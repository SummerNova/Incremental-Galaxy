using System;
using System.Text;
using IncrementalGalaxy.Runtime.Input;

namespace IncrementalGalaxy.Runtime.App
{
    /// <summary>
    /// The names of the controls to show on screen. They follow the device the player last
    /// used and any rebinding, so a prompt never names a key the player isn't using
    /// (see Evidence A3).
    /// </summary>
    public sealed class ControlHints : IDisposable
    {
        private const string StickMove = "Left stick";

        /// <summary>The order players say the movement keys in.</summary>
        private static readonly string[] MoveOrder = { "up", "left", "down", "right" };

        private readonly InputReader _input;
        private readonly KeyBindings _bindings;

        public ControlHints(InputReader input, KeyBindings bindings)
        {
            _input = input != null ? input : throw new ArgumentNullException(nameof(input));
            _bindings = bindings ?? throw new ArgumentNullException(nameof(bindings));
            _input.DeviceChanged += OnDeviceChanged;
            _bindings.Changed += Rebuild;
            Rebuild();
        }

        public string Move { get; private set; }

        public string Dash { get; private set; }

        public string Surge { get; private set; }

        public string Shockwave { get; private set; }

        /// <summary>Raised when any of the names change.</summary>
        public event Action Changed;

        public void Dispose()
        {
            _input.DeviceChanged -= OnDeviceChanged;
            _bindings.Changed -= Rebuild;
        }

        private void OnDeviceChanged(bool gamepad)
        {
            Rebuild();
        }

        private void Rebuild()
        {
            bool gamepad = _input.IsUsingGamepad;
            Move = gamepad ? StickMove : KeyboardMove();
            Dash = _bindings.DisplayOf(_input.DashAction, gamepad);
            Surge = _bindings.DisplayOf(_input.SurgeAction, gamepad);
            Shockwave = _bindings.DisplayOf(_input.ShockwaveAction, gamepad);
            Changed?.Invoke();
        }

        /// <summary>The four movement keys as one word, such as "WASD", or "Up/Left/Down/Right" for longer names.</summary>
        private string KeyboardMove()
        {
            StringBuilder compact = new StringBuilder();
            StringBuilder spaced = new StringBuilder();
            bool allSingle = true;
            foreach (string direction in MoveOrder)
            {
                foreach (BindingSlot slot in _bindings.Slots)
                {
                    if (slot.IsGamepad || slot.Action != _input.MoveAction
                        || !string.Equals(slot.Action.bindings[slot.BindingIndex].name, direction, StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    string key = _bindings.DisplayOf(slot);
                    allSingle &= key.Length == 1;
                    compact.Append(key);
                    if (spaced.Length > 0)
                    {
                        spaced.Append('/');
                    }

                    spaced.Append(key);
                }
            }

            return allSingle ? compact.ToString() : spaced.ToString();
        }
    }
}
