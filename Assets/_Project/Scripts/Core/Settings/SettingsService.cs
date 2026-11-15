using System;
using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Persistence;

namespace IncrementalGalaxy.Core.Settings
{
    /// <summary>
    /// Holds the current settings, saves every change, and tells listeners so they can apply it.
    /// </summary>
    public sealed class SettingsService
    {
        private const string FileName = "settings.json";

        private readonly ISaveStorage _storage;
        private readonly ISaveSerializer _serializer;
        private readonly ILog _log;

        public SettingsService(ISaveStorage storage, ISaveSerializer serializer, ILog log)
        {
            _storage = storage ?? throw new ArgumentNullException(nameof(storage));
            _serializer = serializer ?? throw new ArgumentNullException(nameof(serializer));
            _log = log ?? throw new ArgumentNullException(nameof(log));
            Current = new SettingsData();
        }

        public SettingsData Current { get; private set; }

        public NumberNotation Notation => (NumberNotation)Current.Notation;

        /// <summary>Raised after the settings change, and once after loading.</summary>
        public event Action<SettingsData> Changed;

        /// <summary>Loads the saved settings, or keeps the defaults when there are none.</summary>
        public void Load()
        {
            if (_storage.TryRead(FileName, out string text) && _serializer.TryDeserialize(text, out SettingsData loaded) && loaded != null)
            {
                Current = Sanitize(loaded);
            }
            else if (_storage.Exists(FileName))
            {
                _log.Warn("The settings file was unreadable, so defaults are used.");
            }

            Changed?.Invoke(Current);
        }

        /// <summary>Changes the settings, saves them, and notifies listeners.</summary>
        public void Update(Action<SettingsData> change)
        {
            if (change == null)
            {
                throw new ArgumentNullException(nameof(change));
            }

            change(Current);
            Commit();
        }

        /// <summary>Puts everything except the rebound controls back to its default.</summary>
        public void ResetToDefaults()
        {
            Current = new SettingsData { BindingOverrides = Current.BindingOverrides };
            Commit();
        }

        private void Commit()
        {
            Current = Sanitize(Current);
            _storage.Write(FileName, _serializer.Serialize(Current));
            Changed?.Invoke(Current);
        }

        private static SettingsData Sanitize(SettingsData data)
        {
            data.Version = SettingsData.CurrentVersion;
            data.MasterVolume = MathUtil.Clamp01(data.MasterVolume);
            data.MusicVolume = MathUtil.Clamp01(data.MusicVolume);
            data.SfxVolume = MathUtil.Clamp01(data.SfxVolume);
            data.ScreenShake = MathUtil.Clamp01(data.ScreenShake);
            if (!Enum.IsDefined(typeof(NumberNotation), data.Notation))
            {
                data.Notation = (int)NumberNotation.Standard;
            }

            data.BindingOverrides ??= string.Empty;
            return data;
        }
    }
}
