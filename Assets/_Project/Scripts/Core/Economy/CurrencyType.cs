namespace IncrementalGalaxy.Core.Economy
{
    /// <summary>
    /// The two things the player spends in the skill tree.
    /// </summary>
    public enum CurrencyType
    {
        /// <summary>Earned from orbits. Buys ordinary skill nodes.</summary>
        Stardust = 0,

        /// <summary>The "new materials" earned by evolving. Buys milestone nodes.</summary>
        Elements = 1,
    }
}
