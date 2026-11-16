using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Simulation;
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
            int sibling = PlaceInOrbit(run, 2.6f, 0.1f);
            run.Bodies.Vel[sibling] = run.Bodies.Vel[host];

            TestGame.Tick(run, 1);

            Assert.That(run.Bodies.Phases[sibling], Is.EqualTo(BodyPhase.Moon));
            Assert.That(run.Bodies.Host[sibling], Is.EqualTo(host));
            Assert.That(run.State.OrbitCount, Is.EqualTo(1));
        }

        [Test]
        public void Adopt_SiblingPassingTooFast_StaysInThePlayersOrbit()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            int host = PlaceInOrbit(run, 2f, 0.4f);
            int sibling = PlaceInOrbit(run, 2.6f, 0.1f);

            // Escape speed from the host there is about 5.
            run.Bodies.Vel[sibling] = run.Bodies.Vel[host] + new Vec2(10f, 0f);

            TestGame.Tick(run, 1);

            Assert.That(run.Bodies.Phases[sibling], Is.EqualTo(BodyPhase.Orbiting));
            Assert.That(run.State.OrbitCount, Is.EqualTo(2));
        }

        [Test]
        public void Promote_MoonUnboundFarOutsideTheHillSphere_JoinsThePlayersOrbit()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            int host = PlaceInOrbit(run, 2f, 0.4f);
            int moon = run.Bodies.Add(run.Bodies.Positions[host] + new Vec2(0f, 1.5f), Vec2.Zero, 0.1f, TestGame.PlainType, 0.5f);
            OrbitRings.PlaceMoon(run.Context, moon, host, 1d);

            // The Hill radius is 0.75; at 1.5 the escape speed is about 3.
            run.Bodies.Vel[moon] = run.Bodies.Vel[host] + new Vec2(0f, 10f);

            TestGame.Tick(run, 1);

            Assert.That(run.Bodies.Phases[moon], Is.EqualTo(BodyPhase.Orbiting));
            Assert.That(run.Bodies.MoonCount[host], Is.EqualTo(0));
            Assert.That(run.State.OrbitCount, Is.EqualTo(2));
        }

        private static int PlaceInOrbit(RunSimulation run, float offsetX, float radius)
        {
            int body = TestGame.AddBody(run, offsetX, 0f, radius);
            OrbitRings.Place(run.Context, body, 1d);
            return body;
        }
    }
}
