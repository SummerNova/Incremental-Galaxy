using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Formatting;

namespace IncrementalGalaxy.Editor.Balance
{
    /// <summary>
    /// The result of one simulated playthrough: every run, and the totals a designer cares about.
    /// </summary>
    public sealed class PlaythroughReport
    {
        /// <summary>A guess at the time a person spends on the results and the skill tree between runs.</summary>
        private const float SecondsBetweenRuns = 25f;

        public PlaythroughReport(uint seed, IReadOnlyList<PlaythroughRun> runs, bool won, int totalLevels, bool stalled = false)
        {
            Seed = seed;
            Runs = runs ?? throw new ArgumentNullException(nameof(runs));
            Won = won;
            TotalLevels = totalLevels;
            Stalled = stalled;
        }

        public uint Seed { get; }

        public IReadOnlyList<PlaythroughRun> Runs { get; }

        public bool Won { get; }

        /// <summary>
        /// True when the playthrough was stopped because run after run bought nothing and
        /// reached no new stage. It says the pacing broke down there, not that the game could
        /// never be won: the stardust saved over those runs might still buy something later.
        /// </summary>
        public bool Stalled { get; }

        /// <summary>How many skill levels the tree holds in all.</summary>
        public int TotalLevels { get; }

        /// <summary>Seconds spent inside runs.</summary>
        public float RunSeconds
        {
            get
            {
                float total = 0f;
                foreach (PlaythroughRun run in Runs)
                {
                    total += run.Seconds;
                }

                return total;
            }
        }

        /// <summary>Run time plus an allowance for the screens between runs, in minutes.</summary>
        public float EstimatedMinutes => (RunSeconds + (Runs.Count * SecondsBetweenRuns)) / 60f;

        private string Verdict => Won ? "WON" : Stalled ? "STALLED" : "not won";

        /// <summary>The first run that reached each stage, or 0 for a stage never reached.</summary>
        public int[] FirstRunPerStage(int stageCount)
        {
            int[] first = new int[stageCount];
            foreach (PlaythroughRun run in Runs)
            {
                for (int stage = 0; stage <= run.StageReached && stage < stageCount; stage++)
                {
                    if (first[stage] == 0)
                    {
                        first[stage] = run.Number;
                    }
                }
            }

            return first;
        }

        /// <summary>A one-line verdict, then when each stage was first reached.</summary>
        public string Summary(GameDefinition definition)
        {
            StringBuilder text = new StringBuilder();
            PlaythroughRun last = Runs[Runs.Count - 1];
            text.AppendLine(FormattableString.Invariant(
                $"seed {Seed}: {Verdict} after {Runs.Count} runs, {RunSeconds / 60f:0.0} min in runs, about {EstimatedMinutes:0} min played, {last.LevelsOwned}/{TotalLevels} skill levels"));
            if (Stalled)
            {
                text.AppendLine("  stopped early: its last runs bought nothing and reached no new stage");
            }

            int[] first = FirstRunPerStage(definition.Stages.Count);
            float elapsed = 0f;
            int next = 1;
            foreach (PlaythroughRun run in Runs)
            {
                elapsed += run.Seconds + SecondsBetweenRuns;
                while (next < first.Length && first[next] == run.Number)
                {
                    text.AppendLine(FormattableString.Invariant($"  {definition.Stages[next].Name,-24} first reached in run {run.Number,3}, at about {elapsed / 60f,5:0.0} min"));
                    next++;
                }
            }

            return text.ToString();
        }

        /// <summary>One run as one line of text.</summary>
        public static string Line(PlaythroughRun run, GameDefinition definition)
        {
            return string.Format(
                CultureInfo.InvariantCulture,
                "  run {0,3}: {1,4:0}s  {2,-23} stardust {3,8}  sling {4,4:0%}  elem {5,2:0}  wallet {6,8}  bought {7,3}  owned {8,3}  {9,-7} caps {10,3}  orbit {12,3}  galaxy {13,4}  evolved at [{11}]",
                run.Number,
                run.Seconds,
                definition.Stages[Math.Min(run.StageReached, definition.Stages.Count - 1)].Name,
                NumberFormatter.Format(run.Stardust),
                run.SlingshotShare,
                run.Elements,
                NumberFormatter.Format(run.WalletBeforeShopping),
                run.LevelsBought,
                run.LevelsOwned,
                run.Reason,
                run.StageCaptures,
                run.EvolvedAt,
                run.OrbitCount,
                run.GalaxyScore);
        }

        /// <summary>One line per run.</summary>
        public string Details(GameDefinition definition)
        {
            StringBuilder text = new StringBuilder();
            foreach (PlaythroughRun run in Runs)
            {
                text.AppendLine(Line(run, definition));
            }

            return text.ToString();
        }
    }
}
