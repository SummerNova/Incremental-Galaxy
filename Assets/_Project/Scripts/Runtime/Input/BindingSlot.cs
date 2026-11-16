using System;
using UnityEngine.InputSystem;

namespace IncrementalGalaxy.Runtime.Input
{
    /// <summary>
    /// One control the player can rebind: a single binding of a single action.
    /// </summary>
    public sealed class BindingSlot
    {
        public BindingSlot(string label, InputAction action, int bindingIndex, bool isGamepad, bool canBeEscape)
        {
            Label = label;
            Action = action ?? throw new ArgumentNullException(nameof(action));
            BindingIndex = bindingIndex;
            IsGamepad = isGamepad;
            CanBeEscape = canBeEscape;
        }

        /// <summary>What the control does, in the player's words.</summary>
        public string Label { get; }

        public InputAction Action { get; }

        public int BindingIndex { get; }

        /// <summary>True for a controller binding, false for keyboard and mouse.</summary>
        public bool IsGamepad { get; }

        /// <summary>
        /// True when Escape is a valid key for this control. For every other control Escape
        /// cancels the rebind instead.
        /// </summary>
        public bool CanBeEscape { get; }

        /// <summary>The control this slot is bound to right now, as an Input System path.</summary>
        public string Path => Action.bindings[BindingIndex].effectivePath;
    }
}
