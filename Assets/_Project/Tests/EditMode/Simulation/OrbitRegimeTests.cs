using System;
using System.Collections.Generic;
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
    /// <summary>
    /// Each stage lays its system out by its own orbit regime (ADR 0012). These tests run the
    /// simulation with one regime for every stage.
    /// </summary>
    public sealed class OrbitRegimeTests
    {
        private const int TenSeconds = 600;

        [Test]
        public void Lanes_SecondLaneWouldPassTheReach_StaysOneLaneAndTakesNoMore()
        {
            // Sixteen bodies of radius 0.31 need a second lane at 3.41, whose bodies reach 3.9.
            GameDefinition tight = TestGame.Create(orbits: new OrbitRegime { MaxLanes = 4, MaxReach = 3.5f });
            RunSimulation run = TestGame.NewRun(tight, stats => stats.SetBase(StatId.OrbitSlots, 40f));
            PlaceRing(run, 16, 2f, 0.31f);

            TestGame.Tick(run, 1);

            Assert.That(run.OrbitLaneRadii.Count, Is.EqualTo(1));
            Assert.That(run.Context.Lanes.IsPacked, Is.True);
            Assert.That(run.OrbitReach, Is.LessThanOrEqualTo(3.5f));
        }

        [Test]
        public void Lanes_RoomForOnlyOneMoreSmallBody_AreNotPackedYet()
        {
            // One lane holds fifteen bodies of radius 0.3 (9.55 of circumference, 0.6 each). Fourteen leave room.
            GameDefinition oneLane = TestGame.Create(orbits: new OrbitRegime { MaxLanes = 1 });
            RunSimulation run = TestGame.NewRun(oneLane, stats => stats.SetBase(StatId.OrbitSlots, 40f));
            PlaceRing(run, 14, 2f, 0.3f);

            TestGame.Tick(run, 1);

            Assert.That(run.Context.Lanes.IsPacked, Is.False);
        }

        [Test]
        public void Lanes_NoRoomForEvenTheSmallestBody_ArePackedBeforeAnythingIsSqueezedIn()
        {
            // Fifteen bodies of radius 0.3 take 9.0 of the lane's 9.55. The smallest capture, 0.17, needs 0.34 more: it fits.
            // Sixteen of radius 0.29 take 9.28: 0.34 more does not fit.
            GameDefinition oneLane = TestGame.Create(orbits: new OrbitRegime { MaxLanes = 1 });
            RunSimulation run = TestGame.NewRun(oneLane, stats => stats.SetBase(StatId.OrbitSlots, 40f));
            PlaceRing(run, 16, 2f, 0.29f);

            TestGame.Tick(run, 1);

            Assert.That(run.OrbitLaneRadii.Count, Is.EqualTo(1));
            Assert.That(run.Context.Lanes.IsPacked, Is.True);
        }

        [Test]
        public void Rest_EccentricRegime_OrbitSettlesToTheSharedEllipse()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create(orbits: new OrbitRegime { Eccentricity = 0.3f }));
            int moon = TestGame.AddBody(run, 2.2f, 0f, 0.25f);

            TestGame.Tick(run, TenSeconds);

            KeplerOrbit orbit = run.Bodies.Orbit[moon];
            Assert.That(run.Bodies.Phases[moon], Is.EqualTo(BodyPhase.Orbiting));
            Assert.That(orbit.EccentricityVector.X, Is.EqualTo(0.3f).Within(0.005f));
            Assert.That(orbit.EccentricityVector.Y, Is.EqualTo(0f).Within(0.005f));
        }

        [Test]
        public void Rest_EccentricRegime_InnerLaneStillClearsThePlayer()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create(orbits: new OrbitRegime { Eccentricity = 0.3f }));
            int moon = TestGame.AddBody(run, 2.2f, 0f, 0.25f);

            float closest = float.MaxValue;
            for (int i = 0; i < 2 * TenSeconds; i++)
            {
                TestGame.Tick(run, 1);
                closest = MathF.Min(closest, Distance(run, moon));
            }

            // Its surface never comes nearer the player's than the gap lanes keep (0.15).
            Assert.That(run.Bodies.Phases[moon], Is.EqualTo(BodyPhase.Orbiting));
            Assert.That(closest - 0.25f - 1f, Is.GreaterThanOrEqualTo(0.15f));
        }

        [Test]
        public void Rest_EccentricRegimeWithPrecession_LongAxisKeepsUpWithTheShape()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create(orbits: new OrbitRegime { Eccentricity = 0.3f, Precession = 0.2f }));
            int moon = TestGame.AddBody(run, 2.2f, 0f, 0.25f);

            TestGame.Tick(run, TenSeconds);

            Vec2 eccentricity = run.Bodies.Orbit[moon].EccentricityVector;
            float axis = MathF.Atan2(eccentricity.Y, eccentricity.X);
            Assert.That(eccentricity.Length, Is.EqualTo(0.3f).Within(0.005f));
            Assert.That(KeplerOrbit.WrapAngle(axis - run.OrbitShape.ApsisAngle), Is.EqualTo(0f).Within(0.01f));
            Assert.That(MathF.Abs(run.OrbitShape.ApsisAngle), Is.GreaterThan(0.5f), "After ten seconds the axis has turned two radians.");
        }

        [Test]
        public void Lanes_EccentricRegime_BodiesOnNeighbouringLanesNeverMeet()
        {
            GameDefinition eccentric = TestGame.Create(orbits: new OrbitRegime { Eccentricity = 0.3f, MaxReach = 20f });
            RunSimulation run = TestGame.NewRun(eccentric, stats => stats.SetBase(StatId.OrbitSlots, 40f));
            PlaceRing(run, 24, 3f, 0.3f);

            TestGame.Tick(run, 6 * TenSeconds);

            // Ellipses of one eccentricity on one axis are copies of each other at different sizes, so they can't cross.
            Assert.That(run.OrbitLaneRadii.Count, Is.GreaterThanOrEqualTo(2));
            Assert.That(run.State.OrbitCount, Is.EqualTo(24));
        }

        [Test]
        public void Warp_OvalRegime_BodyRunsFurtherOutAlongTheLongAxis()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create(orbits: new OrbitRegime { Oval = 0.1f }));
            int moon = TestGame.AddBody(run, 2.2f, 0f, 0.25f);
            TestGame.Tick(run, TenSeconds);
            float lane = run.OrbitLaneRadii[0];

            float nearest = float.MaxValue;
            float furthest = 0f;
            for (int i = 0; i < TenSeconds; i++)
            {
                TestGame.Tick(run, 1);
                nearest = MathF.Min(nearest, Distance(run, moon));
                furthest = MathF.Max(furthest, Distance(run, moon));
            }

            Assert.That(furthest, Is.EqualTo(lane * 1.1f).Within(0.02f));
            Assert.That(nearest, Is.EqualTo(lane * 0.9f).Within(0.02f));
        }

        [Test]
        public void Capture_OvalRegime_BodyStaysWhereItWasCaught()
        {
            // Caught on the long axis of ovals stretched by a fifth. Seated as if its lane were
            // round, it would jump a fifth of its distance outward (0.4) on its next step.
            RunSimulation run = TestGame.NewRun(TestGame.Create(orbits: new OrbitRegime { Oval = 0.2f }));
            int moon = TestGame.AddBody(run, 2.0f, 0f, 0.25f);
            TestGame.Tick(run, 1);
            Assert.That(run.Bodies.Phases[moon], Is.EqualTo(BodyPhase.Orbiting));
            Vec2 caught = run.Bodies.Positions[moon];

            TestGame.Tick(run, 1);

            // One step along its orbit moves it about a tenth of a radius.
            Assert.That((run.Bodies.Positions[moon] - caught).Length, Is.LessThan(0.2f));
        }

        [Test]
        public void Seat_OvalRegime_ReadsTheOrbitFromTheSpotTheBodyIsDrawnFrom()
        {
            // On the long axis of ovals stretched by a fifth, a body seen at 2.0 rides the round
            // orbit of 1.667, and moves at that orbit's speed.
            RunSimulation run = TestGame.NewRun(TestGame.Create(orbits: new OrbitRegime { Oval = 0.2f }));
            float size = 2f / 1.2f;
            float speed = MathF.Sqrt(run.Definition.Tuning.OrbitGravity / size);
            int body = TestGame.AddBody(run, 2.0f, 0f, 0.25f, velocityY: speed);
            run.Bodies.Phase[body] = BodyPhase.Orbiting;

            OrbitRings.Seat(run.Context, body);

            Assert.That(run.Bodies.Orbit[body].SemiMajorAxis, Is.EqualTo(size).Within(0.01f));
            Assert.That(run.Bodies.Orbit[body].Eccentricity, Is.LessThan(0.01f));
        }

        [Test]
        public void Seat_OvalRegimeWithAHalo_ReadsTheOrbitWithThePullAtItsOwnSize()
        {
            // Beyond the halo the pull grows with distance. Read at the 2.0 the body is seen at,
            // and not at the 1.667 of its orbit, the pull is a fifth too strong, and the orbit
            // read from it comes out a seventh too small.
            RunSimulation run = TestGame.NewRun(TestGame.Create(orbits: new OrbitRegime { Oval = 0.2f, HaloRadius = 1f }));
            float size = 2f / 1.2f;
            float pull = run.OrbitShape.Gravity(run.Definition.Tuning.OrbitGravity, size);
            int body = TestGame.AddBody(run, 2.0f, 0f, 0.1f, velocityY: MathF.Sqrt(pull / size));
            run.Bodies.Phase[body] = BodyPhase.Orbiting;

            OrbitRings.Seat(run.Context, body);

            Assert.That(run.Bodies.Orbit[body].SemiMajorAxis, Is.EqualTo(size).Within(0.01f));
            Assert.That(run.Bodies.Orbit[body].Eccentricity, Is.LessThan(0.01f));
        }

        [Test]
        public void Lanes_DiscRegime_FirstLaneStaysPutWhateverSitsOnIt()
        {
            // A disc's lanes are spaced by their ratio alone, so none of them may move for a
            // body. If the first one did, every lane would, and a bigger body could then fit
            // where a smaller one had been turned away.
            OrbitRegime disc = new OrbitRegime { MaxLanes = 8, MaxReach = 20f, LaneRatio = 1.1f, KeepsLanesClear = false, Oval = 0.12f };
            RunSimulation small = TestGame.NewRun(TestGame.Create(orbits: disc), stats => stats.SetBase(StatId.OrbitSlots, 60f));
            RunSimulation mixed = TestGame.NewRun(TestGame.Create(orbits: disc), stats => stats.SetBase(StatId.OrbitSlots, 60f));
            PlaceRing(small, 10, 3f, 0.1f);
            PlaceRing(mixed, 10, 3f, 0.1f);
            OrbitRings.Place(mixed.Context, TestGame.AddBody(mixed, 0f, 3.5f, 0.4f), 1d);

            TestGame.Tick(small, 1);
            TestGame.Tick(mixed, 1);

            Assert.That(mixed.OrbitLaneRadii[0], Is.EqualTo(small.OrbitLaneRadii[0]).Within(0.0001f));
        }

        [Test]
        public void Lanes_DiscRegime_AreSpacedByTheRatioAlone()
        {
            GameDefinition disc = TestGame.Create(orbits: new OrbitRegime { MaxLanes = 8, MaxReach = 20f, LaneRatio = 1.1f, KeepsLanesClear = false });
            RunSimulation run = TestGame.NewRun(disc, stats => stats.SetBase(StatId.OrbitSlots, 60f));
            PlaceRing(run, 40, 3f, 0.3f);

            TestGame.Tick(run, 1);

            Assert.That(run.OrbitLaneRadii.Count, Is.GreaterThanOrEqualTo(3));
            Assert.That(run.OrbitLaneRadii[1] / run.OrbitLaneRadii[0], Is.EqualTo(1.1f).Within(0.001f));
            Assert.That(run.OrbitLaneRadii[2] / run.OrbitLaneRadii[1], Is.EqualTo(1.1f).Within(0.001f));
        }

        [Test]
        public void Collide_RegimeWhereBodiesPassThrough_TwoCrossingBodiesBothStay()
        {
            GameDefinition passing = TestGame.Create(tuning: TestGame.OneBodyPerLane(), orbits: new OrbitRegime { BodiesCombine = false });
            RunSimulation run = TestGame.NewRun(passing);
            int inner = TestGame.AddBody(run, 2.0f, 0f, 0.25f);
            int outer = TestGame.AddBody(run, -2.0f, 0f, 0.25f);
            TestGame.Settle(run);

            TestGame.DropOnto(run, outer, inner);
            TestGame.Tick(run, 1);

            Assert.That(run.State.OrbitCount, Is.EqualTo(2));
            Assert.That(run.Bodies.Radii[inner], Is.EqualTo(0.25f));
        }

        [Test]
        public void Collide_RegimeWhereBodiesPassThrough_BiggerBodyStillTakesAMoon()
        {
            GameDefinition passing = TestGame.Create(orbits: new OrbitRegime { BodiesCombine = false });
            RunSimulation run = TestGame.NewRun(passing);
            int moon = TestGame.AddBody(run, 2.0f, 0f, 0.25f);
            TestGame.Settle(run);

            run.Bodies.Add(run.Bodies.Positions[moon] + new Vec2(0.5f, 0f), Vec2.Zero, 0.9f, TestGame.PlainType, 0.5f);
            TestGame.Tick(run, 1);

            Assert.That(run.State.OrbitCount, Is.EqualTo(0));
        }

        [Test]
        public void Capture_Dust_IsLeftAloneUnlessTheStageGathersIt()
        {
            RunSimulation plain = TestGame.NewRun(TestGame.Create());
            RunSimulation gathering = TestGame.NewRun(TestGame.Create(orbits: new OrbitRegime { GathersDust = true }));
            TestGame.AddBody(plain, 2.1f, 0f, 0.1f);
            TestGame.AddBody(gathering, 2.1f, 0f, 0.1f);

            TestGame.Tick(plain, 1);
            TestGame.Tick(gathering, 1);

            Assert.That(plain.State.OrbitCount, Is.EqualTo(0));
            Assert.That(gathering.State.OrbitCount, Is.EqualTo(1));
        }

        [Test]
        public void Capture_FullSystemThatKeepsItsBodies_AbsorbsABetterBodyInsteadOfSwappingItIn()
        {
            GameDefinition keeping = TestGame.Create(orbits: new OrbitRegime { SwapsInBetterBodies = false });
            RunSimulation run = TestGame.NewRun(keeping, stats => stats.SetBase(StatId.OrbitSlots, 1f));
            int small = TestGame.AddBody(run, 2.1f, 0f, 0.2f);
            TestGame.Tick(run, 1);
            Assert.That(run.Bodies.Phases[small], Is.EqualTo(BodyPhase.Orbiting));

            // Four times the area, so worth four times as much: far past the margin that swaps a body in.
            int big = TestGame.AddBody(run, -2.1f, 0f, 0.4f);
            TestGame.Tick(run, 1);

            Assert.That(run.Bodies.Phases[small], Is.EqualTo(BodyPhase.Orbiting));
            Assert.That(run.Bodies.Phases[big], Is.Not.EqualTo(BodyPhase.Orbiting));
            Assert.That(run.State.OrbitCount, Is.EqualTo(1));
        }

        [Test]
        public void Slots_RegimeHoldingSeveralBodiesPerSlot_HasThatManyTimesTheRoom()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create(orbits: new OrbitRegime { BodiesPerSlot = 10 }), stats => stats.SetBase(StatId.OrbitSlots, 3f));

            Assert.That(run.OrbitSlots, Is.EqualTo(30));
        }

        [Test]
        public void Evolve_IntoANewStage_BodiesGiveWayWhileTheLanesMove()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            int moon = TestGame.AddBody(run, 2.0f, 0f, 0.25f);
            TestGame.Settle(run);
            Assert.That(run.Bodies.Transit[moon], Is.EqualTo(0f));

            run.Context.PendingMassGain = TestGame.MassFactor;
            TestGame.Tick(run, 2);

            Assert.That(run.Player.Stage, Is.EqualTo(1));
            Assert.That(run.Bodies.Transit[moon], Is.GreaterThan(0f));
        }

        [Test]
        public void Validate_OvalsStretchedAndTwistedUntilTheyCross_IsAnError()
        {
            // The ovals cross once the stretch times sqrt(1 + 4 * twist^2) reaches 1: here 0.2 * 5.59.
            GameDefinition crossing = TestGame.Create(orbits: new OrbitRegime { Oval = 0.2f, Twist = 2.75f });

            List<string> errors = DefinitionValidator.Validate(crossing);

            Assert.That(errors, Has.Some.Contains("cross"));
        }

        [Test]
        public void Validate_ReachInsideTheFirstLane_IsAnError()
        {
            GameDefinition tooTight = TestGame.Create(orbits: new OrbitRegime { MaxReach = 1.5f });

            List<string> errors = DefinitionValidator.Validate(tooTight);

            Assert.That(errors, Has.Some.Contains("reach"));
        }

        /// <summary>Puts "count" bodies of one size into the player's orbit, evenly round a circle.</summary>
        private static void PlaceRing(RunSimulation run, int count, float distance, float radius)
        {
            for (int i = 0; i < count; i++)
            {
                Vec2 at = Vec2.FromAngle(MathUtil.Tau * i / count) * distance;
                int body = TestGame.AddBody(run, at.X, at.Y, radius);
                OrbitRings.Place(run.Context, body, 1d);
            }
        }

        private static float Distance(RunSimulation run, int index)
        {
            return (run.Bodies.Positions[index] - run.Player.Position).Length;
        }
    }
}
