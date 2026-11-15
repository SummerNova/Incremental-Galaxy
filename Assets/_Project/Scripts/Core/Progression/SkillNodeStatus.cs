namespace IncrementalGalaxy.Core.Progression
{
    /// <summary>
    /// Where a skill node stands for the player right now.
    /// </summary>
    public enum SkillNodeStatus
    {
        /// <summary>Too far from anything owned. Shown as a silhouette.</summary>
        Hidden = 0,

        /// <summary>One step beyond a node the player can buy. Shown with its details, but locked.</summary>
        Revealed = 1,

        /// <summary>Connected to an owned node, but the player hasn't reached the stage it needs.</summary>
        StageLocked = 2,

        /// <summary>Can be bought, if the player can afford it.</summary>
        Available = 3,

        /// <summary>Owned, with levels left to buy.</summary>
        Owned = 4,

        /// <summary>Owned at its top level.</summary>
        Maxed = 5,
    }
}
