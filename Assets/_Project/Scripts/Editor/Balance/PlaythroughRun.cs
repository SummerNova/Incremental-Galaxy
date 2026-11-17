using IncrementalGalaxy.Core.Simulation;

namespace IncrementalGalaxy.Editor.Balance
{
    /// <summary>
    /// One run of a simulated playthrough, and the shopping trip after it.
    /// </summary>
    public readonly struct PlaythroughRun
    {
        public readonly int Number;
        public readonly float Seconds;
        public readonly int StageReached;
        public readonly double Stardust;
        public readonly double Elements;

        /// <summary>Stardust in the wallet when the run ended, before shopping.</summary>
        public readonly double WalletBeforeShopping;
        public readonly int LevelsBought;

        /// <summary>Skill levels owned after shopping, across the whole tree.</summary>
        public readonly int LevelsOwned;
        public readonly RunEndReason Reason;

        /// <summary>The share of the bodies taken from the player in the run that it won back, from 0 to 1. 1 when none was taken.</summary>
        public readonly float MoonsWonBack;

        /// <summary>Bodies captured in the stage the run ended in.</summary>
        public readonly int StageCaptures;

        /// <summary>The second of the run at which each evolution happened, separated by spaces.</summary>
        public readonly string EvolvedAt;

        /// <summary>Bodies orbiting the player itself when the run ended.</summary>
        public readonly int OrbitCount;

        /// <summary>The galaxy count when the run ended: every body in the player's system, by size.</summary>
        public readonly int GalaxyScore;

        public PlaythroughRun(
            int number,
            float seconds,
            int stageReached,
            double stardust,
            double elements,
            double walletBeforeShopping,
            int levelsBought,
            int levelsOwned,
            RunEndReason reason,
            float moonsWonBack,
            int stageCaptures,
            string evolvedAt,
            int orbitCount,
            int galaxyScore)
        {
            OrbitCount = orbitCount;
            GalaxyScore = galaxyScore;
            Number = number;
            Seconds = seconds;
            StageReached = stageReached;
            Stardust = stardust;
            Elements = elements;
            WalletBeforeShopping = walletBeforeShopping;
            LevelsBought = levelsBought;
            LevelsOwned = levelsOwned;
            Reason = reason;
            MoonsWonBack = moonsWonBack;
            StageCaptures = stageCaptures;
            EvolvedAt = evolvedAt;
        }
    }
}
