using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Stats;
using IncrementalGalaxy.Runtime.App;
using IncrementalGalaxy.Runtime.UI;
using NUnit.Framework;

namespace IncrementalGalaxy.Tests.EditMode.Session
{
    public sealed class TutorialCardsTests
    {
        [Test]
        public void ForStage_WithElements_NamesTheStageTraitAndMaterial()
        {
            StageDef stage = new StageDef { Name = "Dwarf Planet", TraitText = "Two more orbit slots.", MaterialName = "Silicates" };

            TutorialCard card = TutorialCards.ForStage(stage, 1d);

            Assert.That(card.Title, Is.EqualTo("Dwarf Planet"));
            Assert.That(card.Body, Is.EqualTo("Two more orbit slots."));
            Assert.That(card.Hint, Is.EqualTo("New material: Silicates. +1 element. Elements unlock milestones in the skill tree."));
        }

        [Test]
        public void ForStage_WithoutElements_HasNoHint()
        {
            TutorialCard card = TutorialCards.ForStage(new StageDef { Name = "Star" }, 0d);

            Assert.That(card.Hint, Is.Empty);
        }

        [Test]
        public void ForUnlock_AnAbility_SaysWhichKeyFiresIt()
        {
            SkillNodeDef node = new SkillNodeDef { Name = "Dash", Description = "A burst of speed.", Unlocks = FeatureId.Dash };

            TutorialCard card = TutorialCards.ForUnlock(node, "Space");

            Assert.That(card.Title, Is.EqualTo("Dash"));
            Assert.That(card.Body, Is.EqualTo("A burst of speed."));
            Assert.That(card.Hint, Is.EqualTo("Press Space during a run."));
        }

        [Test]
        public void ForUnlock_SomethingWithNoButton_HasNoHint()
        {
            SkillNodeDef node = new SkillNodeDef { Name = "Comets", Unlocks = FeatureId.Comets };

            Assert.That(TutorialCards.ForUnlock(node, string.Empty).Hint, Is.Empty);
        }
    }
}
