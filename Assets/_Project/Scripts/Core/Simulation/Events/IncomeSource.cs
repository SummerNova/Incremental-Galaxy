namespace IncrementalGalaxy.Core.Simulation.Events
{
    /// <summary>
    /// Where a payout of stardust came from.
    /// </summary>
    public enum IncomeSource
    {
        /// <summary>Bodies orbiting the player.</summary>
        Orbit = 0,

        /// <summary>A body that pays out when absorbed.</summary>
        Absorb = 2,

        /// <summary>Pieces the player's own impact broke off a rival, once the tree pays for that.</summary>
        Salvage = 3,
    }
}
