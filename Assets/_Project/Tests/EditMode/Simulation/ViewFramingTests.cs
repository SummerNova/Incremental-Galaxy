using System;
using IncrementalGalaxy.Core.Simulation;
using IncrementalGalaxy.Tests.EditMode.Support;
using NUnit.Framework;

namespace IncrementalGalaxy.Tests.EditMode.Simulation
{
    public sealed class ViewFramingTests
    {
        private const float Tolerance = 0.001f;

        [Test]
        public void HalfHeight_AtTheStartOfARun_IsTheBaseHalfHeight()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());

            Assert.That(ViewFraming.HalfHeight(run), Is.EqualTo(run.Definition.Tuning.ViewHalfHeight).Within(Tolerance));
        }

        [Test]
        public void HalfHeight_GrownInsideAStage_ShrinksByTheSwellShare()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());

            // Ten times the radius. A quarter of that growth shows as swell: 10^0.25 = 1.778.
            run.Player.LogScale = Math.Log(10d);

            Assert.That(ViewFraming.HalfHeight(run), Is.EqualTo(9f / 1.7783f).Within(Tolerance));
        }

        [Test]
        public void HalfHeight_JustAfterEvolving_IsBackToTheBaseHalfHeight()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());

            // A new stage begins at 100 times the mass, which is 10 times the radius.
            run.Player.StageStartMass = 100d;
            run.Player.LogScale = Math.Log(10d);

            Assert.That(ViewFraming.HalfHeight(run), Is.EqualTo(9f).Within(Tolerance));
        }

        [Test]
        public void HalfHeight_CameraStillCatchingUp_UsesTheCoverageGiven()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            run.Player.LogScale = Math.Log(2d);

            // A camera that hasn't widened at all yet shows the player twice as big.
            Assert.That(ViewFraming.HalfHeight(run, 0d, 1f), Is.EqualTo(4.5f).Within(Tolerance));
        }

        [Test]
        public void HalfHeight_SystemNeedsMoreRoomThanTheBaseView_WidensToGiveItOpenSpace()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());

            // A system reaching 5 radii gets a view 2.2 times that: it takes under half of it.
            Assert.That(ViewFraming.HalfHeight(run, 0d, 5f), Is.EqualTo(11f).Within(Tolerance));
        }

        [Test]
        public void HalfHeight_PlayerSwollenWithABigSystem_NeverLetsTheSystemFillTheView()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            run.Player.LogScale = Math.Log(10d);

            // The swell alone would close the view to 11 / 1.778 = 6.2. The floor keeps it at 1.7 times the reach.
            Assert.That(ViewFraming.HalfHeight(run, ViewFraming.SettledCoverage(run), 5f), Is.EqualTo(8.5f).Within(Tolerance));
        }

        [Test]
        public void FieldScale_SystemInsideTheBaseView_IsOne()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());

            Assert.That(ViewFraming.FieldScale(run.Definition.Tuning, 3f), Is.EqualTo(1f).Within(Tolerance));
        }

        [Test]
        public void FieldScale_SystemNeedingAWiderView_GrowsWithTheView()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());

            // Reach 9 needs a half height of 19.8, against the base 9.
            Assert.That(ViewFraming.FieldScale(run.Definition.Tuning, 9f), Is.EqualTo(2.2f).Within(Tolerance));
        }

        [Test]
        public void SettledCoverage_NoRun_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => ViewFraming.SettledCoverage(null));
        }
    }
}
