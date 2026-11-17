using System;
using System.Collections.Generic;

namespace IncrementalGalaxy.Runtime.UI
{
    /// <summary>
    /// Everything the skill tree's detail card says about one node, already in words. The
    /// presenter builds it and the view only lays it out.
    /// </summary>
    public sealed class SkillNodeDetail
    {
        public string Name { get; init; } = string.Empty;

        /// <summary>The branch the node belongs to, and whether it is a milestone.</summary>
        public string Kind { get; init; } = string.Empty;

        public int Level { get; init; }

        /// <summary>The node's top level, or 0 to show no level at all.</summary>
        public int MaxLevel { get; init; }

        /// <summary>What one level does, in plain words.</summary>
        public string Effect { get; init; } = string.Empty;

        /// <summary>The heading over the numbers: what they compare.</summary>
        public string ChangesTitle { get; init; } = string.Empty;

        /// <summary>Each stat the node touches, now and after the next level.</summary>
        public IReadOnlyList<SkillDetailLine> Changes { get; init; } = Array.Empty<SkillDetailLine>();

        /// <summary>How the player uses it or sees it at work in a run.</summary>
        public string HowTo { get; init; } = string.Empty;

        /// <summary>Where the node stands: its price, or what unlocks it.</summary>
        public string Status { get; init; } = string.Empty;

        /// <summary>True when the status is good news: the player can buy it now.</summary>
        public bool IsReady { get; init; }

        /// <summary>The nodes this one opens the way to.</summary>
        public string LeadsTo { get; init; } = string.Empty;
    }
}
