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

        /// <summary>Stardust per second right now, from the bodies in the player's system.</summary>
        public double IncomePerSecond { get; internal set; }

        public int OrbitCount { get; internal set; }

        public int Absorbed { get; internal set; }

        public int Captured { get; internal set; }

        public int Shattered { get; internal set; }

        /// <summary>Bodies of the player's that a rival or bigger body has taken or knocked loose in this run.</summary>
        public int MoonsLost { get; internal set; }

        /// <summary>Of those, how many the player has won back.</summary>
        public int MoonsReturned { get; internal set; }

        /// <summary>Bodies captured since entering the current stage. The last stage's win goal counts these.</summary>
        public int StageCaptures { get; internal set; }

        /// <summary>The galaxy the player has gathered, counted once a step: every body in its system, bigger ones 3 or 5.</summary>
        public int GalaxyScore { get; internal set; }

        /// <summary>
        /// How far the player's system reaches from its centre when at rest: its outermost lane and
        /// what sits in it. 1, the player's own radius, when nothing orbits.
        /// </summary>
        public float OrbitReach { get; internal set; } = 1f;

        /// <summary>
        /// Matter the player has absorbed that is not yet part of it, as the natural log of the
        /// growth it will give. It feeds in at the feeding rate.
        /// </summary>
        public double BankedGrowth { get; internal set; }

        /// <summary>
        /// The run's clock when a body was last turned away from the player's orbit for lack of
        /// room in the lanes, with a slot still free. Before any has been, it is far in the past.
        /// </summary>
        public float RoomRefusedAt { get; internal set; } = float.NegativeInfinity;

        public bool HasEnded => EndReason != RunEndReason.None;

        public RunEndReason EndReason { get; internal set; }
    }
}
