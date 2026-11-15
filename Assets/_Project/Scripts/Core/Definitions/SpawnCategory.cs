namespace IncrementalGalaxy.Core.Definitions
{
    /// <summary>
    /// The size class a body spawns in, relative to the player.
    /// </summary>
    public enum SpawnCategory
    {
        /// <summary>Tiny matter. Always absorbed.</summary>
        Dust = 0,

        /// <summary>Small bodies. Captured into orbit while a slot is free, absorbed otherwise.</summary>
        Rock = 1,

        /// <summary>About the player's size. They bounce, and break into pieces when rammed.</summary>
        Rival = 2,

        /// <summary>Bigger than the player. Touching one ends the run.</summary>
        Hazard = 3,

        /// <summary>Fast visitors that add time when absorbed.</summary>
        Comet = 4,
    }
}
