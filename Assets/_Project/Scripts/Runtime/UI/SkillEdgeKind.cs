namespace IncrementalGalaxy.Runtime.UI
{
    /// <summary>
    /// How a line between two skill nodes is drawn.
    /// </summary>
    public enum SkillEdgeKind
    {
        /// <summary>Leads to a node the player can't see yet.</summary>
        Hidden = 0,

        /// <summary>Leads to a node the player can see but doesn't own.</summary>
        Open = 1,

        /// <summary>Leads to a node the player owns.</summary>
        Owned = 2,
    }
}
