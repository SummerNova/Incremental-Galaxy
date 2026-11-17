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
            RunSimulation run = TestGame.NewRun(LadderGame.Create(TestGame.OneBodyPerLane()));
            int inner = PlaceInOrbit(run, 2f, 0f, 0.3f);
            int outer = PlaceInOrbit(run, -2f, 0f, 0.3f);
            TestGame.Settle(run);

            TestGame.DropOnto(run, outer, inner);
            TestGame.Tick(run, 1);

            int merged = TestGame.TheOnly(run, BodyPhase.Orbiting);
            Assert.That(run.Bodies.Radii[merged], Is.EqualTo(0.4243f).Within(Tolerance));
            Assert.That(run.Bodies.Types[merged], Is.EqualTo(LadderGame.Planet));
        }

        [Test]
        public void Merge_LoserHadAMoon_TheWinnerKeepsIt()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create(tuning: TestGame.OneBodyPerLane()));
            int winner = PlaceInOrbit(run, 2f, 0f, 0.3f);
            int loser = PlaceInOrbit(run, -2f, 0f, 0.2f);
            int moon = run.Bodies.Add(run.Bodies.Positions[loser] + new Vec2(0f, -0.4f), Vec2.Zero, 0.05f, TestGame.PlainType, 0.5f);
            OrbitRings.PlaceMoon(run.Context, moon, loser, 1d);
            TestGame.Settle(run);

            // With its moon's lane the loser needs more room than the winner, so it sits further out.
            TestGame.DropOnto(run, loser, winner);
            TestGame.Tick(run, 1);

            // The store sweeps the loser away, so both are found by what they are, not where they were.
            int kept = TestGame.TheOnly(run, BodyPhase.Orbiting);
            int itsMoon = TestGame.TheOnly(run, BodyPhase.Moon);

            Assert.That(run.Bodies.Count, Is.EqualTo(2), "The loser is gone, its moon is not.");
            Assert.That(run.Bodies.Radii[kept], Is.GreaterThan(0.3f), "The bigger of the two won.");
            Assert.That(run.Bodies.Hosts[itsMoon], Is.EqualTo(kept));
            Assert.That(run.Bodies.MoonCount[kept], Is.EqualTo(1));
        }

        [Test]
        public void Merge_PastTheLimitWithTheBodyStoreFull_StaysWholeAtTheLimit()
        {
            SimTuning tuning = TestGame.OneBodyPerLane();
            tuning.MaxBodies = 33;
            RunSimulation run = TestGame.NewRun(TestGame.Create(tuning: tuning));
            int inner = PlaceInOrbit(run, 2f, 0f, 0.45f);
            int outer = PlaceInOrbit(run, -2f, 0f, 0.45f);
            TestGame.Settle(run);

            TestGame.DropOnto(run, outer, inner);
            TestGame.Tick(run, 1);

            Assert.That(run.State.OrbitCount, Is.EqualTo(1));
            Assert.That(run.Bodies.Radii[TestGame.TheOnly(run, BodyPhase.Orbiting)], Is.EqualTo(0.6f).Within(Tolerance), "The absorb limit.");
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

        [Test]
        public void Reconsider_PlayerHasGrownPastTheNextRung_TheBodyBecomesThatKind()
        {
            RunSimulation run = TestGame.NewRun(LadderGame.Create());
            int moon = PlaceInOrbit(run, 2f, 0f, 0.3f);

            // The moon keeps its size against the player. With the player e times bigger, its real
            // size is 0.82, past the planet rung at 0.34 and the star rung at 0.68.
            run.Context.Player.LogScale = 1d;
            SystemShaping.Reconsider(run.Context, moon);

            Assert.That(run.Bodies.Types[moon], Is.EqualTo(LadderGame.Star));
        }

        private static int PlaceInOrbit(RunSimulation run, float offsetX, float offsetY, float radius)
        {
            int body = TestGame.AddBody(run, offsetX, offsetY, radius);
            OrbitRings.Place(run.Context, body, 1d);
            return body;
        }
    }
}
