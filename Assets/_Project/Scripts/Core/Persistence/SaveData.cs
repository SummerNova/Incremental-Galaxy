using System;
using System.Collections.Generic;

namespace IncrementalGalaxy.Core.Persistence
{
    /// <summary>
    /// The save file's contents. A plain data object: its public fields are what gets written,
    /// so renaming one breaks old saves. Change the shape only together with a version bump and
    /// a migration.
    /// </summary>
    [Serializable]
    public sealed class SaveData
    {
        public const int CurrentVersion = 2;

        public int Version = CurrentVersion;
        public double Stardust;
        public double Elements;
        public List<SaveNodeLevel> Nodes = new List<SaveNodeLevel>();
        public int BestStage;
        public int RunsPlayed;
        public double TotalPlaySeconds;
        public double TotalStardustEarned;
        public bool HasWon;
        public long CreatedUtcTicks;
        public long LastPlayedUtcTicks;

        /// <summary>The ids of the lessons the player has been taught. New in version 2.</summary>
        public List<string> Lessons = new List<string>();
    }
}
