using System;
using System.Collections.Generic;
using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Persistence;
using IncrementalGalaxy.Core.Session;
using IncrementalGalaxy.Core.Settings;
using IncrementalGalaxy.Core.Simulation;
using IncrementalGalaxy.Core.Simulation.Events;
using IncrementalGalaxy.Core.Stats;
using IncrementalGalaxy.Runtime.Input;
using IncrementalGalaxy.Runtime.Rendering;
using IncrementalGalaxy.Runtime.Run;
using IncrementalGalaxy.Runtime.UI;
using UnityEngine;

namespace IncrementalGalaxy.Runtime.App
{
    /// <summary>
    /// Moves the game between its screens: menu, save slots, the hub, a run, its results, the
    /// skill tree, and the ending. It decides what each button and the pause and back buttons do
    /// in each place, and steps the run in progress.
    /// </summary>
    public sealed class GameFlow : IDisposable
    {
        private const int NoSlot = -1;

        /// <summary>The constants of a standard linear step from one run's seed to the next.</summary>
        private const uint SeedMultiplier = 1664525u;
        private const uint SeedIncrement = 1013904223u;

        private readonly GameDefinition _definition;
        private readonly GameUi _ui;
        private readonly InputReader _input;
        private readonly RunController _runs;
        private readonly WorldPresenter _world;
        private readonly PlayerProfiles _profiles;
        private readonly SettingsService _settings;
        private readonly HudPresenter _hud;
        private readonly TreePresenter _tree;
        private readonly SettingsPresenter _settingsPresenter;
        private readonly TutorialPresenter _tutorials;
        private readonly GuidePresenter _guide;
        private readonly ITimeProvider _time;
        private readonly AutoPilot _pilot = new AutoPilot();
        private readonly ScreenView[] _mainScreens;
        private Place _place = Place.Menu;
        private ScreenView _settingsOpener;
        private ScreenView _guideOpener;
        private uint _seed;
        private int _cancelFrame = -1;
        private bool _wasListening;

        public GameFlow(
            GameDefinition definition,
            GameUi ui,
            InputReader input,
            RunController runs,
            WorldPresenter world,
            PlayerProfiles profiles,
            SettingsService settings,
            HudPresenter hud,
            TreePresenter tree,
            SettingsPresenter settingsPresenter,
            TutorialPresenter tutorials,
            GuidePresenter guide,
            ITimeProvider time)
        {
            _definition = definition ?? throw new ArgumentNullException(nameof(definition));
            _ui = ui ?? throw new ArgumentNullException(nameof(ui));
            _input = input != null ? input : throw new ArgumentNullException(nameof(input));
            _runs = runs ?? throw new ArgumentNullException(nameof(runs));
            _world = world ?? throw new ArgumentNullException(nameof(world));
            _profiles = profiles ?? throw new ArgumentNullException(nameof(profiles));
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
            _hud = hud ?? throw new ArgumentNullException(nameof(hud));
            _tree = tree ?? throw new ArgumentNullException(nameof(tree));
            _settingsPresenter = settingsPresenter ?? throw new ArgumentNullException(nameof(settingsPresenter));
            _tutorials = tutorials ?? throw new ArgumentNullException(nameof(tutorials));
            _guide = guide ?? throw new ArgumentNullException(nameof(guide));
            _time = time ?? throw new ArgumentNullException(nameof(time));

            _mainScreens = new ScreenView[] { ui.Hud, ui.Menu, ui.Slots, ui.Hub, ui.Tree, ui.Summary, ui.Victory };
            _seed = (uint)(_time.UtcNow.Ticks & 0xFFFFFFFF) | 1u;
            Subscribe();
        }

        /// <summary>Where the player is in the game. Overlays such as pause sit on top of these.</summary>
        private enum Place
        {
            Menu,
            Slots,
            Hub,
            Tree,
            Run,
            Summary,
            Victory,
        }

        /// <summary>When true, the autopilot plays the player's runs too. For checking the game hands-free.</summary>
        public bool UseAutoPilot { get; set; }

        /// <summary>
        /// The autopilot that plays the player's runs, when a check wants another than the
        /// careful one: one that steers round nothing, to watch what danger does, or one that
        /// charges rivals. The run behind the menu always flies with care.
        /// </summary>
        public AutoPilot RunPilot { get; set; }

        /// <summary>Opens the main menu. Call once, after construction.</summary>
        public void Start()
        {
            EnterMenu();
        }

        /// <summary>Advances the run in progress and draws it. Call once per frame.</summary>
        public void Tick(float deltaTime)
        {
            RunSimulation run = _runs.Simulation;
            if (run != null)
            {
                bool isDemo = _place == Place.Menu || _place == Place.Slots;
                bool isPlaying = _place == Place.Run && !_runs.IsPaused;
                PlayerIntent intent = default;
                if (isDemo)
                {
                    intent = _pilot.Decide(run);
                }
                else if (isPlaying && UseAutoPilot)
                {
                    intent = (RunPilot ?? _pilot).Decide(run);
                }
                else if (isPlaying)
                {
                    intent = _input.Read(run.Player.Position);
                }

                // Presses made anywhere but in live play (a click on a menu button, say) are dropped,
                // so they can't fire an ability the moment play starts.
                if (_runs.Tick(deltaTime, in intent) > 0 || !isPlaying)
                {
                    _input.ClearPresses();
                }

                // Ending a run can swap in another one, or none.
                run = _runs.Simulation;
                if (run != null)
                {
                    float presentDelta = _runs.IsPaused ? 0f : deltaTime;
                    if (_place == Place.Run)
                    {
                        _hud.Present(run, presentDelta);
                        ShowStageTutorials(run);
                    }

                    _world.Present(run, _runs.Alpha, presentDelta);
                    run.Events.Clear();
                }
            }

            _wasListening = _settingsPresenter.IsListening;
        }

        /// <summary>Call when the game window gains or loses focus.</summary>
        public void OnFocusChanged(bool hasFocus)
        {
            if (hasFocus || _place != Place.Run || _runs.IsPaused || !_settings.Current.PauseWhenUnfocused)
            {
                return;
            }

            if (_runs.Simulation != null && !_runs.Simulation.State.HasEnded)
            {
                SetPaused(true);
            }
        }

        /// <summary>Banks a run in progress and saves. Call when the game is closing.</summary>
        public void Shutdown()
        {
            if (_profiles.Current != null && _place == Place.Run && _runs.Simulation != null)
            {
                BankRun();
            }

            _profiles.Close();
        }

        public void Dispose()
        {
            _ui.Menu.ContinueClicked -= OnMenuContinue;
            _ui.Menu.PlayClicked -= OnMenuPlay;
            _ui.Menu.SettingsClicked -= OnMenuSettings;
            _ui.Menu.QuitClicked -= OnQuit;
            _ui.Slots.PlayClicked -= OnSlotPlay;
            _ui.Slots.DeleteClicked -= OnSlotDelete;
            _ui.Slots.RestoreClicked -= OnSlotRestore;
            _ui.Slots.BackClicked -= OnSlotsBack;
            _ui.Tree.LaunchClicked -= OnLaunch;
            _ui.Tree.BackClicked -= OnTreeBack;
            _ui.Summary.ContinueClicked -= OnSummaryContinue;
            _ui.Hub.LaunchClicked -= OnHubLaunch;
            _ui.Hub.TreeClicked -= OnHubTree;
            _ui.Hub.SettingsClicked -= OnHubSettings;
            _ui.Hub.MenuClicked -= OnHubMenu;
            _ui.Hub.GuideClicked -= OnHubGuide;
            _ui.Pause.GuideClicked -= OnPauseGuide;
            _ui.Guide.BackClicked -= CloseGuide;
            _ui.Summary.AgainClicked -= OnSummaryAgain;
            _ui.Victory.KeepPlayingClicked -= OnVictoryKeepPlaying;
            _ui.Victory.MenuClicked -= OnVictoryMenu;
            _ui.Pause.ResumeClicked -= OnResume;
            _ui.Pause.SettingsClicked -= OnPauseSettings;
            _ui.Pause.EndRunClicked -= OnEndRun;
            _ui.Pause.MenuClicked -= OnPauseMenu;
            _ui.Settings.BackClicked -= CloseSettings;
            _input.PausePressed -= OnPausePressed;
            _input.BackPressed -= OnBackPressed;
            _runs.RunEnded -= OnRunEnded;
            _tree.NodeBought -= OnNodeBought;
            _tutorials.Finished -= OnTutorialsFinished;
        }

        private void Subscribe()
        {
            _ui.Menu.ContinueClicked += OnMenuContinue;
            _ui.Menu.PlayClicked += OnMenuPlay;
            _ui.Menu.SettingsClicked += OnMenuSettings;
            _ui.Menu.QuitClicked += OnQuit;
            _ui.Slots.PlayClicked += OnSlotPlay;
            _ui.Slots.DeleteClicked += OnSlotDelete;
            _ui.Slots.RestoreClicked += OnSlotRestore;
            _ui.Slots.BackClicked += OnSlotsBack;
            _ui.Tree.LaunchClicked += OnLaunch;
            _ui.Tree.BackClicked += OnTreeBack;
            _ui.Summary.ContinueClicked += OnSummaryContinue;
            _ui.Hub.LaunchClicked += OnHubLaunch;
            _ui.Hub.TreeClicked += OnHubTree;
            _ui.Hub.SettingsClicked += OnHubSettings;
            _ui.Hub.MenuClicked += OnHubMenu;
            _ui.Hub.GuideClicked += OnHubGuide;
            _ui.Pause.GuideClicked += OnPauseGuide;
            _ui.Guide.BackClicked += CloseGuide;
            _ui.Summary.AgainClicked += OnSummaryAgain;
            _ui.Victory.KeepPlayingClicked += OnVictoryKeepPlaying;
            _ui.Victory.MenuClicked += OnVictoryMenu;
            _ui.Pause.ResumeClicked += OnResume;
            _ui.Pause.SettingsClicked += OnPauseSettings;
            _ui.Pause.EndRunClicked += OnEndRun;
            _ui.Pause.MenuClicked += OnPauseMenu;
            _ui.Settings.BackClicked += CloseSettings;
            _input.PausePressed += OnPausePressed;
            _input.BackPressed += OnBackPressed;
            _runs.RunEnded += OnRunEnded;
            _tree.NodeBought += OnNodeBought;
            _tutorials.Finished += OnTutorialsFinished;
        }

        private IRandom NextRandom()
        {
            // A simple step to a new seed, so every run of a session lays space out differently.
            _seed = (_seed * SeedMultiplier) + SeedIncrement;
            return new XorShiftRandom(_seed);
        }

        private string StageName(int index)
        {
            return _definition.Stages[Math.Clamp(index, 0, _definition.Stages.Count - 1)].Name;
        }

        private void ShowOnly(ScreenView screen)
        {
            foreach (ScreenView candidate in _mainScreens)
            {
                candidate.SetShownState(candidate == screen);
            }
        }

        // Menu and save slots.

        private void EnterMenu()
        {
            _tree.Close();
            _profiles.Close();
            _ui.Pause.Hide();
            StartDemo();
            RefreshMenu();
            ShowOnly(_ui.Menu);
            _place = Place.Menu;
        }

        /// <summary>The menu shows the game playing itself, so the first thing a player sees is the game.</summary>
        private void StartDemo()
        {
            GameSession demo = new GameSession(_definition, new Profile(_definition.Tree, _time.UtcNow), _time);
            RunSimulation run = demo.StartRun(NextRandom());
            _runs.Begin(run);
            _world.Begin(run);
        }

        private void RefreshMenu()
        {
            int recent = _profiles.MostRecentSlot;
            if (recent == NoSlot)
            {
                _ui.Menu.SetContinue(false, string.Empty);
                return;
            }

            SlotSummary summary = _profiles.Summary(recent);
            _ui.Menu.SetContinue(true, $"Slot {recent + 1}  -  {StageName(summary.BestStage)}  -  {Ui.Count(summary.RunsPlayed, "run")}");
        }

        private void ShowSlots()
        {
            _ui.Slots.SetSlots(_profiles.Summaries(), StageName);
            ShowOnly(_ui.Slots);
            _ui.Slots.RestoreFocus();
            _place = Place.Slots;
        }

        private void OpenSlot(int slot)
        {
            GameSession session = _profiles.Open(slot);

            // A new player goes straight into a run. The tree means nothing before one.
            if (session.Profile.RunsPlayed == 0)
            {
                StartRun();
            }
            else
            {
                ShowHub();
            }
        }

        private void OnMenuContinue()
        {
            if (_place != Place.Menu)
            {
                return;
            }

            int recent = _profiles.MostRecentSlot;
            if (recent == NoSlot)
            {
                ShowSlots();
            }
            else
            {
                OpenSlot(recent);
            }
        }

        private void OnMenuPlay()
        {
            if (_place != Place.Menu)
            {
                return;
            }

            // With nothing saved and nothing to restore there is no choice to make.
            bool hasAnySave = false;
            foreach (SlotSummary summary in _profiles.Summaries())
            {
                hasAnySave |= summary.Exists || summary.CanRestore;
            }

            if (hasAnySave)
            {
                ShowSlots();
            }
            else
            {
                OpenSlot(0);
            }
        }

        private void OnMenuSettings()
        {
            if (_place == Place.Menu)
            {
                OpenSettings(_ui.Menu);
            }
        }

        private void OnQuit()
        {
            if (_place != Place.Menu)
            {
                return;
            }

#if UNITY_EDITOR
            UnityEditor.EditorApplication.ExitPlaymode();
#else
            Application.Quit();
#endif
        }

        private void OnSlotPlay(int slot)
        {
            if (_place == Place.Slots && !_ui.Dialog.IsShown)
            {
                OpenSlot(slot);
            }
        }

        private void OnSlotDelete(int slot)
        {
            if (_place != Place.Slots)
            {
                return;
            }

            _ui.Dialog.Ask(
                $"Delete slot {slot + 1}?",
                "The save is set aside, and this screen can restore it.",
                "Delete",
                () =>
                {
                    _profiles.Delete(slot);
                    ShowSlots();
                },
                _ui.Slots.RestoreFocus);
        }

        private void OnSlotRestore(int slot)
        {
            if (_place == Place.Slots)
            {
                _profiles.Restore(slot);
                ShowSlots();
            }
        }

        private void OnSlotsBack()
        {
            if (_place != Place.Slots)
            {
                return;
            }

            RefreshMenu();
            ShowOnly(_ui.Menu);
            _place = Place.Menu;
        }

        // The run.

        private void StartRun()
        {
            GameSession session = _profiles.Current;
            RunSimulation run = session.StartRun(NextRandom());
            _runs.Begin(run);
            _world.Begin(run);
            _hud.Begin(run, session.Profile);
            _input.ClearPresses();
            _ui.Pause.Hide();
            ShowOnly(_ui.Hud);
            _place = Place.Run;
        }

        private void SetPaused(bool paused)
        {
            _runs.IsPaused = paused;
            _ui.Pause.SetShownState(paused);
            _input.ClearPresses();
        }

        // Tutorials.

        /// <summary>
        /// A stage reached for the first time ever gets a card, and the run waits until the
        /// player has read it. The pause menu stays closed: the card is the pause.
        /// </summary>
        private void ShowStageTutorials(RunSimulation run)
        {
            IReadOnlyList<EvolveEvent> evolves = run.Events.Evolves;
            for (int i = 0; i < evolves.Count; i++)
            {
                if (evolves[i].IsDiscovery)
                {
                    _tutorials.ShowStage(_definition.Stages[evolves[i].Stage], evolves[i].Elements);
                    if (evolves[i].Elements > 0d)
                    {
                        // The card says what elements are for, so the save has now been taught it.
                        _profiles.Current.Profile.Learn(Lessons.Elements);
                    }
                }
            }

            if (_tutorials.IsShowing && !_runs.IsPaused && !run.State.HasEnded)
            {
                _runs.IsPaused = true;
                _input.ClearPresses();
            }
        }

        /// <summary>Buying a node that unlocks something new explains it straight away.</summary>
        private void OnNodeBought(SkillNodeDef node)
        {
            if (node.Unlocks != FeatureId.None)
            {
                _tutorials.ShowUnlock(node);
            }
        }

        private void OnTutorialsFinished()
        {
            _input.ClearPresses();
            if (_place == Place.Run && !_ui.Pause.IsShown)
            {
                _runs.IsPaused = false;
            }
            else if (_place == Place.Tree)
            {
                _ui.Tree.RestoreFocus();
            }
        }

        /// <summary>Ends the run now and adds what it earned to the profile, without a results screen.</summary>
        private void BankRun()
        {
            RunSimulation run = _runs.Simulation;
            if (!run.State.HasEnded)
            {
                run.Abandon();
            }

            _profiles.Current.CompleteRun(run.BuildResult());
            _runs.Clear();
        }

        private void OnRunEnded(RunSimulation run)
        {
            if (_place != Place.Run)
            {
                if (_place == Place.Menu || _place == Place.Slots)
                {
                    StartDemo();
                }

                return;
            }

            SetPaused(false);
            GameSession session = _profiles.Current;

            // The first results screen is where the skill tree is explained. It is learned before
            // the run is banked, so it is saved with the run.
            bool explainsTree = session.Profile.Learn(Lessons.Tree);
            RunOutcome outcome = session.CompleteRun(run.BuildResult());
            NumberNotation notation = _settings.Notation;

            // The ending gets its own screen the first time. Later wins are ordinary results.
            if (outcome.IsFirstVictory)
            {
                _ui.Victory.Present(RunSummary.VictoryStats(session.Profile, outcome, notation));
                ShowOnly(_ui.Victory);
                _place = Place.Victory;
                return;
            }

            List<string> discoveries = RunSummary.Discoveries(outcome, _definition);
            if (explainsTree)
            {
                discoveries.Add(Lessons.WithId(Lessons.Tree).Prompt);
            }

            _ui.Summary.Present(
                RunSummary.Title(outcome.Result.Reason),
                RunSummary.Subtitle(outcome, _definition, notation),
                RunSummary.Lines(outcome, notation),
                discoveries);
            ShowOnly(_ui.Summary);
            _place = Place.Summary;
        }

        private void OnResume()
        {
            if (_place == Place.Run)
            {
                SetPaused(false);
            }
        }

        private void OnEndRun()
        {
            if (_place != Place.Run || _runs.Simulation == null)
            {
                return;
            }

            // The next step of the run reports the ending, which opens the results as usual.
            _runs.Simulation.Abandon();
            SetPaused(false);
        }

        private void OnPauseSettings()
        {
            if (_place == Place.Run && _runs.IsPaused)
            {
                OpenSettings(_ui.Pause);
            }
        }

        private void OnPauseMenu()
        {
            if (_place != Place.Run || _runs.Simulation == null)
            {
                return;
            }

            BankRun();
            EnterMenu();
        }

        // Between runs.

        private void ShowTree()
        {
            _runs.Clear();
            _world.Hide();
            _tree.Open(_profiles.Current);
            ShowOnly(_ui.Tree);
            _place = Place.Tree;
        }

        private void OnLaunch()
        {
            if (_place == Place.Tree)
            {
                StartRun();
            }
        }

        private void OnTreeBack()
        {
            if (_place == Place.Tree)
            {
                ShowHub();
            }
        }

        private void OnSummaryContinue()
        {
            if (_place == Place.Summary)
            {
                ShowHub();
            }
        }

        // The hub.

        /// <summary>The home base between runs. Every way out of a run's results comes back here.</summary>
        private void ShowHub()
        {
            _runs.Clear();
            _world.Hide();
            _tree.Close();
            Profile profile = _profiles.Current.Profile;
            _ui.Hub.Present(
                HubSummary.Title(profile, _definition),
                HubSummary.Goal(profile, _definition),
                HubSummary.Lines(profile, _settings.Notation),
                HubSummary.UpgradesReady(profile) > 0);
            ShowOnly(_ui.Hub);
            _ui.Hub.RestoreFocus();
            _place = Place.Hub;
        }

        private void OnHubLaunch()
        {
            if (_place == Place.Hub)
            {
                StartRun();
            }
        }

        private void OnHubTree()
        {
            if (_place == Place.Hub)
            {
                ShowTree();
            }
        }

        private void OnHubSettings()
        {
            if (_place == Place.Hub)
            {
                OpenSettings(_ui.Hub);
            }
        }

        private void OnHubMenu()
        {
            if (_place == Place.Hub)
            {
                EnterMenu();
            }
        }

        private void OnSummaryAgain()
        {
            if (_place == Place.Summary)
            {
                StartRun();
            }
        }

        private void OnVictoryKeepPlaying()
        {
            if (_place == Place.Victory)
            {
                ShowHub();
            }
        }

        private void OnVictoryMenu()
        {
            if (_place == Place.Victory)
            {
                EnterMenu();
            }
        }

        // Settings, pause and back.

        private void OpenSettings(ScreenView opener)
        {
            _settingsOpener = opener;
            opener.Hide();
            _ui.Settings.Show();
        }

        private void CloseSettings()
        {
            if (!_ui.Settings.IsShown)
            {
                return;
            }

            _settingsPresenter.CancelListening();
            _ui.Settings.Hide();
            ScreenView opener = _settingsOpener;
            _settingsOpener = null;
            opener?.Show();
        }

        private void OnPauseGuide()
        {
            if (_place == Place.Run && _runs.IsPaused)
            {
                OpenGuide(_ui.Pause);
            }
        }

        private void OnHubGuide()
        {
            if (_place == Place.Hub)
            {
                OpenGuide(_ui.Hub);
            }
        }

        /// <summary>Opens the guide over the screen that asked for it, which comes back when it closes.</summary>
        private void OpenGuide(ScreenView opener)
        {
            _guideOpener = opener;
            opener.Hide();
            _guide.Open(_profiles.Current.Profile);
            _ui.Guide.Show();
        }

        private void CloseGuide()
        {
            if (!_ui.Guide.IsShown)
            {
                return;
            }

            _ui.Guide.Hide();
            ScreenView opener = _guideOpener;
            _guideOpener = null;
            opener?.Show();
        }

        private void OnPausePressed()
        {
            if (!TakeCancelPress())
            {
                return;
            }

            bool inLivePlay = _place == Place.Run && !_ui.Settings.IsShown && !_ui.Guide.IsShown && !_ui.Dialog.IsShown && !_tutorials.IsShowing;
            if (!inLivePlay)
            {
                GoBack();
            }
            else if (_runs.Simulation != null && !_runs.Simulation.State.HasEnded)
            {
                SetPaused(!_runs.IsPaused);
            }
        }

        private void OnBackPressed()
        {
            if (TakeCancelPress())
            {
                GoBack();
            }
        }

        /// <summary>
        /// Escape is both the pause key and the back key, so one press raises both. Only the
        /// first of the two in a frame is acted on.
        /// </summary>
        private bool TakeCancelPress()
        {
            if (_cancelFrame == Time.frameCount)
            {
                return false;
            }

            _cancelFrame = Time.frameCount;
            return true;
        }

        private void GoBack()
        {
            if (_ui.Dialog.IsShown)
            {
                _ui.Dialog.Cancel();
            }
            else if (_tutorials.IsShowing)
            {
                _tutorials.Dismiss();
            }
            else if (_ui.Guide.IsShown)
            {
                CloseGuide();
            }
            else if (_ui.Settings.IsShown)
            {
                // The press that cancels a rebind must not also close the screen.
                if (_settingsPresenter.IsListening || _wasListening)
                {
                    _settingsPresenter.CancelListening();
                }
                else
                {
                    CloseSettings();
                }
            }
            else if (_place == Place.Slots)
            {
                OnSlotsBack();
            }
            else if (_place == Place.Tree)
            {
                OnTreeBack();
            }
            else if (_place == Place.Run && _runs.IsPaused)
            {
                SetPaused(false);
            }
        }
    }
}
