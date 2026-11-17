namespace IncrementalGalaxy.Core.Simulation.Events
{
    /// <summary>
    /// What broke a body, which decides how the break looks.
    /// </summary>
    public enum ShatterKind
    {
        /// <summary>Another body struck it.</summary>
        Impact = 0,

        /// <summary>A blast threw pieces off it, such as the shockwave.</summary>
        Blast = 1,

        /// <summary>It outgrew its size limit and parted into two.</summary>
        Split = 2,
    }
}
