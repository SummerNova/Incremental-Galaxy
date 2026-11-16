using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

namespace IncrementalGalaxy.Tests.EditMode.Conventions
{
    /// <summary>
    /// Enforces the project's code rules by reading the source: no component or object lookups,
    /// and no engine code in Core. See the C# style rules.
    /// </summary>
    public sealed class ProjectConventionTests
    {
        private static readonly KeyValuePair<string, Regex>[] ForbiddenCalls =
        {
            Rule("GetComponent", @"\b(Try)?GetComponents?(InChildren|InParent)?\s*[<(]"),
            Rule("GameObject.Find", @"\bGameObject\s*\.\s*Find\w*\s*[<(]"),
            Rule("transform.Find", @"\b[tT]ransform\s*\.\s*Find\s*\("),
            Rule("FindObjectOfType", @"\bFind(First|Any)?Objects?(OfType|ByType)\s*[<(]"),
            Rule("FindWithTag", @"\bFind(GameObjects?)?WithTag\s*\("),
            Rule("Camera.main", @"\bCamera\s*\.\s*main\b"),
            Rule("Resources.Load", @"\bResources\s*\.\s*(Load\w*|FindObjectsOfTypeAll)\s*[<(]"),
            Rule("UI Toolkit query by name", @"\.\s*Q(uery)?\s*[<(]"),
            Rule("SendMessage", @"\b(SendMessage|SendMessageUpwards|BroadcastMessage)\s*\("),
            Rule("legacy Input", @"\bInput\s*\.\s*(GetKey|GetAxis|GetButton|GetMouseButton|mousePosition)"),
        };

        private static readonly Regex EngineReference = new Regex(@"\bUnity(Engine|Editor)\b", RegexOptions.Compiled);

        private static string ScriptsRoot => Path.Combine(Application.dataPath, "_Project", "Scripts");

        [Test]
        public void ProjectScripts_NeverLookUpComponentsOrObjects()
        {
            List<string> violations = new List<string>();
            foreach (string file in Directory.GetFiles(ScriptsRoot, "*.cs", SearchOption.AllDirectories))
            {
                string[] lines = File.ReadAllLines(file);
                for (int i = 0; i < lines.Length; i++)
                {
                    string line = lines[i];
                    if (IsComment(line))
                    {
                        continue;
                    }

                    foreach (KeyValuePair<string, Regex> rule in ForbiddenCalls)
                    {
                        if (rule.Value.IsMatch(line))
                        {
                            violations.Add($"{Relative(file)}:{i + 1} uses {rule.Key}");
                        }
                    }
                }
            }

            Assert.That(violations, Is.Empty, "Wire references as serialized fields on prefabs, or pass them in. Found:\n" + string.Join("\n", violations));
        }

        [Test]
        public void CoreScripts_NeverReferenceTheEngine()
        {
            List<string> violations = new List<string>();
            string coreRoot = Path.Combine(ScriptsRoot, "Core");
            foreach (string file in Directory.GetFiles(coreRoot, "*.cs", SearchOption.AllDirectories))
            {
                string[] lines = File.ReadAllLines(file);
                for (int i = 0; i < lines.Length; i++)
                {
                    if (!IsComment(lines[i]) && EngineReference.IsMatch(lines[i]))
                    {
                        violations.Add($"{Relative(file)}:{i + 1}");
                    }
                }
            }

            Assert.That(violations, Is.Empty, "Core must stay pure C#. Found engine references in:\n" + string.Join("\n", violations));
        }

        private static KeyValuePair<string, Regex> Rule(string name, string pattern)
        {
            return new KeyValuePair<string, Regex>(name, new Regex(pattern, RegexOptions.Compiled));
        }

        private static bool IsComment(string line)
        {
            string trimmed = line.TrimStart();
            return trimmed.StartsWith("//") || trimmed.StartsWith("*") || trimmed.StartsWith("/*");
        }

        private static string Relative(string file)
        {
            return file.Substring(ScriptsRoot.Length + 1).Replace('\\', '/');
        }
    }
}
