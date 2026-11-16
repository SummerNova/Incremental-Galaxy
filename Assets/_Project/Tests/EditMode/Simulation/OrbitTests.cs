using System;
using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Simulation;
using IncrementalGalaxy.Core.Simulation.Systems;
using IncrementalGalaxy.Core.Stats;
using IncrementalGalaxy.Tests.EditMode.Support;
using NUnit.Framework;

namespace IncrementalGalaxy.Tests.EditMode.Simulation
{
    public sealed class OrbitTests
    {
        [Test]
        public void Capture_ABody_GoesIntoAnOrbitThatHolds()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            int moon = TestGame.AddBody(run, 2.0f, 0f, 0.25f);

            TestGame.Tick(run, 180);

            Assert.That(run.Bodies.Phases[moon], Is.EqualTo(BodyPhase.Orbiting));
            Assert.That(Distance(run, moon), Is.InRange(1.6f, 2.3f));
        }

        [Test]
        public void Orbit_CloserBodies_GoRoundFaster()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            int inner = TestGame.AddBody(run, 1.6f, 0f, 0.2f);
            int outer = TestGame.AddBody(run, -2.15f, 0f, 0.2f);
            TestGame.Tick(run, 1);
            float innerStart = Angle(run, inner);
            float outerStart = Angle(run, outer);

            TestGame.Tick(run, 20);

            // Kepler: angular speed falls with radius to the power 1.5.
            Assert.That(MathUtil.WrapAngle(Angle(run, inner) - innerStart), Is.GreaterThan(MathUtil.WrapAngle(Angle(run, outer) - outerStart)));
        }

        [Test]
        public void Pressure_TwoBodiesCaughtSideBySide_SpreadApart()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            int first = TestGame.AddBody(run, 2.0f, 0f, 0.25f);
            int second = TestGame.AddBody(run, 2.0f, 0.55f, 0.25f);

            TestGame.Tick(run, 180);

            Assert.That(run.State.OrbitCount, Is.EqualTo(2));
            Assert.That((run.Bodies.Positions[first] - run.Bodies.Positions[second]).Length, Is.GreaterThan(1.0f));
        }

        [Test]
        public void Guidance_OrbitThatWouldHitThePlayer_RaisesItself()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            int moon = TestGame.AddBody(run, 2.0f, 0f, 0.25f);
            TestGame.Tick(run, 1);

            // Slowed to 55% of circular speed, its orbit would dip well inside the player.
            Vec2 velocity = run.Bodies.Velocities[moon];
            run.Bodies.Vel[moon] = velocity * 0.55f;
            TestGame.Tick(run, 180);

            Assert.That(run.Bodies.Phases[moon], Is.EqualTo(BodyPhase.Orbiting));
            Assert.That(run.State.Absorbed, Is.EqualTo(0));
        }

        [Test]
        public void Crash_BodyThrownStraightAtThePlayer_IsAbsorbed()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            int moon = TestGame.AddBody(run, 2.0f, 0f, 0.25f);
            TestGame.Tick(run, 1);

            run.Bodies.Vel[moon] = new Vec2(-30f, 0f);
            TestGame.Tick(run, 10);

            Assert.That(run.State.OrbitCount, Is.EqualTo(0));
            Assert.That(run.State.Absorbed, Is.EqualTo(1));
            Assert.That(run.Player.Mass, Is.GreaterThan(1d));
        }

        [Test]
        public void Tether_BodyThrownFastOutward_IsPulledBack()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            int moon = TestGame.AddBody(run, 2.0f, 0f, 0.25f);
            TestGame.Tick(run, 1);

            run.Bodies.Vel[moon] = new Vec2(40f, 0f);
            TestGame.Tick(run, 180);

            Assert.That(run.State.OrbitCount, Is.EqualTo(1));
            Assert.That(Distance(run, moon), Is.LessThan(12f));
        }

        [Test]
        public void Orbit_ACrowdedOrbit_HoldsTogether()
        {
            // Pressure spreads a crowd out, and the tether, which starts further out for a crowd, holds it.
            RunSimulation run = TestGame.NewRun(TestGame.Create(), stats => stats.SetBase(StatId.OrbitSlots, 40f));
            for (int i = 0; i < 36; i++)
            {
                // Two rings of 18, inside the capture zone and spaced so none touch.
                float ring = i % 2 == 0 ? 1.45f : 2.1f;
                Vec2 at = Vec2.FromAngle(MathUtil.Tau * (i / 2) / 18f) * ring;
                TestGame.AddBody(run, at.X, at.Y, 0.18f);
            }

            TestGame.Tick(run, 600);

            Assert.That(run.State.OrbitCount, Is.GreaterThan(30), "A crowded orbit holds together.");
            Assert.That(run.State.Absorbed, Is.LessThan(6));
        }

        [Test]
        public void Moon_MoonsOfMoons_CanHostMoonsOfTheirOwn()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create(), stats => stats.SetBase(StatId.OrbitSlots, 1f));
            int host = TestGame.AddBody(run, 2.1f, 0f, 0.5f);
            TestGame.Tick(run, 1);
            int moon = run.Bodies.Add(run.Bodies.Positions[host] + new Vec2(0.8f, 0f), run.Bodies.Velocities[host], 0.2f, TestGame.PlainType, 0.5f);
            TestGame.Tick(run, 1);
            Assert.That(run.Bodies.Phases[moon], Is.EqualTo(BodyPhase.Moon));

            int moonOfMoon = run.Bodies.Add(run.Bodies.Positions[moon] + new Vec2(0.25f, 0.25f), run.Bodies.Velocities[moon], 0.05f, TestGame.PlainType, 0.5f);
            TestGame.Tick(run, 1);

            Assert.That(run.Bodies.Phases[moonOfMoon], Is.EqualTo(BodyPhase.Moon));
            Assert.That(run.Bodies.Host[moonOfMoon], Is.EqualTo(moon));
            Assert.That(OrbitRings.DepthOf(run.Bodies, moonOfMoon), Is.EqualTo(2));
            Assert.That(OrbitRings.IsPlayersMoon(run.Bodies, moonOfMoon), Is.True);
        }

        [Test]
        public void Orbit_PlayerMovingSteadily_KeepsItsMoons()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            TestGame.AddBody(run, 2.0f, 0f, 0.25f);
            TestGame.AddBody(run, -2.0f, 0f, 0.25f);
            TestGame.Tick(run, 2);

            TestGame.Tick(run, 300, new PlayerIntent(Vec2.Right, Vec2.Zero, false, false, false));

            Assert.That(run.State.OrbitCount, Is.EqualTo(2));
        }

        [Test]
        public void Moon_SmallBodyNearAnOrbiter_BecomesItsMoonAndOrbitsIt()
        {
            // One orbit slot, so the orbit is full and its body catches moons of its own.
            RunSimulation run = TestGame.NewRun(TestGame.Create(), stats => stats.SetBase(StatId.OrbitSlots, 1f));
            int host = TestGame.AddBody(run, 2.1f, 0f, 0.5f);
            TestGame.Tick(run, 1);
            double incomeBefore = run.State.IncomePerSecond;

            int moon = run.Bodies.Add(run.Bodies.Positions[host] + new Vec2(0.8f, 0f), run.Bodies.Velocities[host], 0.15f, TestGame.PlainType, 0.5f);
            TestGame.Tick(run, 60);

            Assert.That(run.Bodies.Phases[moon], Is.EqualTo(BodyPhase.Moon));
            Assert.That(run.Bodies.Host[moon], Is.EqualTo(host));
            Assert.That((run.Bodies.Positions[moon] - run.Bodies.Positions[host]).Length, Is.InRange(0.55f, 1.5f));
            Assert.That(run.State.OrbitCount, Is.EqualTo(1), "Moons of moons don't take the player's orbit places.");
            Assert.That(run.State.IncomePerSecond, Is.GreaterThan(incomeBefore));
        }

        [Test]
        public void Moon_WhenThePlayerGrows_StaysOnItsHost()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create(), stats => stats.SetBase(StatId.OrbitSlots, 1f));
            int host = TestGame.AddBody(run, 2.1f, 0f, 0.5f);
            TestGame.Tick(run, 1);
            int moon = run.Bodies.Add(run.Bodies.Positions[host] + new Vec2(0.8f, 0f), run.Bodies.Velocities[host], 0.15f, TestGame.PlainType, 0.5f);
            TestGame.Tick(run, 30);

            // Mass x3: everything else shrinks to 58% around the player.
            run.Context.PendingMassGain = 2d;
            TestGame.Tick(run, 60);

            Assert.That(run.Bodies.Phases[moon], Is.EqualTo(BodyPhase.Moon));
            Assert.That((run.Bodies.Positions[moon] - run.Bodies.Positions[host]).Length, Is.InRange(0.3f, 1.0f));
        }

        [Test]
        public void Moon_WhenItsHostLeavesTheOrbit_FliesFree()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create(), stats => stats.SetBase(StatId.OrbitSlots, 1f));
            int host = TestGame.AddBody(run, 2.1f, 0f, 0.5f);
            TestGame.Tick(run, 1);
            int moon = run.Bodies.Add(run.Bodies.Positions[host] + new Vec2(0.8f, 0f), run.Bodies.Velocities[host], 0.15f, TestGame.PlainType, 0.5f);
            TestGame.Tick(run, 1);

            OrbitRings.Release(run.Context, host);
            ContactSystem.Absorb(run.Context, host);
            TestGame.Tick(run, 1);

            Assert.That(run.Bodies.Phases[moon], Is.EqualTo(BodyPhase.Free));
        }

        [Test]
        public void Sweep_AfterAnEarlierBodyIsRemoved_KeepsMoonsOnTheirHost()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create(), stats => stats.SetBase(StatId.OrbitSlots, 1f));
            int doomed = TestGame.AddBody(run, 0f, 12f, 0.1f);
            int host = TestGame.AddBody(run, 2.1f, 0f, 0.5f);
            TestGame.Tick(run, 1);
            int moon = run.Bodies.Add(run.Bodies.Positions[host] + new Vec2(0.8f, 0f), run.Bodies.Velocities[host], 0.15f, TestGame.PlainType, 0.5f);
            TestGame.Tick(run, 1);

            run.Bodies.Phase[doomed] = BodyPhase.Removed;
            TestGame.Tick(run, 1);

            // Every index after the removed body moved down by one.
            Assert.That(run.Bodies.Phases[moon - 1], Is.EqualTo(BodyPhase.Moon));
            Assert.That(run.Bodies.Host[moon - 1], Is.EqualTo(host - 1));
            Assert.That(run.Bodies.Phases[host - 1], Is.EqualTo(BodyPhase.Orbiting));
        }

        [Test]
        public void Periapsis_CircularOrbit_IsItsRadius()
        {
            // Circular speed at radius 2 with gravity 8 is 2.
            float periapsis = OrbitPhysicsSystem.Periapsis(new Vec2(2f, 0f), new Vec2(0f, 2f), 8f);

            Assert.That(periapsis, Is.EqualTo(2f).Within(0.001f));
        }

        private static float Distance(RunSimulation run, int index)
        {
            return (run.Bodies.Positions[index] - run.Player.Position).Length;
        }

        private static float Angle(RunSimulation run, int index)
        {
            Vec2 offset = run.Bodies.Positions[index] - run.Player.Position;
            return MathF.Atan2(offset.Y, offset.X);
        }
    }
}
