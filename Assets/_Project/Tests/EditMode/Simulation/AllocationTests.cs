using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Simulation;
using IncrementalGalaxy.Core.Simulation.Systems;
using IncrementalGalaxy.Core.Stats;
using IncrementalGalaxy.Tests.EditMode.Support;
using NUnit.Framework;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace IncrementalGalaxy.Tests.EditMode.Simulation
{
    /// <summary>
    /// A simulation step is a hot path: once its buffers have grown, it must not allocate.
    /// </summary>
    public sealed class AllocationTests
    {
        [Test]
        public void Tick_SettledSystemWithLanesAndMoons_AllocatesNoGarbage()
        {
            // Two lanes of bodies around the player, two of them with moons: every sort and
            // every list of the orbit systems is in use.
            RunSimulation run = TestGame.NewRun(TestGame.Create(), stats => stats.SetBase(StatId.OrbitSlots, 30f));
            int first = -1;
            int second = -1;
            for (int i = 0; i < 20; i++)
            {
                Vec2 at = Vec2.FromAngle(MathUtil.Tau * i / 20f) * 2f;
                int body = TestGame.AddBody(run, at.X, at.Y, 0.3f);
                OrbitRings.Place(run.Context, body, 1d);
                first = i == 0 ? body : first;
                second = i == 1 ? body : second;
            }

            GiveTwoMoons(run, first);
            GiveTwoMoons(run, second);

            // Long enough for every buffer to reach its size and every body its place. A view
            // would clear the events every frame, so they are cleared here too.
            TestGame.Tick(run, 600);
            run.Events.Clear();
            Assert.That(run.OrbitLaneRadii.Count, Is.GreaterThanOrEqualTo(2));

            Assert.That(() => TestGame.Tick(run, 60), Is.Not.AllocatingGCMemory());
        }

        private static void GiveTwoMoons(RunSimulation run, int host)
        {
            for (int k = 0; k < 2; k++)
            {
                Vec2 beside = new Vec2(k == 0 ? 0.6f : -0.6f, 0f);
                int moon = run.Bodies.Add(run.Bodies.Positions[host] + beside, Vec2.Zero, 0.08f, TestGame.PlainType, 0.5f);
                OrbitRings.PlaceMoon(run.Context, moon, host, 0d);
            }
        }
    }
}
