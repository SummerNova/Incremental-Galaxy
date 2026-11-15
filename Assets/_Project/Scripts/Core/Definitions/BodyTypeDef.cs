namespace IncrementalGalaxy.Core.Definitions
{
    /// <summary>
    /// The gameplay side of a kind of space body. Its look lives in the Runtime config.
    /// </summary>
    public sealed class BodyTypeDef
    {
        /// <summary>Stable id, used by saves and config.</summary>
        public string Id { get; init; } = string.Empty;

        public string Name { get; init; } = string.Empty;

        /// <summary>Mass per radius squared, where the player's own density is 1.</summary>
        public float Density { get; init; } = 1f;

        /// <summary>Multiplier on the stardust this body earns while it orbits the player.</summary>
        public float OrbitValue { get; init; } = 1f;

        /// <summary>Stardust paid at once when absorbed, in seconds of a standard orbiter's income.</summary>
        public float AbsorbStardustSeconds { get; init; }

        /// <summary>True for bodies that add time to the clock when absorbed.</summary>
        public bool AddsTime { get; init; }

        /// <summary>True for rare, more valuable variants. Their spawn chance comes from a stat.</summary>
        public bool IsRich { get; init; }
    }
}
