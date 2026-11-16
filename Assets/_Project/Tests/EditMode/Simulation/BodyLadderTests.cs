using IncrementalGalaxy.Core.Simulation;
using IncrementalGalaxy.Tests.EditMode.Support;
using NUnit.Framework;

namespace IncrementalGalaxy.Tests.EditMode.Simulation
{
    public sealed class BodyLadderTests
    {
        [Test]
        public void TypeFor_BelowTheNextRung_KeepsItsType()
        {
            BodyLadder ladder = new BodyLadder(LadderGame.Create());

            Assert.That(ladder.TypeFor(TestGame.PlainType, 0.3f, 0d, false), Is.EqualTo(TestGame.PlainType));
        }

        [Test]
        public void TypeFor_GrownPastTheNextRung_BecomesThatRungsRock()
        {
            BodyLadder ladder = new BodyLadder(LadderGame.Create());

            Assert.That(ladder.TypeFor(TestGame.PlainType, 0.4f, 0d, false), Is.EqualTo(LadderGame.Planet));
        }

        [Test]
        public void TypeFor_GrownPastTwoRungs_ClimbsToTheHighest()
        {
            BodyLadder ladder = new BodyLadder(LadderGame.Create());

            Assert.That(ladder.TypeFor(TestGame.PlainType, 0.7f, 0d, false), Is.EqualTo(LadderGame.Star));
        }

        [Test]
        public void TypeFor_Shrunk_NeverClimbsDown()
        {
            BodyLadder ladder = new BodyLadder(LadderGame.Create());

            Assert.That(ladder.TypeFor(LadderGame.Star, 0.01f, 0d, false), Is.EqualTo(LadderGame.Star));
        }

        [Test]
        public void TypeFor_RichBody_ClimbsTheRichRungs()
        {
            BodyLadder ladder = new BodyLadder(LadderGame.Create());

            Assert.That(ladder.TypeFor(TestGame.RichType, 0.4f, 0d, true), Is.EqualTo(LadderGame.RichPlanet));
        }

        [Test]
        public void TypeFor_PlayerHasGrown_ReadsTheBodysRealSize()
        {
            BodyLadder ladder = new BodyLadder(LadderGame.Create());

            // Radius 0.2 against a player grown e times over is real size 0.54: past the planet rung, short of the star's.
            Assert.That(ladder.TypeFor(TestGame.PlainType, 0.2f, 1d, false), Is.EqualTo(LadderGame.Planet));
        }

        [Test]
        public void RecordStageStart_PlayerGrewPastTheEstimate_MovesTheLaterRungsUp()
        {
            BodyLadder ladder = new BodyLadder(LadderGame.Create());

            // The planet stage really began at log scale 1, not 0.69, so its rung now starts at 0.46.
            ladder.RecordStageStart(1, 1d);

            Assert.That(ladder.TypeFor(TestGame.PlainType, 0.4f, 0d, false), Is.EqualTo(TestGame.PlainType));
            Assert.That(ladder.TypeFor(TestGame.PlainType, 0.5f, 0d, false), Is.EqualTo(LadderGame.Planet));
        }
    }
}
