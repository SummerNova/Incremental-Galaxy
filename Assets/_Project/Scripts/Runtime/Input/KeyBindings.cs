using System;
using System.Collections.Generic;
using UnityEngine.InputSystem;

namespace IncrementalGalaxy.Runtime.Input
{
    /// <summary>
    /// The player's rebindable controls: which exist, what each is bound to, and how to change
    /// one. Remapping is rated one of the best-value accessibility features (see Evidence A3).
    /// </summary>
    public sealed class KeyBindings : IDisposable
    {
        private const string EscapeKey = "<Keyboard>/escape";
        private const string GamepadCancel = "<Gamepad>/start";
        private const string KeyboardDevice = "<Keyboard>";
        private const string MouseDevice = "<Mouse>";
        private const string GamepadDevice = "<Gamepad>";

        private const char LastAsciiCharacter = (char)127;

        /// <summary>If nothing is pressed for this long, listening stops by itself.</summary>
        private const float ListenTimeoutSeconds = 8f;

        /// <summary>The wheel and pointer movement fire constantly, so they can never be a binding.</summary>
        private static readonly string[] ExcludedControls = { "<Mouse>/scroll", "<Mouse>/delta", "<Mouse>/position" };

        private readonly InputActionAsset _asset;
        private readonly List<BindingSlot> _slots = new List<BindingSlot>();
        private InputActionRebindingExtensions.RebindingOperation _operation;
        private BindingSlot _listening;

        public KeyBindings(InputActionAsset asset, InputAction move, InputAction dash, InputAction surge, InputAction shockwave, InputAction pause)
        {
            _asset = asset != null ? asset : throw new ArgumentNullException(nameof(asset));
            AddSlots("Move", move, false);
            AddSlots("Dash", dash, false);
            AddSlots("Gravity Surge", surge, false);
            AddSlots("Shockwave", shockwave, false);
            AddSlots("Pause", pause, true);
        }

        public IReadOnlyList<BindingSlot> Slots => _slots;

        /// <summary>The slot waiting for a key press, or null.</summary>
        public BindingSlot Listening => _listening;

        /// <summary>Raised after any binding changes, and when listening starts or stops.</summary>
        public event Action Changed;

        /// <summary>A short name for the control a slot is bound to, such as "Space" or "LMB".</summary>
        public string DisplayOf(BindingSlot slot)
        {
            return Display(slot.Action, slot.BindingIndex);
        }

        /// <summary>The name of whatever triggers an action on the keyboard and mouse, or on a controller.</summary>
        public string DisplayOf(InputAction action, bool gamepad)
        {
            string group = gamepad ? ControlGroups.Gamepad : ControlGroups.KeyboardMouse;
            for (int i = 0; i < action.bindings.Count; i++)
            {
                InputBinding binding = action.bindings[i];
                if (!binding.isComposite && !binding.isPartOfComposite && HasGroup(binding, group))
                {
                    return Display(action, i);
                }
            }

            return string.Empty;
        }

        /// <summary>Applies saved bindings. Text that can't be read leaves the defaults in place.</summary>
        public void Load(string json)
        {
            _asset.RemoveAllBindingOverrides();
            if (!string.IsNullOrWhiteSpace(json))
            {
                try
                {
                    _asset.LoadBindingOverridesFromJson(json);
                }
                catch (ArgumentException)
                {
                    _asset.RemoveAllBindingOverrides();
                }
            }

            Changed?.Invoke();
        }

        /// <summary>The player's changes, in the Input System's own format, for saving.</summary>
        public string ToJson()
        {
            return _asset.SaveBindingOverridesAsJson();
        }

        /// <summary>
        /// Waits for the player to press something, then binds the slot to it. If another slot
        /// on the same device already uses that control, the two swap, so no control is ever
        /// left with a shared or missing binding.
        /// </summary>
        public void StartRebind(BindingSlot slot)
        {
            if (slot == null)
            {
                throw new ArgumentNullException(nameof(slot));
            }

            CancelRebind();
            string previousPath = slot.Path;

            // The Input System refuses to rebind an action while it is live.
            slot.Action.Disable();
            InputActionRebindingExtensions.RebindingOperation operation = slot.Action.PerformInteractiveRebinding(slot.BindingIndex)
                .WithTimeout(ListenTimeoutSeconds)
                .OnComplete(_ => Finish(slot, previousPath, true))
                .OnCancel(_ => Finish(slot, previousPath, false));

            foreach (string excluded in ExcludedControls)
            {
                operation.WithControlsExcluding(excluded);
            }

            if (slot.IsGamepad)
            {
                operation.WithControlsHavingToMatchPath(GamepadDevice).WithCancelingThrough(GamepadCancel);
            }
            else
            {
                operation.WithControlsHavingToMatchPath(KeyboardDevice).WithControlsHavingToMatchPath(MouseDevice);
                if (!slot.CanBeEscape)
                {
                    operation.WithCancelingThrough(EscapeKey);
                }
            }

            _operation = operation;
            _listening = slot;
            Changed?.Invoke();
            operation.Start();
        }

        public void CancelRebind()
        {
            if (_operation != null)
            {
                _operation.Cancel();
            }
        }

        /// <summary>Puts every control back to its default.</summary>
        public void ResetAll()
        {
            CancelRebind();
            _asset.RemoveAllBindingOverrides();
            Changed?.Invoke();
        }

        public void Dispose()
        {
            if (_operation != null)
            {
                _operation.Dispose();
                _operation = null;
            }
        }

        /// <summary>
        /// Names a binding. Keys are normally named by the player's keyboard layout, so an
        /// AZERTY player sees their own letters. On a layout without Latin letters the key's
        /// position name is used instead ("W", not the local letter): that is how such keyboards
        /// are labelled for games, and it keeps the text reading in one direction.
        /// </summary>
        private static string Display(InputAction action, int bindingIndex)
        {
            string path = action.bindings[bindingIndex].effectivePath;
            if (path != null && path.StartsWith(KeyboardDevice, StringComparison.Ordinal) && !HasLatinKeyboard())
            {
                return InputControlPath.ToHumanReadableString(path, InputControlPath.HumanReadableStringOptions.OmitDevice);
            }

            return action.GetBindingDisplayString(bindingIndex, InputBinding.DisplayStringOptions.DontIncludeInteractions);
        }

        private static bool HasLatinKeyboard()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return true;
            }

            string letter = keyboard.aKey.displayName;
            return !string.IsNullOrEmpty(letter) && letter[0] <= LastAsciiCharacter;
        }

        private static bool HasGroup(InputBinding binding, string group)
        {
            return binding.groups != null && binding.groups.Contains(group);
        }

        private static string Capitalize(string text)
        {
            return string.IsNullOrEmpty(text) ? text : char.ToUpperInvariant(text[0]) + text.Substring(1);
        }

        private void AddSlots(string label, InputAction action, bool canBeEscape)
        {
            for (int i = 0; i < action.bindings.Count; i++)
            {
                InputBinding binding = action.bindings[i];
                if (binding.isComposite)
                {
                    continue;
                }

                bool gamepad = HasGroup(binding, ControlGroups.Gamepad);
                if (binding.isPartOfComposite)
                {
                    _slots.Add(new BindingSlot($"{label} {Capitalize(binding.name)}", action, i, gamepad, canBeEscape));
                }
                else if (action.type == InputActionType.Button && !(gamepad && canBeEscape))
                {
                    // Sticks stay as they are. So does the controller's pause button, because
                    // that button is what cancels a rebind on a controller.
                    _slots.Add(new BindingSlot(label, action, i, gamepad, canBeEscape));
                }
            }
        }

        private void Finish(BindingSlot slot, string previousPath, bool completed)
        {
            if (_operation != null)
            {
                _operation.Dispose();
                _operation = null;
            }

            _listening = null;
            if (completed)
            {
                SwapWithDuplicate(slot, previousPath);
            }

            slot.Action.Enable();
            Changed?.Invoke();
        }

        private void SwapWithDuplicate(BindingSlot changed, string previousPath)
        {
            string newPath = changed.Path;
            foreach (BindingSlot other in _slots)
            {
                if (other == changed || other.IsGamepad != changed.IsGamepad || !string.Equals(other.Path, newPath, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                other.Action.ApplyBindingOverride(other.BindingIndex, previousPath);
                return;
            }
        }
    }
}
