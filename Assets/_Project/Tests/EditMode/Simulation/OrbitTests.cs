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
    public sealed class OrbitTests
    {
        private const float FirstLane = 1.9f;
        private const int TenSeconds = 600;

        [Test]
        public void Capture_ABody_SettlesOnACircleInTheFirstLane()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            int moon = TestGame.AddBody(run, 2.2f, 0f, 0.25f);

            TestGame.Tick(run, TenSeconds);

            Assert.That(run.Bodies.Phases[moon], Is.EqualTo(BodyPhase.Orbiting));
            Assert.That(Distance(run, moon), Is.EqualTo(FirstLane).Within(0.02f));
            Assert.That(run.Bodies.Orbit[moon].Eccentricity, Is.LessThan(0.01f));
            Assert.That(run.OrbitLaneRadii.Count, Is.EqualTo(1));
        }

        [Test]
        public void Orbit_AtRest_GoesRoundThePlayer()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            int moon = TestGame.AddBody(run, 2.0f, 0f, 0.25f);
            TestGame.Tick(run, 1);
            float start = Angle(run, moon);

            TestGame.Tick(run, 30);

            // Half a second on the first lane, which turns once in about 2.4 seconds: counter-clockwise.
            Assert.That(MathUtil.WrapAngle(Angle(run, moon) - start), Is.InRange(1.0f, 1.6f));
        }

        [Test]
        public void Lanes_TwoBodiesCaughtSideBySide_SettleOnOppositeSides()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            int first = TestGame.AddBody(run, 2.0f, 0f, 0.25f);
            int second = TestGame.AddBody(run, 2.0f, 0.55f, 0.25f);

            TestGame.Tick(run, 3 * TenSeconds);

            Assert.That(run.State.OrbitCount, Is.EqualTo(2));
            Assert.That(Separation(run, first, second), Is.EqualTo(MathF.PI).Within(0.15f));
            Assert.That(Distance(run, first), Is.EqualTo(FirstLane).Within(0.05f));
            Assert.That(Distance(run, second), Is.EqualTo(FirstLane).Within(0.05f));
        }

        [Test]
        public void Lanes_ThreeBodiesOfOneSize_SettleIntoATriangle()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create(), stats => stats.SetBase(StatId.OrbitSlots, 3f));
            int a = PlaceInOrbit(run, 2.0f, 0f, 0.2f);
            int b = PlaceInOrbit(run, 2.0f, 0.5f, 0.2f);
            int c = PlaceInOrbit(run, 2.0f, -0.5f, 0.2f);

            TestGame.Tick(run, 4 * TenSeconds);

            float third = 2f * MathF.PI / 3f;
            Assert.That(Separation(run, a, b), Is.EqualTo(third).Within(0.15f));
            Assert.That(Separation(run, b, c), Is.EqualTo(third).Within(0.15f));
            Assert.That(Separation(run, c, a), Is.EqualTo(third).Within(0.15f));
        }

        [Test]
        public void Lanes_MoreBodiesThanTheFirstLaneHolds_OpenASecondLaneThatClearsTheFirst()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create(), stats => stats.SetBase(StatId.OrbitSlots, 20f));

            // Each body of radius 0.3 takes 0.6 of the first lane's 9.55 usable circumference: 15 fit.
            for (int i = 0; i < 16; i++)
            {
                Vec2 at = Vec2.FromAngle(MathUtil.Tau * i / 16f) * 2f;
                PlaceInOrbit(run, at.X, at.Y, 0.3f);
            }

            TestGame.Tick(run, 1);

            Assert.That(run.OrbitLaneRadii.Count, Is.EqualTo(2));
            Assert.That(run.OrbitLaneRadii[0], Is.EqualTo(FirstLane).Within(0.001f));

            // The 2:1 step (1.587) would put it at 3.02. Clearing the first lane takes more: both lanes'
            // bodies may sit 14% off their lane, plus 0.3 + 0.3 of body and the 0.15 gap.
            Assert.That(run.OrbitLaneRadii[1], Is.EqualTo(3.391f).Within(0.002f));
        }

        [Test]
        public void Lanes_MoreBodiesThanTheLanesAllowed_PackTheLastLaneAndTakeNoMore()
        {
            GameDefinition oneLane = TestGame.Create(orbits: new OrbitRegime { MaxLanes = 1 });
            RunSimulation run = TestGame.NewRun(oneLane, stats => stats.SetBase(StatId.OrbitSlots, 40f));

            // One lane has 9.55 of circumference to fill. Fifteen bodies of radius 0.31 take 9.3 of it,
            // which leaves less than the smallest capture (0.17) needs. Twenty are forced in.
            for (int i = 0; i < 20; i++)
            {
                Vec2 at = Vec2.FromAngle(MathUtil.Tau * i / 20f) * 2f;
                PlaceInOrbit(run, at.X, at.Y, 0.31f);
            }

            TestGame.Tick(run, 1);
            TestGame.AddBody(run, 2.1f, 0f, 0.31f);
            TestGame.Tick(run, 1);

            Assert.That(run.OrbitLaneRadii.Count, Is.EqualTo(1));
            Assert.That(run.Context.Lanes.IsPacked, Is.True);
            Assert.That(run.State.Captured, Is.EqualTo(0), "Twenty slots are still free, but the lanes are not, so the rock is not captured.");
            Assert.That(run.State.OrbitCount, Is.EqualTo(20));
        }

        [Test]
        public void Capture_BodyTooBigForTheRoomLeft_IsLeftWhileASmallerOneIsTaken()
        {
            // A lane that may only be filled to a fifth has 2.39 of circumference to give. Three bodies
            // of radius 0.3 take 1.8. A fourth needs 0.6: no room. A body of radius 0.2 needs 0.4: it fits.
            SimTuning tuning = new SimTuning { DustCount = 0, RockCount = 0, BaseOrbitValue = 1f, OrbitLaneFill = 0.2f };
            GameDefinition oneLane = TestGame.Create(tuning: tuning, orbits: new OrbitRegime { MaxLanes = 1 });
            RunSimulation run = TestGame.NewRun(oneLane, stats => stats.SetBase(StatId.OrbitSlots, 40f));
            for (int i = 0; i < 3; i++)
            {
                Vec2 at = Vec2.FromAngle(MathUtil.Tau * i / 3f) * 2f;
                PlaceInOrbit(run, at.X, at.Y, 0.3f);
            }

            // Both arrive in the gaps between the three, so neither touches one of them.
            TestGame.Tick(run, 1);
            Vec2 forBig = Vec2.FromAngle(MathUtil.Tau / 6f) * 2.1f;
            Vec2 forSmall = Vec2.FromAngle(-MathUtil.Tau / 6f) * 2.1f;
            TestGame.AddBody(run, forBig.X, forBig.Y, 0.3f);
            TestGame.AddBody(run, forSmall.X, forSmall.Y, 0.2f);
            TestGame.Tick(run, 1);

            Assert.That(run.State.Captured, Is.EqualTo(1));
            Assert.That(run.State.OrbitCount, Is.EqualTo(4));
            Assert.That(CountBodies(run, BodyPhase.Orbiting, 0.2f), Is.EqualTo(1), "The small one was taken.");
            Assert.That(CountBodies(run, BodyPhase.Free, 0.3f), Is.EqualTo(1), "The big one was left.");
            Assert.That(run.OrbitLaneRadii.Count, Is.EqualTo(1));
        }

        [Test]
        public void Lanes_ManyBodiesCapturedAtOnePlace_SpreadEvenlyRoundTheLane()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create(), stats => stats.SetBase(StatId.OrbitSlots, 8f));
            int[] bodies = new int[8];
            for (int i = 0; i < bodies.Length; i++)
            {
                // All within a tenth of a turn of each other.
                Vec2 at = Vec2.FromAngle(0.08f * i) * 2f;
                bodies[i] = PlaceInOrbit(run, at.X, at.Y, 0.2f);
            }

            TestGame.Tick(run, 2 * TenSeconds);

            float eighth = MathUtil.Tau / 8f;
            for (int i = 0; i < bodies.Length; i++)
            {
                float toNext = KeplerOrbit.WrapAngle(Angle(run, bodies[(i + 1) % bodies.Length]) - Angle(run, bodies[i]));
                Assert.That(toNext, Is.EqualTo(eighth).Within(0.12f), "Each body sits an eighth of a turn behind the next, in the order they were captured.");
            }
        }

        [Test]
        public void Lanes_BodyWithMoons_TakesTheOuterLane()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create(), stats => stats.SetBase(StatId.OrbitSlots, 40f));
            for (int i = 0; i < 24; i++)
            {
                Vec2 at = Vec2.FromAngle(MathUtil.Tau * i / 24f) * 2f;
                PlaceInOrbit(run, at.X, at.Y, 0.25f);
            }

            int host = PlaceInOrbit(run, 0f, 2.1f, 0.25f);
            int moon = run.Bodies.Add(run.Bodies.Positions[host] + new Vec2(0.5f, 0f), Vec2.Zero, 0.08f, TestGame.PlainType, 0.5f);
            OrbitRings.PlaceMoon(run.Context, moon, host, 1d);

            TestGame.Tick(run, TenSeconds);

            // Same size as the rest, but its moon's lane makes it the body that needs most room.
            Assert.That(run.OrbitLaneRadii.Count, Is.EqualTo(2));
            Assert.That(Distance(run, host), Is.EqualTo(run.OrbitLaneRadii[1]).Within(0.3f));
        }

        [Test]
        public void Kick_PlayerSetsOff_StretchesTheOrbitIntoAnEllipse()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            int moon = TestGame.AddBody(run, 2.0f, 0f, 0.25f);
            TestGame.Tick(run, TenSeconds);

            TestGame.Tick(run, 15, new PlayerIntent(Vec2.Right, Vec2.Zero, false, false, false));

            Assert.That(run.Bodies.Orbit[moon].Eccentricity, Is.GreaterThan(0.02f));
            Assert.That(run.State.OrbitCount, Is.EqualTo(1));
        }

        [Test]
        public void Rounding_AfterThePlayerStops_TheOrbitIsACircleAgain()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            int moon = TestGame.AddBody(run, 2.0f, 0f, 0.25f);
            TestGame.Tick(run, TenSeconds);
            TestGame.Tick(run, 60, new PlayerIntent(Vec2.Right, Vec2.Zero, false, false, false));

            TestGame.Tick(run, TenSeconds);

            Assert.That(run.Bodies.Orbit[moon].Eccentricity, Is.LessThan(0.01f));
            Assert.That(Distance(run, moon), Is.EqualTo(FirstLane).Within(0.02f));
        }

        [Test]
        public void Orbit_PlayerCruising_StaysCentredOnThePlayer()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            int first = TestGame.AddBody(run, 2.0f, 0f, 0.25f);
            int second = TestGame.AddBody(run, -2.0f, 0f, 0.25f);
            TestGame.Tick(run, 2);

            TestGame.Tick(run, 300, new PlayerIntent(Vec2.Right, Vec2.Zero, false, false, false));

            // Five seconds at full speed: the player is 35 radii away, and its moons are still round it.
            Assert.That(run.State.OrbitCount, Is.EqualTo(2));
            Assert.That(Distance(run, first), Is.InRange(1.6f, 2.2f));
            Assert.That(Distance(run, second), Is.InRange(1.6f, 2.2f));
        }

        [Test]
        public void Tether_DashingBackAndForth_NeverThrowsABodyOffOrPastItsLimits()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create(), stats => stats.SetBase(StatId.DashCooldown, 0.25f), new[] { FeatureId.Dash });
            int first = TestGame.AddBody(run, 2.0f, 0f, 0.25f);
            int second = TestGame.AddBody(run, -2.0f, 0f, 0.25f);
            TestGame.Tick(run, 2);

            float worstEccentricity = 0f;
            float furthest = 0f;
            for (int i = 0; i < 300; i++)
            {
                Vec2 direction = (i / 20) % 2 == 0 ? Vec2.Right : new Vec2(-1f, 0f);
                TestGame.Tick(run, 1, new PlayerIntent(direction, Vec2.Zero, true, false, false));
                worstEccentricity = MathF.Max(worstEccentricity, MathF.Max(run.Bodies.Orbit[first].Eccentricity, run.Bodies.Orbit[second].Eccentricity));
                furthest = MathF.Max(furthest, MathF.Max(Distance(run, first), Distance(run, second)));
            }

            Assert.That(run.State.OrbitCount, Is.EqualTo(2));
            Assert.That(run.State.Absorbed, Is.EqualTo(0));
            Assert.That(worstEccentricity, Is.LessThanOrEqualTo(run.Definition.Tuning.OrbitMaxEccentricity + 0.001f));
            Assert.That(furthest, Is.LessThan(run.CaptureRadius * run.Definition.Tuning.OrbitReachFactor * 1.05f));
        }

        [Test]
        public void Crash_OrbitInsideThePlayer_FallsInAndIsAbsorbed()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            int moon = TestGame.AddBody(run, 2.0f, 0f, 0.25f);
            TestGame.Tick(run, 1);

            run.Bodies.Orbit[moon] = KeplerOrbit.Circular(0.9f, 0f);
            TestGame.Tick(run, 1);

            Assert.That(run.State.OrbitCount, Is.EqualTo(0));
            Assert.That(run.State.Absorbed, Is.EqualTo(1));
            Assert.That(run.Player.Mass, Is.GreaterThan(1d));
        }

        [Test]
        public void Rescue_OrbitThatWouldDipIntoThePlayer_RoundsOffBeforeItGetsThere()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            int moon = TestGame.AddBody(run, 2.0f, 0f, 0.25f);
            TestGame.Tick(run, 1);

            // At its far point now. Its closest point, 1.05 from the centre, is inside where a body of 0.25 touches the player (1.15).
            run.Bodies.Orbit[moon] = new KeplerOrbit(FirstLane, new Vec2(0.45f, 0f), MathF.PI);
            TestGame.Tick(run, 180);

            Assert.That(run.Bodies.Phases[moon], Is.EqualTo(BodyPhase.Orbiting));
            Assert.That(run.State.Absorbed, Is.EqualTo(0));
        }

        [Test]
        public void Orbit_ACrowdedOrbit_KeepsEveryBodyAndStaysCompact()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create(), stats => stats.SetBase(StatId.OrbitSlots, 40f));
            for (int i = 0; i < 36; i++)
            {
                float ring = i % 2 == 0 ? 1.45f : 2.1f;
                Vec2 at = Vec2.FromAngle(MathUtil.Tau * (i / 2) / 18f) * ring;
                TestGame.AddBody(run, at.X, at.Y, 0.18f);
            }

            TestGame.Tick(run, TenSeconds);

            Assert.That(run.State.OrbitCount, Is.EqualTo(36));
            Assert.That(run.State.Absorbed, Is.EqualTo(0));
            Assert.That(run.OrbitReach, Is.LessThan(3.6f), "36 bodies of 0.18 fit in two lanes.");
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
        public void Moon_PassingBodyWithAMoonOfItsOwn_IsOnlyCaughtWhereMoonsMayNestThatDeep()
        {
            // Caught, the body would sit one level down, and its own moon two.
            RunSimulation shallow = HostPassedByABodyWithAMoon(1f);
            RunSimulation deep = HostPassedByABodyWithAMoon(2f);

            TestGame.Tick(shallow, 1);
            TestGame.Tick(deep, 1);

            Assert.That(CountBodies(shallow, BodyPhase.Free, 0.2f), Is.EqualTo(1), "It is left alone.");
            Assert.That(CountBodies(deep, BodyPhase.Moon, 0.2f), Is.EqualTo(1));
            Assert.That(CountBodies(deep, BodyPhase.Moon, 0.05f), Is.EqualTo(1), "Its moon comes with it.");
        }

        [Test]
        public void Moon_SmallBodyNearAnOrbiter_BecomesItsMoonOnItsLane()
        {
            // One orbit slot, so the orbit is full and its body catches moons of its own.
            RunSimulation run = TestGame.NewRun(TestGame.Create(), stats => stats.SetBase(StatId.OrbitSlots, 1f));
            int host = TestGame.AddBody(run, 2.1f, 0f, 0.5f);
            TestGame.Tick(run, 1);
            double incomeBefore = run.State.IncomePerSecond;

            int moon = run.Bodies.Add(run.Bodies.Positions[host] + new Vec2(0.8f, 0f), run.Bodies.Velocities[host], 0.15f, TestGame.PlainType, 0.5f);
            TestGame.Tick(run, TenSeconds);

            // A moon's lane is 1.9 of its host's radius out.
            Assert.That(run.Bodies.Phases[moon], Is.EqualTo(BodyPhase.Moon));
            Assert.That(run.Bodies.Host[moon], Is.EqualTo(host));
            Assert.That((run.Bodies.Positions[moon] - run.Bodies.Positions[host]).Length, Is.EqualTo(0.95f).Within(0.02f));
            Assert.That(run.State.OrbitCount, Is.EqualTo(1), "Moons of moons don't take the player's orbit places.");
            Assert.That(run.State.IncomePerSecond, Is.GreaterThan(incomeBefore));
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
            float size = run.Bodies.Orbit[moon].SemiMajorAxis;

            run.Bodies.Phase[doomed] = BodyPhase.Removed;
            TestGame.Tick(run, 1);

            // Every index after the removed body moved down by one, and each body's orbit moved with it.
            Assert.That(run.Bodies.Phases[moon - 1], Is.EqualTo(BodyPhase.Moon));
            Assert.That(run.Bodies.Host[moon - 1], Is.EqualTo(host - 1));
            Assert.That(run.Bodies.Phases[host - 1], Is.EqualTo(BodyPhase.Orbiting));
            Assert.That(run.Bodies.Orbit[moon - 1].SemiMajorAxis, Is.EqualTo(size).Within(0.05f));
        }

        [Test]
        public void Growth_ThePlayersSystem_KeepsItsSizeWhileFreeBodiesShrink()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create(), stats => stats.SetBase(StatId.OrbitSlots, 1f));
            int host = TestGame.AddBody(run, 2.1f, 0f, 0.5f);
            TestGame.Tick(run, 1);
            int moon = run.Bodies.Add(run.Bodies.Positions[host] + new Vec2(0.8f, 0f), run.Bodies.Velocities[host], 0.15f, TestGame.PlainType, 0.5f);
            int free = TestGame.AddBody(run, 0f, 10f, 0.8f);
            TestGame.Tick(run, 30);

            // Mass x4: everything that isn't the player's shrinks to half.
            run.Context.PendingMassGain = 3d;
            TestGame.Tick(run, 60);

            Assert.That(run.Bodies.Radii[host], Is.EqualTo(0.5f).Within(0.0001f));
            Assert.That(run.Bodies.Radii[moon], Is.EqualTo(0.15f).Within(0.0001f));
            Assert.That(run.Bodies.Phases[moon], Is.EqualTo(BodyPhase.Moon));
            Assert.That((run.Bodies.Positions[moon] - run.Bodies.Positions[host]).Length, Is.InRange(0.8f, 1.1f));
            Assert.That(run.Bodies.Radii[free], Is.EqualTo(0.4f).Within(0.0001f));
        }

        [Test]
        public void Growth_MoonOfAFreeBody_ShrinksWithItsHost()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            int host = TestGame.AddBody(run, 0f, 10f, 0.8f);
            int moon = run.Bodies.Add(run.Bodies.Positions[host] + new Vec2(1.5f, 0f), Vec2.Zero, 0.2f, TestGame.PlainType, 0.5f);
            OrbitRings.PlaceMoon(run.Context, moon, host, 0d);

            run.Context.PendingMassGain = 3d;
            TestGame.Tick(run, 1);

            Assert.That(run.Bodies.Radii[moon], Is.EqualTo(0.1f).Within(0.0001f));
            Assert.That((run.Bodies.Positions[moon] - run.Bodies.Positions[host]).Length, Is.EqualTo(0.75f).Within(0.05f));
        }

        [Test]
        public void Income_BodyKeptWhileThePlayerGrows_PaysMore()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            TestGame.AddBody(run, 2.0f, 0f, 0.25f);
            TestGame.Tick(run, 2);
            double before = run.State.IncomePerSecond;

            // Half way through the stage in doublings (x2 of x4), so the income scale is the square root of 3.
            run.Context.PendingMassGain = 1d;
            TestGame.Tick(run, 2);

            Assert.That(run.State.IncomePerSecond, Is.EqualTo(before * Math.Sqrt(3d)).Within(before * 0.01d));
        }

        private static int PlaceInOrbit(RunSimulation run, float offsetX, float offsetY, float radius)
        {
            int body = TestGame.AddBody(run, offsetX, offsetY, radius);
            OrbitRings.Place(run.Context, body, 1d);
            return body;
        }

        /// <summary>
        /// One orbit slot, taken by a body of 0.5, so that body catches moons. Inside its reach
        /// drifts a body of 0.2 that has a moon of 0.05 of its own.
        /// </summary>
        private static RunSimulation HostPassedByABodyWithAMoon(float moonDepth)
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create(), stats =>
            {
                stats.SetBase(StatId.OrbitSlots, 1f);
                stats.SetBase(StatId.MoonDepth, moonDepth);
            });
            int host = TestGame.AddBody(run, 2.1f, 0f, 0.5f);
            TestGame.Tick(run, 1);

            Vec2 velocity = run.Bodies.Velocities[host];
            int passing = run.Bodies.Add(run.Bodies.Positions[host] + new Vec2(0.8f, 0f), velocity, 0.2f, TestGame.PlainType, 0.5f);
            int moon = run.Bodies.Add(run.Bodies.Positions[passing] + new Vec2(0.4f, 0f), velocity, 0.05f, TestGame.PlainType, 0.5f);
            OrbitRings.PlaceMoon(run.Context, moon, passing, 0d);
            return run;
        }

        /// <summary>How many bodies are in a phase and have a radius, found by what they are, not by index.</summary>
        private static int CountBodies(RunSimulation run, BodyPhase phase, float radius)
        {
            int count = 0;
            for (int i = 0; i < run.Bodies.Count; i++)
            {
                if (run.Bodies.Phases[i] == phase && MathF.Abs(run.Bodies.Radii[i] - radius) < 0.001f)
                {
                    count++;
                }
            }

            return count;
        }

        /// <summary>The angle between two bodies as seen from the player, from 0 to pi.</summary>
        private static float Separation(RunSimulation run, int a, int b)
        {
            return MathF.Abs(KeplerOrbit.WrapAngle(Angle(run, a) - Angle(run, b)));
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
