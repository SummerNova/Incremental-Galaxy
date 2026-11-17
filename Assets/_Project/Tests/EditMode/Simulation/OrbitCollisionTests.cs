using System;
using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Simulation;
using IncrementalGalaxy.Core.Simulation.Orbits;
using IncrementalGalaxy.Core.Simulation.Systems;
using IncrementalGalaxy.Core.Stats;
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
            // One slot, already taken, and no moons of moons, so the rock merges instead of being caught.
            RunSimulation run = TestGame.NewRun(TestGame.Create(tuning: new SimTuning { DustCount = 0, RockCount = 0, MoonSlots = 0, BaseOrbitValue = 1f }), stats => stats.SetBase(StatId.OrbitSlots, 1f));
            int moon = TestGame.AddBody(run, 2.0f, 0f, 0.4f);
            TestGame.Settle(run);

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
            TestGame.Settle(run);

            run.Bodies.Add(run.Bodies.Positions[moon], Vec2.Zero, 0.05f, TestGame.PlainType, 0.5f);
            TestGame.Tick(run, 1);

            Assert.That(run.Bodies.Radii[moon], Is.EqualTo(0.4f).Within(Tolerance));
        }

        [Test]
        public void Merge_TwoMoonsWhoseOrbitsCross_BecomeOneBiggerMoon()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create(tuning: TestGame.OneBodyPerLane()));
            int inner = TestGame.AddBody(run, 2.0f, 0f, 0.25f);
            int outer = TestGame.AddBody(run, -2.0f, 0f, 0.25f);
            TestGame.Settle(run);

            TestGame.DropOnto(run, outer, inner);
            TestGame.Tick(run, 1);

            Assert.That(run.State.OrbitCount, Is.EqualTo(1));
            Assert.That(run.Bodies.Radii[TestGame.TheOnly(run, BodyPhase.Orbiting)], Is.EqualTo(0.3536f).Within(Tolerance));
        }

        [Test]
        public void Merge_TwoMoonsOnTheSameLane_NeverCombine()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            int first = TestGame.AddBody(run, 2.0f, 0f, 0.25f);
            int second = TestGame.AddBody(run, -2.0f, 0f, 0.25f);
            TestGame.Settle(run);

            // Put on top of each other. Lane-mates trade places like co-orbital moons: they don't merge.
            run.Bodies.Orbit[second] = run.Bodies.Orbit[first];
            TestGame.Tick(run, 1);

            Assert.That(run.State.OrbitCount, Is.EqualTo(2));
            Assert.That(run.Bodies.Radii[first], Is.EqualTo(0.25f).Within(Tolerance));
        }

        [Test]
        public void Merge_BodyStillTravellingToItsLane_DoesNotCombineYet()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create(tuning: TestGame.OneBodyPerLane()));
            int inner = TestGame.AddBody(run, 2.0f, 0f, 0.25f);
            int outer = TestGame.AddBody(run, -2.0f, 0f, 0.25f);
            TestGame.Tick(run, 2);

            // Both were captured two steps ago, so both are still in transit.
            TestGame.DropOnto(run, outer, inner);
            TestGame.Tick(run, 1);

            Assert.That(run.State.OrbitCount, Is.EqualTo(2));
        }

        [Test]
        public void Merge_PastTheAbsorbLimit_SplitsIntoTwoMoonsThatBothStay()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create(tuning: TestGame.OneBodyPerLane()));
            int inner = TestGame.AddBody(run, 2.0f, 0f, 0.45f);
            int outer = TestGame.AddBody(run, -2.0f, 0f, 0.45f);
            TestGame.Settle(run);

            TestGame.DropOnto(run, outer, inner);
            TestGame.Tick(run, 1);

            // sqrt(0.2025 + 0.2025) = 0.64, over the 0.6 absorb limit, so it splits into two of 0.45.
            Assert.That(run.State.OrbitCount, Is.EqualTo(2));
            Assert.That(run.Events.Shatters.Count, Is.EqualTo(1));
            Assert.That(run.State.Absorbed, Is.EqualTo(0));
            for (int i = 0; i < run.Bodies.Count; i++)
            {
                Assert.That(run.Bodies.Phases[i], Is.EqualTo(BodyPhase.Orbiting));
                Assert.That(run.Bodies.Radii[i], Is.EqualTo(0.45f).Within(0.01f));
            }
        }

        [Test]
        public void Merge_SplitWithNoRoomLeft_TakesInTheSmallestBodyInOrbit()
        {
            // Two slots, both full. A rock merging into one moon pushes it past the limit.
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            int grower = TestGame.AddBody(run, 2.0f, 0f, 0.45f);
            TestGame.AddBody(run, -2.0f, 0f, 0.45f);
            TestGame.Settle(run);

            run.Bodies.Add(run.Bodies.Positions[grower], Vec2.Zero, 0.4f, TestGame.PlainType, 0.5f);
            TestGame.Tick(run, 1);

            // sqrt(0.2025 + 0.16) = 0.602 splits into two of 0.426. One half is now the smallest, and goes.
            Assert.That(run.State.OrbitCount, Is.EqualTo(2));
            Assert.That(run.State.Absorbed, Is.EqualTo(1));
        }

        [Test]
        public void Merge_BiggerBodyHittingAMoon_TakesItFromTheOrbit()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            int moon = TestGame.AddBody(run, 2.0f, 0f, 0.3f);
            TestGame.Settle(run);

            Vec2 outward = (run.Bodies.Positions[moon] - run.Player.Position).Normalized;
            run.Bodies.Add(run.Bodies.Positions[moon] + (outward * 1.1f), Vec2.Zero, 0.9f, TestGame.PlainType, 0.5f);
            TestGame.Tick(run, 1);

            // Once the moon is gone, the rival is the only body left.
            Assert.That(run.State.OrbitCount, Is.EqualTo(0));
            Assert.That(run.Bodies.Count, Is.EqualTo(1));
            Assert.That(run.Bodies.Radii[0], Is.EqualTo(0.9487f).Within(Tolerance), "The rival takes the moon's area.");
        }

        [Test]
        public void Capture_SystemWhoseMoonLandsOnAnOrbitingBody_KeepsItsMoon()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            int first = TestGame.AddBody(run, 2.0f, 0f, 0.45f);

            // A rock with a moon, far away for long enough that neither is still settling in.
            int host = TestGame.AddBody(run, 0f, 30f, 0.3f);
            int moon = run.Bodies.Add(run.Bodies.Positions[host] + new Vec2(0.57f, 0f), Vec2.Zero, 0.1f, TestGame.PlainType, 0.5f);
            OrbitRings.PlaceMoon(run.Context, moon, host, 0d);
            TestGame.Settle(run);
            Assert.That(run.Bodies.Transit[moon], Is.EqualTo(0f));

            // The rock arrives in the capture zone a little ahead of the orbiting body. Its moon
            // sits between the two, 2.3 from the player: too far out for the player's pull to
            // tear it off its rock, and close enough to the orbiting body to overlap it.
            Vec2 ahead = (run.Bodies.Positions[first] - run.Player.Position).Normalized;
            Vec2 spot = run.Player.Position + (ahead.Rotated(0.15f) * 2.3f);
            run.Bodies.Pos[host] = run.Player.Position + (ahead.Rotated(0.398f) * 2.15f);
            Vec2 fromHost = spot - run.Bodies.Positions[host];
            run.Bodies.Orbit[moon] = KeplerOrbit.Circular(fromHost.Length, MathF.Atan2(fromHost.Y, fromHost.X));
            TestGame.Tick(run, 1);

            Assert.That(run.State.OrbitCount, Is.EqualTo(2), "The rock is captured.");
            Assert.That(run.Bodies.Count, Is.EqualTo(3), "Its moon travels in with it and is not merged away on the way.");
            Assert.That(run.Bodies.Radii[first], Is.EqualTo(0.45f).Within(Tolerance));
            Assert.That(run.Bodies.Hosts[TestGame.TheOnly(run, BodyPhase.Moon)], Is.EqualTo(host), "And it is still that rock's moon.");
        }

        [Test]
        public void Merge_BiggerBodyTouchingAMoonFarOutsideTheLanes_StillTakesIt()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            int moon = TestGame.AddBody(run, 2.0f, 0f, 0.3f);
            TestGame.Settle(run);

            // Its orbit is three times wider than the one lane, as a body's is for a moment
            // when a system has just lost its outer lanes. It is still the player's to lose.
            run.Bodies.Orbit[moon] = KeplerOrbit.Circular(7f, 0f);
            TestGame.Tick(run, 1);

            // The body that reaches it is so big that its centre is far from the moon, where
            // the moon's own look around does not find it. Only its size brings it this close.
            Vec2 outward = (run.Bodies.Positions[moon] - run.Player.Position).Normalized;
            run.Bodies.Add(run.Bodies.Positions[moon] + (outward * 3f), Vec2.Zero, 3f, TestGame.PlainType, 0.5f);
            TestGame.Tick(run, 1);

            Assert.That(run.State.OrbitCount, Is.EqualTo(0));
        }
    }
}
