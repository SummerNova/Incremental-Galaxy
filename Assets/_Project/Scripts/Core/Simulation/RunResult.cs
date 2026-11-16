namespace IncrementalGalaxy.Core.Simulation
{
    /// <summary>
    /// What a finished run earned and achieved.
    /// </summary>
    public sealed class RunResult
    {
        public RunEndReason Reason { get; init; }

        public double Stardust { get; init; }

        public double Elements { get; init; }

        /// <summary>Index of the highest growth stage the player reached.</summary>
        public int StageReached { get; init; }

        public float Duration { get; init; }

        public int Absorbed { get; init; }

        public int Captured { get; init; }

        public int Shattered { get; init; }

        /// <summary>The player's final mass in kilograms, for display.</summary>
        public double FinalMassKg { get; init; }
    }
}
