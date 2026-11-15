using System.IO;
using UnityEditor;
using UnityEditor.TestTools.TestRunner.Api;
using UnityEngine;

namespace IncrementalGalaxy.Editor.Testing
{
    /// <summary>
    /// Runs the project's tests from the menu or from editor scripts. Results land in
    /// <see cref="TestResultsWriter.ResultsPath"/>.
    /// </summary>
    [InitializeOnLoad]
    public static class TestRunBridge
    {
        static TestRunBridge()
        {
            // Registered on every editor load, so results are written even after play mode reloads scripts.
            TestRunnerApi api = ScriptableObject.CreateInstance<TestRunnerApi>();
            api.RegisterCallbacks(new TestResultsWriter());
        }

        [MenuItem("Incremental Galaxy/Tests/Run EditMode Tests")]
        public static void RunEditMode()
        {
            Run(TestMode.EditMode, true);
        }

        [MenuItem("Incremental Galaxy/Tests/Run PlayMode Tests")]
        public static void RunPlayMode()
        {
            Run(TestMode.PlayMode, false);
        }

        private static void Run(TestMode mode, bool synchronously)
        {
            File.Delete(TestResultsWriter.ResultsPath);
            TestRunnerApi api = ScriptableObject.CreateInstance<TestRunnerApi>();
            ExecutionSettings settings = new ExecutionSettings(new Filter { testMode = mode })
            {
                runSynchronously = synchronously,
            };
            api.Execute(settings);
        }
    }
}
