namespace IncrementalGalaxy.Core.Common
{
    /// <summary>
    /// A random source the simulation can be seeded with, so runs are repeatable in tests.
    /// </summary>
    public interface IRandom
    {
        /// <summary>A value in [0, 1).</summary>
        float NextFloat();

        /// <summary>A value in [min, max).</summary>
        float Range(float min, float max);

        /// <summary>A whole number in [minInclusive, maxExclusive).</summary>
        int Range(int minInclusive, int maxExclusive);
    }
}
