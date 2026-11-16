using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Simulation;
using IncrementalGalaxy.Core.Simulation.Systems;
using IncrementalGalaxy.Tests.EditMode.Support;
using NUnit.Framework;

namespace IncrementalGalaxy.Tests.EditMode.Simulation
{
    public sealed class SystemShapingTests
    {
        private const float Tolerance = 0.001f;

        [Test]
        public void Merge_TwoPlainBodiesIntoAPlanetsSize_BecomesAPlanet()
        {
            RunSimulation run = TestGame.NewRun(LadderGame.Create());
            int first = PlaceInOrbit(run, 2f, 0f, 0.3f);
            int second = PlaceInOrbit(run, -2f, 0f, 0.3f);
            FireInto(run, second, first);

            TestGame.Tick(run, 1);

            Assert.That(run.Bodies.Radii[first], Is.EqualTo(0.4243f).Within(Tolerance));
            Assert.That(run.Bodies.Types[first], Is.EqualTo(LadderGame.Planet));
        }

        [Test]
        public void Merge_LoserHadAMoon_TheWinnerKeepsIt()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            int winner = PlaceInOrbit(run, 2f, 0f, 0.3f);
            int loser = PlaceInOrbit(run, -2f, 0f, 0.2f);
            int moon = run.Bodies.Add(run.Bodies.Positions[loser] + new Vec2(0f, -0.4f), Vec2.Zero, 0.07f, TestGame.PlainType, 0.5f);
            OrbitRings.PlaceMoon(run.Context, moon, loser, 1d);
            FireInto(run, loser, winner);

            TestGame.Tick(run, 1);

            // The store sweeps the loser away, so the moon is found by what it is, not where it was.
            int moonsOfWinner = 0;
            for (int i = 0; i < run.Bodies.Count; i++)
            {
                if (run.Bodies.Phases[i] == BodyPhase.Moon && run.Bodies.Hosts[i] == winner)
                {
                    moonsOfWinner++;
                }
            }

            Assert.That(run.Bodies.Count, Is.EqualTo(2), "The loser is gone, its moon is not.");
            Assert.That(moonsOfWinner, Is.EqualTo(1));
            Assert.That(run.Bodies.MoonCount[winner], Is.EqualTo(1));
        }

        [Test]
        public void Merge_PastTheLimitWithTheBodyStoreFull_StaysWholeAtTheLimit()
        {
            SimTuning tuning = new SimTuning { DustCount = 0, RockCount = 0, BaseOrbitValue = 1f, MaxBodies = 33 };
            RunSimulation run = TestGame.NewRun(TestGame.Create(tuning: tuning));
            int first = PlaceInOrbit(run, 2f, 0f, 0.45f);
            int second = PlaceInOrbit(run, -2f, 0f, 0.45f);
            FireInto(run, second, first);

            TestGame.Tick(run, 1);

            Assert.That(run.State.OrbitCount, Is.EqualTo(1));
            Assert.That(run.Bodies.Radii[first], Is.EqualTo(0.6f).Within(Tolerance), "The absorb limit.");
        }

        [Test]
        public void Place_CapturedBodyWithForeignMoons_TheMoonsStartEarning()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            int host = TestGame.AddBody(run, 2f, 0f, 0.3f);
            int moon = run.Bodies.Add(run.Bodies.Positions[host] + new Vec2(0.5f, 0f), Vec2.Zero, 0.1f, TestGame.PlainType, 0.5f);
            OrbitRings.PlaceMoon(run.Context, moon, host, 0d);

            OrbitRings.Place(run.Context, host, 1d);

            double expected = OrbitRings.ValueOf(run.Context, moon) * run.Context.Tuning.MoonValueShare;
            Assert.That(run.Bodies.OrbitValue[moon], Is.GreaterThan(0d));
            Assert.That(run.Bodies.OrbitValue[moon], Is.EqualTo(expected).Within(1e-9));
        }

        [Test]
        public void HandOverMoons_ToNobodyWithFreeSlots_TheMoonsJoinThePlayersOrbit()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            int host = PlaceInOrbit(run, 2f, 0f, 0.3f);
            int moon = run.Bodies.Add(run.Bodies.Positions[host] + new Vec2(0.5f, 0f), Vec2.Zero, 0.1f, TestGame.PlainType, 0.5f);
            OrbitRings.PlaceMoon(run.Context, moon, host, 1d);

            OrbitRings.HandOverMoons(run.Context, host, BodyStore.NoHost);

            Assert.That(run.Bodies.Phases[moon], Is.EqualTo(BodyPhase.Orbiting));
            Assert.That(run.Bodies.MoonCount[host], Is.EqualTo(0));
            Assert.That(run.State.OrbitCount, Is.EqualTo(2));
        }

        [Test]
        public void HandOverMoons_ToNobodyWithTheOrbitFull_TheMoonsFlyFree()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            int host = PlaceInOrbit(run, 2f, 0f, 0.3f);
            PlaceInOrbit(run, -2f, 0f, 0.3f);
            int moon = run.Bodies.Add(run.Bodies.Positions[host] + new Vec2(0.5f, 0f), Vec2.Zero, 0.1f, TestGame.PlainType, 0.5f);
            OrbitRings.PlaceMoon(run.Context, moon, host, 1d);

            OrbitRings.HandOverMoons(run.Context, host, BodyStore.NoHost);

            Assert.That(run.Bodies.Phases[moon], Is.EqualTo(BodyPhase.Free));
            Assert.That(run.State.OrbitCount, Is.EqualTo(2));
        }

        private static int PlaceInOrbit(RunSimulation run, float offsetX, float offsetY, float radius)
        {
            int body = TestGame.AddBody(run, offsetX, offsetY, radius);
            OrbitRings.Place(run.Context, body, 1d);
            return body;
        }

        /// <summary>Puts one body against another, moving into it fast enough to count as an impact.</summary>
        private static void FireInto(RunSimulation run, int bullet, int target)
        {
            run.Bodies.Pos[bullet] = run.Bodies.Pos[target] + new Vec2(0.2f, 0f);
            run.Bodies.Vel[bullet] = run.Bodies.Vel[target] + new Vec2(-4f, 0f);
        }
    }
}
