using System;
using System.Collections.Generic;
using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Economy;
using IncrementalGalaxy.Core.Simulation;
using IncrementalGalaxy.Core.Simulation.Orbits;
using IncrementalGalaxy.Core.Stats;
using NUnit.Framework;

namespace IncrementalGalaxy.Tests.EditMode.Support
{
    /// <summary>
    /// Small, hand-built game definitions for tests, so they don't depend on the real balance.
    /// </summary>
    internal static class TestGame
    {
        public const float Step = 1f / 60f;
        public const int PlainType = 0;
        public const int RichType = 1;
        public const int CometType = 2;
        public const int StageCount = 3;
        public const int GalaxyTarget = 3;
        public const float MassFactor = 4f;
        public const int SecondStageElements = 2;
        public const int ThirdStageElements = 3;

        public static Dictionary<StatId, float> BaseStats()
        {
            return new Dictionary<StatId, float>
            {
                { StatId.MoveSpeed, 7f },
                { StatId.GravityReach, 3.5f },
                { StatId.GravityPull, 14f },
                { StatId.MassGain, 1f },
                { StatId.AbsorbRatio, 0.6f },
                { StatId.OrbitSlots, 2f },
                { StatId.OrbitIncome, 1f },
                { StatId.SlingshotIncome, 1f },
                { StatId.RunDuration, 60f },
                { StatId.EvolveTimeBonus, 8f },
                { StatId.EvolveEffort, 1f },
                { StatId.MatterDensity, 1f },
                { StatId.RichMatterChance, 0f },
                { StatId.ImpactTimeLoss, 8f },
                { StatId.StardustGain, 1f },
                { StatId.DashCooldown, 3f },
                { StatId.SurgeCooldown, 8f },
                { StatId.SurgeDuration, 2.5f },
                { StatId.ShockwaveCooldown, 12f },
                { StatId.ShockwaveRadius, 6f },
                { StatId.ShieldCharges, 0f },
                { StatId.CometTimeBonus, 3f },
                { StatId.HazardPull, 1f },

                // Tests of moons need them from the first stage. The real game opens them later.
                { StatId.MoonDepth, 3f },
            };
        }

        public static BodyTypeDef[] BodyTypes()
        {
            return new[]
            {
                new BodyTypeDef { Id = "plain", Name = "Plain" },
                new BodyTypeDef { Id = "rich", Name = "Rich", Density = 2f, OrbitValue = 3f, IsRich = true },
                new BodyTypeDef { Id = "comet", Name = "Comet", AddsTime = true },
            };
        }

        public static SpawnEntryDef[] Spawns()
        {
            return new[]
            {
                new SpawnEntryDef { TypeIndex = PlainType, Category = SpawnCategory.Dust },
                new SpawnEntryDef { TypeIndex = PlainType, Category = SpawnCategory.Rock },
                new SpawnEntryDef { TypeIndex = PlainType, Category = SpawnCategory.Rival },
                new SpawnEntryDef { TypeIndex = PlainType, Category = SpawnCategory.Hazard },
                new SpawnEntryDef { TypeIndex = RichType, Category = SpawnCategory.Rock },
                new SpawnEntryDef { TypeIndex = CometType, Category = SpawnCategory.Comet },
            };
        }

        /// <summary>
        /// Three stages. With "populated" false, space stays empty so tests can place bodies by hand.
        /// "orbits" is the orbit regime of every stage: four round, clear lanes when left out.
        /// </summary>
        public static GameDefinition Create(bool populated = false, SimTuning tuning = null, Dictionary<StatId, float> stats = null, SkillTreeDef tree = null, float growthCost = 1f, bool growsAtOnce = true, OrbitRegime orbits = null)
        {
            float bigBodies = populated ? 3f : 0f;
            // Income tests work in units of one stardust per standard orbiter, whatever the real balance is.
            SimTuning usedTuning = tuning ?? (populated ? new SimTuning { BaseOrbitValue = 1f } : new SimTuning { DustCount = 0, RockCount = 0, BaseOrbitValue = 1f });

            // Tests set growth and look at once. The feeding rate, which spreads growth out, has tests of its own.
            if (growsAtOnce)
            {
                usedTuning.FeedingRate = 0f;
            }

            StageDef[] stages = new StageDef[StageCount];
            for (int i = 0; i < StageCount; i++)
            {
                stages[i] = new StageDef
                {
                    Id = "stage" + i,
                    Name = "Stage " + i,
                    MaterialName = "Material " + i,
                    RealMassStartKg = Math.Pow(10d, 20 + (i * 3)),
                    RealMassEndKg = Math.Pow(10d, 23 + (i * 3)),
                    MassFactor = MassFactor,
                    GrowthCost = growthCost,
                    ElementsAward = i == 0 ? 0 : i + 1,
                    GalaxyTarget = i == StageCount - 1 ? GalaxyTarget : 0,
                    HazardCount = bigBodies,
                    RivalCount = bigBodies,
                    Orbits = orbits ?? new OrbitRegime(),
                    Spawns = Spawns(),
                };
            }

            return new GameDefinition
            {
                Stages = stages,
                BodyTypes = BodyTypes(),
                Tree = tree ?? Tree(),
                Tuning = usedTuning,
                BaseStats = stats ?? BaseStats(),
            };
        }

        /// <summary>A five-node tree: a root, two branches off it, a node two steps out, and a milestone.</summary>
        public static SkillTreeDef Tree()
        {
            return new SkillTreeDef(new[]
            {
                new SkillNodeDef
                {
                    Id = "root", Name = "Root", MaxLevel = 1, BaseCost = 10d,
                    Modifiers = new[] { new StatModifier(StatId.MassGain, StatOp.Multiply, 0.5f) },
                },
                new SkillNodeDef
                {
                    Id = "reach", Name = "Reach", MaxLevel = 3, BaseCost = 20d, CostGrowth = 2d, Requires = new[] { "root" },
                    Modifiers = new[] { new StatModifier(StatId.GravityReach, StatOp.Add, 1f) },
                },
                new SkillNodeDef
                {
                    Id = "slots", Name = "Slots", MaxLevel = 2, BaseCost = 25d, CostGrowth = 2d, Requires = new[] { "root" },
                    Modifiers = new[] { new StatModifier(StatId.OrbitSlots, StatOp.Add, 1f) },
                },
                new SkillNodeDef
                {
                    Id = "far", Name = "Far", MaxLevel = 1, BaseCost = 100d, Requires = new[] { "reach" },
                    Modifiers = new[] { new StatModifier(StatId.GravityPull, StatOp.Multiply, 1f) },
                },
                new SkillNodeDef
                {
                    Id = "dash", Name = "Dash", MaxLevel = 1, BaseCost = 2d, Currency = CurrencyType.Elements,
                    Requires = new[] { "root" }, RequiredStage = 1, Unlocks = FeatureId.Dash,
                },
            });
        }

        public static RunSimulation NewRun(GameDefinition definition, Action<StatBlock> changeStats = null, FeatureId[] features = null, int bestStageBefore = 0, uint seed = 12345u)
        {
            StatBlock stats = definition.CreateBaseStats();
            changeStats?.Invoke(stats);
            FeatureSet featureSet = new FeatureSet();
            if (features != null)
            {
                foreach (FeatureId feature in features)
                {
                    featureSet.Unlock(feature);
                }
            }

            return new RunSimulation(definition, stats, featureSet, new XorShiftRandom(seed), bestStageBefore);
        }

        /// <summary>Puts a body at an offset from the player and returns its index.</summary>
        public static int AddBody(RunSimulation run, float offsetX, float offsetY, float radius, float velocityX = 0f, float velocityY = 0f, int type = PlainType)
        {
            Vec2 position = run.Player.Position + new Vec2(offsetX, offsetY);
            return run.Bodies.Add(position, new Vec2(velocityX, velocityY), radius, type, 0.5f);
        }

        public static void Tick(RunSimulation run, int steps, PlayerIntent input = default)
        {
            for (int i = 0; i < steps; i++)
            {
                run.Tick(Step, in input);
            }
        }

        /// <summary>
        /// The index of the one body in a phase. A test looks a body up this way after a step
        /// that removed others: the store closes the gaps, so an index kept from before the
        /// step may point at another body.
        /// </summary>
        public static int TheOnly(RunSimulation run, BodyPhase phase)
        {
            int found = -1;
            int count = 0;
            for (int i = 0; i < run.Bodies.Count; i++)
            {
                if (run.Bodies.Phases[i] == phase)
                {
                    found = i;
                    count++;
                }
            }

            Assert.That(count, Is.EqualTo(1), "Bodies that are " + phase + ".");
            return found;
        }

        /// <summary>
        /// Tuning with empty space in which every orbiting body gets a lane of its own, so a test
        /// can make two orbits cross. Bodies sharing a lane never collide.
        /// </summary>
        public static SimTuning OneBodyPerLane()
        {
            return new SimTuning { DustCount = 0, RockCount = 0, BaseOrbitValue = 1f, OrbitLaneFill = 0.05f };
        }

        /// <summary>Five seconds: long enough for new orbiting bodies to reach their lanes and be able to collide.</summary>
        public static void Settle(RunSimulation run)
        {
            Tick(run, 300);
        }

        /// <summary>
        /// Bends the orbit of a body in the player's orbit so its closest point is where another
        /// one is right now, and puts it there. On the next step the two overlap.
        /// </summary>
        public static void DropOnto(RunSimulation run, int outer, int inner)
        {
            Vec2 offset = run.Bodies.Positions[inner] - run.Player.Position;
            float angle = MathF.Atan2(offset.Y, offset.X);
            float size = run.Bodies.Orbit[outer].SemiMajorAxis;
            float eccentricity = 1f - (offset.Length / size);
            run.Bodies.Orbit[outer] = new KeplerOrbit(size, Vec2.FromAngle(angle) * eccentricity, angle);
        }
    }
}
