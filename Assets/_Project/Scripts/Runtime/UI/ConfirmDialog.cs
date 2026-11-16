using System;
using UnityEngine.UIElements;

namespace IncrementalGalaxy.Runtime.UI
{
    /// <summary>
    /// A yes-or-no question on top of everything else. Focus starts on the safe answer.
    /// </summary>
    public sealed class ConfirmDialog : ScreenView
    {
        private readonly Label _title;
        private readonly Label _message;
        private readonly Button _confirm;
        private readonly Button _cancel;
        private Action _onConfirm;
        private Action _onClosed;

        public ConfirmDialog()
            : base("dialog")
        {
            _title = Ui.Text(string.Empty, "panel__title");
            _message = Ui.Text(string.Empty, "dialog__message");
            _confirm = Ui.Action("Yes", Confirm, "button--danger");
            _cancel = Ui.Action("Cancel", Cancel, "button--primary");
            Add(Ui.Box("dialog__panel").With(
                _title,
                _message,
                Ui.Box("dialog__buttons").With(_cancel, _confirm)));
        }

        protected override Focusable DefaultFocus => _cancel;

        /// <param name="onConfirm">Runs when the player agrees.</param>
        /// <param name="onClosed">Runs when the dialog closes, whatever the answer. Use it to give focus back.</param>
        public void Ask(string title, string message, string confirmText, Action onConfirm, Action onClosed = null)
        {
            _title.text = title;
            _message.text = message;
            _confirm.text = confirmText;
            _onConfirm = onConfirm;
            _onClosed = onClosed;
            Show();
        }

        /// <summary>Closes the dialog as if the player had declined.</summary>
        public void Cancel()
        {
            if (IsShown)
            {
                Close();
            }
        }

        private void Confirm()
        {
            Action action = _onConfirm;
            Close();
            action?.Invoke();
        }

        private void Close()
        {
            Action closed = _onClosed;
            _onConfirm = null;
            _onClosed = null;
            Hide();
            closed?.Invoke();
        }
    }
}
