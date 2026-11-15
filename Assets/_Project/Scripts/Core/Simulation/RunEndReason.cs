namespace IncrementalGalaxy.Core.Simulation
{
    /// <summary>
    /// Why a run ended.
    /// </summary>
    public enum RunEndReason
    {
        None = 0,

        /// <summary>The clock ran out.</summary>
        TimeUp = 1,

        /// <summary>A bigger body destroyed the player.</summary>
        Destroyed = 2,

        /// <summary>The player ended the run from the pause menu.</summary>
        Abandoned = 3,

        /// <summary>The galaxy grew big enough. The game is won.</summary>
        Victory = 4,
    }
}
