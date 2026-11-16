using System;
using UnityEngine.UIElements;

namespace IncrementalGalaxy.Runtime.UI
{
    /// <summary>
    /// The main menu. Continue comes first whenever a save exists, because players start a game
    /// once and continue it many times (see Evidence A12).
    /// </summary>
    public sealed class MainMenuView : ScreenView
    {
        private readonly Button _continue;
        private readonly Button _play;
        private readonly Label _continueHint;
        private bool _canContinue;

        public MainMenuView()
            : base("menu")
        {
            _continueHint = Ui.Text(string.Empty, "menu__hint");
            _continue = Ui.Action("Continue", () => ContinueClicked?.Invoke(), "button--primary");
            _play = Ui.Action("Play", () => PlayClicked?.Invoke());

            Add(Ui.Box("menu__panel").With(
                Ui.Text("INCREMENTAL\nGALAXY", "menu__title"),
                Ui.Text("From a lone asteroid to a galaxy", "menu__subtitle"),
                _continue,
                _continueHint,
                _play,
                Ui.Action("Settings", () => SettingsClicked?.Invoke()),
                Ui.Action("Quit", () => QuitClicked?.Invoke())));
            Add(Ui.Text("Prototype build. All art and balance are placeholders.", "menu__footer"));
        }

        public event Action ContinueClicked;

        public event Action PlayClicked;

        public event Action SettingsClicked;

        public event Action QuitClicked;

        protected override Focusable DefaultFocus => _canContinue ? _continue : _play;

        /// <summary>Shows or hides Continue, with a line saying which save it resumes.</summary>
        public void SetContinue(bool available, string hint)
        {
            _canContinue = available;
            _continue.SetShown(available);
            _continueHint.SetShown(available);
            _continueHint.text = hint;
            _play.EnableInClassList("button--primary", !available);
            _play.text = available ? "Save Slots" : "Play";
        }
    }
}
