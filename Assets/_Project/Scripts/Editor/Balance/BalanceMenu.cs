using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Editor.Content;
using IncrementalGalaxy.Runtime.Config;
using UnityEditor;

namespace IncrementalGalaxy.Editor.Balance
{
    /// <summary>
    /// Menu entry that simulates whole playthroughs with the current balance data and writes
    /// what happened to a text file. Run it after changing costs, rewards or tuning.
    /// </summary>
    public static class BalanceMenu
    {
        public const string ReportPath = "Logs/balance.txt";

        /// <summary>Every finished run is added to this file as it ends, so a long simulation shows how far it is.</summary>
        public const string ProgressPath = "Logs/balance-progress.txt";

        private const int MaxRuns = 80;

        private static readonly object ProgressLock = new object();

        /// <summary>Several seeds, because one lucky or unlucky playthrough proves little.</summary>
        private static readonly uint[] Seeds = { 11u, 23u, 47u };

        [MenuItem("Incremental Galaxy/Balance/Simulate Playthroughs")]
        public static void Simulate()
        {
            GameConfig config = AssetDatabase.LoadAssetAtPath<GameConfig>(ProjectPaths.GameConfig);
            if (config == null)
            {
                UnityEngine.Debug.LogError("No game config found. Run Incremental Galaxy/Content/Rebuild Placeholder Content first.");
                return;
            }

            // The definition is plain data, so the playthroughs can run off the main thread and
            // the editor stays usable. The report file says RUNNING until they finish.
            GameDefinition definition = config.BuildDefinition();
            File.WriteAllText(ReportPath, "RUNNING" + Environment.NewLine);
            File.WriteAllText(ProgressPath, string.Empty);
            Task.Run(() => WriteReport(definition));
        }

        private static void WriteProgress(uint seed, PlaythroughRun run, GameDefinition definition)
        {
            lock (ProgressLock)
            {
                File.AppendAllText(ProgressPath, $"seed {seed}{PlaythroughReport.Line(run, definition)}{Environment.NewLine}");
            }
        }

        private static void WriteReport(GameDefinition definition)
        {
            try
            {
                Stopwatch watch = Stopwatch.StartNew();
                // Each seed is its own playthrough, so they run side by side.
                PlaythroughReport[] reports = new PlaythroughReport[Seeds.Length];
                Parallel.For(0, Seeds.Length, i =>
                {
                    uint seed = Seeds[i];
                    reports[i] = new PlaythroughSimulator(definition).Play(seed, MaxRuns, run => WriteProgress(seed, run, definition));
                });

                StringBuilder summary = new StringBuilder();
                StringBuilder details = new StringBuilder();
                foreach (PlaythroughReport report in reports)
                {
                    summary.Append(report.Summary(definition));
                }

                details.AppendLine($"Every run of seed {reports[0].Seed}:");
                details.Append(reports[0].Details(definition));

                PlaythroughRun fullTree = new PlaythroughSimulator(definition).PlayWithFullTree(Seeds[0]);
                details.AppendLine();
                details.AppendLine("One run with the whole tree bought:");
                details.AppendLine(PlaythroughReport.Line(fullTree, definition));

                File.WriteAllText(ReportPath, $"DONE in {watch.Elapsed.TotalSeconds:0.0}s{Environment.NewLine}{summary}{Environment.NewLine}{details}");
            }
            catch (Exception exception)
            {
                File.WriteAllText(ReportPath, "FAILED" + Environment.NewLine + exception);
            }
        }
    }
}
