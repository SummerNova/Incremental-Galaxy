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
    /// The numbers the skill tree shows for a node: what a run starts with now, and what it
    /// would start with after the next level.
    /// </summary>
    public sealed class SkillPreviewTests
    {
        private const float Tolerance = 0.0001f;

        private GameDefinition _definition;
        private SkillTreeState _state;
        private Wallet _wallet;

        [SetUp]
        public void SetUp()
        {
            _definition = TestGame.Create();
            _state = new SkillTreeState(_definition.Tree);
            _wallet = new Wallet();
            _wallet.Add(CurrencyType.Stardust, 10000d);
            _wallet.Add(CurrencyType.Elements, 10d);
        }

        [Test]
        public void NextLevel_UnboughtNode_ShowsTheStartingValueAndTheFirstLevel()
        {
            IReadOnlyList<StatChange> changes = SkillPreview.NextLevel(_definition, _state, Node("reach"));

            Assert.That(changes.Count, Is.EqualTo(1));
            Assert.That(changes[0].Stat, Is.EqualTo(StatId.GravityReach));
            Assert.That(changes[0].Now, Is.EqualTo(3.5f).Within(Tolerance));
            Assert.That(changes[0].Next, Is.EqualTo(4.5f).Within(Tolerance));
            Assert.That(changes[0].Start, Is.EqualTo(3.5f).Within(Tolerance));
        }

        [Test]
        public void NextLevel_NodeWithLevelsOwned_CountsFromWhereThePlayerStands()
        {
            _state.TryBuy(Node("root"), _wallet, 0);
            _state.TryBuy(Node("reach"), _wallet, 0);
            _state.TryBuy(Node("reach"), _wallet, 0);

            StatChange change = SkillPreview.NextLevel(_definition, _state, Node("reach"))[0];

            Assert.That(change.Now, Is.EqualTo(5.5f).Within(Tolerance));
            Assert.That(change.Next, Is.EqualTo(6.5f).Within(Tolerance));
        }

        [Test]
        public void NextLevel_NodeAtItsTopLevel_ChangesNothing()
        {
            _state.TryBuy(Node("root"), _wallet, 0);
            for (int i = 0; i < 3; i++)
            {
                _state.TryBuy(Node("reach"), _wallet, 0);
            }

            StatChange change = SkillPreview.NextLevel(_definition, _state, Node("reach"))[0];

            Assert.That(change.Now, Is.EqualTo(6.5f).Within(Tolerance));
            Assert.That(change.Next, Is.EqualTo(change.Now).Within(Tolerance));
        }

        [Test]
        public void NextLevel_AMultiplier_StacksWithWhatOtherNodesGive()
        {
            // The root gives half again as much mass. "far" doubles the pull, which nothing else touches.
            _state.TryBuy(Node("root"), _wallet, 0);

            StatChange pull = SkillPreview.NextLevel(_definition, _state, Node("far"))[0];

            Assert.That(pull.Now, Is.EqualTo(14f).Within(Tolerance));
            Assert.That(pull.Next, Is.EqualTo(28f).Within(Tolerance));
        }

        [Test]
        public void NextLevel_ANodeThatOnlyUnlocksAnAbility_HasNoNumbers()
        {
            Assert.That(SkillPreview.NextLevel(_definition, _state, Node("dash")), Is.Empty);
        }

        [Test]
        public void NextLevel_Preview_LeavesThePlayersLevelsAsTheyWere()
        {
            SkillPreview.NextLevel(_definition, _state, Node("reach"));

            Assert.That(_state.GetLevel("reach"), Is.EqualTo(0));
        }

        private SkillNodeDef Node(string id)
        {
            Assert.That(_definition.Tree.TryGet(id, out SkillNodeDef node), Is.True);
            return node;
        }
    }
}
