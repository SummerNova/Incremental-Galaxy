using System.Collections.Generic;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Session;
using IncrementalGalaxy.Core.Settings;
using IncrementalGalaxy.Core.Simulation;
using IncrementalGalaxy.Runtime.App;
using IncrementalGalaxy.Runtime.UI;
using IncrementalGalaxy.Tests.EditMode.Support;
using NUnit.Framework;

namespace IncrementalGalaxy.Tests.EditMode.Session
{
    /// <summary>
    /// The words and numbers of the results screen.
    /// </summary>
    public sealed class RunSummaryTests
    {
        [TestCase(RunEndReason.TimeUp, "Time's Up")]
        [TestCase(RunEndReason.Abandoned, "Run Ended")]
        [TestCase(RunEndReason.Destroyed, "Out of Time")]
        [TestCase(RunEndReason.Victory, "Galaxy Formed")]
        public void Title_ForEachEnding_NamesIt(RunEndReason reason, string expected)
        {
            Assert.That(RunSummary.Title(reason), Is.EqualTo(expected));
        }

        [Test]
        public void Lines_ForAQuietRun_LeaveOutElementsAndShattered()
        {
            RunOutcome outcome = Outcome(new RunResult { Stardust = 120d, Absorbed = 7, Captured = 2, Duration = 61f }, previousBest: 0);

            List<SummaryLine> lines = RunSummary.Lines(outcome, NumberNotation.Standard);

            Assert.That(Labels(lines), Is.EqualTo(new[] { "Stardust earned", "Bodies absorbed", "Bodies captured into orbit", "Time in space" }));
            Assert.That(lines[0].Format(lines[0].Value), Is.EqualTo("120"));
        }

        [Test]
        public void Lines_WhenTheRunEarnedThem_IncludeElementsAndShattered()
        {
            RunOutcome outcome = Outcome(new RunResult { Stardust = 5d, Elements = 2d, Shattered = 3 }, previousBest: 0);

            List<SummaryLine> lines = RunSummary.Lines(outcome, NumberNotation.Standard);

            Assert.That(Labels(lines), Does.Contain("Elements discovered"));
            Assert.That(Labels(lines), Does.Contain("Rivals shattered"));
        }

        [Test]
        public void Discoveries_ForStagesReachedForTheFirstTime_ListEachWithItsAward()
        {
            GameDefinition definition = TestGame.Create();
            RunOutcome outcome = Outcome(new RunResult { StageReached = 2 }, previousBest: 0);

            List<string> discoveries = RunSummary.Discoveries(outcome, definition);

            Assert.That(discoveries.Count, Is.EqualTo(2));
            Assert.That(discoveries[0], Does.Contain("Stage 1").And.Contain("Material 1").And.Contain($"+{TestGame.SecondStageElements} elements"));
            Assert.That(discoveries[1], Does.Contain("Stage 2").And.Contain($"+{TestGame.ThirdStageElements} elements"));
        }

        [Test]
        public void Discoveries_ForStagesReachedBefore_AreEmpty()
        {
            RunOutcome outcome = Outcome(new RunResult { StageReached = 1 }, previousBest: 2);

            Assert.That(RunSummary.Discoveries(outcome, TestGame.Create()), Is.Empty);
        }

        private static RunOutcome Outcome(RunResult result, int previousBest)
        {
            return new RunOutcome(result, previousBest, false);
        }

        private static string[] Labels(List<SummaryLine> lines)
        {
            string[] labels = new string[lines.Count];
            for (int i = 0; i < labels.Length; i++)
            {
                labels[i] = lines[i].Label;
            }

            return labels;
        }
    }
}
