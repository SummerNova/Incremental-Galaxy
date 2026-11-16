using System.Collections.Generic;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Tests.EditMode.Support;

namespace IncrementalGalaxy.Tests.EditMode.Simulation
{
    /// <summary>
    /// The test game with a real body ladder: each stage has its own rock, so bodies that grow
    /// can climb from plain to planet to star. With a mass factor of 4 the rungs start at real
    /// radius 0.34 (planet) and 0.68 (star) while the player is at its starting size.
    /// </summary>
    internal static class LadderGame
    {
        public const int Planet = 3;
        public const int Star = 4;
        public const int RichPlanet = 5;

        public static GameDefinition Create(SimTuning tuning = null)
        {
            GameDefinition basic = TestGame.Create(tuning: tuning);
            List<BodyTypeDef> types = new List<BodyTypeDef>(TestGame.BodyTypes())
            {
                new BodyTypeDef { Id = "planet", Name = "Planet" },
                new BodyTypeDef { Id = "star", Name = "Star" },
                new BodyTypeDef { Id = "richplanet", Name = "Rich planet", Density = 2f, OrbitValue = 3f, IsRich = true },
            };

            int[] rocks = { TestGame.PlainType, Planet, Star };
            StageDef[] stages = new StageDef[TestGame.StageCount];
            for (int i = 0; i < stages.Length; i++)
            {
                StageDef stage = basic.Stages[i];
                List<SpawnEntryDef> spawns = new List<SpawnEntryDef>
                {
                    new SpawnEntryDef { TypeIndex = TestGame.PlainType, Category = SpawnCategory.Dust },
                    new SpawnEntryDef { TypeIndex = rocks[i], Category = SpawnCategory.Rock },
                    new SpawnEntryDef { TypeIndex = TestGame.CometType, Category = SpawnCategory.Comet },
                };

                if (i == 0)
                {
                    spawns.Add(new SpawnEntryDef { TypeIndex = TestGame.RichType, Category = SpawnCategory.Rock });
                }
                else if (i == 1)
                {
                    spawns.Add(new SpawnEntryDef { TypeIndex = RichPlanet, Category = SpawnCategory.Rock });
                }

                stages[i] = new StageDef
                {
                    Id = stage.Id,
                    Name = stage.Name,
                    MaterialName = stage.MaterialName,
                    MassFactor = stage.MassFactor,
                    GrowthCost = stage.GrowthCost,
                    ElementsAward = stage.ElementsAward,
                    GalaxyTarget = stage.GalaxyTarget,
                    Spawns = spawns.ToArray(),
                };
            }

            return new GameDefinition
            {
                Stages = stages,
                BodyTypes = types.ToArray(),
                Tree = basic.Tree,
                Tuning = basic.Tuning,
                BaseStats = basic.BaseStats,
            };
        }
    }
}
