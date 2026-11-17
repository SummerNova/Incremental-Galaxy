using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace IncrementalGalaxy.Runtime.UI
{
    /// <summary>
    /// The home base between runs: where the save stands, what to aim for next, and the way to
    /// the skill tree, the next run, the settings and the menu.
    /// </summary>
    public sealed class HubView : ScreenView
    {
        private readonly Label _title;
        private readonly Label _goal;
        private readonly VisualElement _lines;
        private readonly Button _launch;
        private readonly Button _tree;
        private bool _treeFirst;

        public HubView()
            : base("hub")
        {
            _title = Ui.Text(string.Empty, "panel__title");
            _goal = Ui.Text(string.Empty, "hub__goal");
            _lines = Ui.Box("summary__lines");
            _launch = Ui.Action("Launch Run", () => LaunchClicked?.Invoke(), "button--primary");
            _tree = Ui.Action("Skill Tree", () => TreeClicked?.Invoke());
            Add(Ui.Box("hub__panel").With(
                _title,
                _goal,
                _lines,
                Ui.Box("hub__buttons").With(
                    _launch,
                    _tree,
                    Ui.Action("How It Works", () => GuideClicked?.Invoke()),
                    Ui.Action("Settings", () => SettingsClicked?.Invoke()),
                    Ui.Action("Main Menu", () => MenuClicked?.Invoke(), "button--quiet"))));
        }

        public event Action LaunchClicked;

        public event Action TreeClicked;

        public event Action GuideClicked;

        public event Action SettingsClicked;

        public event Action MenuClicked;

        /// <summary>The skill tree gets focus while there is something to buy, the next run otherwise.</summary>
        protected override Focusable DefaultFocus => _treeFirst ? _tree : _launch;

        public void Present(string title, string goal, IReadOnlyList<KeyValuePair<string, string>> lines, bool hasUpgradesReady)
        {
            _title.text = title;
            _goal.text = goal;
            _treeFirst = hasUpgradesReady;
            _tree.EnableInClassList("button--primary", hasUpgradesReady);
            _launch.EnableInClassList("button--primary", !hasUpgradesReady);
            _lines.Clear();
            foreach (KeyValuePair<string, string> line in lines)
            {
                _lines.Add(Ui.Box("summary__line").With(Ui.Text(line.Key, "summary__label"), Ui.Text(line.Value, "summary__value")));
            }
        }
    }
}
