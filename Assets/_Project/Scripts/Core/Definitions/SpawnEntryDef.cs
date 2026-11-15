namespace IncrementalGalaxy.Core.Definitions
{
    /// <summary>
    /// One line of a stage's spawn table: which body type fills which size class.
    /// </summary>
    public sealed class SpawnEntryDef
    {
        /// <summary>Index into the game definition's body types.</summary>
        public int TypeIndex { get; init; }

        public SpawnCategory Category { get; init; }

        /// <summary>Relative chance among entries of the same category.</summary>
        public float Weight { get; init; } = 1f;
    }
}
