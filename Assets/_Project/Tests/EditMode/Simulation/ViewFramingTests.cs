using System;
using IncrementalGalaxy.Core.Common;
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
        public void TryTimeToEnterView_BodyAtRestThatTheViewFliesToward_IsOnItsWayIn()
        {
            // 5 beyond the right edge of a view 16 by 9 half-wide, with its near side 3 from it.
            // The body stands still and the player flies at it at 6, so it closes at 6.
            Vec2 offset = new Vec2(21f, 0f);
            Vec2 againstTheView = Vec2.Zero - new Vec2(6f, 0f);

            bool isComing = ViewFraming.TryTimeToEnterView(offset, againstTheView, 2f, new Vec2(16f, 9f), out float seconds);

            Assert.That(isComing, Is.True);
            Assert.That(seconds, Is.EqualTo(0.5f).Within(Tolerance));
        }

        [Test]
        public void TryTimeToEnterView_BodyBeyondACorner_IsMeasuredToTheCorner()
        {
            // 3 beyond the right edge and 4 above the top: 5 from the corner, 3 once its radius is taken off.
            Vec2 offset = new Vec2(19f, 13f);
            Vec2 towardTheCorner = new Vec2(-3f, -4f).Normalized * 2f;

            bool isComing = ViewFraming.TryTimeToEnterView(offset, towardTheCorner, 2f, new Vec2(16f, 9f), out float seconds);

            Assert.That(isComing, Is.True);
            Assert.That(seconds, Is.EqualTo(1.5f).Within(Tolerance));
        }

        [Test]
        public void TryTimeToEnterView_BodyMovingAway_IsNotOnItsWayIn()
        {
            bool isComing = ViewFraming.TryTimeToEnterView(new Vec2(21f, 0f), new Vec2(1f, 0f), 2f, new Vec2(16f, 9f), out float _);

            Assert.That(isComing, Is.False);
        }

        [Test]
        public void TryTimeToEnterView_BodyAlreadyReachingIntoTheView_IsNotOnItsWayIn()
        {
            // Its centre is 1 beyond the edge, and it is 2 across: part of it shows.
            bool isComing = ViewFraming.TryTimeToEnterView(new Vec2(17f, 0f), new Vec2(-5f, 0f), 2f, new Vec2(16f, 9f), out float _);

            Assert.That(isComing, Is.False);
        }

        [Test]
        public void SettledCoverage_NoRun_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => ViewFraming.SettledCoverage(null));
        }
    }
}
