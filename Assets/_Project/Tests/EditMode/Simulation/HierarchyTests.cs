using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Simulation;
using IncrementalGalaxy.Core.Simulation.Orbits;
using IncrementalGalaxy.Core.Simulation.Systems;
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

        private static int PlaceInOrbit(RunSimulation run, float offsetX, float radius)
        {
            int body = TestGame.AddBody(run, offsetX, 0f, radius);
            OrbitRings.Place(run.Context, body, 1d);
            return body;
        }

        /// <summary>Puts a body on its neighbour's orbit, a fifth of a radian ahead of it.</summary>
        private static void PutBeside(RunSimulation run, int body, int neighbour)
        {
            KeplerOrbit orbit = run.Bodies.Orbit[neighbour];
            run.Bodies.Orbit[body] = new KeplerOrbit(orbit.SemiMajorAxis, orbit.EccentricityVector, orbit.MeanLongitude + 0.2f);
        }
    }
}
