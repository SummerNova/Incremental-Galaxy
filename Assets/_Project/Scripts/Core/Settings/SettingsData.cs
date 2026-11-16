using System;

namespace IncrementalGalaxy.Core.Settings
{
    /// <summary>
    /// The player's settings, shared by every save slot. A plain data object: its public fields
    /// are what gets written to disk.
    /// </summary>
    [Serializable]
    public sealed class SettingsData
    {
        public const int CurrentVersion = 1;

        public int Version = CurrentVersion;

        // Audio, each from 0 to 1.
        public float MasterVolume = 1f;
        public float MusicVolume = 0.8f;
        public float SfxVolume = 1f;

        // Video.
        public bool Fullscreen = true;
        public bool VSync = true;

        // Comfort.
        /// <summary>Screen shake strength, from 0 (off) to 1.</summary>
        public float ScreenShake = 1f;

        /// <summary>Stills the drifting background and softens camera zoom effects.</summary>
        public bool ReducedMotion;

        public bool FloatingNumbers = true;

        /// <summary>A value of <see cref="NumberNotation"/>.</summary>
        public int Notation;

        public bool PauseWhenUnfocused = true;

        /// <summary>The player's rebound controls, in the Input System's own format.</summary>
        public string BindingOverrides = string.Empty;

        public SettingsData Clone()
        {
            return (SettingsData)MemberwiseClone();
        }
    }
}
