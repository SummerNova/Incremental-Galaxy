using System;
using UnityEngine.UIElements;

namespace IncrementalGalaxy.Runtime.UI
{
    /// <summary>
    /// One line of the settings screen: a name on the left and its value on the right. The
    /// whole row takes focus, so a controller or keyboard changes the value with left and
    /// right, or with confirm, and never has to land on a small button first.
    /// </summary>
    public sealed class SettingRow : VisualElement
    {
        private readonly Label _value;

        /// <param name="label">The setting's name.</param>
        /// <param name="hasSteps">True to show minus and plus buttons for the mouse.</param>
        public SettingRow(string label, bool hasSteps)
        {
            AddToClassList("row");
            focusable = true;

            _value = Ui.Text(string.Empty, "row__value");
            VisualElement control = Ui.Box("row__control");
            if (hasSteps)
            {
                control.Add(StepButton("-", -1));
                control.Add(_value);
                control.Add(StepButton("+", 1));
            }
            else
            {
                control.Add(_value);
            }

            Add(Ui.Text(label, "row__label"));
            Add(control);

            RegisterCallback<ClickEvent>(OnClick);
            RegisterCallback<NavigationSubmitEvent>(OnSubmit);
            RegisterCallback<NavigationMoveEvent>(OnMove);
        }

        /// <summary>Raised when the row is clicked or confirmed.</summary>
        public event Action Activated;

        /// <summary>Raised with -1 or +1 when the player steps the value down or up.</summary>
        public event Action<int> Stepped;

        public void SetValue(string text)
        {
            _value.text = text;
        }

        /// <summary>Marks the row as waiting for input, such as a key press for a rebind.</summary>
        public void SetWaiting(bool waiting)
        {
            EnableInClassList("row--waiting", waiting);
        }

        private Button StepButton(string text, int direction)
        {
            Button button = new Button(() => Stepped?.Invoke(direction)) { text = text, focusable = false };
            button.RemoveFromClassList(Button.ussClassName);
            button.AddToClassList("row__step");
            return button;
        }

        private void OnClick(ClickEvent evt)
        {
            // The step buttons handle their own clicks.
            if (!(evt.target is Button))
            {
                Activated?.Invoke();
            }
        }

        private void OnSubmit(NavigationSubmitEvent evt)
        {
            Activated?.Invoke();
            evt.StopPropagation();
        }

        private void OnMove(NavigationMoveEvent evt)
        {
            int direction = evt.direction == NavigationMoveEvent.Direction.Left ? -1 : (evt.direction == NavigationMoveEvent.Direction.Right ? 1 : 0);

            // A row with nothing to step, such as a key binding, lets left and right move the focus.
            if (direction == 0 || Stepped == null)
            {
                return;
            }

            Stepped?.Invoke(direction);

            // Left and right change the value here, so they must not also move the focus away.
            evt.StopPropagation();
            focusController?.IgnoreEvent(evt);
        }
    }
}
