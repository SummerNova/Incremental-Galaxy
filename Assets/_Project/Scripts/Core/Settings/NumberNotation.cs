namespace IncrementalGalaxy.Core.Settings
{
    /// <summary>
    /// How big numbers are written.
    /// </summary>
    public enum NumberNotation
    {
        /// <summary>K, M, B, T while the size is familiar, then scientific: 12.3K, 4.56M, 1.23e15.</summary>
        Standard = 0,

        /// <summary>Scientific from a thousand up: 1.23e4.</summary>
        Scientific = 1,
    }
}
