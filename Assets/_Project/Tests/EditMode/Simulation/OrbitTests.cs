using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Simulation;
using IncrementalGalaxy.Core.Simulation.Systems;
using IncrementalGalaxy.Tests.EditMode.Support;
using NUnit.Framework;

namespace IncrementalGalaxy.Tests.EditMode.Simulation
{
    public sealed class OrbitTests
    {
        [Test]
        public void Capture_SmallBodies_AllShareTheBelt()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            int first = TestGame.AddBody(run, 2.1f, 0f, 0.25f);
            int second = TestGame.AddBody(run, -2.1f, 0f, 0.25f);

            TestGame.Tick(run, 1);

            Assert.That(run.Bodies.OrbitRing[first], Is.EqualTo(OrbitRings.BeltRing));
            Assert.That(run.Bodies.OrbitRing[second], Is.EqualTo(OrbitRings.BeltRing));
            Assert.That(run.State.OrbitCount, Is.EqualTo(2));
        }

        [Test]
        public void Capture_BigBodies_EachTakeARingOfTheirOwn()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            int first = TestGame.AddBody(run, 2.1f, 0f, 0.5f);
            int second = TestGame.AddBody(run, -2.1f, 0f, 0.45f);

            TestGame.Tick(run, 1);

            Assert.That(run.Bodies.OrbitRing[first], Is.EqualTo(1));
            Assert.That(run.Bodies.OrbitRing[second], Is.EqualTo(2));
            Assert.That(run.RingRadius(2), Is.GreaterThan(run.RingRadius(1)));
        }

        [Test]
        public void Moon_SmallBodyNearAnOrbiter_BecomesItsMoonAndEarns()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            int host = TestGame.AddBody(run, 2.1f, 0f, 0.5f);
            TestGame.Tick(run, 1);
            double incomeBefore = run.State.IncomePerSecond;

            int moon = run.Bodies.Add(run.Bodies.Positions[host] + new Vec2(0.8f, 0f), Vec2.Zero, 0.15f, TestGame.PlainType, 0.5f);
            TestGame.Tick(run, 1);

            Assert.That(run.Bodies.Phases[moon], Is.EqualTo(BodyPhase.Moon));
            Assert.That(run.Bodies.Host[moon], Is.EqualTo(host));
            Assert.That(run.Bodies.MoonCount[host], Is.EqualTo(1));
            Assert.That(run.State.OrbitCount, Is.EqualTo(1), "Moons don't take the player's orbit places.");
            Assert.That(run.State.IncomePerSecond, Is.GreaterThan(incomeBefore));
        }

        [Test]
        public void Moon_WhenItsHostLeavesTheOrbit_FliesFree()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            int host = TestGame.AddBody(run, 2.1f, 0f, 0.5f);
            TestGame.Tick(run, 1);
            int moon = run.Bodies.Add(run.Bodies.Positions[host] + new Vec2(0.8f, 0f), Vec2.Zero, 0.15f, TestGame.PlainType, 0.5f);
            TestGame.Tick(run, 1);

            OrbitRings.Release(run.Context, host);
            ContactSystem.Absorb(run.Context, host);
            TestGame.Tick(run, 1);

            Assert.That(run.Bodies.Phases[moon], Is.EqualTo(BodyPhase.Free));
        }

        [Test]
        public void Sweep_AfterAnEarlierBodyIsRemoved_KeepsMoonsOnTheirHost()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            int doomed = TestGame.AddBody(run, 0f, 12f, 0.1f);
            int host = TestGame.AddBody(run, 2.1f, 0f, 0.5f);
            TestGame.Tick(run, 1);
            int moon = run.Bodies.Add(run.Bodies.Positions[host] + new Vec2(0.8f, 0f), Vec2.Zero, 0.15f, TestGame.PlainType, 0.5f);
            TestGame.Tick(run, 1);

            run.Bodies.Phase[doomed] = BodyPhase.Removed;
            TestGame.Tick(run, 1);

            // Every index after the removed body moved down by one.
            Assert.That(run.Bodies.Phases[moon - 1], Is.EqualTo(BodyPhase.Moon));
            Assert.That(run.Bodies.Host[moon - 1], Is.EqualTo(host - 1));
            Assert.That(run.Bodies.Phases[host - 1], Is.EqualTo(BodyPhase.Orbiting));
        }

        [Test]
        public void Orbit_WhileThePlayerMoves_TrailsBehindIt()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());

            TestGame.Tick(run, 30, new PlayerIntent(Vec2.Right, Vec2.Zero, false, false, false));

            Assert.That(run.Player.OrbitCenter.X, Is.LessThan(run.Player.Position.X));
            Assert.That(run.Player.OrbitCenter.X, Is.GreaterThan(0f));
        }

        [Test]
        public void Orbit_WhenThePlayerJumpsAway_BodiesBreakFree()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            int rock = TestGame.AddBody(run, 2.1f, 0f, 0.3f);
            TestGame.Tick(run, 1);

            run.Player.Position += new Vec2(0f, 20f);
            run.Player.OrbitCenter = run.Player.Position;
            TestGame.Tick(run, 1);

            Assert.That(run.Bodies.Phases[rock], Is.EqualTo(BodyPhase.Free));
            Assert.That(run.State.OrbitCount, Is.EqualTo(0));
        }
    }
}
