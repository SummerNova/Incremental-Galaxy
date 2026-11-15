using System;

namespace IncrementalGalaxy.Core.Persistence
{
    /// <summary>
    /// What the save-slot screen shows about one slot.
    /// </summary>
    public readonly struct SlotSummary
    {
        public readonly int Slot;
        public readonly bool Exists;

        /// <summary>True when the slot is empty but a deleted save can still be brought back.</summary>
        public readonly bool CanRestore;

        public readonly int BestStage;
        public readonly int RunsPlayed;
        public readonly double TotalPlaySeconds;
        public readonly bool HasWon;
        public readonly DateTime LastPlayedUtc;

        public SlotSummary(int slot, bool exists, bool canRestore, int bestStage, int runsPlayed, double totalPlaySeconds, bool hasWon, DateTime lastPlayedUtc)
        {
            Slot = slot;
            Exists = exists;
            CanRestore = canRestore;
            BestStage = bestStage;
            RunsPlayed = runsPlayed;
            TotalPlaySeconds = totalPlaySeconds;
            HasWon = hasWon;
            LastPlayedUtc = lastPlayedUtc;
        }

        public static SlotSummary Empty(int slot, bool canRestore)
        {
            return new SlotSummary(slot, false, canRestore, 0, 0, 0d, false, DateTime.MinValue);
        }
    }
}
