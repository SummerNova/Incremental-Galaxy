using System;
using System.Collections.Generic;
using System.Globalization;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Formatting;
using IncrementalGalaxy.Core.Session;
using IncrementalGalaxy.Core.Settings;
using IncrementalGalaxy.Core.Simulation;
using IncrementalGalaxy.Core.Simulation.Events;
using IncrementalGalaxy.Core.Stats;
using IncrementalGalaxy.Runtime.Common;
using IncrementalGalaxy.Runtime.Config;
using IncrementalGalaxy.Runtime.UI;
using UnityEngine;

namespace IncrementalGalaxy.Runtime.App
{
    /// <summary>
    /// Keeps the HUD in step with the run: the clock, the stage, earnings and abilities, plus
    /// the short messages that teach the game as things first happen. Play is never stopped
    /// for a lesson: each rule gets one short line the first time it matters, chosen by the
    /// <see cref="RunTutor"/>, and can be read again in the guide.
    /// </summary>
    public sealed class HudPresenter
    {
        /// <summary>Text is rebuilt this often, not every frame, so the HUD makes little garbage.</summary>
        private const float RefreshInterval = 0.1f;
        private const float LowTimeSeconds = 10f;

        private const double MinFloatingIncome = 1d;

        /// <summary>"No room" stays beside the orbit count this long after a body was last turned away for room.</summary>
        private const float NoRoomHintSeconds = 1.5f;

        /// <summary>Steady income shows as one number this often, not one per payout, so numbers never pile up.</summary>
        private const float IncomeTextInterval = 0.5f;

        /// <summary>Where income numbers appear, in player radii from the player: on one side, then the other.</summary>
        private const float IncomeTextSide = 1.5f;
        private const float IncomeTextRise = 1.1f;
        private const double PercentPerUnit = 100d;

        /// <summary>Mass losses under one percent are left out of the hit text.</summary>
        private const double MinShownPercent = 1d;

        private readonly HudView _hud;
        private readonly FloatingTextLayer _floating;
        private readonly GameConfig _config;
        private readonly Camera _camera;
        private readonly ControlHints _hints;
        private readonly SettingsService _settings;
        private float _refreshLeft;
        private RunTutor _tutor;
        private double _pendingIncome;
        private int _pendingLost;
        private int _pendingBack;
        private float _moonTextLeft;
        private float _incomeTextLeft;
        private bool _incomeOnRight;

        public HudPresenter(HudView hud, FloatingTextLayer floating, GameConfig config, Camera camera, ControlHints hints, SettingsService settings)
        {
            _hud = hud ?? throw new ArgumentNullException(nameof(hud));
            _floating = floating ?? throw new ArgumentNullException(nameof(floating));
            _config = config != null ? config : throw new ArgumentNullException(nameof(config));
            _camera = camera;
            _hints = hints ?? throw new ArgumentNullException(nameof(hints));
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        }

        /// <summary>Call when a run starts.</summary>
        public void Begin(RunSimulation run, Profile profile)
        {
            _tutor = new RunTutor(profile, run.Definition.Lessons);
            _pendingIncome = 0d;
            _pendingLost = 0;
            _pendingBack = 0;
            _moonTextLeft = 0f;
            _incomeTextLeft = IncomeTextInterval;
            _refreshLeft = RefreshInterval;
            Refresh(run);
            Teach(run);
        }

        /// <summary>Call every frame of a run, before the simulation's events are cleared.</summary>
        public void Present(RunSimulation run, float deltaTime)
        {
            Teach(run);
            PlayEvents(run);
            ShowAbilities(run);
            ShowSteadyIncome(run, deltaTime);
            ShowMoonChanges(run, deltaTime);

            _refreshLeft -= deltaTime;
            if (_refreshLeft <= 0f)
            {
                _refreshLeft = RefreshInterval;
                Refresh(run);
            }
        }

        private static float Fraction(float left, float total)
        {
            return total > 0f ? Mathf.Clamp01(left / total) : 0f;
        }

        private static string Seconds(float seconds)
        {
            return seconds.ToString("0.#", CultureInfo.InvariantCulture) + "s";
        }

        /// <summary>The share of mass a hit cost, as "  -12% mass", or nothing when it cost none worth showing.</summary>
        private static string MassText(double share)
        {
            double percent = share * PercentPerUnit;
            return percent < MinShownPercent ? string.Empty : "  -" + percent.ToString("0", CultureInfo.InvariantCulture) + "% mass";
        }

        private static string Elements(double amount)
        {
            return amount.ToString("0", CultureInfo.InvariantCulture) + (amount == 1d ? " element" : " elements");
        }

        private StageConfig StageOf(int index)
        {
            return _config.Stages[Mathf.Clamp(index, 0, _config.Stages.Count - 1)];
        }

        private void ShowAbilities(RunSimulation run)
        {
            PlayerState player = run.Player;
            ResolvedStats stats = run.Stats;
            _hud.SetAbility(0, run.HasFeature(FeatureId.Dash), "Dash", _hints.Dash, Fraction(player.DashCooldownLeft, stats.DashCooldown));
            _hud.SetAbility(1, run.HasFeature(FeatureId.Surge), "Surge", _hints.Surge, Fraction(player.SurgeCooldownLeft, stats.SurgeCooldown));
            _hud.SetAbility(2, run.HasFeature(FeatureId.Shockwave), "Shockwave", _hints.Shockwave, Fraction(player.ShockwaveCooldownLeft, stats.ShockwaveCooldown));
        }

        private void Refresh(RunSimulation run)
        {
            RunState state = run.State;
            NumberNotation notation = _settings.Notation;
            _hud.SetClock(TimeFormatter.Clock(state.TimeLeft), state.TimeLeft < LowTimeSeconds);

            StageDef stage = run.CurrentStage;
            string detail = run.IsLastStage && stage.GalaxyTarget > 0
                ? $"Galaxy {run.GalaxyScore}/{stage.GalaxyTarget}"
                : MassFormatter.Format(run.DisplayMassKg, notation);
            _hud.SetStage(stage.Name, run.StageProgress, run.IsLastStage ? 0f : run.BankedProgress, detail, StageOf(run.Player.Stage).AccentColor);

            string income = string.Empty;
            if (state.IncomePerSecond > 0d)
            {
                income = "+" + NumberFormatter.Format(state.IncomePerSecond, notation) + "/s";
            }

            _hud.SetStardust(NumberFormatter.Format(Math.Floor(state.StardustEarned), notation), income);

            // Slots can be free while the lanes are not: a stage's lanes only reach so far. When
            // a body has just been turned away for that, the count says why it was not caught.
            bool wasTurnedAway = state.Elapsed - state.RoomRefusedAt <= NoRoomHintSeconds;
            string orbit = $"{state.OrbitCount}/{run.OrbitSlots}" + (wasTurnedAway ? "  no room" : string.Empty);
            _hud.SetOrbit(orbit, state.ElementsEarned > 0d ? "+" + Elements(state.ElementsEarned) : string.Empty);
        }

        /// <summary>
        /// Explains a rule the first time it matters, once for each save, in one line. The
        /// tutor picks the line and paces them.
        /// </summary>
        private void Teach(RunSimulation run)
        {
            Lesson lesson = _tutor.Next(run);
            if (lesson != null)
            {
                _hud.ShowPrompt(lesson.Prompt.Replace("{move}", _hints.Move));
            }
        }

        private void PlayEvents(RunSimulation run)
        {
            SimEvents events = run.Events;
            NumberNotation notation = _settings.Notation;

            IReadOnlyList<EvolveEvent> evolves = events.Evolves;
            for (int i = 0; i < evolves.Count; i++)
            {
                ShowEvolution(evolves[i]);
            }

            IReadOnlyList<IncomeEvent> incomes = events.Incomes;
            for (int i = 0; i < incomes.Count; i++)
            {
                IncomeEvent income = incomes[i];
                if (income.Source == IncomeSource.Orbit)
                {
                    // Orbit income pays out many times a second. It is added up
                    // and shown as one number by ShowSteadyIncome.
                    _pendingIncome += income.Amount;
                }
                else if (income.Amount >= MinFloatingIncome)
                {
                    _floating.Spawn(_camera, income.Position.ToVector2(), "+" + NumberFormatter.Format(income.Amount, notation), FloatingStyle.Stardust);
                }
            }

            IReadOnlyList<TimeBonusEvent> bonuses = events.TimeBonuses;
            for (int i = 0; i < bonuses.Count; i++)
            {
                _floating.Spawn(_camera, bonuses[i].Position.ToVector2(), "+" + Seconds(bonuses[i].Seconds), FloatingStyle.Time);
            }

            IReadOnlyList<PlayerHitEvent> hits = events.PlayerHits;
            for (int i = 0; i < hits.Count; i++)
            {
                PlayerHitEvent hit = hits[i];
                bool shielded = hit.TimeLost <= 0f;
                string text = shielded ? "Shielded" : "-" + Seconds(hit.TimeLost) + MassText(hit.MassLost);
                _floating.Spawn(_camera, hit.Position.ToVector2(), text, shielded ? FloatingStyle.Time : FloatingStyle.Damage);
            }

            // Bodies taken and won back are counted up and shown as one number each, like the
            // steady income: several can go in a second.
            _pendingLost += events.MoonsLost.Count;
            _pendingBack += events.MoonsReturned.Count;
        }

        /// <summary>Says how many bodies were taken from the player, and how many came back, since it last said so.</summary>
        private void ShowMoonChanges(RunSimulation run, float deltaTime)
        {
            _moonTextLeft -= deltaTime;
            if (_moonTextLeft > 0f || (_pendingLost == 0 && _pendingBack == 0))
            {
                return;
            }

            _moonTextLeft = IncomeTextInterval;
            Vector2 at = run.Player.Position.ToVector2();
            if (_pendingLost > 0)
            {
                _floating.Spawn(_camera, at + new Vector2(0f, -IncomeTextRise), "-" + _pendingLost.ToString(CultureInfo.InvariantCulture) + " taken", FloatingStyle.Damage);
                _pendingLost = 0;
            }

            if (_pendingBack > 0)
            {
                _floating.Spawn(_camera, at + new Vector2(0f, IncomeTextRise * 2f), "+" + _pendingBack.ToString(CultureInfo.InvariantCulture) + " back", FloatingStyle.Time);
                _pendingBack = 0;
            }
        }

        private void ShowSteadyIncome(RunSimulation run, float deltaTime)
        {
            _incomeTextLeft -= deltaTime;
            if (_incomeTextLeft > 0f)
            {
                return;
            }

            _incomeTextLeft = IncomeTextInterval;
            if (_pendingIncome < MinFloatingIncome)
            {
                return;
            }

            // Alternating sides keeps two numbers in a row from covering each other.
            _incomeOnRight = !_incomeOnRight;
            Vector2 position = run.Player.Position.ToVector2() + new Vector2(_incomeOnRight ? IncomeTextSide : -IncomeTextSide, IncomeTextRise);
            _floating.Spawn(_camera, position, "+" + NumberFormatter.Format(_pendingIncome, _settings.Notation), FloatingStyle.Stardust);
            _pendingIncome = 0d;
        }

        private void ShowEvolution(in EvolveEvent evolve)
        {
            StageConfig stage = StageOf(evolve.Stage);
            string subtitle = stage.TraitText;
            if (evolve.IsDiscovery && evolve.Elements > 0d)
            {
                subtitle = $"New material: {stage.MaterialName}   +{Elements(evolve.Elements)}\n{stage.TraitText}";
            }

            _hud.ShowBanner(stage.DisplayName.ToUpperInvariant(), subtitle, stage.AccentColor);

            // The stage name and bar should change with the banner, not a tenth of a second later.
            _refreshLeft = 0f;
        }
    }
}
