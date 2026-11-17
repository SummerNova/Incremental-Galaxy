using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace IncrementalGalaxy.Runtime.UI
{
    /// <summary>
    /// The guide: every rule the game has explained to this player, to read again at their
    /// own pace. A rule they have not met yet shows as a closed line, so they can see how
    /// much there is left to find without being told it ahead of time.
    /// </summary>
    public sealed class GuideView : ScreenView
    {
        private const string UnmetTitle = "Not met yet";
        private const string UnmetText = "The game explains this the first time it matters.";

        private readonly ScrollView _list;
        private readonly Label _count;
        private readonly Button _back;
        private VisualElement _firstRow;

        public GuideView()
            : base("guide")
        {
            _list = new ScrollView(ScrollViewMode.Vertical);
            _list.AddToClassList("guide__list");

            // The list is walked row by row. Neither it nor its scroll bar may take the focus on the way.
            _list.focusable = false;
            _list.verticalScroller.slider.focusable = false;
            _list.verticalScroller.lowButton.focusable = false;
            _list.verticalScroller.highButton.focusable = false;
            _count = Ui.Text(string.Empty, "panel__note");
            _back = Ui.Action("Back", () => BackClicked?.Invoke(), "button--primary");
            Add(Ui.Box("guide__panel").With(
                Ui.Text("How It Works", "panel__title"),
                _count,
                _list,
                _back));
        }

        public event Action BackClicked;

        /// <summary>Reading starts at the top of the list. The cancel button closes the guide from anywhere in it.</summary>
        protected override Focusable DefaultFocus => _firstRow ?? _back;

        /// <summary>Fills the list.</summary>
        public void Refresh(IReadOnlyList<GuideEntry> entries)
        {
            _list.Clear();
            _list.scrollOffset = Vector2.zero;
            _firstRow = null;
            int learned = 0;
            for (int i = 0; i < entries.Count; i++)
            {
                GuideEntry entry = entries[i];
                learned += entry.IsLearned ? 1 : 0;
                VisualElement row = Ui.Box("guide__row").With(
                    Ui.Text(entry.IsLearned ? entry.Title : UnmetTitle, "guide__title"),
                    Ui.Text(entry.IsLearned ? entry.Text : UnmetText, "guide__text"));
                row.EnableInClassList("guide__row--unmet", !entry.IsLearned);

                // A row takes focus so that a controller or the arrow keys can walk the list.
                row.focusable = true;
                row.RegisterCallback<FocusInEvent>(OnRowFocused);
                _firstRow ??= row;
                _list.Add(row);
            }

            _count.text = $"{learned} of {entries.Count} met";
        }

        /// <summary>The list follows the focus, so the row being read is always in view.</summary>
        private void OnRowFocused(FocusInEvent evt)
        {
            if (evt.currentTarget is VisualElement row)
            {
                _list.ScrollTo(row);
            }
        }
    }
}
