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
    public sealed class HierarchyTests
    {
        [Test]
        public void Adopt_SmallerSiblingBoundInsideTheHillSphere_BecomesItsMoon()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            int host = PlaceInOrbit(run, 2f, 0.4f);
            int sibling = PlaceInOrbit(run, -2f, 0.1f);
            TestGame.Settle(run);

            // Side by side on their lane: 0.38 apart, well inside the host's Hill sphere of 0.71.
            PutBeside(run, sibling, host);
            TestGame.Tick(run, 1);

            Assert.That(run.Bodies.Phases[sibling], Is.EqualTo(BodyPhase.Moon));
            Assert.That(run.Bodies.Host[sibling], Is.EqualTo(host));
            Assert.That(run.State.OrbitCount, Is.EqualTo(1));
        }

        [Test]
        public void Adopt_HostTooWeakToHoldASiblingPassingBy_LeavesItInThePlayersOrbit()
        {
            // With almost no pull of its own, the host's escape speed is far below the speed the
            // two pass each other at, so the sibling is not bound to it.
            SimTuning tuning = new SimTuning { DustCount = 0, RockCount = 0, BaseOrbitValue = 1f, MoonGravityScale = 0.0001f };
            RunSimulation run = TestGame.NewRun(TestGame.Create(tuning: tuning));
            int host = PlaceInOrbit(run, 2f, 0.4f);
            int sibling = PlaceInOrbit(run, -2f, 0.1f);
            TestGame.Settle(run);

            PutBeside(run, sibling, host);
            TestGame.Tick(run, 1);

            Assert.That(run.Bodies.Phases[sibling], Is.EqualTo(BodyPhase.Orbiting));
            Assert.That(run.State.OrbitCount, Is.EqualTo(2));
        }

        [Test]
        public void Adopt_BodyThatHasJustJoinedItsLane_IsLeftAloneUntilItSettles()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            int host = PlaceInOrbit(run, 2f, 0.4f);
            int sibling = PlaceInOrbit(run, -2f, 0.1f);
            TestGame.Tick(run, 2);

            PutBeside(run, sibling, host);
            TestGame.Tick(run, 1);

            Assert.That(run.Bodies.Phases[sibling], Is.EqualTo(BodyPhase.Orbiting));
        }

        [Test]
        public void Adopt_SiblingWithAMoonOfItsOwn_IsLeftWhenItsMoonWouldSitTooDeep()
        {
            // Moons may sit one level deep here. Adopted, the sibling's own moon would sit two levels down.
            RunSimulation run = TestGame.NewRun(TestGame.Create(), stats => stats.SetBase(StatId.MoonDepth, 1f));
            int host = PlaceInOrbit(run, 2f, 0.4f);
            int sibling = PlaceInOrbit(run, -2f, 0.1f);
            GiveAMoon(run, sibling);
            TestGame.Settle(run);

            PutBeside(run, sibling, host);
            TestGame.Tick(run, 1);

            Assert.That(run.Bodies.Phases[sibling], Is.EqualTo(BodyPhase.Orbiting));
            Assert.That(run.State.OrbitCount, Is.EqualTo(2));
        }

        [Test]
        public void Adopt_SiblingWithAMoonOfItsOwn_ComesWithItWhenMoonsMayNestThatDeep()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create(), stats => stats.SetBase(StatId.MoonDepth, 2f));
            int host = PlaceInOrbit(run, 2f, 0.4f);
            int sibling = PlaceInOrbit(run, -2f, 0.1f);
            int moon = GiveAMoon(run, sibling);
            TestGame.Settle(run);

            PutBeside(run, sibling, host);
            TestGame.Tick(run, 1);

            Assert.That(run.Bodies.Phases[sibling], Is.EqualTo(BodyPhase.Moon));
            Assert.That(run.Bodies.Host[sibling], Is.EqualTo(host));
            Assert.That(run.Bodies.Host[moon], Is.EqualTo(sibling), "Its moon stays its moon.");
        }

        [Test]
        public void HeightOf_BodyWhoseMoonHasAMoon_IsTwoBeforeAndAfterTheLanesMeasureIt()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            int host = PlaceInOrbit(run, 2f, 0.5f);
            int moon = run.Bodies.Add(run.Bodies.Positions[host] + new Vec2(0.95f, 0f), Vec2.Zero, 0.2f, TestGame.PlainType, 0.5f);
            OrbitRings.PlaceMoon(run.Context, moon, host, 0d);
            int moonOfMoon = run.Bodies.Add(run.Bodies.Positions[moon] + new Vec2(0.38f, 0f), Vec2.Zero, 0.05f, TestGame.PlainType, 0.5f);
            OrbitRings.PlaceMoon(run.Context, moonOfMoon, moon, 0d);

            // Counted by walking the moons before the first step, and read from the lanes' own measure after it.
            int before = OrbitRings.HeightOf(run.Context, host);
            TestGame.Tick(run, 1);

            Assert.That(before, Is.EqualTo(2));
            Assert.That(OrbitRings.HeightOf(run.Context, host), Is.EqualTo(2));
            Assert.That(OrbitRings.HeightOf(run.Context, moon), Is.EqualTo(1));
            Assert.That(OrbitRings.HeightOf(run.Context, moonOfMoon), Is.EqualTo(0));
        }

        private static int PlaceInOrbit(RunSimulation run, float offsetX, float radius)
        {
            int body = TestGame.AddBody(run, offsetX, 0f, radius);
            OrbitRings.Place(run.Context, body, 1d);
            return body;
        }

        /// <summary>Gives a body a small moon, just big enough not to be cleared away.</summary>
        private static int GiveAMoon(RunSimulation run, int host)
        {
            int moon = run.Bodies.Add(run.Bodies.Positions[host] + new Vec2(0.19f, 0f), Vec2.Zero, 0.04f, TestGame.PlainType, 0.5f);
            OrbitRings.PlaceMoon(run.Context, moon, host, 0d);
            return moon;
        }

        /// <summary>Puts a body on its neighbour's orbit, a fifth of a radian ahead of it.</summary>
        private static void PutBeside(RunSimulation run, int body, int neighbour)
        {
            KeplerOrbit orbit = run.Bodies.Orbit[neighbour];
            run.Bodies.Orbit[body] = new KeplerOrbit(orbit.SemiMajorAxis, orbit.EccentricityVector, orbit.MeanLongitude + 0.2f);
        }
    }
}
