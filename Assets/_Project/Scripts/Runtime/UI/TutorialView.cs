using System;
using UnityEngine.UIElements;

namespace IncrementalGalaxy.Runtime.UI
{
    /// <summary>
    /// A card that explains something the player has just unlocked. It sits over everything but
    /// dialogs, and stays until the player dismisses it.
    /// </summary>
    public sealed class TutorialView : ScreenView
    {
        private readonly Label _kicker;
        private readonly Label _title;
        private readonly Label _body;
        private readonly Label _hint;
        private readonly Button _dismiss;

        public TutorialView()
            : base("tutorial")
        {
            _kicker = Ui.Text(string.Empty, "tutorial__kicker");
            _title = Ui.Text(string.Empty, "tutorial__title");
            _body = Ui.Text(string.Empty, "tutorial__body");
            _hint = Ui.Text(string.Empty, "tutorial__hint");
            _dismiss = Ui.Action("Got it", () => DismissClicked?.Invoke(), "button--primary");
            Add(Ui.Box("tutorial__panel").With(
                _kicker,
                _title,
                _body,
                _hint,
                Ui.Box("dialog__buttons").With(_dismiss)));
        }

        public event Action DismissClicked;

        protected override Focusable DefaultFocus => _dismiss;

        public void Present(in TutorialCard card)
        {
            _kicker.text = card.Kicker;
            _title.text = card.Title;
            _body.text = card.Body;
            _hint.text = card.Hint;
            _hint.SetShown(!string.IsNullOrEmpty(card.Hint));
            if (IsShown)
            {
                _dismiss.Focus();
            }
        }
    }
}
