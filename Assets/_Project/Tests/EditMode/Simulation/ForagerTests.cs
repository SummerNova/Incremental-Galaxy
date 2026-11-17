using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Simulation;
using IncrementalGalaxy.Tests.EditMode.Support;
using NUnit.Framework;

namespace IncrementalGalaxy.Tests.EditMode.Simulation
{
    public sealed class ForagerTests
    {
        /// <summary>A forager looks around once in eight steps, so this many steps always include one look.</summary>
        private const int OneLook = 8;
        private const float RivalRadius = 0.9f;

        [Test]
        public void Forager_WithFoodInSight_TurnsTowardIt()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            int rival = TestGame.AddBody(run, 12f, 0f, 0.9f, velocityY: 0.5f);
            TestGame.AddBody(run, 16f, 0f, 0.1f);

            TestGame.Tick(run, 60);

            Assert.That(run.Bodies.Velocities[rival].X, Is.GreaterThan(0.1f));
            Assert.That(run.Bodies.Velocities[rival].Length, Is.EqualTo(0.5f).Within(0.01f), "Turning keeps its speed.");
        }

        [Test]
        public void Forager_EarlierBodiesRemovedEveryStep_StillLooksAround()
        {
            // Sixty specks are stored ahead of the rival, and one is removed every step. Each
            // removal lowers the rival's place in the store by one, which must not change when it
            // next looks around: a turn worked out from that place would never come.
            RunSimulation run = RunWithSpecksAhead(60);

            for (int step = 0; step < 60; step++)
            {
                run.Bodies.Phase[0] = BodyPhase.Removed;
                TestGame.Tick(run, 1);
            }

            Vec2 velocity = VelocityOfTheRival(run);
            Assert.That(velocity.X, Is.GreaterThan(0.1f), "It turned toward the food.");
            Assert.That(velocity.Length, Is.EqualTo(0.5f).Within(0.01f));
        }

        [Test]
        public void Forager_EarlierBodiesRemovedEveryStep_TurnsNoFasterThanItsTurnRate()
        {
            // With 63 specks ahead of it, a turn worked out from the rival's place in the store
            // would come on every step, and it would turn eight times too fast.
            RunSimulation run = RunWithSpecksAhead(63);

            for (int step = 0; step < 10; step++)
            {
                run.Bodies.Phase[0] = BodyPhase.Removed;
                TestGame.Tick(run, 1);
            }

            // At 0.8 radians a second it can have turned 0.21 at most by now: two looks' worth.
            Vec2 velocity = VelocityOfTheRival(run);
            Assert.That(velocity.X, Is.LessThan(0.5f * 0.25f));
        }

        [Test]
        public void Forager_FoodNearThePlayer_IsLeftAlone()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            int rival = TestGame.AddBody(run, 8f, 0f, 0.9f, velocityY: 0.5f);
            TestGame.AddBody(run, 4f, 0f, 0.1f);

            TestGame.Tick(run, 60);

            Assert.That(run.Bodies.Velocities[rival].X, Is.EqualTo(0f).Within(0.001f));
        }

        [Test]
        public void Forager_ReachingFood_EatsItAndGrows()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            int hazard = TestGame.AddBody(run, 12f, 0f, 2f);
            TestGame.AddBody(run, 12.5f, 0f, 0.4f);

            TestGame.Tick(run, OneLook);

            Assert.That(run.Bodies.Count, Is.EqualTo(1));
            Assert.That(run.Bodies.Radii[hazard], Is.GreaterThan(2f));
            Assert.That(run.State.Absorbed, Is.EqualTo(0), "Food a forager eats is lost to the player.");
        }

        [Test]
        public void Forager_NearASmallerBody_CatchesItAsAMoon()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            int hazard = TestGame.AddBody(run, 14f, 0f, 2f);
            int rock = TestGame.AddBody(run, 18f, 0f, 0.4f);

            TestGame.Tick(run, OneLook);

            Assert.That(run.Bodies.Phases[rock], Is.EqualTo(BodyPhase.Moon));
            Assert.That(run.Bodies.Host[rock], Is.EqualTo(hazard));
            Assert.That(run.State.IncomePerSecond, Is.EqualTo(0d), "Another body's moon earns nothing for the player.");
        }

        [Test]
        public void Steal_PlayerCloseToAnotherBodysMoon_TearsItFreeAndCapturesIt()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            int hazard = TestGame.AddBody(run, 14f, 0f, 2f);
            int rock = TestGame.AddBody(run, 18f, 0f, 0.4f);
            TestGame.Tick(run, OneLook);
            Assert.That(run.Bodies.Phases[rock], Is.EqualTo(BodyPhase.Moon));

            // The player arrives right next to the moon, close enough to out-pull its host.
            run.Player.Position = run.Bodies.Positions[rock] + new Vec2(0f, 1.8f);
            TestGame.Tick(run, 1);

            Assert.That(run.Bodies.MoonCount[hazard], Is.EqualTo(0));
            Assert.That(run.Bodies.Phases[rock], Is.EqualTo(BodyPhase.Free).Or.EqualTo(BodyPhase.Orbiting));
            TestGame.Tick(run, 1);
            Assert.That(run.State.OrbitCount, Is.EqualTo(1), "Once free, the player's own capture takes it.");
        }

        /// <summary>
        /// A rival drifting past food it can see, with "specks" small bodies stored ahead of it:
        /// far from everything, out of its sight, and inside the field so nothing clears them away.
        /// </summary>
        private static RunSimulation RunWithSpecksAhead(int specks)
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            for (int i = 0; i < specks; i++)
            {
                TestGame.AddBody(run, -25f, -15f + (i * 0.45f), 0.1f);
            }

            TestGame.AddBody(run, 12f, 0f, RivalRadius, velocityY: 0.5f);
            TestGame.AddBody(run, 16f, 0f, 0.1f);
            return run;
        }

        /// <summary>Finds the rival by its size, as removals keep changing where it is stored.</summary>
        private static Vec2 VelocityOfTheRival(RunSimulation run)
        {
            for (int i = 0; i < run.Bodies.Count; i++)
            {
                if (run.Bodies.Radii[i] == RivalRadius)
                {
                    return run.Bodies.Velocities[i];
                }
            }

            Assert.Fail("The rival is gone.");
            return Vec2.Zero;
        }
    }
}
