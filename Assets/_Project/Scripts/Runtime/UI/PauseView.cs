using System;
using UnityEngine.UIElements;

namespace IncrementalGalaxy.Runtime.UI
{
    /// <summary>
    /// The pause menu. A real pause is the most asked-for missing feature in comparable games.
    /// </summary>
    public sealed class PauseView : ScreenView
    {
        private readonly Button _resume;

        public PauseView()
            : base("pause")
        {
            _resume = Ui.Action("Resume", () => ResumeClicked?.Invoke(), "button--primary");
            Add(Ui.Box("pause__panel").With(
                Ui.Text("Paused", "panel__title"),
                _resume,
                Ui.Action("How It Works", () => GuideClicked?.Invoke()),
                Ui.Action("Settings", () => SettingsClicked?.Invoke()),
                Ui.Action("End Run", () => EndRunClicked?.Invoke()),
                Ui.Text("Ending a run keeps everything it earned.", "panel__note"),
                Ui.Action("Main Menu", () => MenuClicked?.Invoke(), "button--quiet")));
        }

        public event Action ResumeClicked;

        public event Action GuideClicked;

        public event Action SettingsClicked;

        public event Action EndRunClicked;

        public event Action MenuClicked;

        protected override Focusable DefaultFocus => _resume;
    }
}
