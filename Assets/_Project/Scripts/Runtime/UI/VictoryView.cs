using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace IncrementalGalaxy.Runtime.UI
{
    /// <summary>
    /// Shown when the galaxy is formed. The game has a real ending, and the player can keep
    /// playing after it (see Evidence C12).
    /// </summary>
    public sealed class VictoryView : ScreenView
    {
        private readonly VisualElement _lines;
        private readonly Button _keepPlaying;

        public VictoryView()
            : base("victory")
        {
            _lines = Ui.Box("summary__lines");
            _keepPlaying = Ui.Action("Keep Playing", () => KeepPlayingClicked?.Invoke(), "button--primary");
            Add(Ui.Box("victory__panel").With(
                Ui.Text("A GALAXY IS BORN", "victory__title"),
                Ui.Text("From a lone asteroid, you gathered enough stars to form a galaxy.", "summary__subtitle"),
                _lines,
                Ui.Box("dialog__buttons").With(
                    Ui.Action("Main Menu", () => MenuClicked?.Invoke()),
                    _keepPlaying)));
        }

        public event Action KeepPlayingClicked;

        public event Action MenuClicked;

        protected override Focusable DefaultFocus => _keepPlaying;

        public void Present(IReadOnlyList<KeyValuePair<string, string>> stats)
        {
            _lines.Clear();
            foreach (KeyValuePair<string, string> stat in stats)
            {
                _lines.Add(Ui.Box("summary__line").With(Ui.Text(stat.Key, "summary__label"), Ui.Text(stat.Value, "summary__value")));
            }
        }
    }
}
