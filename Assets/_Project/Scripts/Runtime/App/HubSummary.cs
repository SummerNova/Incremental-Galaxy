using System;
using System.Collections.Generic;
using System.Globalization;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Formatting;
using IncrementalGalaxy.Core.Progression;
using IncrementalGalaxy.Core.Session;
using IncrementalGalaxy.Core.Settings;

namespace IncrementalGalaxy.Runtime.App
{
    /// <summary>
    /// Turns a save into the words and numbers of the hub between runs.
    /// </summary>
    public static class HubSummary
    {
        /// <summary>The headline: the furthest stage the save has reached.</summary>
        public static string Title(Profile profile, GameDefinition definition)
        {
            return StageOf(definition, profile.BestStage).Name;
        }

        /// <summary>What to aim for next: the next stage to discover, or the galaxy.</summary>
        public static string Goal(Profile profile, GameDefinition definition)
        {
            if (profile.HasWon)
            {
                return "Galaxy formed. Every run from here is for the fun of it.";
            }

            int next = profile.BestStage + 1;
            if (next < definition.Stages.Count)
            {
                return $"Next discovery: {definition.Stages[next].Name}";
            }

            StageDef last = StageOf(definition, profile.BestStage);
            return $"Next goal: capture {last.GalaxyTarget.ToString(CultureInfo.InvariantCulture)} bodies to form a galaxy";
        }

        public static List<KeyValuePair<string, string>> Lines(Profile profile, NumberNotation notation)
        {
            SkillTreeState tree = profile.Tree;
            int owned = 0;
            foreach (KeyValuePair<string, int> level in tree.OwnedLevels())
            {
                owned += level.Value;
            }

            int total = 0;
            foreach (SkillNodeDef node in tree.Tree.Nodes)
            {
                total += node.MaxLevel;
            }

            return new List<KeyValuePair<string, string>>
            {
                Line("Stardust", NumberFormatter.Format(Math.Floor(profile.Wallet.Stardust), notation)),
                Line("Elements", NumberFormatter.FormatCount(profile.Wallet.Elements, notation)),
                Line("Upgrades you can buy", UpgradesReady(profile).ToString(CultureInfo.InvariantCulture)),
                Line("Skill levels owned", $"{owned.ToString(CultureInfo.InvariantCulture)} / {total.ToString(CultureInfo.InvariantCulture)}"),
                Line("Runs played", profile.RunsPlayed.ToString(CultureInfo.InvariantCulture)),
                Line("Time played", TimeFormatter.PlayTime(profile.TotalPlaySeconds)),
            };
        }

        /// <summary>How many skill nodes the save can buy a level of right now.</summary>
        public static int UpgradesReady(Profile profile)
        {
            int ready = 0;
            foreach (SkillNodeDef node in profile.Tree.Tree.Nodes)
            {
                if (profile.Tree.CanBuy(node, profile.Wallet, profile.BestStage))
                {
                    ready++;
                }
            }

            return ready;
        }

        private static KeyValuePair<string, string> Line(string label, string value)
        {
            return new KeyValuePair<string, string>(label, value);
        }

        private static StageDef StageOf(GameDefinition definition, int index)
        {
            return definition.Stages[Math.Clamp(index, 0, definition.Stages.Count - 1)];
        }
    }
}
