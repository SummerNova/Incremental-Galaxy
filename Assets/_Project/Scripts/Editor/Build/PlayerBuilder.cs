using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace IncrementalGalaxy.Editor.Build
{
    /// <summary>
    /// Builds the playable Windows game from the menu. The result goes to
    /// <see cref="OutputPath"/>, which git ignores, and a short report to <see cref="ReportPath"/>.
    /// It changes no project setting: the build target has to be Windows already.
    /// </summary>
    public static class PlayerBuilder
    {
        public const string OutputPath = "Builds/Windows/IncrementalGalaxy.exe";
        public const string ReportPath = "Logs/build-report.txt";

        private const double BytesPerMegabyte = 1024d * 1024d;

        [MenuItem("Incremental Galaxy/Build/Build Windows Player")]
        public static void BuildWindows()
        {
            if (OpenScenes.HaveUnsavedChanges())
            {
                Refuse("the open scene has unsaved changes. Save or discard them, then build again.");
                return;
            }

            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.StandaloneWindows64)
            {
                Refuse($"the build target is {EditorUserBuildSettings.activeBuildTarget}. Switch it to Windows in Build Profiles first.");
                return;
            }

            string[] scenes = EnabledScenes();
            if (scenes.Length == 0)
            {
                Refuse("no scene is enabled in the build list. Run Incremental Galaxy/Build/Rebuild Scene And Prefabs first.");
                return;
            }

            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = OutputPath,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None,
            };

            BuildSummary summary = BuildPipeline.BuildPlayer(options).summary;
            string report = $"{summary.result}: {OutputPath}, {summary.totalSize / BytesPerMegabyte:0.0} MB, {summary.totalErrors} errors, {summary.totalWarnings} warnings, {summary.totalTime.TotalSeconds:0} s";
            File.WriteAllText(ReportPath, report);
            if (summary.result == BuildResult.Succeeded)
            {
                Debug.Log("Build " + report);
            }
            else
            {
                Debug.LogError("Build " + report);
            }
        }

        private static string[] EnabledScenes()
        {
            List<string> scenes = new List<string>();
            foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
            {
                if (scene.enabled)
                {
                    scenes.Add(scene.path);
                }
            }

            return scenes.ToArray();
        }

        private static void Refuse(string reason)
        {
            File.WriteAllText(ReportPath, "NOT BUILT: " + reason);
            Debug.LogError("The game was not built: " + reason);
        }
    }
}
