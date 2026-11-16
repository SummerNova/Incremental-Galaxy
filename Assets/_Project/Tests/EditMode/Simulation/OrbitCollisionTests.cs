using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Simulation;
using IncrementalGalaxy.Tests.EditMode.Support;
using NUnit.Framework;

namespace IncrementalGalaxy.Tests.EditMode.Simulation
{
    public sealed class OrbitCollisionTests
    {
        private const float Tolerance = 0.001f;

        [Test]
        public void Merge_MoonTouchingSmallerRock_GrowsTheMoon()
        {
            // No moons of moons here, so the rock merges instead of being caught.
            RunSimulation run = TestGame.NewRun(TestGame.Create(tuning: new SimTuning { DustCount = 0, RockCount = 0, MoonSlots = 0 }));
            int moon = TestGame.AddBody(run, 2.0f, 0f, 0.4f);
            TestGame.Tick(run, 2);

            run.Bodies.Add(run.Bodies.Positions[moon], Vec2.Zero, 0.2f, TestGame.PlainType, 0.5f);
            TestGame.Tick(run, 1);

            Assert.That(run.Bodies.Radii[moon], Is.EqualTo(0.4472f).Within(Tolerance), "Area adds up: radius sqrt(0.16 + 0.04).");
            Assert.That(run.Player.Mass, Is.EqualTo(1d), "Merging feeds the moon, not the player.");
        }

        [Test]
        public void Merge_DustTouchingAMoon_PassesThroughToThePlayer()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            int moon = TestGame.AddBody(run, 2.0f, 0f, 0.4f);
            TestGame.Tick(run, 2);

            run.Bodies.Add(run.Bodies.Positions[moon], Vec2.Zero, 0.05f, TestGame.PlainType, 0.5f);
            TestGame.Tick(run, 1);

            Assert.That(run.Bodies.Radii[moon], Is.EqualTo(0.4f).Within(Tolerance));
        }

        [Test]
        public void Merge_TwoMoonsColliding_BecomeOneBiggerMoon()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            int first = TestGame.AddBody(run, 2.0f, 0f, 0.25f);
            int second = TestGame.AddBody(run, -2.0f, 0f, 0.25f);
            TestGame.Tick(run, 2);

            run.Bodies.Pos[second] = run.Bodies.Pos[first];
            TestGame.Tick(run, 1);

            Assert.That(run.State.OrbitCount, Is.EqualTo(1));
            Assert.That(run.Bodies.Radii[first], Is.EqualTo(0.3536f).Within(Tolerance));
        }

        [Test]
        public void Merge_PastTheAbsorbLimit_BreaksApartIntoPiecesNearTheOrbit()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            int first = TestGame.AddBody(run, 2.0f, 0f, 0.45f);
            int second = TestGame.AddBody(run, -2.0f, 0f, 0.45f);
            TestGame.Tick(run, 2);

            run.Bodies.Pos[second] = run.Bodies.Pos[first];
            TestGame.Tick(run, 1);

            // sqrt(0.2025 + 0.2025) = 0.64, over the 0.6 absorb limit.
            Assert.That(run.State.OrbitCount, Is.EqualTo(0));
            Assert.That(run.Events.Shatters.Count, Is.EqualTo(1));
            Assert.That(run.Bodies.Count, Is.GreaterThan(2), "The pieces stay in space to be caught again.");
            foreach (Vec2 position in run.Bodies.Positions)
            {
                Assert.That((position - run.Player.Position).Length, Is.LessThan(4f));
            }
        }

        [Test]
        public void Merge_BiggerBodyHittingAMoon_TakesItFromTheOrbit()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            int moon = TestGame.AddBody(run, 2.0f, 0f, 0.3f);
            TestGame.Tick(run, 2);

            Vec2 outward = (run.Bodies.Positions[moon] - run.Player.Position).Normalized;
            run.Bodies.Add(run.Bodies.Positions[moon] + (outward * 1.1f), Vec2.Zero, 0.9f, TestGame.PlainType, 0.5f);
            TestGame.Tick(run, 1);

            // Once the moon is gone, the rival is the only body left.
            Assert.That(run.State.OrbitCount, Is.EqualTo(0));
            Assert.That(run.Bodies.Count, Is.EqualTo(1));
            Assert.That(run.Bodies.Radii[0], Is.EqualTo(0.9487f).Within(Tolerance), "The rival takes the moon's area.");
        }
    }
}
