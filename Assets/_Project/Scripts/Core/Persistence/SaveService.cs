using System;
using IncrementalGalaxy.Core.Common;

namespace IncrementalGalaxy.Core.Persistence
{
    /// <summary>
    /// Loads and saves the save slots. A damaged file falls back to its backup, and a deleted
    /// slot can be restored.
    /// </summary>
    public sealed class SaveService
    {
        public const int SlotCount = 3;

        private readonly ISaveStorage _storage;
        private readonly ISaveSerializer _serializer;
        private readonly SaveMigrator _migrator;
        private readonly ILog _log;

        public SaveService(ISaveStorage storage, ISaveSerializer serializer, SaveMigrator migrator, ILog log)
        {
            _storage = storage ?? throw new ArgumentNullException(nameof(storage));
            _serializer = serializer ?? throw new ArgumentNullException(nameof(serializer));
            _migrator = migrator ?? throw new ArgumentNullException(nameof(migrator));
            _log = log ?? throw new ArgumentNullException(nameof(log));
        }

        public static string SlotFileName(int slot)
        {
            return $"slot{slot + 1}.json";
        }

        public bool Exists(int slot)
        {
            return _storage.Exists(SlotFileName(slot));
        }

        /// <summary>Loads a slot, using its backup when the main file is unreadable.</summary>
        public bool TryLoad(int slot, out SaveData data)
        {
            string name = SlotFileName(slot);
            if (_storage.TryRead(name, out string text) && TryParse(text, out data))
            {
                return true;
            }

            if (_storage.TryReadBackup(name, out string backup) && TryParse(backup, out data))
            {
                _log.Warn($"Save slot {slot + 1} was unreadable, so its backup was loaded.");
                return true;
            }

            data = null;
            return false;
        }

        public void Save(int slot, SaveData data)
        {
            if (data == null)
            {
                throw new ArgumentNullException(nameof(data));
            }

            data.Version = SaveData.CurrentVersion;
            _storage.Write(SlotFileName(slot), _serializer.Serialize(data));
        }

        /// <summary>Removes a slot. The file is kept aside, so <see cref="TryRestore"/> can undo it.</summary>
        public void Delete(int slot)
        {
            _storage.MoveToTrash(SlotFileName(slot));
        }

        public bool TryRestore(int slot)
        {
            return _storage.TryRestoreFromTrash(SlotFileName(slot));
        }

        public SlotSummary GetSummary(int slot)
        {
            if (!TryLoad(slot, out SaveData data))
            {
                return SlotSummary.Empty(slot, _storage.ExistsInTrash(SlotFileName(slot)));
            }

            long ticks = Math.Clamp(data.LastPlayedUtcTicks, DateTime.MinValue.Ticks, DateTime.MaxValue.Ticks);
            return new SlotSummary(slot, true, false, data.BestStage, data.RunsPlayed, data.TotalPlaySeconds, data.HasWon, new DateTime(ticks, DateTimeKind.Utc));
        }

        /// <summary>The slot played most recently, or -1 when every slot is empty.</summary>
        public int FindMostRecentSlot()
        {
            int best = -1;
            DateTime bestTime = DateTime.MinValue;
            for (int slot = 0; slot < SlotCount; slot++)
            {
                SlotSummary summary = GetSummary(slot);
                if (summary.Exists && (best < 0 || summary.LastPlayedUtc > bestTime))
                {
                    best = slot;
                    bestTime = summary.LastPlayedUtc;
                }
            }

            return best;
        }

        private bool TryParse(string text, out SaveData data)
        {
            data = null;
            if (string.IsNullOrWhiteSpace(text))
            {
                return false;
            }

            return _migrator.TryUpgrade(text, _serializer, out string upgraded)
                && _serializer.TryDeserialize(upgraded, out data)
                && data != null;
        }
    }
}
