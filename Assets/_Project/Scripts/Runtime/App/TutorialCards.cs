using System.Globalization;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Runtime.UI;

namespace IncrementalGalaxy.Runtime.App
{
    /// <summary>
    /// Writes tutorial cards from the content the game already has: a stage's name, trait and
    /// material, or a skill node's name and description.
    /// </summary>
    public static class TutorialCards
    {
        /// <summary>The card for a stage reached for the first time.</summary>
        public static TutorialCard ForStage(StageDef stage, double elementsAwarded)
        {
            string hint = string.Empty;
            if (elementsAwarded > 0d)
            {
                string count = elementsAwarded.ToString("0", CultureInfo.InvariantCulture);
                string noun = elementsAwarded == 1d ? "element" : "elements";
                hint = $"New material: {stage.MaterialName}. +{count} {noun} to spend on milestones in the skill tree.";
            }

            return new TutorialCard("New stage", stage.Name, stage.TraitText, hint);
        }

        /// <summary>The card for a skill node that unlocks something new. "key" is empty for things with no button.</summary>
        public static TutorialCard ForUnlock(SkillNodeDef node, string key)
        {
            string hint = string.IsNullOrEmpty(key) ? string.Empty : $"Press {key} during a run.";
            return new TutorialCard("Unlocked", node.Name, node.Description, hint);
        }
    }
}
