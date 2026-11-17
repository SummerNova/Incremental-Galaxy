using System.Collections.Generic;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Economy;
using IncrementalGalaxy.Core.Stats;
using IncrementalGalaxy.Runtime.Config;
using UnityEngine;

namespace IncrementalGalaxy.Editor.Content
{
    /// <summary>
    /// The prototype's placeholder content: stages, body types, base stats and the skill tree.
    /// The design vault documents it (Run Design and Progression Design), and is the source of
    /// truth when the two differ. The content builder turns this into config assets, and those
    /// assets are what the game reads.
    /// </summary>
    internal static class PlaceholderContent
    {
        private const float GravityAngle = 90f;
        private const float MassAngle = 150f;
        private const float OrbitAngle = 210f;
        private const float TimeAngle = 270f;
        private const float CosmosAngle = 330f;
        private const float AbilityAngle = 30f;

        private const float Tier1 = 1.5f;
        private const float Tier2 = 2.75f;
        private const float Tier3 = 4f;
        private const float Tier4 = 5.25f;
        private const float Tier5 = 6.5f;
        private const float Tier6 = 7.75f;
        /// <summary>How far along its ring a side node sits from its branch's line, in tree units.</summary>
        private const float Side = 0.95f;
        private const float MinDistance = 0.01f;

        /// <summary>
        /// How far out each bridge sits, on the line between its two branches: between the third
        /// and fourth rings, clear of the side nodes of both, and each on a circle of its own.
        /// </summary>
        private const float BridgeNear = 4.6f;
        private const float BridgeMid = 4.7f;
        private const float BridgeFar = 4.8f;

        /// <summary>
        /// Each of the first stages takes this many times more matter to grow through than the
        /// one before. With <see cref="LateGrowthCostPerStage"/> it is the main dial for how long
        /// the game lasts: the skill tree has to buy back every step.
        /// </summary>
        private const float GrowthCostPerStage = 4.5f;

        /// <summary>The same step for the later stages, which start after <see cref="EarlyStages"/> steps.</summary>
        private const float LateGrowthCostPerStage = 3.2f;

        /// <summary>How many steps up from the first stage use the early growth cost.</summary>
        private const int EarlyStages = 2;

        /// <summary>
        /// Every stardust price below is written at a small, easy-to-compare size and multiplied
        /// by this. It sets how many levels one run's stardust buys.
        /// </summary>
        private const double StardustCostScale = 50d;

        /// <summary>
        /// Each ring of the tree costs this many times more again, on top of the prices written
        /// below. Income snowballs late in the game, so the outer rings have to stay ahead of it.
        /// </summary>
        private const double RingCostStretch = 2d;

        public static List<StatValueEntry> BaseStats()
        {
            return new List<StatValueEntry>
            {
                new StatValueEntry(StatId.MoveSpeed, 7f),
                new StatValueEntry(StatId.GravityReach, 3.2f),
                new StatValueEntry(StatId.GravityPull, 12f),
                new StatValueEntry(StatId.MassGain, 2.5f),
                new StatValueEntry(StatId.AbsorbRatio, 0.6f),
                new StatValueEntry(StatId.OrbitSlots, 3f),
                new StatValueEntry(StatId.OrbitIncome, 1f),
                new StatValueEntry(StatId.RecallReach, 1f),
                new StatValueEntry(StatId.RunDuration, 60f),
                new StatValueEntry(StatId.EvolveTimeBonus, 6f),
                new StatValueEntry(StatId.EvolveEffort, 1f),
                new StatValueEntry(StatId.MatterDensity, 1f),
                new StatValueEntry(StatId.RichMatterChance, 0f),
                new StatValueEntry(StatId.ImpactTimeLoss, 8f),
                new StatValueEntry(StatId.StardustGain, 1f),
                new StatValueEntry(StatId.DashCooldown, 4f),
                new StatValueEntry(StatId.SurgeCooldown, 9f),
                new StatValueEntry(StatId.SurgeDuration, 2.5f),
                new StatValueEntry(StatId.ShockwaveCooldown, 14f),
                new StatValueEntry(StatId.ShockwaveRadius, 6f),
                new StatValueEntry(StatId.ShieldCharges, 0f),
                new StatValueEntry(StatId.CometTimeBonus, 3f),
                new StatValueEntry(StatId.HazardPull, 1f),
                new StatValueEntry(StatId.MoonDepth, 0f),
                new StatValueEntry(StatId.SalvageSeconds, 0f),
                new StatValueEntry(StatId.EvolveTimePerOrbiter, 0f),
            };
        }

        public static List<BodySpec> Bodies()
        {
            return new List<BodySpec>
            {
                Body("dust_grain", "Dust", BodyLook.Dust, Rgb(0.62f, 0.56f, 0.5f), Rgb(0.34f, 0.3f, 0.27f), 0.2f),
                Body("pebble", "Pebble", BodyLook.Asteroid, Rgb(0.55f, 0.5f, 0.45f), Rgb(0.3f, 0.27f, 0.25f), 0f),
                Rich("metal_nugget", "Metal Nugget", BodyLook.Ore, Rgb(0.46f, 0.43f, 0.41f), Rgb(1f, 0.75f, 0.25f), 1.3f, 1.6f),
                Body("asteroid", "Asteroid", BodyLook.Asteroid, Rgb(0.52f, 0.48f, 0.44f), Rgb(0.27f, 0.25f, 0.24f), 0f),
                Rich("iron_asteroid", "Iron Asteroid", BodyLook.Ore, Rgb(0.42f, 0.38f, 0.38f), Rgb(1f, 0.55f, 0.2f), 1.3f, 1.6f),
                Body("planetoid", "Planetoid", BodyLook.Planetoid, Rgb(0.62f, 0.59f, 0.56f), Rgb(0.34f, 0.32f, 0.32f), 0f),
                Rich("icy_moon", "Icy Moon", BodyLook.IceWorld, Rgb(0.78f, 0.92f, 1f), Rgb(0.42f, 0.62f, 0.88f), 0.5f, 1.3f),
                Body("rocky_planet", "Rocky Planet", BodyLook.RockyPlanet, Rgb(0.24f, 0.48f, 0.76f), Rgb(0.36f, 0.6f, 0.32f), 0.1f),
                Rich("ocean_world", "Ocean World", BodyLook.RockyPlanet, Rgb(0.14f, 0.56f, 0.92f), Rgb(0.2f, 0.82f, 0.72f), 0.6f, 1.3f),
                Body("gas_giant", "Gas Giant", BodyLook.GasGiant, Rgb(0.86f, 0.66f, 0.46f), Rgb(0.6f, 0.4f, 0.3f), 0.05f),
                Rich("ringed_giant", "Ringed Giant", BodyLook.RingedGiant, Rgb(0.92f, 0.82f, 0.56f), Rgb(0.72f, 0.56f, 0.36f), 0.4f, 1.3f),
                Body("red_dwarf", "Red Dwarf", BodyLook.Star, Hdr(1f, 0.36f, 0.2f, 2f), Hdr(1f, 0.72f, 0.32f, 2.6f), 1.5f),
                Body("star", "Star", BodyLook.Star, Hdr(1f, 0.76f, 0.3f, 2f), Hdr(1f, 0.96f, 0.72f, 3f), 2f),
                Body("giant_star", "Giant Star", BodyLook.Star, Hdr(1f, 0.46f, 0.16f, 2.2f), Hdr(1f, 0.82f, 0.42f, 3f), 2f),
                Rich("blue_giant", "Blue Giant", BodyLook.Star, Hdr(0.4f, 0.6f, 1f, 2.5f), Hdr(0.82f, 0.9f, 1f, 3.5f), 2.5f, 1.4f),
                Rich("white_dwarf", "White Dwarf", BodyLook.Star, Hdr(0.86f, 0.9f, 1f, 2.5f), Hdr(1f, 1f, 1f, 3.5f), 2.5f, 2f),
                Body("neutron_star", "Neutron Star", BodyLook.NeutronStar, Hdr(0.6f, 0.8f, 1f, 3f), Hdr(0.92f, 0.96f, 1f, 4f), 3f),
                Body("black_hole", "Black Hole", BodyLook.BlackHole, Hdr(1f, 0.6f, 0.2f, 3f), Hdr(1f, 0.9f, 0.7f, 4f), 2f),
                Rich("small_black_hole", "Small Black Hole", BodyLook.BlackHole, Hdr(0.8f, 0.5f, 1f, 2.5f), Hdr(1f, 0.85f, 1f, 3.5f), 2f, 2f),
                new BodySpec(
                    new BodyTypeDef { Id = "comet", Name = "Comet", AddsTime = true },
                    BodyLook.Comet,
                    Hdr(0.7f, 0.95f, 1f, 2.5f),
                    Hdr(0.4f, 0.7f, 1f, 1.5f),
                    2f),
            };
        }

        public static List<StageSpec> Stages()
        {
            return new List<StageSpec>
            {
                new StageSpec
                {
                    Definition = new StageDef
                    {
                        Id = "asteroid", Name = "Asteroid",
                        TraitText = "A lone rock. Pull in dust to grow. Small rocks circle you in one ring.",
                        RealMassStartKg = 1e15, RealMassEndKg = 5e20, MassFactor = 100f, GrowthCost = StageGrowthCost(0),
                        HazardCount = 3f, RivalCount = 6f,
                        Orbits = new OrbitRegime { MaxLanes = 1, MaxReach = 3.4f },
                    },
                    Dust = "dust_grain", Rock = "pebble", RichRock = "metal_nugget", Rival = "asteroid", Hazard = "planetoid",
                    PlayerLook = BodyLook.Asteroid, PlayerColorA = Rgb(0.8f, 0.72f, 0.62f), PlayerColorB = Rgb(0.46f, 0.39f, 0.34f), PlayerGlow = 0.05f,
                    Accent = Rgb(0.86f, 0.76f, 0.62f),
                },
                new StageSpec
                {
                    Definition = new StageDef
                    {
                        Id = "dwarf_planet", Name = "Dwarf Planet", MaterialName = "Silicates",
                        TraitText = "Heavy enough to pull itself round. Two more orbit slots, and room for a second ring.",
                        RealMassStartKg = 5e20, RealMassEndKg = 3e23, MassFactor = 100f, GrowthCost = StageGrowthCost(1), ElementsAward = 1,
                        HazardCount = 3f, RivalCount = 6f,
                        Traits = new[] { new StatModifier(StatId.OrbitSlots, StatOp.Add, 2f) },
                        Orbits = new OrbitRegime { MaxLanes = 2, MaxReach = 5.2f },
                    },
                    Dust = "pebble", Rock = "asteroid", RichRock = "iron_asteroid", Rival = "planetoid", Hazard = "rocky_planet",
                    PlayerLook = BodyLook.Planetoid, PlayerColorA = Rgb(0.82f, 0.78f, 0.72f), PlayerColorB = Rgb(0.5f, 0.47f, 0.44f), PlayerGlow = 0.05f,
                    Accent = Rgb(0.82f, 0.82f, 0.88f),
                },
                new StageSpec
                {
                    Definition = new StageDef
                    {
                        Id = "planet", Name = "Rocky Planet", MaterialName = "Iron",
                        TraitText = "An atmosphere forms. Your pull reaches 15% further, and bodies in your orbit can hold moons of their own.",
                        RealMassStartKg = 3e23, RealMassEndKg = 6e25, MassFactor = 110f, GrowthCost = StageGrowthCost(2), ElementsAward = 1,
                        HazardCount = 3f, RivalCount = 6f,
                        Traits = new[] { new StatModifier(StatId.GravityReach, StatOp.Multiply, 0.15f), new StatModifier(StatId.MoonDepth, StatOp.Add, 1f) },
                        Orbits = new OrbitRegime { MaxLanes = 2, MaxReach = 6f },
                    },
                    Dust = "asteroid", Rock = "planetoid", RichRock = "icy_moon", Rival = "rocky_planet", Hazard = "gas_giant",
                    PlayerLook = BodyLook.RockyPlanet, PlayerColorA = Rgb(0.2f, 0.5f, 0.86f), PlayerColorB = Rgb(0.36f, 0.72f, 0.36f), PlayerGlow = 0.3f,
                    Accent = Rgb(0.42f, 0.76f, 1f),
                },
                new StageSpec
                {
                    Definition = new StageDef
                    {
                        Id = "gas_giant", Name = "Gas Giant", MaterialName = "Hydrogen",
                        TraitText = "Runaway gas capture. Pull +30%, four more orbit slots and a third ring. Each ring turns twice for every turn of the next, like Jupiter's moons.",
                        RealMassStartKg = 6e25, RealMassEndKg = 2.5e28, MassFactor = 120f, GrowthCost = StageGrowthCost(3), ElementsAward = 2,
                        HazardCount = 3f, RivalCount = 6f,
                        Traits = new[]
                        {
                            new StatModifier(StatId.GravityPull, StatOp.Multiply, 0.3f),
                            new StatModifier(StatId.OrbitSlots, StatOp.Add, 4f),
                        },
                        Orbits = new OrbitRegime { MaxLanes = 3, MaxReach = 7.2f },
                    },
                    Dust = "planetoid", Rock = "rocky_planet", RichRock = "ocean_world", Rival = "gas_giant", Hazard = "red_dwarf",
                    PlayerLook = BodyLook.RingedGiant, PlayerColorA = Rgb(0.96f, 0.74f, 0.46f), PlayerColorB = Rgb(0.76f, 0.46f, 0.3f), PlayerGlow = 0.25f,
                    Accent = Rgb(1f, 0.76f, 0.46f),
                },
                new StageSpec
                {
                    Definition = new StageDef
                    {
                        Id = "star", Name = "Star", MaterialName = "Helium",
                        TraitText = "Fusion ignites. Orbiting bodies pay 50% more, and a fourth ring opens: a whole planetary system.",
                        RealMassStartKg = 1.6e29, RealMassEndKg = 4e30, MassFactor = 130f, GrowthCost = StageGrowthCost(4), ElementsAward = 2, SystemMoons = 2,
                        HazardCount = 4f, RivalCount = 6f,
                        Traits = new[] { new StatModifier(StatId.OrbitIncome, StatOp.Multiply, 0.5f) },
                        Orbits = new OrbitRegime { MaxLanes = 4, MaxReach = 8.5f },
                    },
                    Dust = "rocky_planet", Rock = "gas_giant", RichRock = "ringed_giant", Rival = "star", Hazard = "giant_star",
                    PlayerLook = BodyLook.Star, PlayerColorA = Hdr(1f, 0.7f, 0.25f, 2.2f), PlayerColorB = Hdr(1f, 0.95f, 0.75f, 3.2f), PlayerGlow = 2.2f,
                    Accent = Rgb(1f, 0.86f, 0.4f),
                },
                new StageSpec
                {
                    Definition = new StageDef
                    {
                        Id = "neutron_star", Name = "Neutron Star", MaterialName = "Gold",
                        TraitText = "Collapsed and dense. Pull +50%, bigger bodies tug you less, and your system whirls in tight, fast rings.",
                        RealMassStartKg = 2.4e30, RealMassEndKg = 4.6e30, MassFactor = 140f, GrowthCost = StageGrowthCost(5), ElementsAward = 3, SystemMoons = 2,
                        HazardCount = 4f, RivalCount = 7f,
                        Traits = new[]
                        {
                            new StatModifier(StatId.GravityPull, StatOp.Multiply, 0.5f),
                            new StatModifier(StatId.HazardPull, StatOp.Multiply, -0.3f),
                        },

                        // Rings three turns to two apart, and a much stronger pull.
                        Orbits = new OrbitRegime { MaxLanes = 4, MaxReach = 8.5f, LaneRatio = 1.31f, Pull = 1.8f },
                    },
                    Dust = "gas_giant", Rock = "red_dwarf", RichRock = "white_dwarf", Rival = "neutron_star", Hazard = "black_hole",
                    PlayerLook = BodyLook.NeutronStar, PlayerColorA = Hdr(0.55f, 0.8f, 1f, 3f), PlayerColorB = Hdr(0.95f, 0.98f, 1f, 4f), PlayerGlow = 3f,
                    Accent = Rgb(0.6f, 0.86f, 1f),
                },
                new StageSpec
                {
                    Definition = new StageDef
                    {
                        Id = "black_hole", Name = "Black Hole", MaterialName = "Exotic Matter",
                        TraitText = "Nothing escapes. Reach +30%, impacts cost half the time, and your orbit grows with your mass. Orbits stretch into ellipses that whip past you and slowly turn.",
                        RealMassStartKg = 6e30, RealMassEndKg = 2e35, MassFactor = 150f, GrowthCost = StageGrowthCost(6), ElementsAward = 3, SystemMoons = 3, GrowsOrbitSlots = true,
                        HazardCount = 4f, RivalCount = 7f,
                        Traits = new[]
                        {
                            new StatModifier(StatId.GravityReach, StatOp.Multiply, 0.3f),
                            new StatModifier(StatId.ImpactTimeLoss, StatOp.Multiply, -0.5f),
                        },

                        // Ellipses sharing one long axis, which turns once in about 50 seconds. They
                        // need more room than circles, so this stage reaches further.
                        Orbits = new OrbitRegime { MaxLanes = 4, MaxReach = 11.5f, Pull = 1.4f, Eccentricity = 0.15f, Precession = 0.12f },
                    },
                    Dust = "red_dwarf", Rock = "star", RichRock = "small_black_hole", Rival = "black_hole", Hazard = "black_hole",
                    PlayerLook = BodyLook.BlackHole, PlayerColorA = Hdr(1f, 0.55f, 0.15f, 3f), PlayerColorB = Hdr(1f, 0.9f, 0.7f, 4f), PlayerGlow = 2.5f,
                    Accent = Rgb(1f, 0.62f, 0.26f),
                },
                new StageSpec
                {
                    Definition = new StageDef
                    {
                        Id = "supermassive_black_hole", Name = "Supermassive Black Hole", MaterialName = "Dark Matter",
                        TraitText = "The heart of a galaxy. Stars of every size join your disc, ten to a slot, and wind into spiral arms. Gather a galaxy to win.",
                        RealMassStartKg = 2e35, RealMassEndKg = 8e39, MassFactor = 150f, GrowthCost = StageGrowthCost(7), ElementsAward = 4, GalaxyTarget = 1000, GrowsOrbitSlots = true,
                        HazardCount = 4f, RivalCount = 7f,
                        Traits = new[]
                        {
                            new StatModifier(StatId.OrbitSlots, StatOp.Add, 12f),

                            // A galaxy is a disc of single stars: they no longer take moons.
                            new StatModifier(StatId.MoonDepth, StatOp.Add, -1f),
                        },

                        // A disc of thin, overlapping lanes whose stars pass through each other,
                        // with the heaviest at the middle. Each lane is an oval turned a little more
                        // than the one inside it, which draws two arms with a pitch of 20 degrees.
                        // The pull holds up at range, so the rim turns as fast as the middle.
                        // Anything that comes inside the disc joins it.
                        Orbits = new OrbitRegime
                        {
                            MaxLanes = 16, MaxReach = 11.5f, LaneRatio = 1.11f, KeepsLanesClear = false, HeaviestInside = true,
                            BodiesPerSlot = 10, GathersDust = true, CapturesAtItsEdge = true, SwapsInBetterBodies = false, BodiesCombine = false,
                            HaloRadius = 2.5f, Oval = 0.12f, Twist = 2.75f, PatternSpeed = 0.05f,
                            DrawsLanes = false,
                        },
                    },
                    Dust = "star", Rock = "giant_star", RichRock = "small_black_hole", Rival = "black_hole", Hazard = "black_hole",
                    PlayerLook = BodyLook.BlackHole, PlayerColorA = Hdr(0.7f, 0.45f, 1f, 3.2f), PlayerColorB = Hdr(1f, 0.85f, 1f, 4.5f), PlayerGlow = 3f,
                    Accent = Rgb(0.76f, 0.56f, 1f),
                },
            };
        }

        public static List<SkillNodeDef> SkillNodes()
        {
            List<SkillNodeDef> nodes = new List<SkillNodeDef>
            {
                new SkillNodeDef
                {
                    Id = "core", Name = "First Light", Description = "Your pull reaches 0.3 further.", HowTo = SkillHowTo.For("core"),
                    Branch = SkillBranch.Core, BaseCost = StardustPrice(5d, 0f),
                    Modifiers = new[] { new StatModifier(StatId.GravityReach, StatOp.Add, 0.3f) },
                },
            };

            // Gravity: reach and pull.
            nodes.Add(Stat("g_reach", "Wider Pull", "+0.3 reach per level.", SkillBranch.Gravity, GravityAngle, Tier1, 0f, "core", 5, 12d, 1.55d, StatId.GravityReach, StatOp.Add, 0.3f));
            nodes.Add(Stat("g_pull", "Stronger Pull", "+15% pull strength per level.", SkillBranch.Gravity, GravityAngle, Tier2, 0f, "g_reach", 5, 45d, 1.6d, StatId.GravityPull, StatOp.Multiply, 0.15f));
            nodes.Add(Stat("g_calm", "Steady Course", "Bigger bodies pull you 10% less per level.", SkillBranch.Gravity, GravityAngle, Tier2, Side, "g_reach", 4, 300d, 1.8d, StatId.HazardPull, StatOp.Multiply, -0.1f, "m_core"));
            nodes.Add(Stat("g_well", "Deep Well", "+15% reach per level.", SkillBranch.Gravity, GravityAngle, Tier3, 0f, "g_pull", 4, 800d, 1.9d, StatId.GravityReach, StatOp.Multiply, 0.15f));
            nodes.Add(Stat("g_grip", "Tidal Grip", "Absorb bodies 0.04 bigger per level.", SkillBranch.Gravity, GravityAngle, Tier4, 0f, "g_well", 3, 7000d, 2.3d, StatId.AbsorbRatio, StatOp.Add, 0.04f));
            nodes.Add(Stat("g_crush", "Crushing Gravity", "+25% pull strength per level.", SkillBranch.Gravity, GravityAngle, Tier5, 0f, "g_grip", 4, 150000d, 2.1d, StatId.GravityPull, StatOp.Multiply, 0.25f));

            // Mass: growing faster, and the big multipliers bought with elements.
            nodes.Add(Stat("m_core", "Dense Core", "+12% mass from everything you absorb, per level.", SkillBranch.Mass, MassAngle, Tier1, 0f, "core", 5, 10d, 1.55d, StatId.MassGain, StatOp.Multiply, 0.12f));
            nodes.Add(Milestone("m_spark", "Fusion Spark", "Twice the mass from everything you absorb.", SkillBranch.Mass, MassAngle, Tier2, -Side, "m_core", 1d, 1, StatId.MassGain, 1f));
            nodes.Add(Stat("m_accrete", "Accretion", "+15% mass per level.", SkillBranch.Mass, MassAngle, Tier2, 0f, "m_core", 5, 160d, 1.7d, StatId.MassGain, StatOp.Multiply, 0.15f));
            nodes.Add(Stat("m_ease", "Easy Evolution", "Each stage needs 6% less growth per level.", SkillBranch.Mass, MassAngle, Tier3, 0f, "m_accrete", 5, 750d, 1.9d, StatId.EvolveEffort, StatOp.Multiply, -0.06f));
            nodes.Add(Stat("m_runaway", "Runaway Growth", "+25% mass per level.", SkillBranch.Mass, MassAngle, Tier4, 0f, "m_ease", 5, 14000d, 2d, StatId.MassGain, StatOp.Multiply, 0.25f));
            nodes.Add(Milestone("m_furnace", "Stellar Furnace", "2.5 times the mass from everything you absorb.", SkillBranch.Mass, MassAngle, Tier4, -Side, "m_runaway", 2d, 4, StatId.MassGain, 1.5f));
            nodes.Add(Stat("m_compress", "Compression", "Each stage needs 8% less growth per level.", SkillBranch.Mass, MassAngle, Tier5, 0f, "m_runaway", 4, 350000d, 2.2d, StatId.EvolveEffort, StatOp.Multiply, -0.08f));
            nodes.Add(Milestone("m_singularity", "Singularity", "Three times the mass from everything you absorb.", SkillBranch.Mass, MassAngle, Tier6, 0f, "m_compress", 3d, 6, StatId.MassGain, 2f));

            // Orbit: more slots and more stardust.
            nodes.Add(Stat("o_slot", "Extra Orbit", "+1 orbit slot per level.", SkillBranch.Orbit, OrbitAngle, Tier1, 0f, "core", 4, 15d, 1.9d, StatId.OrbitSlots, StatOp.Add, 1f));
            nodes.Add(Stat("o_income", "Rich Orbits", "+20% stardust from orbiting bodies per level.", SkillBranch.Orbit, OrbitAngle, Tier2, 0f, "o_slot", 5, 35d, 1.6d, StatId.OrbitIncome, StatOp.Multiply, 0.2f));
            nodes.Add(Stat("o_sling", "Recall", "Win a taken body back from 25% further away per level. What orbits inside that reach can't be taken.", SkillBranch.Orbit, OrbitAngle, Tier2, Side, "o_slot", 4, 280d, 1.8d, StatId.RecallReach, StatOp.Multiply, 0.25f));
            nodes.Add(Stat("o_heavy", "Heavy Moons", "+25% stardust from orbiting bodies per level.", SkillBranch.Orbit, OrbitAngle, Tier3, 0f, "o_income", 3, 400d, 2d, StatId.OrbitIncome, StatOp.Multiply, 0.25f));
            nodes.Add(Stat("o_rings", "Moon Rings", "+2 orbit slots per level.", SkillBranch.Orbit, OrbitAngle, Tier4, 0f, "o_heavy", 4, 2500d, 2.2d, StatId.OrbitSlots, StatOp.Add, 2f));
            nodes.Add(Milestone("o_resonance", "Resonance", "2.5 times the stardust from orbiting bodies.", SkillBranch.Orbit, OrbitAngle, Tier4, -Side, "o_rings", 1d, 3, StatId.OrbitIncome, 1.5f));
            nodes.Add(Stat("o_prism", "Stardust Prism", "+15% of all stardust per level.", SkillBranch.Orbit, OrbitAngle, Tier5, 0f, "o_rings", 5, 22000d, 2d, StatId.StardustGain, StatOp.Multiply, 0.15f));
            nodes.Add(Milestone("o_golden", "Golden Age", "Three times all stardust.", SkillBranch.Orbit, OrbitAngle, Tier5, Side, "o_prism", 2d, 5, StatId.StardustGain, 2f));
            nodes.Add(Stat("o_arms", "Galactic Arms", "+6 orbit slots per level.", SkillBranch.Orbit, OrbitAngle, Tier6, 0f, "o_prism", 4, 2000000d, 2.5d, StatId.OrbitSlots, StatOp.Add, 6f));

            // Time: a longer clock, and ways to refill it.
            nodes.Add(Stat("t_long", "Long Night", "+6 seconds on the clock per level.", SkillBranch.Time, TimeAngle, Tier1, 0f, "core", 5, 20d, 1.7d, StatId.RunDuration, StatOp.Add, 6f));
            nodes.Add(Stat("t_wind", "Second Wind", "+2 seconds restored at each evolution, per level.", SkillBranch.Time, TimeAngle, Tier2, 0f, "t_long", 5, 130d, 1.7d, StatId.EvolveTimeBonus, StatOp.Add, 2f));
            nodes.Add(Stat("t_skin", "Thick Crust", "Lose 1 second less per impact, per level.", SkillBranch.Time, TimeAngle, Tier2, Side, "t_long", 4, 260d, 1.8d, StatId.ImpactTimeLoss, StatOp.Add, -1f, "c_dust"));
            nodes.Add(Feature("t_comets", "Comets", "Comets cross space. Absorb one for 3 more seconds.", SkillBranch.Time, TimeAngle, Tier3, 0f, "t_wind", 600d, FeatureId.Comets));
            nodes.Add(Milestone("t_shield", "Magnetosphere", "The first impact of each run costs no time.", SkillBranch.Time, TimeAngle, Tier3, Side, "t_skin", 1d, 2, StatId.ShieldCharges, 1f, StatOp.Add));
            nodes.Add(Stat("t_tails", "Comet Tails", "+1 second per comet, per level.", SkillBranch.Time, TimeAngle, Tier4, 0f, "t_comets", 4, 3200d, 2d, StatId.CometTimeBonus, StatOp.Add, 1f));
            nodes.Add(Stat("t_deep", "Deep Time", "+15 seconds on the clock per level.", SkillBranch.Time, TimeAngle, Tier5, 0f, "t_tails", 5, 32000d, 2.1d, StatId.RunDuration, StatOp.Add, 15f));

            // Cosmos: more matter, and richer matter.
            nodes.Add(Stat("c_dust", "Dust Clouds", "+12% more matter in space per level.", SkillBranch.Cosmos, CosmosAngle, Tier1, 0f, "core", 5, 18d, 1.6d, StatId.MatterDensity, StatOp.Multiply, 0.12f));
            nodes.Add(Stat("c_veins", "Rich Veins", "+8% chance of rich matter per level.", SkillBranch.Cosmos, CosmosAngle, Tier2, 0f, "c_dust", 5, 95d, 1.7d, StatId.RichMatterChance, StatOp.Add, 0.08f));
            nodes.Add(Stat("c_fields", "Dense Fields", "+20% more matter per level.", SkillBranch.Cosmos, CosmosAngle, Tier3, 0f, "c_veins", 4, 5200d, 2d, StatId.MatterDensity, StatOp.Multiply, 0.2f));
            nodes.Add(Milestone("c_nebula", "Nebula", "60% more matter in space.", SkillBranch.Cosmos, CosmosAngle, Tier3, -Side, "c_fields", 1d, 3, StatId.MatterDensity, 0.6f));
            nodes.Add(Stat("c_belt", "Treasure Belt", "+10% chance of rich matter per level.", SkillBranch.Cosmos, CosmosAngle, Tier4, 0f, "c_fields", 4, 65000d, 2.1d, StatId.RichMatterChance, StatOp.Add, 0.1f));
            nodes.Add(Stat("c_core", "Galactic Core", "+30% more matter per level.", SkillBranch.Cosmos, CosmosAngle, Tier5, 0f, "c_belt", 3, 1500000d, 2.4d, StatId.MatterDensity, StatOp.Multiply, 0.3f));

            // Abilities: tools against danger, unlocked with elements.
            nodes.Add(Stat("a_thrust", "Thrusters", "+12% speed per level.", SkillBranch.Abilities, AbilityAngle, Tier1, 0f, "core", 5, 25d, 1.6d, StatId.MoveSpeed, StatOp.Multiply, 0.12f));
            nodes.Add(Unlock("a_dash", "Dash", "A burst of speed that breaks rivals apart.", SkillBranch.Abilities, AbilityAngle, Tier2, 0f, "a_thrust", 1d, 1, FeatureId.Dash));
            nodes.Add(Stat("a_dash_cd", "Quick Dash", "Dash recharges 0.5 seconds faster per level.", SkillBranch.Abilities, AbilityAngle, Tier2, -Side, "a_dash", 4, 520d, 1.8d, StatId.DashCooldown, StatOp.Add, -0.5f));
            nodes.Add(Unlock("a_surge", "Gravity Surge", "Aim a burst of pull that reaches much further.", SkillBranch.Abilities, AbilityAngle, Tier3, 0f, "a_dash", 1d, 2, FeatureId.Surge));
            nodes.Add(Stat("a_surge_len", "Long Surge", "+0.5 seconds of surge per level.", SkillBranch.Abilities, AbilityAngle, Tier3, -Side, "a_surge", 4, 4200d, 2d, StatId.SurgeDuration, StatOp.Add, 0.5f));
            nodes.Add(Stat("a_surge_cd", "Surge Recharge", "Surge recharges 1 second faster per level.", SkillBranch.Abilities, AbilityAngle, Tier3, Side, "a_surge", 4, 8500d, 2d, StatId.SurgeCooldown, StatOp.Add, -1f));
            nodes.Add(Unlock("a_shock", "Shockwave", "A blast that shatters rivals and shoves bigger bodies away.", SkillBranch.Abilities, AbilityAngle, Tier4, 0f, "a_surge", 2d, 3, FeatureId.Shockwave));
            nodes.Add(Stat("a_shock_r", "Wide Shockwave", "+1 shockwave reach per level.", SkillBranch.Abilities, AbilityAngle, Tier4, -Side, "a_shock", 4, 42000d, 2d, StatId.ShockwaveRadius, StatOp.Add, 1f));
            nodes.Add(Stat("a_shock_cd", "Shockwave Recharge", "Shockwave recharges 2 seconds faster per level.", SkillBranch.Abilities, AbilityAngle, Tier4, Side, "a_shock", 4, 64000d, 2d, StatId.ShockwaveCooldown, StatOp.Add, -2f));

            // Bridges (ADR 0015): one between two branches, needing a node of each, and doing
            // what neither branch does alone. Each sits on the line between its two branches.
            nodes.Add(Bridge("x_systems", "Deep Systems", "One more level of moons around the bodies in your orbit.", SkillBranch.Orbit, 180f, BridgeMid, "m_ease", "o_heavy", 1, 2500d, 1d, 3, StatId.MoonDepth, StatOp.Add, 1f));
            nodes.Add(Bridge("x_orbits", "Long Orbits", "Each evolution gives 0.1 seconds more for every body in your orbit, per level.", SkillBranch.Time, 240f, BridgeNear, "o_income", "t_wind", 3, 500d, 2d, 0, StatId.EvolveTimePerOrbiter, StatOp.Add, 0.1f));
            nodes.Add(Bridge("x_salvage", "Salvage", "Breaking pieces off a rival pays stardust, more per level.", SkillBranch.Abilities, 0f, BridgeFar, "c_veins", "a_dash_cd", 3, 300d, 2.2d, 0, StatId.SalvageSeconds, StatOp.Add, 30f));

            // Resonances (ADR 0015): one level applies once for every level owned in another
            // branch, across the wheel from its own.
            nodes.Add(Resonance("r_assist", "Gravity Assist", "+1% speed for each Orbit level you own.", SkillBranch.Abilities, SkillBranch.Orbit, AbilityAngle, Tier2, Side, new[] { "a_thrust", "g_pull" }, 700d, StatId.MoveSpeed, StatOp.Multiply, 0.01f));
            nodes.Add(Resonance("r_dilation", "Time Dilation", "+0.25 seconds on the clock for each Gravity level you own.", SkillBranch.Time, SkillBranch.Gravity, TimeAngle, Tier4, -Side, new[] { "t_comets" }, 1500d, StatId.RunDuration, StatOp.Add, 0.25f));
            nodes.Add(Resonance("r_metals", "Metallicity", "+1% mass for each Cosmos level you own.", SkillBranch.Mass, SkillBranch.Cosmos, MassAngle, Tier3, -Side, new[] { "m_accrete" }, 2000d, StatId.MassGain, StatOp.Multiply, 0.01f));

            return nodes;
        }

        private static BodySpec Body(string id, string name, BodyLook look, Color colorA, Color colorB, float glow)
        {
            return new BodySpec(new BodyTypeDef { Id = id, Name = name }, look, colorA, colorB, glow);
        }

        /// <summary>A rare variant: denser, and worth three times as much in orbit.</summary>
        private static BodySpec Rich(string id, string name, BodyLook look, Color colorA, Color colorB, float glow, float density)
        {
            BodyTypeDef definition = new BodyTypeDef { Id = id, Name = name, Density = density, OrbitValue = 3f, IsRich = true };
            return new BodySpec(definition, look, colorA, colorB, glow);
        }

        /// <summary>The real price of a node, from its written price and how far out on the tree it sits.</summary>
        private static double StardustPrice(double written, float distance)
        {
            double ring = System.Math.Max(0d, System.Math.Round((distance - Tier1) / (Tier2 - Tier1)));
            return System.Math.Round(written * StardustCostScale * System.Math.Pow(RingCostStretch, ring));
        }

        private static float StageGrowthCost(int stage)
        {
            int early = Mathf.Min(stage, EarlyStages);
            return Mathf.Pow(GrowthCostPerStage, early) * Mathf.Pow(LateGrowthCostPerStage, stage - early);
        }

        private static Color Rgb(float r, float g, float b)
        {
            return new Color(r, g, b, 1f);
        }

        /// <summary>A colour brighter than white, which the bloom effect turns into glow.</summary>
        private static Color Hdr(float r, float g, float b, float intensity)
        {
            return new Color(r * intensity, g * intensity, b * intensity, 1f);
        }

        /// <summary>
        /// A place on the tree: on the ring "distance" out from the root, and "side" along that
        /// ring from the branch's own line. Every node of a tier sits on one circle, so the
        /// tree reads as orbits around the root.
        /// </summary>
        private static Vector2 Position(float angleDegrees, float distance, float side)
        {
            float radians = (angleDegrees * Mathf.Deg2Rad) + (side / Mathf.Max(distance, MinDistance));
            return new Vector2(Mathf.Cos(radians), Mathf.Sin(radians)) * distance;
        }

        /// <param name="alsoFrom">A second parent, in the neighbouring branch. Owning either opens the node.</param>
        private static SkillNodeDef Stat(string id, string name, string description, SkillBranch branch, float angle, float distance, float side, string requires, int maxLevel, double cost, double growth, StatId stat, StatOp op, float value, string alsoFrom = null)
        {
            Vector2 position = Position(angle, distance, side);
            return new SkillNodeDef
            {
                Id = id, Name = name, Description = description, HowTo = SkillHowTo.For(id), Branch = branch,
                X = position.x, Y = position.y,
                Requires = alsoFrom == null ? new[] { requires } : new[] { requires, alsoFrom },
                MaxLevel = maxLevel, BaseCost = StardustPrice(cost, distance), CostGrowth = growth,
                Modifiers = new[] { new StatModifier(stat, op, value) },
            };
        }

        /// <summary>A node between two branches that needs a node of each (ADR 0015).</summary>
        private static SkillNodeDef Bridge(string id, string name, string description, SkillBranch branch, float angle, float distance, string first, string second, int maxLevel, double cost, double growth, int requiredStage, StatId stat, StatOp op, float value)
        {
            Vector2 position = Position(angle, distance, 0f);
            return new SkillNodeDef
            {
                Id = id, Name = name, Description = description, HowTo = SkillHowTo.For(id), Branch = branch,
                X = position.x, Y = position.y,
                Requires = new[] { first, second }, NeedsEveryParent = true,
                MaxLevel = maxLevel, BaseCost = StardustPrice(cost, distance), CostGrowth = growth,
                RequiredStage = requiredStage,
                Modifiers = new[] { new StatModifier(stat, op, value) },
            };
        }

        /// <summary>A one-level node whose effect applies once for every level owned in another branch (ADR 0015).</summary>
        private static SkillNodeDef Resonance(string id, string name, string description, SkillBranch branch, SkillBranch counts, float angle, float distance, float side, string[] requires, double cost, StatId stat, StatOp op, float valueForEachLevel)
        {
            Vector2 position = Position(angle, distance, side);
            return new SkillNodeDef
            {
                Id = id, Name = name, Description = description, HowTo = SkillHowTo.For(id), Branch = branch,
                X = position.x, Y = position.y,
                Requires = requires, ScalesWith = counts,
                BaseCost = StardustPrice(cost, distance), CostGrowth = 1d,
                Modifiers = new[] { new StatModifier(stat, op, valueForEachLevel) },
            };
        }

        private static SkillNodeDef Feature(string id, string name, string description, SkillBranch branch, float angle, float distance, float side, string requires, double cost, FeatureId feature)
        {
            Vector2 position = Position(angle, distance, side);
            return new SkillNodeDef
            {
                Id = id, Name = name, Description = description, HowTo = SkillHowTo.For(id), Branch = branch,
                X = position.x, Y = position.y,
                Requires = new[] { requires },
                BaseCost = StardustPrice(cost, distance), CostGrowth = 1d,
                Unlocks = feature,
            };
        }

        /// <summary>A one-time node bought with elements, open once the player has reached a stage.</summary>
        private static SkillNodeDef Milestone(string id, string name, string description, SkillBranch branch, float angle, float distance, float side, string requires, double elements, int requiredStage, StatId stat, float value, StatOp op = StatOp.Multiply)
        {
            Vector2 position = Position(angle, distance, side);
            return new SkillNodeDef
            {
                Id = id, Name = name, Description = description, HowTo = SkillHowTo.For(id), Branch = branch,
                X = position.x, Y = position.y,
                Requires = new[] { requires },
                Currency = CurrencyType.Elements, BaseCost = elements, CostGrowth = 1d,
                RequiredStage = requiredStage,
                Modifiers = new[] { new StatModifier(stat, op, value) },
            };
        }

        private static SkillNodeDef Unlock(string id, string name, string description, SkillBranch branch, float angle, float distance, float side, string requires, double elements, int requiredStage, FeatureId feature)
        {
            Vector2 position = Position(angle, distance, side);
            return new SkillNodeDef
            {
                Id = id, Name = name, Description = description, HowTo = SkillHowTo.For(id), Branch = branch,
                X = position.x, Y = position.y,
                Requires = new[] { requires },
                Currency = CurrencyType.Elements, BaseCost = elements, CostGrowth = 1d,
                RequiredStage = requiredStage,
                Unlocks = feature,
            };
        }
    }
}
