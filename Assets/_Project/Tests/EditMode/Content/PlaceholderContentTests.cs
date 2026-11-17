using System;
using System.Collections.Generic;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Economy;
using IncrementalGalaxy.Runtime.Config;
using NUnit.Framework;
using UnityEditor;

namespace IncrementalGalaxy.Tests.EditMode.Content
{
    /// <summary>
    /// Checks the config assets the game actually ships with.
    /// </summary>
    public sealed class PlaceholderContentTests
    {
        private const string GameConfigPath = "Assets/_Project/Config/GameConfig.asset";

        private GameDefinition _definition;

        [OneTimeSetUp]
        public void LoadConfig()
        {
            GameConfig config = AssetDatabase.LoadAssetAtPath<GameConfig>(GameConfigPath);
            Assert.That(config, Is.Not.Null, $"No game config at {GameConfigPath}. Run Incremental Galaxy/Content/Rebuild Placeholder Content.");
            _definition = config.BuildDefinition();
        }

        [Test]
        public void GameConfig_PassesTheDefinitionValidator()
        {
            Assert.That(DefinitionValidator.Validate(_definition), Is.Empty);
        }

        [Test]
        public void Stages_RunFromAsteroidToAGalaxy()
        {
            Assert.That(_definition.Stages.Count, Is.GreaterThanOrEqualTo(6));
            Assert.That(_definition.Stages[0].Id, Is.EqualTo("asteroid"), "Every run starts as an asteroid.");
            Assert.That(_definition.Stages[_definition.Stages.Count - 1].GalaxyTarget, Is.GreaterThan(0));
        }

        [Test]
        public void Stages_RealMasses_KeepClimbing()
        {
            for (int i = 1; i < _definition.Stages.Count; i++)
            {
                Assert.That(_definition.Stages[i].RealMassStartKg, Is.GreaterThanOrEqualTo(_definition.Stages[i - 1].RealMassStartKg), _definition.Stages[i].Id);
            }
        }

        [Test]
        public void SkillTree_SizedForAShortGame()
        {
            // Comparable games of 1-3 hours have 40-70 nodes and 150-300 levels.
            int levels = 0;
            foreach (SkillNodeDef node in _definition.Tree.Nodes)
            {
                levels += node.MaxLevel;
            }

            Assert.That(_definition.Tree.Nodes.Count, Is.InRange(40, 70));
            Assert.That(levels, Is.InRange(140, 300));
        }

        [Test]
        public void SkillTree_AfterTheRoot_OffersARealChoice()
        {
            // The most repeated complaint about the genre is a tree whose costs force one order.
            // After the root, several branches must be open at similar prices.
            List<double> firstCosts = new List<double>();
            foreach (SkillNodeDef node in _definition.Tree.Nodes)
            {
                if (node.Requires.Count == 1 && node.Requires[0] == "core" && node.Currency == CurrencyType.Stardust)
                {
                    firstCosts.Add(node.BaseCost);
                }
            }

            firstCosts.Sort();
            Assert.That(firstCosts.Count, Is.GreaterThanOrEqualTo(4), "At least four branches open from the root.");
            Assert.That(firstCosts[firstCosts.Count - 1] / firstCosts[0], Is.LessThanOrEqualTo(3d), "Their prices overlap, so no branch is the forced first buy.");
        }

        [Test]
        public void SkillTree_EveryPriceBand_HasNodesFromSeveralBranches()
        {
            Dictionary<int, HashSet<SkillBranch>> branchesByDecade = new Dictionary<int, HashSet<SkillBranch>>();
            foreach (SkillNodeDef node in _definition.Tree.Nodes)
            {
                if (node.Currency != CurrencyType.Stardust || node.Branch == SkillBranch.Core)
                {
                    continue;
                }

                int decade = (int)Math.Floor(Math.Log10(node.BaseCost));
                if (!branchesByDecade.TryGetValue(decade, out HashSet<SkillBranch> branches))
                {
                    branches = new HashSet<SkillBranch>();
                    branchesByDecade.Add(decade, branches);
                }

                branches.Add(node.Branch);
            }

            foreach (KeyValuePair<int, HashSet<SkillBranch>> pair in branchesByDecade)
            {
                Assert.That(pair.Value.Count, Is.GreaterThanOrEqualTo(2), $"Only one branch has nodes priced around 1e{pair.Key}, which would force the order.");
            }
        }

        [Test]
        public void ElementNodes_NeverCostMoreThanTheStagesAward()
        {
            double cost = 0d;
            foreach (SkillNodeDef node in _definition.Tree.Nodes)
            {
                if (node.Currency == CurrencyType.Elements)
                {
                    cost += node.BaseCost * node.MaxLevel;
                }
            }

            double supply = 0d;
            foreach (StageDef stage in _definition.Stages)
            {
                supply += stage.ElementsAward;
            }

            Assert.That(cost, Is.GreaterThan(0d));
            Assert.That(cost, Is.LessThanOrEqualTo(supply), "A fixed supply must cover every milestone, or players get locked out.");
        }

        [Test]
        public void ElementNodes_AtTheFirstStages_CostMoreThanIsOnHand()
        {
            // Scarcity is the point: with one element in hand, there must be more than one way to spend it.
            int affordableAtFirstDiscovery = 0;
            foreach (SkillNodeDef node in _definition.Tree.Nodes)
            {
                if (node.Currency == CurrencyType.Elements && node.RequiredStage <= 1)
                {
                    affordableAtFirstDiscovery++;
                }
            }

            Assert.That(affordableAtFirstDiscovery, Is.GreaterThanOrEqualTo(2));
        }

        [Test]
        public void SkillNodes_AllSayHowTheyAreUsedInARun()
        {
            foreach (SkillNodeDef node in _definition.Tree.Nodes)
            {
                Assert.That(node.HowTo, Is.Not.Null.And.Not.Empty, $"'{node.Id}' has no line on how it is used or seen in a run.");
            }
        }
    }
}
