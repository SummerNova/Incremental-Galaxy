using System;
using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Simulation;
using IncrementalGalaxy.Tests.EditMode.Support;
using NUnit.Framework;

namespace IncrementalGalaxy.Tests.EditMode.Simulation
{
    public sealed class MassDamageTests
    {
        private const double MassTolerance = 1e-4;

        [Test]
        public void Contact_SafeFoodInsidePassiveReach_IsAbsorbedWithoutTouching()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            TestGame.AddBody(run, 1.4f, 0f, 0.15f);

            TestGame.Tick(run, 1);

            Assert.That(run.State.Absorbed, Is.EqualTo(1));
            Assert.That(run.Player.Mass, Is.EqualTo(1.0225d).Within(MassTolerance));
        }

        [Test]
        public void Contact_RiskyFoodByTouch_ChipsSomeOfThePlayersMassOff()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            TestGame.AddBody(run, 1.2f, 0f, 0.55f);

            TestGame.Tick(run, 1);

            // Gain 0.3025. Risk (0.55 - 0.35) / (0.6 - 0.35) = 0.8, so it costs 0.3025 x 0.5 x 0.8.
            Assert.That(run.Player.Mass, Is.EqualTo(1d + 0.3025d - 0.121d).Within(MassTolerance));
            Assert.That(run.Events.Shatters.Count, Is.EqualTo(1));
            Assert.That(run.Bodies.Count, Is.GreaterThan(1), "The lost mass flies off as fragments.");
        }

        [Test]
        public void Contact_FragmentsBrokenOffThePlayer_CantBeTakenBackStraightAway()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            TestGame.AddBody(run, 1.2f, 0f, 0.55f);

            TestGame.Tick(run, 30);

            Assert.That(run.State.Absorbed, Is.EqualTo(1));
        }

        [Test]
        public void Contact_BiggerBody_BreaksTheSameMassOffBoth()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            run.Context.PendingMassGain = 1d;
            TestGame.Tick(run, 1);
            TestGame.AddBody(run, 3.2f, 0f, 2f, velocityX: -6f);

            TestGame.Tick(run, 10);

            // Broken area: 0.15 x 4 / (1 + 4) = 0.12, which is 12% of the player and 3% of the body.
            Assert.That(run.Events.PlayerHits.Count, Is.EqualTo(1));
            Assert.That(run.Events.PlayerHits[0].MassLost, Is.EqualTo(0.12d).Within(MassTolerance));
            Assert.That(run.Player.Mass, Is.EqualTo(2d * 0.88d).Within(MassTolerance));
            Assert.That(run.Events.Shatters.Count, Is.EqualTo(2), "Both bodies break.");
        }

        [Test]
        public void Contact_BiggerBodyAtTheStartOfAStage_NeverTakesTheStageAway()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            TestGame.AddBody(run, 3.2f, 0f, 2f, velocityX: -6f);

            TestGame.Tick(run, 10);

            Assert.That(run.Events.PlayerHits[0].MassLost, Is.EqualTo(0d));
            Assert.That(run.Player.Mass, Is.EqualTo(1d));
        }

        [Test]
        public void Collision_PiecesKnockedOffARival_SprayOutSidewaysFromTheImpact()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            int rival = TestGame.AddBody(run, 2.05f, 0f, 1f, velocityX: -6f);

            TestGame.Tick(run, 1);

            // The hit is along the x axis, so the pieces fly along y, to both sides.
            Vec2 rivalVelocity = run.Bodies.Velocities[rival];
            int up = 0;
            int down = 0;
            for (int i = 0; i < run.Bodies.Count; i++)
            {
                if (i == rival)
                {
                    continue;
                }

                Vec2 relative = run.Bodies.Velocities[i] - rivalVelocity;
                Assert.That(MathF.Abs(relative.Y), Is.GreaterThan(MathF.Abs(relative.X)), "Pieces fly across the line of the hit.");
                Assert.That(run.Bodies.Positions[i].X, Is.LessThan(1.6f), "Pieces start at the point of impact, not inside the rival.");
                up += relative.Y > 0f ? 1 : 0;
                down += relative.Y < 0f ? 1 : 0;
            }

            Assert.That(up, Is.GreaterThan(0));
            Assert.That(down, Is.GreaterThan(0));
        }
    }
}
