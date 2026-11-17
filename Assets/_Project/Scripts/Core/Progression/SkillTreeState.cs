using System;
using System.Collections.Generic;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Economy;
using IncrementalGalaxy.Core.Stats;

namespace IncrementalGalaxy.Core.Progression
{
    /// <summary>
    /// Which skill nodes the player owns, and the rules for buying more.
    /// </summary>
    public sealed class SkillTreeState
    {
        private readonly SkillTreeDef _tree;
        private readonly Dictionary<string, int> _levels = new Dictionary<string, int>(StringComparer.Ordinal);

        public SkillTreeState(SkillTreeDef tree)
        {
            _tree = tree ?? throw new ArgumentNullException(nameof(tree));
        }

        public SkillTreeDef Tree => _tree;

        /// <summary>Raised after a node gains a level, with the node and its new level.</summary>
        public event Action<SkillNodeDef, int> NodePurchased;

        public int GetLevel(string nodeId)
        {
            return _levels.TryGetValue(nodeId ?? string.Empty, out int level) ? level : 0;
        }

        /// <summary>Sets a level directly. Used when loading a save, so it ignores costs and unknown ids.</summary>
        public void RestoreLevel(string nodeId, int level)
        {
            if (!_tree.TryGet(nodeId, out SkillNodeDef node) || level <= 0)
            {
                return;
            }

            _levels[node.Id] = Math.Min(level, node.MaxLevel);
        }

        /// <summary>Every owned node with its level, for saving.</summary>
        public IEnumerable<KeyValuePair<string, int>> OwnedLevels()
        {
            return _levels;
        }

        public int OwnedNodeCount => _levels.Count;

        /// <summary>The price of the node's next level.</summary>
        public double GetNextCost(SkillNodeDef node)
        {
            return CostFormula.NodeCost(node.BaseCost, node.CostGrowth, GetLevel(node.Id));
        }

        public SkillNodeStatus GetStatus(SkillNodeDef node, int bestStageReached)
        {
            int level = GetLevel(node.Id);
            if (level >= node.MaxLevel)
            {
                return SkillNodeStatus.Maxed;
            }

            if (level > 0)
            {
                return SkillNodeStatus.Owned;
            }

            if (IsConnected(node))
            {
                return bestStageReached >= node.RequiredStage ? SkillNodeStatus.Available : SkillNodeStatus.StageLocked;
            }

            return IsNextToConnected(node) ? SkillNodeStatus.Revealed : SkillNodeStatus.Hidden;
        }

        public bool CanBuy(SkillNodeDef node, Wallet wallet, int bestStageReached)
        {
            SkillNodeStatus status = GetStatus(node, bestStageReached);
            bool open = status == SkillNodeStatus.Available || status == SkillNodeStatus.Owned;
            return open && wallet.CanAfford(node.Currency, GetNextCost(node));
        }

        /// <summary>Buys one level if the rules and the wallet allow it.</summary>
        public bool TryBuy(SkillNodeDef node, Wallet wallet, int bestStageReached)
        {
            if (!CanBuy(node, wallet, bestStageReached))
            {
                return false;
            }

            if (!wallet.TrySpend(node.Currency, GetNextCost(node)))
            {
                return false;
            }

            int newLevel = GetLevel(node.Id) + 1;
            _levels[node.Id] = newLevel;
            NodePurchased?.Invoke(node, newLevel);
            return true;
        }

        /// <summary>Adds every owned node's effects to the stats and features.</summary>
        public void ApplyTo(StatBlock stats, FeatureSet features)
        {
            ApplyTo(stats, features, null);
        }

        /// <summary>
        /// Adds every owned node's effects, counting one node a level higher than it is. It is
        /// how the tree shows what the next level of that node would do.
        /// </summary>
        /// <param name="raised">The node to count one level higher, or null for none.</param>
        public void ApplyTo(StatBlock stats, FeatureSet features, SkillNodeDef raised)
        {
            foreach (SkillNodeDef node in _tree.Nodes)
            {
                int level = GetLevel(node.Id) + (node == raised ? 1 : 0);
                if (level <= 0)
                {
                    continue;
                }

                for (int i = 0; i < node.Modifiers.Count; i++)
                {
                    StatModifier modifier = node.Modifiers[i];
                    stats.Apply(in modifier, level);
                }

                features.Unlock(node.Unlocks);
            }
        }

        private bool IsConnected(SkillNodeDef node)
        {
            if (node.Requires.Count == 0)
            {
                return true;
            }

            for (int i = 0; i < node.Requires.Count; i++)
            {
                if (GetLevel(node.Requires[i]) > 0)
                {
                    return true;
                }
            }

            return false;
        }

        private bool IsNextToConnected(SkillNodeDef node)
        {
            for (int i = 0; i < node.Requires.Count; i++)
            {
                if (_tree.TryGet(node.Requires[i], out SkillNodeDef parent) && IsConnected(parent))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
