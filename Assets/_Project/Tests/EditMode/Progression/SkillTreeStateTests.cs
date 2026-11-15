using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Economy;
using IncrementalGalaxy.Core.Progression;
using IncrementalGalaxy.Core.Stats;
using IncrementalGalaxy.Tests.EditMode.Support;
using NUnit.Framework;

namespace IncrementalGalaxy.Tests.EditMode.Progression
{
    public sealed class SkillTreeStateTests
    {
        private SkillTreeDef _tree;
        private SkillTreeState _state;
        private Wallet _wallet;

        [SetUp]
        public void SetUp()
        {
            _tree = TestGame.Tree();
            _state = new SkillTreeState(_tree);
            _wallet = new Wallet(stardust: 1000d, elements: 10d);
        }

        [Test]
        public void GetStatus_OnAFreshTree_OpensTheRootAndRevealsItsNeighbours()
        {
            Assert.That(_state.GetStatus(Node("root"), 0), Is.EqualTo(SkillNodeStatus.Available));
            Assert.That(_state.GetStatus(Node("reach"), 0), Is.EqualTo(SkillNodeStatus.Revealed));
            Assert.That(_state.GetStatus(Node("slots"), 0), Is.EqualTo(SkillNodeStatus.Revealed));
            Assert.That(_state.GetStatus(Node("far"), 0), Is.EqualTo(SkillNodeStatus.Hidden));
        }

        [Test]
        public void TryBuy_TheRoot_OpensBothBranchesAtOnce()
        {
            Assert.That(_state.TryBuy(Node("root"), _wallet, 0), Is.True);

            Assert.That(_state.GetStatus(Node("root"), 0), Is.EqualTo(SkillNodeStatus.Maxed));
            Assert.That(_state.GetStatus(Node("reach"), 0), Is.EqualTo(SkillNodeStatus.Available));
            Assert.That(_state.GetStatus(Node("slots"), 0), Is.EqualTo(SkillNodeStatus.Available));
            Assert.That(_state.GetStatus(Node("far"), 0), Is.EqualTo(SkillNodeStatus.Revealed));
            Assert.That(_wallet.Stardust, Is.EqualTo(990d));
        }

        [Test]
        public void TryBuy_ALockedNode_FailsAndCostsNothing()
        {
            Assert.That(_state.TryBuy(Node("reach"), _wallet, 0), Is.False);
            Assert.That(_wallet.Stardust, Is.EqualTo(1000d));
        }

        [Test]
        public void TryBuy_RepeatedLevels_CostsMoreEachTimeUntilMaxed()
        {
            SkillNodeDef reach = Node("reach");
            _state.TryBuy(Node("root"), _wallet, 0);

            Assert.That(_state.GetNextCost(reach), Is.EqualTo(20d));
            Assert.That(_state.TryBuy(reach, _wallet, 0), Is.True);
            Assert.That(_state.GetStatus(reach, 0), Is.EqualTo(SkillNodeStatus.Owned));
            Assert.That(_state.GetNextCost(reach), Is.EqualTo(40d));
            Assert.That(_state.TryBuy(reach, _wallet, 0), Is.True);
            Assert.That(_state.TryBuy(reach, _wallet, 0), Is.True);
            Assert.That(_state.GetStatus(reach, 0), Is.EqualTo(SkillNodeStatus.Maxed));
            Assert.That(_state.TryBuy(reach, _wallet, 0), Is.False, "A maxed node can't be bought again.");
            Assert.That(_wallet.Stardust, Is.EqualTo(1000d - 10d - 20d - 40d - 80d));
        }

        [Test]
        public void TryBuy_WithoutEnoughCurrency_Fails()
        {
            Wallet poor = new Wallet(stardust: 5d);

            Assert.That(_state.TryBuy(Node("root"), poor, 0), Is.False);
            Assert.That(_state.GetLevel("root"), Is.EqualTo(0));
        }

        [Test]
        public void GetStatus_MilestoneBeforeItsStage_IsStageLocked()
        {
            SkillNodeDef dash = Node("dash");
            _state.TryBuy(Node("root"), _wallet, 0);

            Assert.That(_state.GetStatus(dash, 0), Is.EqualTo(SkillNodeStatus.StageLocked));
            Assert.That(_state.TryBuy(dash, _wallet, 0), Is.False);
            Assert.That(_state.GetStatus(dash, 1), Is.EqualTo(SkillNodeStatus.Available));
            Assert.That(_state.TryBuy(dash, _wallet, 1), Is.True);
            Assert.That(_wallet.Elements, Is.EqualTo(8d), "Milestones are paid in elements.");
        }

        [Test]
        public void ApplyTo_OwnedNodes_ChangeStatsAndUnlockFeatures()
        {
            _state.TryBuy(Node("root"), _wallet, 1);
            _state.TryBuy(Node("reach"), _wallet, 1);
            _state.TryBuy(Node("reach"), _wallet, 1);
            _state.TryBuy(Node("dash"), _wallet, 1);
            StatBlock stats = new StatBlock();
            stats.SetBase(StatId.GravityReach, 3.5f);
            stats.SetBase(StatId.MassGain, 1f);
            FeatureSet features = new FeatureSet();

            _state.ApplyTo(stats, features);

            Assert.That(stats.Get(StatId.GravityReach), Is.EqualTo(5.5f).Within(0.0001f));
            Assert.That(stats.Get(StatId.MassGain), Is.EqualTo(1.5f).Within(0.0001f));
            Assert.That(features.Has(FeatureId.Dash), Is.True);
            Assert.That(features.Has(FeatureId.Surge), Is.False);
        }

        [Test]
        public void RestoreLevel_FromASave_ClampsToMaxAndIgnoresUnknownNodes()
        {
            _state.RestoreLevel("reach", 99);
            _state.RestoreLevel("removed-node", 2);
            _state.RestoreLevel("slots", 0);

            Assert.That(_state.GetLevel("reach"), Is.EqualTo(3));
            Assert.That(_state.GetLevel("removed-node"), Is.EqualTo(0));
            Assert.That(_state.OwnedNodeCount, Is.EqualTo(1));
        }

        [Test]
        public void NodePurchased_OnBuy_ReportsTheNodeAndItsNewLevel()
        {
            SkillNodeDef bought = null;
            int level = 0;
            _state.NodePurchased += (node, newLevel) =>
            {
                bought = node;
                level = newLevel;
            };

            _state.TryBuy(Node("root"), _wallet, 0);

            Assert.That(bought, Is.SameAs(Node("root")));
            Assert.That(level, Is.EqualTo(1));
        }

        private SkillNodeDef Node(string id)
        {
            Assert.That(_tree.TryGet(id, out SkillNodeDef node), Is.True, $"Test tree has no node '{id}'.");
            return node;
        }
    }
}
