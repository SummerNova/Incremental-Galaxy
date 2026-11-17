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
    }
}
