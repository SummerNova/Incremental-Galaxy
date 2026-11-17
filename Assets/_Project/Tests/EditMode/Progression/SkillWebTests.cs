using System.Collections.Generic;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Economy;
using IncrementalGalaxy.Core.Progression;
using IncrementalGalaxy.Core.Stats;
using IncrementalGalaxy.Tests.EditMode.Support;
using NUnit.Framework;

namespace IncrementalGalaxy.Tests.EditMode.Progression
{
    /// <summary>
    /// The ties between branches of the skill tree (ADR 0015): a bridge needs both of the
    /// nodes it hangs from, and a resonance counts the levels owned in another branch.
    /// </summary>
    public sealed class SkillWebTests
    {
        private const float Tolerance = 0.0001f;

        private GameDefinition _definition;
        private SkillTreeState _state;
        private Wallet _wallet;

        [SetUp]
        public void SetUp()
        {
            _definition = TestGame.Create(tree: Web());
            _state = new SkillTreeState(_definition.Tree);
            _wallet = new Wallet(stardust: 100000d, elements: 10d);
            Buy("root");
        }

        [Test]
        public void Bridge_WithOneOfItsTwoNodesOwned_ShowsItselfButStaysShut()
        {
            Buy("pull");

            Assert.That(_state.GetStatus(Node("bridge"), 0), Is.EqualTo(SkillNodeStatus.Revealed));
            Assert.That(_state.TryBuy(Node("bridge"), _wallet, 0), Is.False);
        }

        [Test]
        public void Bridge_WithBothOfItsNodesOwned_Opens()
        {
            Buy("pull");
            Buy("slots");

            Assert.That(_state.GetStatus(Node("bridge"), 0), Is.EqualTo(SkillNodeStatus.Available));
            Assert.That(_state.TryBuy(Node("bridge"), _wallet, 0), Is.True);
        }

        [Test]
        public void MissingParents_OfABridge_NamesWhatIsStillToBuy()
        {
            Buy("pull");
            List<SkillNodeDef> missing = new List<SkillNodeDef>();

            _state.MissingParents(Node("bridge"), missing);

            Assert.That(missing.Count, Is.EqualTo(1));
            Assert.That(missing[0].Id, Is.EqualTo("slots"));
        }

        [Test]
        public void CrossLink_WithEitherOfItsTwoNodesOwned_Opens()
        {
            Buy("slots");

            Assert.That(_state.GetStatus(Node("either"), 0), Is.EqualTo(SkillNodeStatus.Available));
        }

        [Test]
        public void LevelsIn_ABranch_AddsUpEveryNodeOfIt()
        {
            Buy("pull");
            Buy("pull");
            Buy("either");

            Assert.That(_state.LevelsIn(SkillBranch.Gravity), Is.EqualTo(3));
            Assert.That(_state.LevelsIn(SkillBranch.Orbit), Is.EqualTo(0));
        }

        [Test]
        public void Resonance_AppliesOnceForEveryLevelOwnedInTheBranchItCounts()
        {
            Buy("pull");
            Buy("pull");
            Buy("clock");

            // Half a second for each of the two Gravity levels.
            Assert.That(Stats().Get(StatId.RunDuration), Is.EqualTo(61f).Within(Tolerance));

            Buy("pull");
            Assert.That(Stats().Get(StatId.RunDuration), Is.EqualTo(61.5f).Within(Tolerance));
        }

        [Test]
        public void Resonance_WithNothingOwnedInTheBranchItCounts_GivesNothingYet()
        {
            Buy("clock");

            Assert.That(Stats().Get(StatId.RunDuration), Is.EqualTo(60f).Within(Tolerance));
        }

        [Test]
        public void NextLevel_OfANodeAResonanceCounts_ShowsWhatItDoesToTheResonanceToo()
        {
            Buy("pull");
            Buy("clock");

            IReadOnlyList<StatChange> changes = SkillPreview.NextLevel(_definition, _state, Node("pull"));

            Assert.That(changes.Count, Is.EqualTo(2));
            Assert.That(changes[0].Stat, Is.EqualTo(StatId.GravityReach), "The node's own stat comes first.");
            Assert.That(changes[1].Stat, Is.EqualTo(StatId.RunDuration));
            Assert.That(changes[1].Now, Is.EqualTo(60.5f).Within(Tolerance));
            Assert.That(changes[1].Next, Is.EqualTo(61f).Within(Tolerance));
        }

        [Test]
        public void Validate_ABridgeHangingFromOneNode_IsReported()
        {
            SkillTreeDef tree = new SkillTreeDef(new[]
            {
                new SkillNodeDef { Id = "root", Modifiers = Reach() },
                new SkillNodeDef { Id = "bridge", Requires = new[] { "root" }, NeedsEveryParent = true, Modifiers = Reach() },
            });

            Assert.That(DefinitionValidator.Validate(TestGame.Create(tree: tree)), Has.Some.Contains("is a bridge"));
        }

        [Test]
        public void Validate_AResonanceCountingItsOwnBranch_IsReported()
        {
            SkillTreeDef tree = new SkillTreeDef(new[]
            {
                new SkillNodeDef { Id = "root", Modifiers = Reach() },
                new SkillNodeDef { Id = "echo", Branch = SkillBranch.Time, ScalesWith = SkillBranch.Time, Requires = new[] { "root" }, Modifiers = Reach() },
            });

            Assert.That(DefinitionValidator.Validate(TestGame.Create(tree: tree)), Has.Some.Contains("counts the levels"));
        }

        [Test]
        public void Validate_ABridgeWhoseSecondNodeCanNeverBeBought_IsReportedAsOutOfReach()
        {
            SkillTreeDef tree = new SkillTreeDef(new[]
            {
                new SkillNodeDef { Id = "root", Modifiers = Reach() },
                new SkillNodeDef { Id = "island", Requires = new[] { "island" }, Modifiers = Reach() },
                new SkillNodeDef { Id = "bridge", Requires = new[] { "root", "island" }, NeedsEveryParent = true, Modifiers = Reach() },
            });

            Assert.That(DefinitionValidator.Validate(TestGame.Create(tree: tree)), Has.Some.Contains("'bridge' can never be reached"));
        }

        /// <summary>A root, a Gravity node and an Orbit node off it, a bridge between those two, a node either of them opens, and a resonance in Time that counts Gravity.</summary>
        private static SkillTreeDef Web()
        {
            return new SkillTreeDef(new[]
            {
                new SkillNodeDef { Id = "root", BaseCost = 1d, Modifiers = new[] { new StatModifier(StatId.MassGain, StatOp.Multiply, 0.5f) } },
                new SkillNodeDef { Id = "pull", Branch = SkillBranch.Gravity, MaxLevel = 3, BaseCost = 1d, CostGrowth = 1d, Requires = new[] { "root" }, Modifiers = Reach() },
                new SkillNodeDef { Id = "slots", Branch = SkillBranch.Orbit, MaxLevel = 2, BaseCost = 1d, CostGrowth = 1d, Requires = new[] { "root" }, Modifiers = new[] { new StatModifier(StatId.OrbitSlots, StatOp.Add, 1f) } },
                new SkillNodeDef
                {
                    Id = "bridge", Branch = SkillBranch.Time, BaseCost = 1d, Requires = new[] { "pull", "slots" }, NeedsEveryParent = true,
                    Modifiers = new[] { new StatModifier(StatId.EvolveTimePerOrbiter, StatOp.Add, 0.2f) },
                },
                new SkillNodeDef { Id = "either", Branch = SkillBranch.Gravity, BaseCost = 1d, Requires = new[] { "pull", "slots" }, Modifiers = Reach() },
                new SkillNodeDef
                {
                    Id = "clock", Branch = SkillBranch.Time, BaseCost = 1d, Requires = new[] { "root" }, ScalesWith = SkillBranch.Gravity,
                    Modifiers = new[] { new StatModifier(StatId.RunDuration, StatOp.Add, 0.5f) },
                },
            });
        }

        private static StatModifier[] Reach()
        {
            return new[] { new StatModifier(StatId.GravityReach, StatOp.Add, 1f) };
        }

        private StatBlock Stats()
        {
            StatBlock stats = _definition.CreateBaseStats();
            _state.ApplyTo(stats, new FeatureSet());
            return stats;
        }

        private void Buy(string id)
        {
            Assert.That(_state.TryBuy(Node(id), _wallet, 0), Is.True, $"Could not buy '{id}'.");
        }

        private SkillNodeDef Node(string id)
        {
            Assert.That(_definition.Tree.TryGet(id, out SkillNodeDef node), Is.True);
            return node;
        }
    }
}
