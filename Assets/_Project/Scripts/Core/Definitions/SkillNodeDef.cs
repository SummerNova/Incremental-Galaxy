using System;
using System.Collections.Generic;
using IncrementalGalaxy.Core.Economy;
using IncrementalGalaxy.Core.Stats;

namespace IncrementalGalaxy.Core.Definitions
{
    /// <summary>
    /// One node of the skill tree.
    /// </summary>
    public sealed class SkillNodeDef
    {
        /// <summary>Stable id, used by saves. Never rename one that has shipped.</summary>
        public string Id { get; init; } = string.Empty;

        public string Name { get; init; } = string.Empty;

        /// <summary>What one level does, in plain words.</summary>
        public string Description { get; init; } = string.Empty;

        /// <summary>
        /// How the player uses it or sees it at work in a run, in one short line. "{move}",
        /// "{dash}", "{surge}" and "{shockwave}" stand for the player's own controls.
        /// </summary>
        public string HowTo { get; init; } = string.Empty;

        public SkillBranch Branch { get; init; }

        /// <summary>Position on the tree screen, in tree units.</summary>
        public float X { get; init; }

        public float Y { get; init; }

        /// <summary>The node opens once the player owns any one of these. Empty for the root.</summary>
        public IReadOnlyList<string> Requires { get; init; } = Array.Empty<string>();

        public int MaxLevel { get; init; } = 1;

        public CurrencyType Currency { get; init; } = CurrencyType.Stardust;

        /// <summary>Price of the first level.</summary>
        public double BaseCost { get; init; } = 10d;

        /// <summary>Each level costs this many times the one before.</summary>
        public double CostGrowth { get; init; } = 1.6d;

        /// <summary>Applied once per level owned.</summary>
        public IReadOnlyList<StatModifier> Modifiers { get; init; } = Array.Empty<StatModifier>();

        /// <summary>A feature the first level switches on.</summary>
        public FeatureId Unlocks { get; init; } = FeatureId.None;

        /// <summary>The growth stage the player must have reached, in any run, before buying this.</summary>
        public int RequiredStage { get; init; }
    }
}
