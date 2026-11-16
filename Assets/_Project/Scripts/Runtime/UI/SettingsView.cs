using System;
using System.Collections.Generic;
using IncrementalGalaxy.Core.Settings;
using IncrementalGalaxy.Runtime.Input;
using UnityEngine;
using UnityEngine.UIElements;

namespace IncrementalGalaxy.Runtime.UI
{
    /// <summary>
    /// The settings screen: sound, display, comfort and controls. The options offered are the
    /// ones accessibility guidelines ask for as a baseline: separate volumes, remapping, a
    /// screen shake amount rather than a switch, and a way to turn off floating numbers
    /// (see Evidence A2, A3 and A9).
    /// </summary>
    public sealed class SettingsView : ScreenView
    {
        private const float VolumeStep = 0.1f;
        private const long UnblockDelayMs = 250;

        private static readonly string[] NotationNames = { "Short (12.3K)", "Scientific (1.23e4)" };

        private readonly List<Action<SettingsData>> _refreshers = new List<Action<SettingsData>>();
        private readonly List<KeyValuePair<BindingSlot, SettingRow>> _bindingRows = new List<KeyValuePair<BindingSlot, SettingRow>>();
        private readonly VisualElement _keyboardRows;
        private readonly VisualElement _gamepadRows;
        private readonly Button _back;
        private bool _inputBlocked;

        public SettingsView()
            : base("settings")
        {
            _keyboardRows = Ui.Box("settings__rows");
            _gamepadRows = Ui.Box("settings__rows");
            _back = Ui.Action("Back", () => BackClicked?.Invoke(), "button--primary");

            VisualElement general = Ui.Box("settings__column").With(
                Ui.Text("Sound", "settings__heading"),
                Stepper("Master volume", d => d.MasterVolume, (d, v) => d.MasterVolume = v),
                Stepper("Music", d => d.MusicVolume, (d, v) => d.MusicVolume = v),
                Stepper("Effects", d => d.SfxVolume, (d, v) => d.SfxVolume = v),
                Ui.Text("This prototype has no sound yet. The sliders are ready for it.", "panel__note"),
                Ui.Text("Display", "settings__heading"),
                Toggle("Fullscreen", d => d.Fullscreen, (d, v) => d.Fullscreen = v),
                Toggle("VSync", d => d.VSync, (d, v) => d.VSync = v),
                Ui.Text("Comfort", "settings__heading"),
                Stepper("Screen shake", d => d.ScreenShake, (d, v) => d.ScreenShake = v),
                Toggle("Reduced motion", d => d.ReducedMotion, (d, v) => d.ReducedMotion = v),
                Toggle("Floating numbers", d => d.FloatingNumbers, (d, v) => d.FloatingNumbers = v),
                Choice("Number format", NotationNames, d => d.Notation, (d, v) => d.Notation = v),
                Toggle("Pause when the window loses focus", d => d.PauseWhenUnfocused, (d, v) => d.PauseWhenUnfocused = v));

            VisualElement controls = Ui.Box("settings__column").With(
                Ui.Text("Keyboard and mouse", "settings__heading"),
                _keyboardRows,
                Ui.Text("Controller", "settings__heading"),
                _gamepadRows,
                Ui.Text("The left stick moves, the right stick aims, and Start pauses.", "panel__note"));

            Add(Ui.Box("settings__panel").With(
                Ui.Text("Settings", "panel__title"),
                Ui.Box("settings__columns").With(general, controls),
                Ui.Box("dialog__buttons").With(
                    Ui.Action("Reset Controls", () => ResetControlsClicked?.Invoke(), "button--quiet"),
                    Ui.Action("Reset Settings", () => ResetSettingsClicked?.Invoke(), "button--quiet"),
                    _back)));

            RegisterCallback<NavigationMoveEvent>(BlockWhileListening, TrickleDown.TrickleDown);
            RegisterCallback<NavigationSubmitEvent>(BlockWhileListening, TrickleDown.TrickleDown);
            RegisterCallback<NavigationCancelEvent>(BlockWhileListening, TrickleDown.TrickleDown);
            RegisterCallback<PointerDownEvent>(BlockWhileListening, TrickleDown.TrickleDown);
        }

        /// <summary>Raised with the change the player asked for. The listener applies and saves it.</summary>
        public event Action<Action<SettingsData>> Edited;

        public event Action<BindingSlot> RebindClicked;

        public event Action ResetControlsClicked;

        public event Action ResetSettingsClicked;

        public event Action BackClicked;

        protected override Focusable DefaultFocus => _back;

        /// <summary>Shows the current value of every setting.</summary>
        public void Refresh(SettingsData data)
        {
            foreach (Action<SettingsData> refresher in _refreshers)
            {
                refresher(data);
            }
        }

        /// <summary>Builds one row per rebindable control.</summary>
        public void SetBindings(IReadOnlyList<BindingSlot> slots)
        {
            _keyboardRows.Clear();
            _gamepadRows.Clear();
            _bindingRows.Clear();
            foreach (BindingSlot slot in slots)
            {
                BindingSlot captured = slot;
                SettingRow row = new SettingRow(slot.Label, false);
                row.Activated += () => RebindClicked?.Invoke(captured);
                _bindingRows.Add(new KeyValuePair<BindingSlot, SettingRow>(slot, row));
                (slot.IsGamepad ? _gamepadRows : _keyboardRows).Add(row);
            }
        }

        /// <summary>Shows what each control is bound to, and which one is waiting for a press.</summary>
        public void RefreshBindings(Func<BindingSlot, string> display, BindingSlot listening)
        {
            foreach (KeyValuePair<BindingSlot, SettingRow> pair in _bindingRows)
            {
                bool waiting = pair.Key == listening;
                pair.Value.SetWaiting(waiting);
                pair.Value.SetValue(waiting ? (pair.Key.IsGamepad ? "Press a button..." : "Press a key...") : display(pair.Key));
            }

            if (listening != null)
            {
                _inputBlocked = true;
            }
            else if (_inputBlocked)
            {
                // The press that finished the rebind may still be on its way to the UI. Without
                // this short wait it would also act as a click on the focused row.
                schedule.Execute(() => _inputBlocked = false).ExecuteLater(UnblockDelayMs);
            }
        }

        private static string Percent(float fraction)
        {
            int percent = Mathf.RoundToInt(fraction * 100f);
            return percent <= 0 ? "Off" : percent + "%";
        }

        private SettingRow Stepper(string label, Func<SettingsData, float> get, Action<SettingsData, float> set)
        {
            SettingRow row = new SettingRow(label, true);
            row.Stepped += direction => Edited?.Invoke(d =>
            {
                float stepped = Mathf.Round((get(d) + (direction * VolumeStep)) / VolumeStep) * VolumeStep;
                set(d, Mathf.Clamp01(stepped));
            });
            _refreshers.Add(d => row.SetValue(Percent(get(d))));
            return row;
        }

        private SettingRow Toggle(string label, Func<SettingsData, bool> get, Action<SettingsData, bool> set)
        {
            SettingRow row = new SettingRow(label, false);
            Action flip = () => Edited?.Invoke(d => set(d, !get(d)));
            row.Activated += flip;
            row.Stepped += _ => flip();
            _refreshers.Add(d =>
            {
                row.SetValue(get(d) ? "On" : "Off");
                row.EnableInClassList("row--off", !get(d));
            });
            return row;
        }

        private SettingRow Choice(string label, string[] names, Func<SettingsData, int> get, Action<SettingsData, int> set)
        {
            SettingRow row = new SettingRow(label, false);
            Action<int> cycle = direction => Edited?.Invoke(d => set(d, ((get(d) + direction) % names.Length + names.Length) % names.Length));
            row.Activated += () => cycle(1);
            row.Stepped += cycle;
            _refreshers.Add(d => row.SetValue(names[Mathf.Clamp(get(d), 0, names.Length - 1)]));
            return row;
        }

        private void BlockWhileListening(EventBase evt)
        {
            if (!_inputBlocked)
            {
                return;
            }

            evt.StopImmediatePropagation();
            focusController?.IgnoreEvent(evt);
        }
    }
}
