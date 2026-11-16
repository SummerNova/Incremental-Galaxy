using System;
using System.Collections.Generic;
using System.Globalization;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Formatting;
using IncrementalGalaxy.Core.Session;
using IncrementalGalaxy.Core.Settings;
using IncrementalGalaxy.Core.Simulation;
using IncrementalGalaxy.Runtime.UI;

namespace IncrementalGalaxy.Runtime.App
{
    /// <summary>
    /// Turns a finished run into the words and numbers of the results screen.
    /// </summary>
    public static class RunSummary
    {
        public static string Title(RunEndReason reason)
        {
            switch (reason)
            {
                case RunEndReason.Victory:
                    return "Galaxy Formed";
                case RunEndReason.Destroyed:
                    return "Out of Time";
                case RunEndReason.Abandoned:
                    return "Run Ended";
                default:
                    return "Time's Up";
            }
        }

        /// <summary>One line under the title: how far the run got.</summary>
        public static string Subtitle(RunOutcome outcome, GameDefinition definition, NumberNotation notation)
        {
            StageDef stage = StageOf(definition, outcome.Result.StageReached);
            return $"Reached {stage.Name}  -  {MassFormatter.Format(outcome.Result.FinalMassKg, notation)}";
        }

        public static List<SummaryLine> Lines(RunOutcome outcome, NumberNotation notation)
        {
            RunResult result = outcome.Result;
            Func<double, string> count = value => NumberFormatter.FormatCount(value, notation);
            List<SummaryLine> lines = new List<SummaryLine>
            {
                new SummaryLine("Stardust earned", result.Stardust, value => NumberFormatter.Format(Math.Floor(value), notation)),
            };

            if (result.Elements > 0d)
            {
                lines.Add(new SummaryLine("Elements discovered", result.Elements, count));
            }

            lines.Add(new SummaryLine("Bodies absorbed", result.Absorbed, count));
            lines.Add(new SummaryLine("Bodies captured into orbit", result.Captured, count));
            if (result.Shattered > 0)
            {
                lines.Add(new SummaryLine("Rivals shattered", result.Shattered, count));
            }

            lines.Add(new SummaryLine("Time in space", result.Duration, value => TimeFormatter.Clock((float)value)));
            return lines;
        }

        /// <summary>One line for every stage this run reached for the first time ever.</summary>
        public static List<string> Discoveries(RunOutcome outcome, GameDefinition definition)
        {
            List<string> discoveries = new List<string>();
            for (int stage = outcome.PreviousBestStage + 1; stage <= outcome.Result.StageReached && stage < definition.Stages.Count; stage++)
            {
                StageDef def = definition.Stages[stage];
                string award = def.ElementsAward > 0
                    ? $"  +{def.ElementsAward.ToString(CultureInfo.InvariantCulture)} {(def.ElementsAward == 1 ? "element" : "elements")}"
                    : string.Empty;
                discoveries.Add($"New stage: {def.Name}. Discovered {def.MaterialName}.{award}");
            }

            return discoveries;
        }

        /// <summary>The lifetime numbers shown when the game is won.</summary>
        public static List<KeyValuePair<string, string>> VictoryStats(Profile profile, RunOutcome outcome, NumberNotation notation)
        {
            return new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("Runs played", profile.RunsPlayed.ToString(CultureInfo.InvariantCulture)),
                new KeyValuePair<string, string>("Time played", TimeFormatter.PlayTime(profile.TotalPlaySeconds)),
                new KeyValuePair<string, string>("Stardust gathered", NumberFormatter.Format(Math.Floor(profile.TotalStardustEarned), notation)),
                new KeyValuePair<string, string>("Final mass", MassFormatter.Format(outcome.Result.FinalMassKg, notation)),
            };
        }

        private static StageDef StageOf(GameDefinition definition, int index)
        {
            return definition.Stages[Math.Clamp(index, 0, definition.Stages.Count - 1)];
        }
    }
}
