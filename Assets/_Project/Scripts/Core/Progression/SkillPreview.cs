using System;
using System.Collections.Generic;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Stats;

namespace IncrementalGalaxy.Core.Progression
{
    /// <summary>
    /// Works out what the next level of a skill node would change, so the tree can show the
    /// numbers before and after instead of asking the player to work them out.
    /// </summary>
    public static class SkillPreview
    {
        /// <summary>
        /// Every stat a node touches, as a run starts with it now and as it would with one more
        /// level of the node. Stage traits are not counted: they come and go within a run.
        /// </summary>
        public static IReadOnlyList<StatChange> NextLevel(GameDefinition definition, SkillTreeState tree, SkillNodeDef node)
        {
            if (definition == null)
            {
                throw new ArgumentNullException(nameof(definition));
            }

            if (tree == null)
            {
                throw new ArgumentNullException(nameof(tree));
            }

            if (node == null)
            {
                throw new ArgumentNullException(nameof(node));
            }

            StatBlock start = definition.CreateBaseStats();
            StatBlock now = definition.CreateBaseStats();
            StatBlock next = definition.CreateBaseStats();
            FeatureSet features = new FeatureSet();
            tree.ApplyTo(now, features);
            tree.ApplyTo(next, features, tree.GetLevel(node.Id) < node.MaxLevel ? node : null);

            List<StatChange> changes = new List<StatChange>(node.Modifiers.Count);
            for (int i = 0; i < node.Modifiers.Count; i++)
            {
                StatId stat = node.Modifiers[i].Stat;
                if (!Holds(changes, stat))
                {
                    changes.Add(new StatChange(stat, now.Get(stat), next.Get(stat), start.Get(stat)));
                }
            }

            return changes;
        }

        private static bool Holds(List<StatChange> changes, StatId stat)
        {
            for (int i = 0; i < changes.Count; i++)
            {
                if (changes[i].Stat == stat)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
