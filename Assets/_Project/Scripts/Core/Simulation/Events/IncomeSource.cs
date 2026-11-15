namespace IncrementalGalaxy.Core.Simulation.Events
{
    /// <summary>
    /// Where a payout of stardust came from.
    /// </summary>
    public enum IncomeSource
    {
        /// <summary>Bodies orbiting the player.</summary>
        Orbit = 0,

        /// <summary>The player orbiting a bigger body.</summary>
        Slingshot = 1,

        /// <summary>A body that pays out when absorbed.</summary>
        Absorb = 2,
    }
}
