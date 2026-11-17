using System;
using System.Collections.Generic;
using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Simulation;
using IncrementalGalaxy.Core.Simulation.Events;
using IncrementalGalaxy.Runtime.Common;
using IncrementalGalaxy.Runtime.Config;
using IncrementalGalaxy.Runtime.Run;
using UnityEngine;

namespace IncrementalGalaxy.Runtime.Rendering
{
    /// <summary>
    /// Shows a run: draws the bodies, moves the camera, and turns what happened in the simulation
    /// into feedback. The amounts are deliberately moderate: research on game feel found both no
    /// feedback and extreme feedback worse than a medium dose.
    /// </summary>
    public sealed class WorldPresenter
    {
        private const float HitFreezeSeconds = 0.08f;
        private const float EvolveFreezeSeconds = 0.1f;
        private const float ShatterFreezeSeconds = 0.03f;
        private const int MaxAbsorbBurstsPerFrame = 10;
        private const int MaxShatterEffectsPerFrame = 6;

        private static readonly Color HitColor = new Color(1f, 0.3f, 0.25f, 0.9f);
        private static readonly Color TimeColor = new Color(0.5f, 0.95f, 1f, 0.9f);

        private readonly GameConfig _config;
        private readonly BodyRenderer _bodies;
        private readonly BackdropRenderer _backdrop;
        private readonly CameraRig _camera;
        private readonly BurstEffects _bursts;
        private readonly RunController _runs;
        private readonly PulseEffects _pulses = new PulseEffects();
        private readonly ImpactEffects _impacts;

        public WorldPresenter(GameConfig config, BodyRenderer bodies, BackdropRenderer backdrop, CameraRig camera, BurstEffects bursts, RunController runs)
        {
            _config = config ?? throw new ArgumentNullException(nameof(config));
            _bodies = bodies;
            _backdrop = backdrop;
            _camera = camera;
            _bursts = bursts;
            _runs = runs ?? throw new ArgumentNullException(nameof(runs));
            _impacts = new ImpactEffects(config, bursts, _pulses);
            _bodies.Construct(config);
        }

        /// <summary>The player's position this frame, between the last two simulation steps.</summary>
        public Vector2 PlayerPosition { get; private set; }

        /// <summary>Call when a run starts, to reset effects and put the camera on the player.</summary>
        public void Begin(RunSimulation simulation)
        {
            _pulses.Clear();
            _bursts.Clear();
            PlayerPosition = simulation.Player.Position.ToVector2();
            _camera.Snap(simulation, PlayerPosition);
            _backdrop.Tint = StageOf(simulation).AccentColor;
            _backdrop.ZoomLog = _camera.CoverageLog;
        }

        /// <summary>Draws one frame of the run and plays the feedback for everything that just happened.</summary>
        public void Present(RunSimulation simulation, float alpha, float deltaTime)
        {
            PlayerState player = simulation.Player;
            PlayerPosition = Vec2.Lerp(player.PreviousPosition, player.Position, alpha).ToVector2();

            PlayEvents(simulation);
            _pulses.Tick(deltaTime);
            _camera.Sync(simulation, PlayerPosition, deltaTime);
            _backdrop.ZoomLog = _camera.CoverageLog;
            _backdrop.Tint = Color.Lerp(_backdrop.Tint, StageOf(simulation).AccentColor, 1f - Mathf.Exp(-2f * deltaTime));
            _bodies.Render(simulation, alpha, _pulses, deltaTime, _camera.ViewHalfSize);
        }

        /// <summary>Stops drawing the world, for screens that don't show a run.</summary>
        public void Hide()
        {
            _bodies.Clear();
            _pulses.Clear();
            _bursts.Clear();
        }

        private StageConfig StageOf(RunSimulation simulation)
        {
            return _config.Stages[Mathf.Min(simulation.Player.Stage, _config.Stages.Count - 1)];
        }

        private Color ColorOf(int type)
        {
            Color color = _config.BodyTypes[type].ColorA;
            color.a = 1f;
            return color;
        }

        private void PlayEvents(RunSimulation simulation)
        {
            SimEvents events = simulation.Events;
            Color accent = StageOf(simulation).AccentColor;

            IReadOnlyList<AbsorbEvent> absorbs = events.Absorbs;
            for (int i = 0; i < absorbs.Count && i < MaxAbsorbBurstsPerFrame; i++)
            {
                AbsorbEvent absorb = absorbs[i];
                int count = Mathf.Clamp(Mathf.RoundToInt(absorb.Radius * 22f), 2, 10);
                _bursts.Emit(absorb.Position.ToVector2(), ColorOf(absorb.Type), count, 2.6f, Mathf.Clamp(absorb.Radius * 0.5f, 0.06f, 0.2f), 0.35f);
                if (absorb.MassGain > 0.04f)
                {
                    _camera.Shake(Mathf.Min(0.02f + absorb.MassGain, 0.12f));
                }
            }

            IReadOnlyList<CaptureEvent> captures = events.Captures;
            for (int i = 0; i < captures.Count; i++)
            {
                CaptureEvent capture = captures[i];
                Vector2 position = capture.Position.ToVector2();
                _pulses.Add(position, capture.Radius, capture.Radius * 3.2f, 0.4f, WithAlpha(accent, 0.9f), 0.06f);
                _bursts.Emit(position, WithAlpha(accent, 1f), 6, 2f, 0.1f, 0.4f);
            }

            PlayShatters(simulation);

            IReadOnlyList<BounceEvent> bounces = events.Bounces;
            for (int i = 0; i < bounces.Count; i++)
            {
                _camera.Shake(Mathf.Clamp(bounces[i].Impact * 0.03f, 0.04f, 0.2f));
            }

            IReadOnlyList<PlayerHitEvent> hits = events.PlayerHits;
            for (int i = 0; i < hits.Count; i++)
            {
                PlayerHitEvent hit = hits[i];
                Vector2 position = hit.Position.ToVector2();
                _pulses.Add(position, 1f, hit.Destroyed ? 9f : 5f, 0.55f, HitColor, 0.075f);
                _bursts.Emit(position, HitColor, hit.Destroyed ? 40 : 18, 6f, 0.16f, 0.6f);
                _camera.Shake(hit.Destroyed ? 0.8f : 0.5f);
                _runs.Freeze(HitFreezeSeconds);
            }

            IReadOnlyList<EvolveEvent> evolves = events.Evolves;
            for (int i = 0; i < evolves.Count; i++)
            {
                Color stageColor = WithAlpha(_config.Stages[Mathf.Min(evolves[i].Stage, _config.Stages.Count - 1)].AccentColor, 1f);
                _pulses.Add(PlayerPosition, 1f, 16f, 0.9f, stageColor, 0.09f);
                _pulses.Add(PlayerPosition, 1f, 10f, 0.7f, stageColor, 0.07f);
                _pulses.Add(PlayerPosition, 1f, 5f, 0.5f, Color.white, 0.05f);
                _bursts.Emit(PlayerPosition, stageColor, 36, 7f, 0.18f, 0.8f);
                _camera.Shake(0.45f);
                _runs.Freeze(EvolveFreezeSeconds);
            }

            IReadOnlyList<TimeBonusEvent> timeBonuses = events.TimeBonuses;
            for (int i = 0; i < timeBonuses.Count; i++)
            {
                _pulses.Add(timeBonuses[i].Position.ToVector2(), 0.4f, 2.4f, 0.5f, TimeColor, 0.065f);
            }

            IReadOnlyList<AbilityEvent> abilities = events.Abilities;
            for (int i = 0; i < abilities.Count; i++)
            {
                PlayAbility(simulation, abilities[i], accent);
            }
        }

        /// <summary>
        /// Everything that broke this frame. A ring of bodies can ram one rival many times in a
        /// frame: they share one shake, the strongest, and only the first few are drawn. The
        /// shake goes with how much broke off and how near it was, and the game holds still
        /// only for an impact the player itself is part of.
        /// </summary>
        private void PlayShatters(RunSimulation simulation)
        {
            IReadOnlyList<ShatterEvent> shatters = simulation.Events.Shatters;
            float shatterSpeed = simulation.Definition.Tuning.ImpactShatterSpeed;
            float viewHalfHeight = _camera.ViewHalfSize.y;

            // Where the player was in the step the events are from, not where it is drawn between steps.
            Vec2 player = simulation.Player.Position;
            float shake = 0f;
            bool freezes = false;
            int drawn = 0;
            for (int i = 0; i < shatters.Count; i++)
            {
                ShatterEvent shatter = shatters[i];
                float distance = (shatter.Position - player).Length;
                shake = Mathf.Max(shake, ImpactDose.Shake(shatter.Broken, distance, viewHalfHeight));
                freezes |= shatter.Kind == ShatterKind.Impact && ImpactDose.Freezes(shatter.Broken, shatter.Destroyed, distance);

                // The player's own impacts are drawn first, so a ring grinding at a rival
                // beside it can't use up the few that are drawn.
                if (ImpactDose.IsThePlayers(distance) && drawn < MaxShatterEffectsPerFrame)
                {
                    _impacts.Play(shatter, shatterSpeed, !_camera.ReducedMotion);
                    drawn++;
                }
            }

            for (int i = 0; i < shatters.Count && drawn < MaxShatterEffectsPerFrame; i++)
            {
                ShatterEvent shatter = shatters[i];
                if (!ImpactDose.IsThePlayers((shatter.Position - player).Length))
                {
                    _impacts.Play(shatter, shatterSpeed, !_camera.ReducedMotion);
                    drawn++;
                }
            }

            _camera.Shake(shake);
            if (freezes)
            {
                _runs.Freeze(ShatterFreezeSeconds);
            }
        }

        private void PlayAbility(RunSimulation simulation, AbilityEvent ability, Color accent)
        {
            Vector2 position = ability.Position.ToVector2();
            switch (ability.Ability)
            {
                case AbilityId.Dash:
                    _bursts.EmitCone(position, -ability.Direction.ToVector2(), 28f, WithAlpha(accent, 1f), 14, 6f, 0.14f, 0.35f);
                    _camera.Shake(0.1f);
                    break;

                case AbilityId.Surge:
                    _pulses.Add(position, simulation.Stats.GravityReach * 1.6f, 1f, 0.45f, WithAlpha(accent, 0.8f), 0.05f);
                    break;

                case AbilityId.Shockwave:
                    _pulses.Add(position, 1f, simulation.Stats.ShockwaveRadius, 0.45f, Color.white, 0.1f);
                    _pulses.Add(position, 1f, simulation.Stats.ShockwaveRadius * 0.8f, 0.6f, WithAlpha(accent, 0.9f), 0.07f);
                    _camera.Shake(0.4f);
                    break;
            }
        }

        private static Color WithAlpha(Color color, float alpha)
        {
            color.a = alpha;
            return color;
        }
    }
}
