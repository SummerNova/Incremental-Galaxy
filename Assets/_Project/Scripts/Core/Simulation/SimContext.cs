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
    /// The data one run's systems share. It holds state only: the rules live in the systems.
    /// </summary>
    internal sealed class SimContext
    {
        public SimContext(GameDefinition definition, StatBlock playerStats, FeatureSet features, IRandom random, int bestStageBefore)
        {
            Definition = definition ?? throw new ArgumentNullException(nameof(definition));
            PlayerStats = playerStats ?? throw new ArgumentNullException(nameof(playerStats));
            Features = features ?? throw new ArgumentNullException(nameof(features));
            Random = random ?? throw new ArgumentNullException(nameof(random));
            Tuning = definition.Tuning;
            Ladder = new BodyLadder(definition);
            BestStageBefore = Math.Max(0, bestStageBefore);
            RefreshOrbitShape();
        }

        /// <summary>
        /// The highest stage the player had reached before this run. Stages beyond it are new
        /// discoveries, and only those award elements.
        /// </summary>
        public int BestStageBefore { get; }

        public GameDefinition Definition { get; }

        public SimTuning Tuning { get; }

        public StatBlock PlayerStats { get; }

        public FeatureSet Features { get; }

        public IRandom Random { get; }

        public PlayerState Player { get; } = new PlayerState();

        public BodyStore Bodies { get; } = new BodyStore();

        public SimEvents Events { get; } = new SimEvents();

        public RunState State { get; } = new RunState();

        public ResolvedStats Stats { get; } = new ResolvedStats();

        /// <summary>Indices of free bodies big enough to destroy the player. Rebuilt every tick.</summary>
        public List<int> Hazards { get; } = new List<int>(16);

        /// <summary>Indices of free bodies too big to absorb, hazards included. Rebuilt every tick.</summary>
        public List<int> LargeBodies { get; } = new List<int>(64);

        /// <summary>Where the live bodies are, for finding near ones quickly. Rebuilt once a step, after contacts.</summary>
        public SpatialGrid Grid { get; } = new SpatialGrid();

        /// <summary>The ladder bodies climb as they grow, from asteroids up to black holes.</summary>
        public BodyLadder Ladder { get; }

        /// <summary>
        /// The lanes of the player's system, worked out once a step before the orbits move.
        /// Anything about to add a body to the system asks them first whether it fits.
        /// </summary>
        public OrbitLanes Lanes { get; } = new OrbitLanes();

        /// <summary>Mass absorbed this tick, as a fraction of the player's mass. Applied by the growth system.</summary>
        public double PendingMassGain { get; set; }

        /// <summary>Mass broken off the player this tick, as a fraction of its mass. Applied at once by the growth system.</summary>
        public double PendingMassLoss { get; set; }

        public bool PendingShockwave { get; set; }

        public StageDef CurrentStage => Definition.Stages[Player.Stage];

        public bool IsLastStage => Player.Stage >= Definition.Stages.Count - 1;

        /// <summary>
        /// The shape the orbits around the player rest in during this step, from the stage's
        /// orbit regime and the run's clock. Refreshed once a step, before the orbits move.
        /// </summary>
        public OrbitShape OrbitShape { get; private set; }

        /// <summary>
        /// How many bodies can orbit the player: the stat, plus slots that grow with every doubling
        /// of the player's mass once it has reached a stage that grows them. A stage that gathers
        /// crowds of small bodies holds several in each slot.
        /// </summary>
        public int OrbitSlots
        {
            get
            {
                int slots = Stats.OrbitSlots;
                if (Player.SlotGrowthStartMass > 0d)
                {
                    double doublings = Math.Log(Player.Mass / Player.SlotGrowthStartMass, 2d);
                    slots += (int)Math.Floor(Math.Max(0d, doublings) * Tuning.SlotsPerMassDoubling);
                }

                return slots * Math.Max(1, CurrentStage.Orbits.BodiesPerSlot);
            }
        }

        /// <summary>
        /// Income multiplier from growth. It multiplies by the tuning's "income per stage" for
        /// every stage crossed, and rises smoothly inside a stage as the player grows through it.
        /// </summary>
        public double EconomyScale => Math.Pow(Tuning.IncomePerStage, Player.Stage + GrowthSystem.GrowthShare(this));

        public void ResolveStats()
        {
            Stats.Resolve(PlayerStats, Definition.Stages, Player.Stage, Tuning);
        }

        /// <summary>Works out the orbit shape for the stage the player is in and the time now.</summary>
        public void RefreshOrbitShape()
        {
            OrbitShape = new OrbitShape(CurrentStage.Orbits, OrbitLanes.InnermostRadius(Tuning), State.Elapsed);
        }

        /// <summary>Refreshes the hazard and large-body lists after bodies have moved, grown or been removed.</summary>
        public void RebuildLargeBodyLists()
        {
            Hazards.Clear();
            LargeBodies.Clear();
            float absorbRatio = Stats.AbsorbRatio;
            float hazardRatio = Tuning.HazardMinRatio;
            BodyStore bodies = Bodies;
            for (int i = 0; i < bodies.Count; i++)
            {
                if (bodies.Phase[i] != BodyPhase.Free)
                {
                    continue;
                }

                float radius = bodies.Rad[i];
                if (radius > absorbRatio)
                {
                    LargeBodies.Add(i);
                    if (radius >= hazardRatio)
                    {
                        Hazards.Add(i);
                    }
                }
            }
        }

        public void EndRun(RunEndReason reason)
        {
            if (!State.HasEnded)
            {
                State.EndReason = reason;
            }
        }

        /// <summary>
        /// Adds seconds to the clock, but never beyond the longest a run may last. Returns the
        /// seconds actually added.
        /// </summary>
        public float AddTime(float seconds)
        {
            float room = Tuning.MaxRunSeconds - State.Elapsed - State.TimeLeft;
            float added = MathF.Max(0f, MathF.Min(seconds, room));
            State.TimeLeft += added;
            return added;
        }
    }
}
