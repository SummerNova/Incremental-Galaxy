using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Session;
using IncrementalGalaxy.Core.Simulation;
using IncrementalGalaxy.Editor.Content;
using IncrementalGalaxy.Runtime.Config;
using UnityEditor;

namespace IncrementalGalaxy.Editor.Balance
{
    /// <summary>
    /// Menu entry that times the simulation's steps, part by part, for a new player and for a
    /// player with the whole skill tree, and writes the result to a text file. The whole-tree
    /// run is the heaviest scene the game has: a full system with nested moons in a wide field.
    /// Run it before and after any change that could cost time in a step.
    /// </summary>
    public static class TimingMenu
    {
        public const string ReportPath = "Logs/timing.txt";

        private const float Step = 1f / 60f;
        private const uint Seed = 7u;
        private const float NewPlayerSeconds = 60f;
        private const float WholeTreeSeconds = 90f;

        [MenuItem("Incremental Galaxy/Balance/Time The Simulation")]
        public static void Time()
        {
            GameConfig config = AssetDatabase.LoadAssetAtPath<GameConfig>(ProjectPaths.GameConfig);
            if (config == null)
            {
                UnityEngine.Debug.LogError("No game config found. Run Incremental Galaxy/Content/Rebuild Placeholder Content first.");
                return;
            }

            GameDefinition definition = config.BuildDefinition();
            File.WriteAllText(ReportPath, "RUNNING" + Environment.NewLine);
            Task.Run(() => WriteReport(definition));
        }

        private static void WriteReport(GameDefinition definition)
        {
            try
            {
                // One after the other, so the two runs don't slow each other down.
                PlaythroughSimulator simulator = new PlaythroughSimulator(definition);
                StringBuilder text = new StringBuilder();
                text.Append(Fly("new player", simulator.PlaySession(Seed, 0), NewPlayerSeconds));
                text.AppendLine();
                text.Append(Fly("whole tree", simulator.FullTreeSession(), WholeTreeSeconds));
                File.WriteAllText(ReportPath, "DONE" + Environment.NewLine + text);
            }
            catch (Exception exception)
            {
                File.WriteAllText(ReportPath, "FAILED" + Environment.NewLine + exception);
            }
        }

        private static string Fly(string name, GameSession session, float seconds)
        {
            StepTimer timer = new StepTimer();
            AutoPilot pilot = new AutoPilot();
            RunSimulation run = session.StartRun(new XorShiftRandom(Seed), timer);
            int steps = (int)(seconds / Step);
            long rivals = 0L;
            long hazards = 0L;
            long inSystems = 0L;
            int done = 0;
            for (; done < steps && !run.State.HasEnded; done++)
            {
                PlayerIntent intent = pilot.Decide(run);
                run.Tick(Step, in intent);
                run.Events.Clear();
                timer.CountBodies(run.Bodies.Count);
                Count(run, ref rivals, ref hazards, ref inSystems);
            }

            int counted = Math.Max(1, done);
            return timer.Report($"{name}, ended as {run.CurrentStage.Name} after {run.State.Elapsed:0} s")
                + $"  on average: {rivals / counted} rivals, {hazards / counted} bigger bodies, {inSystems / counted} bodies in systems, view {ViewFraming.HalfHeight(run):0.0} radii half-high at the end{Environment.NewLine}";
        }

        private static void Count(RunSimulation run, ref long rivals, ref long hazards, ref long inSystems)
        {
            ReadOnlySpan<float> radii = run.Bodies.Radii;
            ReadOnlySpan<BodyPhase> phases = run.Bodies.Phases;
            float absorbRatio = run.Stats.AbsorbRatio;
            float hazardRatio = run.Definition.Tuning.HazardMinRatio;
            for (int i = 0; i < radii.Length; i++)
            {
                if (phases[i] == BodyPhase.Orbiting || phases[i] == BodyPhase.Moon)
                {
                    inSystems++;
                }
                else if (phases[i] == BodyPhase.Free && radii[i] >= hazardRatio)
                {
                    hazards++;
                }
                else if (phases[i] == BodyPhase.Free && radii[i] > absorbRatio)
                {
                    rivals++;
                }
            }
        }
    }
}
