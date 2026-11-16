using System;
using System.Collections.Generic;
using System.IO;
using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Persistence;
using IncrementalGalaxy.Core.Session;

namespace IncrementalGalaxy.Runtime.App
{
    /// <summary>
    /// The save slots as the game uses them: open one to play it, and it saves itself after
    /// every purchase and every run. Players never have to remember to save, and a lost save
    /// is the complaint this guards against (see Evidence A4).
    /// </summary>
    public sealed class PlayerProfiles
    {
        private const int NoSlot = -1;

        private readonly GameDefinition _definition;
        private readonly SaveService _saves;
        private readonly ITimeProvider _time;
        private readonly ILog _log;

        public PlayerProfiles(GameDefinition definition, SaveService saves, ITimeProvider time, ILog log)
        {
            _definition = definition ?? throw new ArgumentNullException(nameof(definition));
            _saves = saves ?? throw new ArgumentNullException(nameof(saves));
            _time = time ?? throw new ArgumentNullException(nameof(time));
            _log = log ?? throw new ArgumentNullException(nameof(log));
        }

        /// <summary>The slot being played, or null on the menus.</summary>
        public GameSession Current { get; private set; }

        public int CurrentSlot { get; private set; } = NoSlot;

        /// <summary>The slot played most recently, or -1 when every slot is empty.</summary>
        public int MostRecentSlot => _saves.FindMostRecentSlot();

        public SlotSummary Summary(int slot)
        {
            return _saves.GetSummary(slot);
        }

        public IReadOnlyList<SlotSummary> Summaries()
        {
            List<SlotSummary> summaries = new List<SlotSummary>(SaveService.SlotCount);
            for (int slot = 0; slot < SaveService.SlotCount; slot++)
            {
                summaries.Add(_saves.GetSummary(slot));
            }

            return summaries;
        }

        /// <summary>Loads the slot, or starts a new game in it when it is empty.</summary>
        public GameSession Open(int slot)
        {
            Close();
            Profile profile = _saves.TryLoad(slot, out SaveData data)
                ? SaveMapper.ToProfile(data, _definition)
                : new Profile(_definition.Tree, _time.UtcNow);

            Current = new GameSession(_definition, profile, _time);
            CurrentSlot = slot;
            Current.Changed += Save;
            Save();
            return Current;
        }

        /// <summary>Saves and lets go of the current slot.</summary>
        public void Close()
        {
            if (Current == null)
            {
                return;
            }

            Save();
            Current.Changed -= Save;
            Current = null;
            CurrentSlot = NoSlot;
        }

        public void Save()
        {
            if (Current == null)
            {
                return;
            }

            try
            {
                _saves.Save(CurrentSlot, SaveMapper.ToData(Current.Profile));
            }
            catch (IOException exception)
            {
                _log.Error($"Saving slot {CurrentSlot + 1} failed: {exception.Message}");
            }
            catch (UnauthorizedAccessException exception)
            {
                _log.Error($"Saving slot {CurrentSlot + 1} failed: {exception.Message}");
            }
        }

        /// <summary>Removes a slot. It can be brought back with <see cref="Restore"/>.</summary>
        public void Delete(int slot)
        {
            if (slot == CurrentSlot)
            {
                Close();
            }

            _saves.Delete(slot);
        }

        public bool Restore(int slot)
        {
            return _saves.TryRestore(slot);
        }
    }
}
