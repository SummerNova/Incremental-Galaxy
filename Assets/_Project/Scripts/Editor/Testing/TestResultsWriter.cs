using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEditor.TestTools.TestRunner.Api;

namespace IncrementalGalaxy.Editor.Testing
{
    /// <summary>
    /// Writes the outcome of every test run to a text file, so it can be read without the
    /// Test Runner window.
    /// </summary>
    internal sealed class TestResultsWriter : ICallbacks
    {
        public const string ResultsPath = "Logs/test-results.txt";

        private readonly List<string> _failures = new List<string>();
        private int _passed;
        private int _failed;
        private int _skipped;

        public void RunStarted(ITestAdaptor testsToRun)
        {
            _failures.Clear();
            _passed = 0;
            _failed = 0;
            _skipped = 0;
        }

        public void TestStarted(ITestAdaptor test)
        {
        }

        public void TestFinished(ITestResultAdaptor result)
        {
            if (result.Test.IsSuite)
            {
                return;
            }

            switch (result.TestStatus)
            {
                case TestStatus.Passed:
                    _passed++;
                    break;

                case TestStatus.Failed:
                    _failed++;
                    string message = (result.Message ?? string.Empty).Trim().Replace("\n", "\n    ");
                    _failures.Add($"FAIL {result.Test.FullName}\n    {message}");
                    break;

                default:
                    _skipped++;
                    break;
            }
        }

        public void RunFinished(ITestResultAdaptor result)
        {
            StringBuilder text = new StringBuilder();
            string duration = result.Duration.ToString("0.0", CultureInfo.InvariantCulture);
            text.AppendLine($"RESULT passed={_passed} failed={_failed} skipped={_skipped} duration={duration}s");
            foreach (string failure in _failures)
            {
                text.AppendLine(failure);
            }

            Directory.CreateDirectory(Path.GetDirectoryName(ResultsPath));
            File.WriteAllText(ResultsPath, text.ToString());
        }
    }
}
