using System;
using IncrementalGalaxy.Core.Settings;
using IncrementalGalaxy.Runtime.Input;
using IncrementalGalaxy.Runtime.UI;

namespace IncrementalGalaxy.Runtime.App
{
    /// <summary>
    /// Connects the settings screen to the settings service and the key bindings. Every change
    /// is applied and saved at once, so there is no Apply button to forget.
    /// </summary>
    public sealed class SettingsPresenter : IDisposable
    {
        private readonly SettingsView _view;
        private readonly SettingsService _settings;
        private readonly KeyBindings _bindings;
        private readonly ConfirmDialog _dialog;

        public SettingsPresenter(SettingsView view, SettingsService settings, KeyBindings bindings, ConfirmDialog dialog)
        {
            _view = view ?? throw new ArgumentNullException(nameof(view));
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
            _bindings = bindings ?? throw new ArgumentNullException(nameof(bindings));
            _dialog = dialog ?? throw new ArgumentNullException(nameof(dialog));

            _view.SetBindings(_bindings.Slots);
            _view.Edited += OnEdited;
            _view.RebindClicked += OnRebindClicked;
            _view.ResetControlsClicked += OnResetControlsClicked;
            _view.ResetSettingsClicked += OnResetSettingsClicked;
            _settings.Changed += _view.Refresh;
            _bindings.Changed += OnBindingsChanged;

            _view.Refresh(_settings.Current);
            _view.RefreshBindings(_bindings.DisplayOf, _bindings.Listening);
        }

        /// <summary>True while a control is waiting for the player to press something.</summary>
        public bool IsListening => _bindings.Listening != null;

        public void CancelListening()
        {
            _bindings.CancelRebind();
        }

        public void Dispose()
        {
            _view.Edited -= OnEdited;
            _view.RebindClicked -= OnRebindClicked;
            _view.ResetControlsClicked -= OnResetControlsClicked;
            _view.ResetSettingsClicked -= OnResetSettingsClicked;
            _settings.Changed -= _view.Refresh;
            _bindings.Changed -= OnBindingsChanged;
        }

        private void OnEdited(Action<SettingsData> change)
        {
            _settings.Update(change);
        }

        private void OnRebindClicked(BindingSlot slot)
        {
            _bindings.StartRebind(slot);
        }

        private void OnResetControlsClicked()
        {
            _dialog.Ask("Reset controls?", "Every key and button goes back to its default.", "Reset", _bindings.ResetAll, _view.RestoreFocus);
        }

        private void OnResetSettingsClicked()
        {
            _dialog.Ask("Reset settings?", "Sound, display and comfort options go back to their defaults. Controls are kept.", "Reset", _settings.ResetToDefaults, _view.RestoreFocus);
        }

        private void OnBindingsChanged()
        {
            _view.RefreshBindings(_bindings.DisplayOf, _bindings.Listening);
            if (_bindings.Listening != null)
            {
                return;
            }

            string json = _bindings.ToJson();
            if (json != _settings.Current.BindingOverrides)
            {
                _settings.Update(data => data.BindingOverrides = json);
            }
        }
    }
}
