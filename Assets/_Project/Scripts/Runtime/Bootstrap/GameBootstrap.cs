using System.IO;
using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Persistence;
using IncrementalGalaxy.Core.Settings;
using IncrementalGalaxy.Core.Simulation;
using IncrementalGalaxy.Runtime.App;
using IncrementalGalaxy.Runtime.Common;
using IncrementalGalaxy.Runtime.Config;
using IncrementalGalaxy.Runtime.Input;
using IncrementalGalaxy.Runtime.Persistence;
using IncrementalGalaxy.Runtime.Rendering;
using IncrementalGalaxy.Runtime.Run;
using IncrementalGalaxy.Runtime.UI;
using UnityEngine;
using UnityEngine.UIElements;

namespace IncrementalGalaxy.Runtime.Bootstrap
{
    /// <summary>
    /// The scene's composition root. It builds the game's services, hands every view and
    /// presenter what it needs, and forwards Unity's frame and lifetime messages to the game
    /// flow. Nothing else in the scene looks anything up.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class GameBootstrap : MonoBehaviour
    {
        private const string SaveFolder = "Saves";

        [Header("Data")]
        [SerializeField] private GameConfig _config;

        [Header("Scene objects")]
        [SerializeField] private InputReader _input;
        [SerializeField] private BodyRenderer _bodies;
        [SerializeField] private BackdropRenderer _backdrop;
        [SerializeField] private CameraRig _cameraRig;
        [SerializeField] private BurstEffects _bursts;
        [SerializeField] private UiHost _ui;

        [Header("Debug")]
        [Tooltip("Lets the autopilot play the player's runs, for looking at the game without touching the controls.")]
        [SerializeField] private bool _autoPilot;

        private RunController _runs;
        private KeyBindings _bindings;
        private ControlHints _hints;
        private SettingsApplier _settingsApplier;
        private SettingsPresenter _settingsPresenter;
        private TreePresenter _treePresenter;
        private TutorialPresenter _tutorials;
        private GameFlow _flow;

        /// <summary>When true, the autopilot plays instead of the player.</summary>
        public bool UseAutoPilot
        {
            get => _autoPilot;
            set => _autoPilot = value;
        }

        /// <summary>The autopilot that plays, when a check wants another than the careful one. Null for the careful one.</summary>
        public AutoPilot RunPilot { get; set; }

        /// <summary>The run in progress, if any. For tests and debugging.</summary>
        public RunSimulation CurrentRun => _runs != null ? _runs.Simulation : null;

        /// <summary>The element every screen hangs from. For the editor's hands-free play checks.</summary>
        internal VisualElement UiRoot => _ui.Root;

        // Start, not Awake: by now the UI document has built its root element.
        private void Start()
        {
            GameDefinition definition = _config.BuildDefinition();
            foreach (string error in DefinitionValidator.Validate(definition))
            {
                Debug.LogError("Game config: " + error, _config);
            }

            UnityLog log = new UnityLog();
            SystemTimeProvider time = new SystemTimeProvider();
            FileSaveStorage storage = new FileSaveStorage(Path.Combine(Application.persistentDataPath, SaveFolder));
            JsonSaveSerializer serializer = new JsonSaveSerializer();
            SaveService saves = new SaveService(storage, serializer, new SaveMigrator(new ISaveMigration[] { new LessonsMigration() }, SaveData.CurrentVersion), log);
            SettingsService settings = new SettingsService(storage, serializer, log);
            settings.Load();

            _bindings = new KeyBindings(_input.Actions, _input.MoveAction, _input.DashAction, _input.SurgeAction, _input.ShockwaveAction, _input.PauseAction);
            _bindings.Load(settings.Current.BindingOverrides);
            _hints = new ControlHints(_input, _bindings);

            GameUi ui = new GameUi(_ui.Root, definition.Tree);
            _runs = new RunController();
            WorldPresenter world = new WorldPresenter(_config, _bodies, _backdrop, _cameraRig, _bursts, _runs);
            _settingsApplier = new SettingsApplier(settings, _cameraRig, _backdrop, ui.Floating);
            _settingsPresenter = new SettingsPresenter(ui.Settings, settings, _bindings, ui.Dialog);
            _treePresenter = new TreePresenter(ui.Tree, definition, settings, _hints);
            _tutorials = new TutorialPresenter(ui.Tutorial, _hints);
            HudPresenter hud = new HudPresenter(ui.Hud, ui.Floating, _config, _cameraRig.Camera, _hints, settings);
            PlayerProfiles profiles = new PlayerProfiles(definition, saves, time, log);

            GuidePresenter guide = new GuidePresenter(ui.Guide, _hints);

            _flow = new GameFlow(definition, ui, _input, _runs, world, profiles, settings, hud, _treePresenter, _settingsPresenter, _tutorials, guide, time);
            _flow.Start();
        }

        private void Update()
        {
            if (_flow == null)
            {
                return;
            }

            _flow.UseAutoPilot = _autoPilot;
            _flow.RunPilot = RunPilot;
            _flow.Tick(Time.deltaTime);
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (_flow != null)
            {
                _flow.OnFocusChanged(hasFocus);
            }
        }

        private void OnApplicationQuit()
        {
            if (_flow != null)
            {
                _flow.Shutdown();
            }
        }

        private void OnDestroy()
        {
            if (_flow == null)
            {
                return;
            }

            _flow.Shutdown();
            _flow.Dispose();
            _treePresenter.Dispose();
            _tutorials.Dispose();
            _settingsPresenter.Dispose();
            _settingsApplier.Dispose();
            _hints.Dispose();
            _bindings.Dispose();
            _flow = null;
        }

#if UNITY_EDITOR
        internal void Configure(GameConfig config, InputReader input, BodyRenderer bodies, BackdropRenderer backdrop, CameraRig cameraRig, BurstEffects bursts, UiHost ui)
        {
            _config = config;
            _input = input;
            _bodies = bodies;
            _backdrop = backdrop;
            _cameraRig = cameraRig;
            _bursts = bursts;
            _ui = ui;
        }
#endif
    }
}
