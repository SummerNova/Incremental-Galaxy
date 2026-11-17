using System;
using System.Collections.Generic;
using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Simulation.Events;
using IncrementalGalaxy.Core.Simulation.Orbits;
using IncrementalGalaxy.Core.Simulation.Systems;
using IncrementalGalaxy.Core.Stats;

namespace IncrementalGalaxy.Core.Simulation
{
    /// <summary>
    /// One run, from a lone asteroid until the clock runs out. Call <see cref="Tick"/> at a fixed
    /// step. It has no Unity dependencies, so tests and the balance bot can run it headless.
    /// </summary>
    public sealed class RunSimulation
    {
        private readonly SimContext _ctx;
        private readonly PlayerSystem _playerSystem = new PlayerSystem();
        private readonly BodySystem _bodySystem = new BodySystem();
        private readonly OrbitMotionSystem _orbitMotionSystem = new OrbitMotionSystem();
        private readonly LargeBodySystem _largeBodySystem = new LargeBodySystem();
        private readonly ForagerSystem _foragerSystem = new ForagerSystem();
        private readonly ContactSystem _contactSystem = new ContactSystem();
        private readonly OrbiterFeedSystem _orbiterFeedSystem = new OrbiterFeedSystem();
        private readonly OrbitCollisionSystem _orbitCollisionSystem = new OrbitCollisionSystem();
        private readonly HierarchySystem _hierarchySystem = new HierarchySystem();
        private readonly ShockwaveSystem _shockwaveSystem = new ShockwaveSystem();
        private readonly IncomeSystem _incomeSystem = new IncomeSystem();
        private readonly GrowthSystem _growthSystem = new GrowthSystem();
        private readonly SpawnSystem _spawnSystem = new SpawnSystem();
        private readonly IStepProfiler _profiler;

        /// <param name="definition">The game's rules and tuning.</param>
        /// <param name="playerStats">Base stats with the skill tree already applied.</param>
        /// <param name="features">The features the skill tree has unlocked.</param>
        /// <param name="random">The random source. Seed it for a repeatable run.</param>
        /// <param name="bestStageBefore">The highest stage the player has ever reached. Stages beyond it award elements.</param>
        /// <param name="profiler">Told when each part of a step finishes, or null to time nothing.</param>
        public RunSimulation(GameDefinition definition, StatBlock playerStats, FeatureSet features, IRandom random, int bestStageBefore, IStepProfiler profiler = null)
        {
            if (definition == null)
            {
                throw new ArgumentNullException(nameof(definition));
            }

            if (definition.Stages.Count == 0)
            {
                throw new ArgumentException("A game definition needs at least one stage.", nameof(definition));
            }

            _profiler = profiler;
            _ctx = new SimContext(definition, playerStats, features, random, bestStageBefore);
            _ctx.ResolveStats();
            _ctx.State.TimeLeft = MathF.Min(_ctx.Stats.RunDuration, definition.Tuning.MaxRunSeconds);
            _ctx.Player.ShieldCharges = _ctx.Stats.ShieldCharges;
            _spawnSystem.Populate(_ctx);
        }

        public GameDefinition Definition => _ctx.Definition;

        /// <summary>The simulation's shared state, for tests that need to set up exact situations.</summary>
        internal SimContext Context => _ctx;

        public PlayerState Player => _ctx.Player;

        public BodyStore Bodies => _ctx.Bodies;

        public SimEvents Events => _ctx.Events;

        public RunState State => _ctx.State;

        public ResolvedStats Stats => _ctx.Stats;

        public StageDef CurrentStage => _ctx.CurrentStage;

        public bool IsLastStage => _ctx.IsLastStage;

        /// <summary>How far through its current stage the player is, from 0 to 1.</summary>
        public float StageProgress => GrowthSystem.StageProgress(_ctx);

        /// <summary>
        /// How much further along its stage the matter still feeding in will take the player, on
        /// the same scale as <see cref="StageProgress"/>.
        /// </summary>
        public float BankedProgress => GrowthSystem.BankedProgress(_ctx);

        /// <summary>A body this close to the player gets captured, if a place in orbit is free.</summary>
        public float CaptureRadius => OrbitRings.CaptureRadius(_ctx);

        /// <summary>How many bodies can orbit the player right now. It grows with mass in the late stages.</summary>
        public int OrbitSlots => _ctx.OrbitSlots;

        /// <summary>The galaxy the player has gathered: every body in its system, bigger ones counting 3 or 5.</summary>
        public int GalaxyScore => _ctx.State.GalaxyScore;

        /// <summary>The radii of the lanes the player's orbiting bodies share, innermost first, in player radii.</summary>
        public IReadOnlyList<float> OrbitLaneRadii => _ctx.Lanes.Radii;

        /// <summary>The shape those lanes rest in right now: round, ellipses on a shared axis, or twisted ovals.</summary>
        public OrbitShape OrbitShape => _ctx.OrbitShape;

        /// <summary>
        /// How far the player's system reaches from its centre when at rest: its outermost lane
        /// and what sits in it. 1, the player's own radius, when nothing orbits.
        /// </summary>
        public float OrbitReach => _ctx.State.OrbitReach;

        /// <summary>The player's mass in kilograms, mapped onto the real range of its stage. Display only.</summary>
        public double DisplayMassKg
        {
            get
            {
                StageDef stage = _ctx.CurrentStage;
                double progress = MathUtil.Clamp01(GrowthSystem.LogGrowth(_ctx) / GrowthSystem.LogGrowthNeeded(_ctx, stage));
                if (_ctx.IsLastStage)
                {
                    progress = Math.Max(progress, StageProgress);
                }

                return stage.RealMassStartKg * Math.Pow(stage.RealMassEndKg / stage.RealMassStartKg, progress);
            }
        }

        public bool HasFeature(FeatureId feature)
        {
            return _ctx.Features.Has(feature);
        }

        /// <summary>Advances the run by one step. Does nothing once the run has ended.</summary>
        public void Tick(float deltaSeconds, in PlayerIntent input)
        {
            if (_ctx.State.HasEnded || deltaSeconds <= 0f)
            {
                return;
            }

            BodyStore bodies = _ctx.Bodies;
            _profiler?.BeginStep();
            bodies.SnapshotPositions();
            _ctx.RebuildLargeBodyLists();
            _profiler?.EndPart(StepPart.Prepare);

            _playerSystem.Update(_ctx, input, deltaSeconds);
            _profiler?.EndPart(StepPart.Player);
            _bodySystem.Update(_ctx, deltaSeconds);
            _profiler?.EndPart(StepPart.FreeBodies);
            _orbitMotionSystem.Update(_ctx, deltaSeconds);
            _profiler?.EndPart(StepPart.Orbits);
            _foragerSystem.Update(_ctx, deltaSeconds);
            _profiler?.EndPart(StepPart.Foraging);
            _largeBodySystem.Update(_ctx);
            _profiler?.EndPart(StepPart.LargeBodies);
            _contactSystem.Update(_ctx);
            _profiler?.EndPart(StepPart.Contacts);
            _ctx.Grid.Build(bodies, _ctx.Tuning.GridCellSize);
            _profiler?.EndPart(StepPart.Grid);
            _orbiterFeedSystem.Update(_ctx);
            _profiler?.EndPart(StepPart.OrbiterFeeding);
            _hierarchySystem.Update(_ctx);
            _profiler?.EndPart(StepPart.Hierarchy);
            _orbitCollisionSystem.Update(_ctx);
            _profiler?.EndPart(StepPart.OrbitCollisions);
            _shockwaveSystem.Update(_ctx);
            _profiler?.EndPart(StepPart.Shockwave);

            // Removed bodies are dropped here, which changes indices, so the lists are rebuilt.
            bodies.Sweep();
            _ctx.RebuildLargeBodyLists();
            _profiler?.EndPart(StepPart.Sweep);

            _incomeSystem.Update(_ctx, deltaSeconds);
            _profiler?.EndPart(StepPart.Income);
            _growthSystem.Update(_ctx, deltaSeconds);
            _profiler?.EndPart(StepPart.Growth);
            _spawnSystem.Update(_ctx, deltaSeconds);
            bodies.Sweep();

            // Last, so it sees every way a taken body can have come back during the step.
            MoonTheft.WelcomeReturned(_ctx);
            _profiler?.EndPart(StepPart.Spawning);

            RunState state = _ctx.State;
            state.Elapsed += deltaSeconds;
            state.TimeLeft -= deltaSeconds;
            if (state.TimeLeft <= 0f)
            {
                state.TimeLeft = 0f;
                _ctx.EndRun(RunEndReason.TimeUp);
            }
        }

        /// <summary>Ends the run early, for example from the pause menu. The player keeps what they earned.</summary>
        public void Abandon()
        {
            _ctx.EndRun(RunEndReason.Abandoned);
        }

        public RunResult BuildResult()
        {
            RunState state = _ctx.State;
            return new RunResult
            {
                Reason = state.EndReason,
                Stardust = state.StardustEarned,
                Elements = state.ElementsEarned,
                StageReached = _ctx.Player.Stage,
                Duration = state.Elapsed,
                Absorbed = state.Absorbed,
                Captured = state.Captured,
                Shattered = state.Shattered,
                FinalMassKg = DisplayMassKg,
            };
        }
    }
}
