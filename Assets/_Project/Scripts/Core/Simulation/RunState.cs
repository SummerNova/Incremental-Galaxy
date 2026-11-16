namespace IncrementalGalaxy.Core.Simulation
{
    /// <summary>
    /// The clock, earnings and counters of the run in progress.
    /// </summary>
    public sealed class RunState
    {
        public float TimeLeft { get; internal set; }

        public float Elapsed { get; internal set; }

        public double StardustEarned { get; internal set; }

        public double ElementsEarned { get; internal set; }

        /// <summary>Stardust per second right now, from orbits and slingshots together.</summary>
        public double IncomePerSecond { get; internal set; }

        /// <summary>True while the player is inside a bigger body's orbit band and earning from it.</summary>
        public bool IsSlingshotting { get; internal set; }

        public int OrbitCount { get; internal set; }

        public int Absorbed { get; internal set; }

        public int Captured { get; internal set; }

        public int Shattered { get; internal set; }

        /// <summary>Bodies captured since entering the current stage. The last stage's win goal counts these.</summary>
        public int StageCaptures { get; internal set; }

        /// <summary>The galaxy the player has gathered, counted once a step: every body in its system, bigger ones 3 or 5.</summary>
        public int GalaxyScore { get; internal set; }

        public bool HasEnded => EndReason != RunEndReason.None;

        public RunEndReason EndReason { get; internal set; }
    }
}
