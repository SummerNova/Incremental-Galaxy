using IncrementalGalaxy.Core.Simulation;

namespace IncrementalGalaxy.Core.Session
{
    /// <summary>
    /// A finished run, plus what it changed for the player's profile.
    /// </summary>
    public sealed class RunOutcome
    {
        public RunOutcome(RunResult result, int previousBestStage, bool isFirstVictory)
        {
            Result = result;
            PreviousBestStage = previousBestStage;
            IsFirstVictory = isFirstVictory;
        }

        public RunResult Result { get; }

        public int PreviousBestStage { get; }

        /// <summary>True when the run reached a growth stage the player had never reached before.</summary>
        public bool IsNewBestStage => Result.StageReached > PreviousBestStage;

        public bool IsFirstVictory { get; }
    }
}
