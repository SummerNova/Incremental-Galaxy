using System;
using IncrementalGalaxy.Core.Settings;
using IncrementalGalaxy.Runtime.Rendering;
using IncrementalGalaxy.Runtime.UI;
using UnityEngine;

namespace IncrementalGalaxy.Runtime.App
{
    /// <summary>
    /// Makes the player's settings take effect: volume, display mode, and the comfort options
    /// that tone down camera and screen effects.
    /// </summary>
    public sealed class SettingsApplier : IDisposable
    {
        private const int WindowedWidth = 1280;
        private const int WindowedHeight = 720;

        /// <summary>With VSync off the game would otherwise render thousands of frames a second for nothing.</summary>
        private const int FrameRateWithoutVSync = 240;
        private const int FrameRateFromDisplay = -1;

        private readonly SettingsService _settings;
        private readonly CameraRig _camera;
        private readonly BackdropRenderer _backdrop;
        private readonly FloatingTextLayer _floating;
        private bool? _appliedFullscreen;

        public SettingsApplier(SettingsService settings, CameraRig camera, BackdropRenderer backdrop, FloatingTextLayer floating)
        {
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
            _camera = camera;
            _backdrop = backdrop;
            _floating = floating ?? throw new ArgumentNullException(nameof(floating));
            _settings.Changed += Apply;
            Apply(_settings.Current);
        }

        public void Dispose()
        {
            _settings.Changed -= Apply;
        }

        private void Apply(SettingsData data)
        {
            AudioListener.volume = data.MasterVolume;
            _camera.ShakeScale = data.ScreenShake;
            _camera.ReducedMotion = data.ReducedMotion;
            _backdrop.IsAnimated = !data.ReducedMotion;
            _floating.IsEnabled = data.FloatingNumbers;

            // In the editor these would change the project's own settings instead of a window.
            if (Application.isEditor)
            {
                return;
            }

            QualitySettings.vSyncCount = data.VSync ? 1 : 0;
            Application.targetFrameRate = data.VSync ? FrameRateFromDisplay : FrameRateWithoutVSync;

            // Only on a real change: setting the resolution again would undo a window the player resized.
            if (_appliedFullscreen != data.Fullscreen)
            {
                _appliedFullscreen = data.Fullscreen;
                if (data.Fullscreen)
                {
                    Screen.SetResolution(Display.main.systemWidth, Display.main.systemHeight, FullScreenMode.FullScreenWindow);
                }
                else
                {
                    Screen.SetResolution(WindowedWidth, WindowedHeight, FullScreenMode.Windowed);
                }
            }
        }
    }
}
