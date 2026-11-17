using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Session;
using IncrementalGalaxy.Editor.Content;
using IncrementalGalaxy.Runtime.Config;
using UnityEditor;

namespace IncrementalGalaxy.Editor.Balance
{
    /// <summary>
    /// Menu entry that probes how the orbit behaves at four points in the game (a new player,
    /// mid game, late game, and with the whole skill tree) and writes the numbers to a text
    /// file. Run it before and after changing anything about orbits, the camera or danger.
    /// </summary>
    public static class FeelMenu
    {
        public const string ReportPath = "Logs/feel.txt";

        private const uint ProfileSeed = 11u;
        private const uint FlightSeed = 7u;
        private const int MidGameRuns = 8;
        private const int LateGameRuns = 13;
        private const float DangerSeconds = 60f;

        [MenuItem("Incremental Galaxy/Balance/Probe Orbit Feel")]
        public static void Probe()
        {
            GameConfig config = AssetDatabase.LoadAssetAtPath<GameConfig>(ProjectPaths.GameConfig);
            if (config == null)
            {
                UnityEngine.Debug.LogError("No game config found. Run Incremental Galaxy/Content/Rebuild Placeholder Content first.");
                return;
            }

            // The definition is plain data, so the flights can run off the main thread.
            GameDefinition definition = config.BuildDefinition();
            File.WriteAllText(ReportPath, "RUNNING" + Environment.NewLine);
            Task.Run(() => WriteReport(definition));
        }

        private static void WriteReport(GameDefinition definition)
        {
            try
            {
                Stopwatch watch = Stopwatch.StartNew();

                // A flight only reads its profile, so the profiles are played once and shared,
                // and the flights run side by side.
                PlaythroughSimulator simulator = new PlaythroughSimulator(definition);
                GameSession[] profiles = new GameSession[4];
                Parallel.Invoke(
                    () => profiles[0] = simulator.PlaySession(ProfileSeed, 0),
                    () => profiles[1] = simulator.PlaySession(ProfileSeed, MidGameRuns),
                    () => profiles[2] = simulator.PlaySession(ProfileSeed, LateGameRuns),
                    () => profiles[3] = simulator.FullTreeSession());

                Func<string>[] sections =
                {
                    () => Routine(definition, "new player", profiles[0], 18f),
                    () => Routine(definition, "mid game", profiles[1], 25f),
                    () => Routine(definition, "late game", profiles[2], 30f),
                    () => Routine(definition, "whole tree", profiles[3], 30f),
                    () => Danger("mid game", profiles[1]),
                    () => Danger("late game", profiles[2]),
                };
                string[] written = new string[sections.Length];
                Parallel.For(0, sections.Length, i => written[i] = sections[i]());

                StringBuilder text = new StringBuilder();
                text.AppendLine("Orbit feel probe. Distances are in player radii.");
                text.AppendLine("\"of view\" is how far the orbit reaches over the view's half height: above 1.00 it leaves the screen.");
                text.AppendLine("\"swing\" is how much a body's distance from the player varies (0 is a circle). \"lopsided\" is 0 when bodies surround the player evenly.");
                text.AppendLine();
                for (int i = 0; i < written.Length; i++)
                {
                    if (i == 4)
                    {
                        text.AppendLine($"Danger over {DangerSeconds:0} s of autopilot, steering around bigger bodies or ignoring them:");
                    }

                    text.Append(written[i]);
                }

                File.WriteAllText(ReportPath, $"DONE in {watch.Elapsed.TotalSeconds:0.0}s{Environment.NewLine}{text}");
            }
            catch (Exception exception)
            {
                File.WriteAllText(ReportPath, "FAILED" + Environment.NewLine + exception);
            }
        }

        private static string Routine(GameDefinition definition, string name, GameSession session, float gatherSeconds)
        {
            StringBuilder text = new StringBuilder();
            FeelProbe probe = new FeelProbe();
            IReadOnlyList<FeelPhaseReport> phases = probe.FlyRoutine(session, FlightSeed, gatherSeconds);

            text.Append("Profile: ").Append(name)
                .Append(" (").Append(session.Profile.RunsPlayed).Append(" runs played)")
                .Append("  ended as ").Append(definition.Stages[probe.StageReached].Name)
                .Append("  evolved at [");
            for (int i = 0; i < probe.EvolvedAt.Count; i++)
            {
                text.Append(i == 0 ? string.Empty : " ").Append(probe.EvolvedAt[i].ToString("0.0", CultureInfo.InvariantCulture));
            }

            text.AppendLine("] s");
            foreach (FeelPhaseReport phase in phases)
            {
                text.AppendLine(phase.Line());
            }

            text.AppendLine();
            return text.ToString();
        }

        private static string Danger(string name, GameSession session)
        {
            FeelProbe probe = new FeelProbe();
            FeelPhaseReport careful = probe.FlyFreely(session, FlightSeed, DangerSeconds, true);
            FeelPhaseReport careless = probe.FlyFreely(session, FlightSeed, DangerSeconds, false);
            return "  " + name + Environment.NewLine
                + "  " + careful.Line() + Environment.NewLine
                + "  " + careless.Line() + Environment.NewLine;
        }
    }
}
