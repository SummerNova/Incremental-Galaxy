using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Simulation;
using IncrementalGalaxy.Core.Simulation.Systems;
using IncrementalGalaxy.Core.Stats;
using IncrementalGalaxy.Tests.EditMode.Support;
using NUnit.Framework;

namespace IncrementalGalaxy.Tests.EditMode.Simulation
{
    public sealed class GalaxyTests
    {
        [Test]
        public void Worth_BySize_StepsFromOneToThreeToFive()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());

            // Against the absorb limit of 0.6: under 35% counts 1, under 70% counts 3, above counts 5.
            Assert.That(GalaxyCount.WorthOf(run.Context, 0.15f), Is.EqualTo(1));
            Assert.That(GalaxyCount.WorthOf(run.Context, 0.3f), Is.EqualTo(3));
            Assert.That(GalaxyCount.WorthOf(run.Context, 0.5f), Is.EqualTo(5));
        }

        [Test]
        public void Worth_AfterThePlayerGrows_StaysTheSameForTheSameBody()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            int moon = TestGame.AddBody(run, 2.0f, 0f, 0.3f);
            TestGame.Tick(run, 1);
            int before = run.GalaxyScore;

            run.Context.PendingMassGain = 1d;
            TestGame.Tick(run, 1);

            Assert.That(run.Bodies.Radii[moon], Is.EqualTo(0.3f).Within(0.0001f), "The player's bodies keep their size as it grows.");
            Assert.That(run.GalaxyScore, Is.EqualTo(before));
        }

        [Test]
        public void Score_CountsMoonsOfMoonsToo()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create(), stats => stats.SetBase(StatId.OrbitSlots, 1f));
            int host = TestGame.AddBody(run, 2.1f, 0f, 0.5f);
            TestGame.Tick(run, 1);
            run.Bodies.Add(run.Bodies.Positions[host] + new Vec2(0.8f, 0f), run.Bodies.Velocities[host], 0.15f, TestGame.PlainType, 0.5f);
            TestGame.Tick(run, 1);

            // The host counts 5 (0.5 of 0.6), its small moon 1.
            Assert.That(run.GalaxyScore, Is.EqualTo(6));
        }

        [Test]
        public void Slots_OnceGrowing_RiseWithEveryDoublingOfMass()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            int before = run.OrbitSlots;
            run.Context.Player.SlotGrowthStartMass = run.Player.Mass;

            run.Context.PendingMassGain = 3d;
            TestGame.Tick(run, 1);

            // Mass x4 is two doublings.
            Assert.That(run.OrbitSlots, Is.EqualTo(before + (int)(2f * run.Definition.Tuning.SlotsPerMassDoubling)));
        }
    }
}
