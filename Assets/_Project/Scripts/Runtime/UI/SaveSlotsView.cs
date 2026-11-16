using System;
using System.Collections.Generic;
using IncrementalGalaxy.Core.Formatting;
using IncrementalGalaxy.Core.Persistence;
using UnityEngine.UIElements;

namespace IncrementalGalaxy.Runtime.UI
{
    /// <summary>
    /// The three save slots. Delete asks first and can be undone from the same card, because a
    /// confirmation alone has not stopped players from losing saves (see Evidence A4).
    /// </summary>
    public sealed class SaveSlotsView : ScreenView
    {
        private readonly VisualElement _cards;
        private readonly Button _back;
        private Button _firstPlay;

        public SaveSlotsView()
            : base("slots")
        {
            _cards = Ui.Box("slots__cards");
            _back = Ui.Action("Back", () => BackClicked?.Invoke());
            Add(Ui.Box("slots__panel").With(
                Ui.Text("Save Slots", "panel__title"),
                _cards,
                _back));
        }

        public event Action<int> PlayClicked;

        public event Action<int> DeleteClicked;

        public event Action<int> RestoreClicked;

        public event Action BackClicked;

        protected override Focusable DefaultFocus => _firstPlay != null ? _firstPlay : _back;

        /// <summary>Rebuilds the cards. "stageName" turns a stage index into its display name.</summary>
        public void SetSlots(IReadOnlyList<SlotSummary> slots, Func<int, string> stageName)
        {
            _cards.Clear();
            _firstPlay = null;
            foreach (SlotSummary slot in slots)
            {
                int index = slot.Slot;
                VisualElement card = Ui.Box("slot");
                card.Add(Ui.Text($"Slot {index + 1}", "slot__title"));

                if (slot.Exists)
                {
                    card.Add(Ui.Text(stageName(slot.BestStage) + (slot.HasWon ? "  -  Galaxy formed" : string.Empty), "slot__stage"));
                    card.Add(Ui.Text($"{Ui.Count(slot.RunsPlayed, "run")}  -  {TimeFormatter.PlayTime(slot.TotalPlaySeconds)} played", "slot__info"));
                    card.Add(Ui.Text("Last played " + slot.LastPlayedUtc.ToLocalTime().ToString("d MMM, HH:mm"), "slot__info"));
                }
                else
                {
                    card.Add(Ui.Text("Empty", "slot__stage"));
                    card.Add(Ui.Text(slot.CanRestore ? "A deleted save can be restored." : "Start a new game here.", "slot__info"));
                }

                Button play = Ui.Action(slot.Exists ? "Continue" : "New Game", () => PlayClicked?.Invoke(index), "button--primary");
                card.Add(play);
                _firstPlay ??= play;

                if (slot.Exists)
                {
                    card.Add(Ui.Action("Delete", () => DeleteClicked?.Invoke(index), "button--quiet"));
                }
                else if (slot.CanRestore)
                {
                    card.Add(Ui.Action("Restore deleted save", () => RestoreClicked?.Invoke(index), "button--quiet"));
                }

                _cards.Add(card);
            }
        }
    }
}
