using System;
using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Simulation;
using IncrementalGalaxy.Core.Simulation.Systems;
using IncrementalGalaxy.Core.Stats;
using IncrementalGalaxy.Tests.EditMode.Support;
using NUnit.Framework;

namespace IncrementalGalaxy.Tests.EditMode.Simulation
{
    /// <summary>
    /// A body only joins the player's system if it fits into the lanes (ADR 0012). These tests
    /// cover the cases where the answer is not obvious: a body that makes room by widening its
    /// lane, a body that takes another's place, and bodies that leave in the same step.
    /// </summary>
    public sealed class OrbitRoomTests
    {
        private const float Tolerance = 0.001f;

        [Test]
        public void Capture_BodyLandingOnAnOrbitingOne_BothStay()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            int first = TestGame.AddBody(run, 2.0f, 0f, 0.3f);
            TestGame.Settle(run);

            // It arrives on top of the first, inside the capture zone, in the same step it is captured.
            Vec2 at = run.Bodies.Positions[first] - run.Player.Position;
            TestGame.AddBody(run, at.X * 1.05f, at.Y * 1.05f, 0.3f);
            TestGame.Tick(run, 1);

            Assert.That(run.State.OrbitCount, Is.EqualTo(2), "A body on its way to its place can't merge with the bodies already there.");
        }

        [Test]
        public void Capture_SystemBroughtInThatWidensItsLaneEnoughToFit_IsTaken()
        {
            // One lane holds sixteen bodies of 0.29 and has no room for the smallest capture.
            // A body of 0.6 with a moon needs 1.31 of room, which pushes the lane out to 2.86,
            // where all seventeen fit: 11.9 used of 14.4.
            GameDefinition oneLane = TestGame.Create(orbits: new OrbitRegime { MaxLanes = 1 });
            RunSimulation run = TestGame.NewRun(oneLane, stats => stats.SetBase(StatId.OrbitSlots, 40f));
            PlaceRing(run, 16, 2f, 0.29f);
            TestGame.Tick(run, 1);
            Assert.That(run.State.IsOrbitPacked, Is.True);

            // In the gap between two of the sixteen, so it touches neither.
            Vec2 at = Vec2.FromAngle(MathUtil.Tau / 32f) * 2.15f;
            int host = TestGame.AddBody(run, at.X, at.Y, 0.6f);
            int moon = run.Bodies.Add(run.Bodies.Positions[host] + new Vec2(1.2f, 0f), Vec2.Zero, 0.1f, TestGame.PlainType, 0.5f);
            OrbitRings.PlaceMoon(run.Context, moon, host, 0d);
            TestGame.Tick(run, 1);

            Assert.That(run.State.OrbitCount, Is.EqualTo(17));
        }

        [Test]
        public void HasRoomToGrow_OneBodyCouldNotGrowThatFar_AnotherIsStillAskedForItself()
        {
            // One lane: a body of 1.0 and twenty-five of 0.2. A small one growing to need 1.2
            // adds 2.0 of width, which does not fit. The big one growing to 1.2 adds 0.4, which does.
            GameDefinition oneLane = TestGame.Create(orbits: new OrbitRegime { MaxLanes = 1 });
            RunSimulation run = TestGame.NewRun(oneLane, stats => stats.SetBase(StatId.OrbitSlots, 40f));
            int big = Place(run, 3f, 0f, 1.0f);
            int small = Place(run, -3f, 0f, 0.2f);
            for (int i = 0; i < 24; i++)
            {
                Vec2 at = Vec2.FromAngle(0.5f + (0.2f * i)) * 3f;
                Place(run, at.X, at.Y, 0.2f);
            }

            TestGame.Tick(run, 1);
            OrbitLanes lanes = run.Context.Lanes;

            Assert.That(lanes.HasRoomToGrow(run.Context, small, 1.2f), Is.False);
            Assert.That(lanes.HasRoomToGrow(run.Context, big, 1.2f), Is.True, "One body's answer must not be given to another.");
        }

        [Test]
        public void Reach_OverFullLane_CoversItsBiggestBody()
        {
            // Sixteen bodies of 0.3 and one of 0.6 are forced into the only lane, which is then
            // over-full. Wherever the lane sits, the body of 0.6 reaches at least 1.9 x 1.06 + 0.6
            // from the player, and the system's reach has to say so.
            GameDefinition oneLane = TestGame.Create(orbits: new OrbitRegime { MaxLanes = 1 });
            RunSimulation run = TestGame.NewRun(oneLane, stats => stats.SetBase(StatId.OrbitSlots, 40f));
            PlaceRing(run, 16, 2f, 0.3f);
            Place(run, 0f, 2.2f, 0.6f);

            TestGame.Tick(run, 1);

            Assert.That(run.OrbitLaneRadii.Count, Is.EqualTo(1));
            Assert.That(run.OrbitReach, Is.GreaterThanOrEqualTo(2.6f));
        }

        [Test]
        public void Moon_HostHasNoRoomToWidenForIt_IsNotCaught()
        {
            // The host's lane with a moon would reach 3.4 radii from the player.
            RunSimulation roomy = HostWithAPassingRock(new OrbitRegime());
            RunSimulation tight = HostWithAPassingRock(new OrbitRegime { MaxReach = 3f });

            TestGame.Tick(roomy, 1);
            TestGame.Tick(tight, 1);

            Assert.That(CountBodies(roomy, BodyPhase.Moon), Is.EqualTo(1));
            Assert.That(CountBodies(tight, BodyPhase.Moon), Is.EqualTo(0));
            Assert.That(CountBodies(tight, BodyPhase.Free), Is.EqualTo(1), "It is left alone, not lost.");
        }

        [Test]
        public void Swap_BetterBodyThatWouldNotFitInTheWeakestOnesPlace_IsNotSwappedIn()
        {
            // The one slot holds a body of 0.2. A body of 0.5 with a moon is worth far more, but
            // it needs 1.1 of room, and its lane would reach 3.9 where the system may reach 3.5.
            GameDefinition tight = TestGame.Create(orbits: new OrbitRegime { MaxReach = 3.5f });
            RunSimulation run = TestGame.NewRun(tight, stats => stats.SetBase(StatId.OrbitSlots, 1f));
            TestGame.AddBody(run, 2.0f, 0f, 0.2f);
            TestGame.Settle(run);

            int host = TestGame.AddBody(run, -2.1f, 0f, 0.5f);
            int moon = run.Bodies.Add(run.Bodies.Positions[host] - new Vec2(1f, 0f), Vec2.Zero, 0.1f, TestGame.PlainType, 0.5f);
            OrbitRings.PlaceMoon(run.Context, moon, host, 0d);
            TestGame.Tick(run, 1);

            Assert.That(run.State.OrbitCount, Is.EqualTo(1));
            Assert.That(CountBodies(run, BodyPhase.Orbiting, 0.2f), Is.EqualTo(1), "The small one keeps its place.");
        }

        [Test]
        public void Swap_BetterBodyThatFitsInTheWeakestOnesPlace_IsSwappedIn()
        {
            GameDefinition tight = TestGame.Create(orbits: new OrbitRegime { MaxReach = 3.5f });
            RunSimulation run = TestGame.NewRun(tight, stats => stats.SetBase(StatId.OrbitSlots, 1f));
            TestGame.AddBody(run, 2.0f, 0f, 0.2f);
            TestGame.Settle(run);

            TestGame.AddBody(run, -2.1f, 0f, 0.5f);
            TestGame.Tick(run, 1);

            Assert.That(run.State.OrbitCount, Is.EqualTo(1));
            Assert.That(CountBodies(run, BodyPhase.Orbiting, 0.5f), Is.EqualTo(1));
        }

        [Test]
        public void Merge_TwoBodiesInAFullSystemOutgrowingTheLimit_SplitBackIntoTwo()
        {
            // Two lanes hold one body each, so the system has no room for a third. The two of
            // 0.45 merge into one of 0.636, over the 0.6 limit, and it splits into two of 0.45:
            // the two places the pair had.
            RunSimulation run = TwoBodiesOnTwoLanes(0.45f);
            (int inner, int outer) = InnerAndOuter(run);

            TestGame.DropOnto(run, outer, inner);
            TestGame.Tick(run, 1);

            Assert.That(run.State.OrbitCount, Is.EqualTo(2));
            Assert.That(OrbitingArea(run), Is.EqualTo(2f * 0.45f * 0.45f).Within(Tolerance), "No mass is lost.");
        }

        [Test]
        public void Grow_BodyOutgrowingItsLimitWithNoRoomForATwin_StaysWholeAtTheLimit()
        {
            // Two lanes, one body each. The inner one, of 0.55, takes in a rock of 0.3 and comes
            // to 0.626. Splitting would need a third place, so it stays whole.
            RunSimulation run = TwoBodiesOnTwoLanes(0.55f);
            (int inner, int _) = InnerAndOuter(run);

            run.Bodies.Add(run.Bodies.Positions[inner], Vec2.Zero, 0.3f, TestGame.PlainType, 0.5f);
            TestGame.Tick(run, 1);

            Assert.That(run.State.OrbitCount, Is.EqualTo(2));
            Assert.That(CountBodies(run, BodyPhase.Orbiting, 0.6f), Is.EqualTo(1));
        }

        [Test]
        public void Grow_HostOutgrowingItsLimitWithNoRoomForATwinBesideItsMoons_StaysWholeAtTheLimit()
        {
            // One lane that may be filled to 15%. A body of 0.55 with a moon of 0.2 takes in a
            // rock of 0.3 and comes to 0.627. Two bare halves of 0.443 would fit on the lane:
            // 1.77 of 1.79. But the half that keeps the moon needs 1.09 of room, and the pair
            // then takes 3.07 of the 2.46 that a lane pushed out that far can give.
            SimTuning tuning = new SimTuning { DustCount = 0, RockCount = 0, BaseOrbitValue = 1f, OrbitLaneFill = 0.15f };
            GameDefinition oneLane = TestGame.Create(tuning: tuning, orbits: new OrbitRegime { MaxLanes = 1 });
            RunSimulation run = TestGame.NewRun(oneLane, stats => stats.SetBase(StatId.OrbitSlots, 4f));
            int host = TestGame.AddBody(run, 2.0f, 0f, 0.55f);
            TestGame.Tick(run, 1);
            int moon = run.Bodies.Add(run.Bodies.Positions[host] + new Vec2(1.05f, 0f), run.Bodies.Velocities[host], 0.2f, TestGame.PlainType, 0.5f);
            OrbitRings.PlaceMoon(run.Context, moon, host, 0d);
            TestGame.Settle(run);

            run.Bodies.Add(run.Bodies.Positions[host], Vec2.Zero, 0.3f, TestGame.PlainType, 0.5f);
            TestGame.Tick(run, 1);

            Assert.That(run.State.OrbitCount, Is.EqualTo(1));
            Assert.That(CountBodies(run, BodyPhase.Orbiting, 0.6f), Is.EqualTo(1));
            Assert.That(CountBodies(run, BodyPhase.Moon), Is.EqualTo(1), "It keeps its moon.");
        }

        /// <summary>Two bodies of one size, each on a lane of its own, in a system that may have only two lanes.</summary>
        private static RunSimulation TwoBodiesOnTwoLanes(float radius)
        {
            GameDefinition twoLanes = TestGame.Create(tuning: TestGame.OneBodyPerLane(), orbits: new OrbitRegime { MaxLanes = 2 });
            RunSimulation run = TestGame.NewRun(twoLanes);
            TestGame.AddBody(run, 2.0f, 0f, radius);
            TestGame.AddBody(run, -2.0f, 0f, radius);
            TestGame.Settle(run);
            Assert.That(run.OrbitLaneRadii.Count, Is.EqualTo(2));
            return run;
        }

        /// <summary>The body on the inner lane and the body on the outer one.</summary>
        private static (int Inner, int Outer) InnerAndOuter(RunSimulation run)
        {
            int inner = -1;
            int outer = -1;
            for (int i = 0; i < run.Bodies.Count; i++)
            {
                if (run.Bodies.Phases[i] != BodyPhase.Orbiting)
                {
                    continue;
                }

                if (inner < 0)
                {
                    inner = i;
                }
                else if (run.Bodies.Orbit[i].SemiMajorAxis < run.Bodies.Orbit[inner].SemiMajorAxis)
                {
                    outer = inner;
                    inner = i;
                }
                else
                {
                    outer = i;
                }
            }

            return (inner, outer);
        }

        /// <summary>One slot, taken by a body of 0.4, with a rock of 0.1 inside its reach but touching nothing.</summary>
        private static RunSimulation HostWithAPassingRock(OrbitRegime orbits)
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create(orbits: orbits), stats => stats.SetBase(StatId.OrbitSlots, 1f));
            int host = TestGame.AddBody(run, 2.0f, 0f, 0.4f);
            TestGame.Settle(run);

            Vec2 outward = (run.Bodies.Positions[host] - run.Player.Position).Normalized;
            run.Bodies.Add(run.Bodies.Positions[host] + (outward * 0.8f), run.Bodies.Velocities[host], 0.1f, TestGame.PlainType, 0.5f);
            return run;
        }

        private static int Place(RunSimulation run, float offsetX, float offsetY, float radius)
        {
            int body = TestGame.AddBody(run, offsetX, offsetY, radius);
            OrbitRings.Place(run.Context, body, 1d);
            return body;
        }

        private static void PlaceRing(RunSimulation run, int count, float distance, float radius)
        {
            for (int i = 0; i < count; i++)
            {
                Vec2 at = Vec2.FromAngle(MathUtil.Tau * i / count) * distance;
                Place(run, at.X, at.Y, radius);
            }
        }

        private static int CountBodies(RunSimulation run, BodyPhase phase)
        {
            int count = 0;
            for (int i = 0; i < run.Bodies.Count; i++)
            {
                if (run.Bodies.Phases[i] == phase)
                {
                    count++;
                }
            }

            return count;
        }

        private static int CountBodies(RunSimulation run, BodyPhase phase, float radius)
        {
            int count = 0;
            for (int i = 0; i < run.Bodies.Count; i++)
            {
                if (run.Bodies.Phases[i] == phase && MathF.Abs(run.Bodies.Radii[i] - radius) < Tolerance)
                {
                    count++;
                }
            }

            return count;
        }

        private static float OrbitingArea(RunSimulation run)
        {
            float area = 0f;
            for (int i = 0; i < run.Bodies.Count; i++)
            {
                if (run.Bodies.Phases[i] == BodyPhase.Orbiting)
                {
                    area += run.Bodies.Radii[i] * run.Bodies.Radii[i];
                }
            }

            return area;
        }
    }
}
