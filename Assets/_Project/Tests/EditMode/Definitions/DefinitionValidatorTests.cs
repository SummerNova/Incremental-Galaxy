using System.Collections.Generic;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Economy;
using IncrementalGalaxy.Core.Stats;
using IncrementalGalaxy.Tests.EditMode.Support;
using NUnit.Framework;

namespace IncrementalGalaxy.Tests.EditMode.Definitions
{
    public sealed class DefinitionValidatorTests
    {
        [Test]
        public void Validate_ASoundDefinition_FindsNothing()
        {
            Assert.That(DefinitionValidator.Validate(TestGame.Create(populated: true)), Is.Empty);
        }

        [Test]
        public void Validate_AMissingBaseStat_IsReported()
        {
            Dictionary<StatId, float> stats = TestGame.BaseStats();
            stats.Remove(StatId.MoveSpeed);

            AssertHasError(TestGame.Create(stats: stats), "MoveSpeed");
        }

        [Test]
        public void Validate_BodiesWithNoToughness_AreReported()
        {
            AssertHasError(TestGame.Create(tuning: new SimTuning { ImpactShatterSpeed = 0f }), "impact shatter speed");
        }

        [TestCase(0f)]
        [TestCase(1.5f)]
        public void Validate_PiecesThatDoNotGetSmaller_AreReported(float falloff)
        {
            AssertHasError(TestGame.Create(tuning: new SimTuning { FragmentSizeFalloff = falloff }), "fragment size falloff");
        }

        [Test]
        public void Validate_ALessonThatStaysUpForNoTime_IsReported()
        {
            GameDefinition definition = TestGame.Create();
            definition.Lessons.ReadSeconds = 0f;

            AssertHasError(definition, "more than zero seconds");
        }

        [Test]
        public void Validate_QuietShorterThanALessonStaysUp_IsReported()
        {
            GameDefinition definition = TestGame.Create();
            definition.Lessons.QuietSeconds = definition.Lessons.ReadSeconds - 1f;

            AssertHasError(definition, "quiet between two lessons");
        }

        [Test]
        public void Validate_ANodeNobodyCanReach_IsReported()
        {
            SkillTreeDef tree = new SkillTreeDef(new[]
            {
                Node("root"),
                Node("island", "nowhere"),
            });

            List<string> errors = DefinitionValidator.Validate(TestGame.Create(tree: tree));

            Assert.That(errors, Has.Some.Contains("'island' requires 'nowhere'"));
            Assert.That(errors, Has.Some.Contains("'island' can never be reached"));
        }

        [Test]
        public void Validate_DuplicateNodeIds_AreReported()
        {
            SkillTreeDef tree = new SkillTreeDef(new[] { Node("root"), Node("root") });

            AssertHasError(TestGame.Create(tree: tree), "used twice");
        }

        [Test]
        public void Validate_ATreeWithNoStartingNode_IsReported()
        {
            SkillTreeDef tree = new SkillTreeDef(new[] { Node("a", "b"), Node("b", "a") });

            AssertHasError(TestGame.Create(tree: tree), "no starting node");
        }

        [Test]
        public void Validate_ElementNodesCostingMoreThanTheStagesAward_AreReported()
        {
            SkillTreeDef tree = new SkillTreeDef(new[]
            {
                Node("root"),
                new SkillNodeDef
                {
                    Id = "greedy", Requires = new[] { "root" }, Currency = CurrencyType.Elements, BaseCost = 4d, CostGrowth = 1d, MaxLevel = 2,
                    Unlocks = FeatureId.Dash,
                },
            });

            // The test stages award 2 + 3 = 5 elements, and this node costs 8.
            AssertHasError(TestGame.Create(tree: tree), "Element nodes cost 8");
        }

        [Test]
        public void Validate_ANodeThatDoesNothing_IsReported()
        {
            SkillTreeDef tree = new SkillTreeDef(new[] { new SkillNodeDef { Id = "root" } });

            AssertHasError(TestGame.Create(tree: tree), "does nothing");
        }

        private static SkillNodeDef Node(string id, params string[] requires)
        {
            return new SkillNodeDef
            {
                Id = id,
                Requires = requires,
                Modifiers = new[] { new StatModifier(StatId.MassGain, StatOp.Multiply, 0.1f) },
            };
        }

        private static void AssertHasError(GameDefinition definition, string fragment)
        {
            Assert.That(DefinitionValidator.Validate(definition), Has.Some.Contains(fragment));
        }
    }
}
