using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Simulation;
using IncrementalGalaxy.Core.Simulation.Events;
using IncrementalGalaxy.Core.Stats;
using IncrementalGalaxy.Tests.EditMode.Support;
using NUnit.Framework;

namespace IncrementalGalaxy.Tests.EditMode.Simulation
{
    /// <summary>
    /// What the two bridges of the skill tree change in a run (ADR 0015): stardust for what
    /// the player's own impact breaks off a rival, and time at an evolution for every body
    /// in orbit.
    /// </summary>
    public sealed class TreeEffectsTests
    {
        [Test]
        public void Salvage_DashingThroughARival_PaysStardustWhereItBroke()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create(), stats => stats.SetBase(StatId.SalvageSeconds, 30f), new[] { FeatureId.Dash });
            TestGame.AddBody(run, 2.2f, 0f, 0.9f);

            double paid = DashRight(run);

            Assert.That(paid, Is.GreaterThan(0d));
            Assert.That(run.State.StardustEarned, Is.GreaterThanOrEqualTo(paid));
        }

        [Test]
        public void Salvage_WithoutTheBridge_PaysNothing()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create(), features: new[] { FeatureId.Dash });
            TestGame.AddBody(run, 2.2f, 0f, 0.9f);

            Assert.That(DashRight(run), Is.EqualTo(0d));
        }

        [Test]
        public void Salvage_ABiggerRival_PaysMore()
        {
            RunSimulation small = TestGame.NewRun(TestGame.Create(), stats => stats.SetBase(StatId.SalvageSeconds, 30f), new[] { FeatureId.Dash });
            RunSimulation big = TestGame.NewRun(TestGame.Create(), stats => stats.SetBase(StatId.SalvageSeconds, 30f), new[] { FeatureId.Dash });
            TestGame.AddBody(small, 2.0f, 0f, 0.7f);
            TestGame.AddBody(big, 2.2f, 0f, 0.9f);

            Assert.That(DashRight(big), Is.GreaterThan(DashRight(small) * 1.4d), "The pay goes with the area that broke off.");
        }

        [Test]
        public void Evolve_WithBodiesInOrbit_GivesTimeForEachOfThem()
        {
            RunSimulation plain = TestGame.NewRun(TestGame.Create());
            RunSimulation bridged = TestGame.NewRun(TestGame.Create(), stats => stats.SetBase(StatId.EvolveTimePerOrbiter, 0.5f));
            foreach (RunSimulation run in new[] { plain, bridged })
            {
                TestGame.AddBody(run, 2.0f, 0f, 0.3f);
                TestGame.Settle(run);
                Assert.That(run.State.OrbitCount, Is.EqualTo(1), "The body was not captured.");
                run.Context.PendingMassGain = TestGame.MassFactor;
                TestGame.Tick(run, 1);
                Assert.That(run.Player.Stage, Is.EqualTo(1));
            }

            Assert.That(bridged.Events.Evolves[0].TimeBonus - plain.Events.Evolves[0].TimeBonus, Is.EqualTo(0.5f).Within(0.001f));
        }

        [Test]
        public void Evolve_WithAnEmptyOrbit_GivesNoMoreThanBefore()
        {
            RunSimulation plain = TestGame.NewRun(TestGame.Create());
            RunSimulation bridged = TestGame.NewRun(TestGame.Create(), stats => stats.SetBase(StatId.EvolveTimePerOrbiter, 0.5f));
            foreach (RunSimulation run in new[] { plain, bridged })
            {
                run.Context.PendingMassGain = TestGame.MassFactor;
                TestGame.Tick(run, 1);
            }

            Assert.That(bridged.Events.Evolves[0].TimeBonus, Is.EqualTo(plain.Events.Evolves[0].TimeBonus).Within(0.001f));
        }

        /// <summary>Dashes to the right through whatever is there, and returns the salvage paid on the way.</summary>
        private static double DashRight(RunSimulation run)
        {
            double paid = 0d;
            for (int step = 0; step < 9; step++)
            {
                TestGame.Tick(run, 1, new PlayerIntent(Vec2.Right, Vec2.Zero, step == 0, false, false));
                for (int i = 0; i < run.Events.Incomes.Count; i++)
                {
                    if (run.Events.Incomes[i].Source == IncomeSource.Salvage)
                    {
                        paid += run.Events.Incomes[i].Amount;
                    }
                }

                run.Events.Clear();
            }

            return paid;
        }
    }
}
