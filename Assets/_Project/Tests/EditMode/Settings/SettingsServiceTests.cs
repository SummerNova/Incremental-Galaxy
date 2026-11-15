using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Settings;
using IncrementalGalaxy.Runtime.Persistence;
using IncrementalGalaxy.Tests.EditMode.Support;
using NUnit.Framework;

namespace IncrementalGalaxy.Tests.EditMode.Settings
{
    public sealed class SettingsServiceTests
    {
        private InMemorySaveStorage _storage;
        private SettingsService _settings;

        [SetUp]
        public void SetUp()
        {
            _storage = new InMemorySaveStorage();
            _settings = NewService();
        }

        [Test]
        public void Load_WithNoFile_KeepsDefaultsAndNotifies()
        {
            int notified = 0;
            _settings.Changed += _ => notified++;

            _settings.Load();

            Assert.That(notified, Is.EqualTo(1));
            Assert.That(_settings.Current.MasterVolume, Is.EqualTo(1f));
            Assert.That(_settings.Current.ScreenShake, Is.EqualTo(1f));
            Assert.That(_settings.Current.FloatingNumbers, Is.True);
            Assert.That(_settings.Notation, Is.EqualTo(NumberNotation.Standard));
        }

        [Test]
        public void Update_SavesAtOnce_SoANewSessionSeesTheChange()
        {
            _settings.Update(settings =>
            {
                settings.MusicVolume = 0.25f;
                settings.ReducedMotion = true;
                settings.BindingOverrides = "bindings";
            });

            SettingsService next = NewService();
            next.Load();

            Assert.That(next.Current.MusicVolume, Is.EqualTo(0.25f));
            Assert.That(next.Current.ReducedMotion, Is.True);
            Assert.That(next.Current.BindingOverrides, Is.EqualTo("bindings"));
        }

        [Test]
        public void Update_WithOutOfRangeValues_ClampsThem()
        {
            _settings.Update(settings =>
            {
                settings.MasterVolume = 7f;
                settings.ScreenShake = -1f;
                settings.Notation = 42;
                settings.BindingOverrides = null;
            });

            Assert.That(_settings.Current.MasterVolume, Is.EqualTo(1f));
            Assert.That(_settings.Current.ScreenShake, Is.EqualTo(0f));
            Assert.That(_settings.Notation, Is.EqualTo(NumberNotation.Standard));
            Assert.That(_settings.Current.BindingOverrides, Is.EqualTo(string.Empty));
        }

        [Test]
        public void ResetToDefaults_KeepsTheReboundControls()
        {
            _settings.Update(settings =>
            {
                settings.SfxVolume = 0.1f;
                settings.BindingOverrides = "bindings";
            });

            _settings.ResetToDefaults();

            Assert.That(_settings.Current.SfxVolume, Is.EqualTo(1f));
            Assert.That(_settings.Current.BindingOverrides, Is.EqualTo("bindings"));
        }

        [Test]
        public void Load_WithADamagedFile_FallsBackToDefaults()
        {
            _storage.Write("settings.json", "not json at all");

            _settings.Load();

            Assert.That(_settings.Current.MasterVolume, Is.EqualTo(1f));
        }

        private SettingsService NewService()
        {
            return new SettingsService(_storage, new JsonSaveSerializer(), new NullLog());
        }
    }
}
