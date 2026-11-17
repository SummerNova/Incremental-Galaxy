using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Editor.Balance;
using IncrementalGalaxy.Tests.EditMode.Support;
using NUnit.Framework;

namespace IncrementalGalaxy.Tests.EditMode.Balance
{
    public sealed class PlaythroughSimulatorTests
    {
        private const uint Seed = 7u;

        /// <summary>The simulator stops after this many runs in a row that bought nothing and reached no new stage.</summary>
        private const int StalledRuns = 8;

        [Test]
        public void Play_NothingCanEverBeBought_StopsAsStalledInsteadOfPlayingEveryRun()
        {
            PlaythroughSimulator simulator = new PlaythroughSimulator(GameWithATreeNobodyCanAfford());

            PlaythroughReport report = simulator.Play(Seed, 50);

            Assert.That(report.Won, Is.False);
            Assert.That(report.Stalled, Is.True);
            Assert.That(report.Runs.Count, Is.EqualTo(StalledRuns));
            string summary = report.Summary(GameWithATreeNobodyCanAfford());
            Assert.That(summary, Does.Contain("STALLED"));
            Assert.That(summary, Does.Contain("stopped early"), "The summary says why it stopped.");
        }

        [Test]
        public void Play_GivenAProgressCallback_CallsItOnceForEveryRunInOrder()
        {
            PlaythroughSimulator simulator = new PlaythroughSimulator(GameWithATreeNobodyCanAfford());
            int calls = 0;
            int lastNumber = 0;

            PlaythroughReport report = simulator.Play(Seed, 3, run =>
            {
                calls++;
                Assert.That(run.Number, Is.EqualTo(lastNumber + 1));
                lastNumber = run.Number;
            });

            Assert.That(calls, Is.EqualTo(3));
            Assert.That(report.Runs.Count, Is.EqualTo(3));
            Assert.That(report.Stalled, Is.False, "Three runs are too few to call it stalled.");
        }

        /// <summary>Empty space and a one-node tree priced out of reach, so no run can change the next.</summary>
        private static GameDefinition GameWithATreeNobodyCanAfford()
        {
            SkillTreeDef tree = new SkillTreeDef(new[]
            {
                new SkillNodeDef { Id = "root", Name = "Root", MaxLevel = 1, BaseCost = 1e30d },
            });
            return TestGame.Create(tree: tree);
        }
    }
}
