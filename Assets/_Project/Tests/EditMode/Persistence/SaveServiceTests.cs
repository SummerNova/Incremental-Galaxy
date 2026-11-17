using System;
using System.Globalization;
using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Economy;
using IncrementalGalaxy.Core.Persistence;
using IncrementalGalaxy.Core.Session;
using IncrementalGalaxy.Runtime.Persistence;
using IncrementalGalaxy.Tests.EditMode.Support;
using NUnit.Framework;

namespace IncrementalGalaxy.Tests.EditMode.Persistence
{
    public sealed class SaveServiceTests
    {
        private static readonly DateTime Created = new DateTime(2026, 11, 16, 8, 0, 0, DateTimeKind.Utc);

        private InMemorySaveStorage _storage;
        private JsonSaveSerializer _serializer;
        private SaveService _service;
        private GameDefinition _definition;

        [SetUp]
        public void SetUp()
        {
            _storage = new InMemorySaveStorage();
            _serializer = new JsonSaveSerializer();
            _service = new SaveService(_storage, _serializer, new SaveMigrator(null, SaveData.CurrentVersion), new NullLog());
            _definition = TestGame.Create();
        }

        [Test]
        public void SaveThenLoad_AProfile_RoundTripsEveryField()
        {
            Profile profile = SampleProfile();

            _service.Save(1, SaveMapper.ToData(profile));
            Assert.That(_service.TryLoad(1, out SaveData loaded), Is.True);
            Profile restored = SaveMapper.ToProfile(loaded, _definition);

            Assert.That(restored.Wallet.Stardust, Is.EqualTo(1234.5d));
            Assert.That(restored.Wallet.Elements, Is.EqualTo(3d));
            Assert.That(restored.Tree.GetLevel("root"), Is.EqualTo(1));
            Assert.That(restored.Tree.GetLevel("reach"), Is.EqualTo(2));
            Assert.That(restored.BestStage, Is.EqualTo(2));
            Assert.That(restored.RunsPlayed, Is.EqualTo(17));
            Assert.That(restored.TotalPlaySeconds, Is.EqualTo(900d));
            Assert.That(restored.TotalStardustEarned, Is.EqualTo(5000d));
            Assert.That(restored.HasWon, Is.True);
            Assert.That(restored.CreatedUtc, Is.EqualTo(Created));
            Assert.That(restored.LastPlayedUtc, Is.EqualTo(Created.AddHours(2)));
        }

        [Test]
        public void SaveThenLoad_AProfile_KeepsTheLessonsItHasLearned()
        {
            Profile profile = SampleProfile();
            profile.Learn(Lessons.Capture);
            profile.Learn(Lessons.Danger);

            _service.Save(1, SaveMapper.ToData(profile));
            Assert.That(_service.TryLoad(1, out SaveData loaded), Is.True);
            Profile restored = SaveMapper.ToProfile(loaded, _definition);

            Assert.That(restored.HasLearned(Lessons.Capture), Is.True);
            Assert.That(restored.HasLearned(Lessons.Danger), Is.True);
            Assert.That(restored.HasLearned(Lessons.Rival), Is.False);
        }

        [Test]
        public void ToProfile_ALessonThisBuildDoesNotHave_IsDropped()
        {
            SaveData data = SaveMapper.ToData(SampleProfile());
            data.Lessons.Add("a_lesson_from_another_build");

            Profile restored = SaveMapper.ToProfile(data, _definition);

            Assert.That(restored.Learned, Is.Empty);
        }

        [Test]
        public void LessonsMigration_ASaveFromBeforeLessons_KeepsEverythingElse()
        {
            SaveData data = Upgraded(VersionOne(bestStage: 2, runsPlayed: 17));

            Assert.That(data.Version, Is.EqualTo(2));
            Assert.That(data.Stardust, Is.EqualTo(1234.5d));
            Assert.That(data.Elements, Is.EqualTo(3d));
            Assert.That(data.Nodes.Count, Is.EqualTo(1));
            Assert.That(data.Nodes[0].Id, Is.EqualTo("root"));
            Assert.That(data.BestStage, Is.EqualTo(2));
            Assert.That(data.RunsPlayed, Is.EqualTo(17));
            Assert.That(data.HasWon, Is.True);
        }

        [Test]
        public void LessonsMigration_ASaveThatHasPlayed_KnowsWhatTheOldBuildTaughtItAndNothingElse()
        {
            SaveData data = Upgraded(VersionOne(bestStage: 2, runsPlayed: 17));

            Assert.That(data.Lessons, Is.EquivalentTo(new[] { Lessons.Tree, Lessons.Elements }), "It has seen a results screen, and the card for a new stage.");
        }

        [Test]
        public void LessonsMigration_ASaveThatNeverPlayed_HasLearnedNothing()
        {
            SaveData data = Upgraded(VersionOne(bestStage: 0, runsPlayed: 0));

            Assert.That(data.Lessons, Is.Empty);
        }

        [Test]
        public void TryLoad_AnEmptySlot_ReturnsFalse()
        {
            Assert.That(_service.TryLoad(0, out SaveData data), Is.False);
            Assert.That(data, Is.Null);
            Assert.That(_service.GetSummary(0).Exists, Is.False);
        }

        [Test]
        public void TryLoad_WhenTheFileIsDamaged_FallsBackToTheBackup()
        {
            Profile profile = SampleProfile();
            _service.Save(0, SaveMapper.ToData(profile));
            profile.RunsPlayed = 18;
            _service.Save(0, SaveMapper.ToData(profile));
            _storage.Corrupt(SaveService.SlotFileName(0), "{ this is not json");

            Assert.That(_service.TryLoad(0, out SaveData loaded), Is.True);
            Assert.That(loaded.RunsPlayed, Is.EqualTo(17), "The backup holds the save from before the last write.");
        }

        [Test]
        public void TryLoad_ASaveFromANewerBuild_IsRefused()
        {
            SaveData future = SaveMapper.ToData(SampleProfile());
            future.Version = SaveData.CurrentVersion + 1;
            _storage.Write(SaveService.SlotFileName(0), _serializer.Serialize(future));

            Assert.That(_service.TryLoad(0, out _), Is.False);
        }

        [Test]
        public void DeleteThenRestore_ASlot_BringsTheSaveBack()
        {
            _service.Save(2, SaveMapper.ToData(SampleProfile()));

            _service.Delete(2);
            Assert.That(_service.Exists(2), Is.False);
            Assert.That(_service.TryLoad(2, out _), Is.False, "A deleted slot must not come back from its backup.");
            Assert.That(_service.GetSummary(2).CanRestore, Is.True);

            Assert.That(_service.TryRestore(2), Is.True);
            Assert.That(_service.TryLoad(2, out SaveData loaded), Is.True);
            Assert.That(loaded.RunsPlayed, Is.EqualTo(17));
        }

        [Test]
        public void FindMostRecentSlot_WithSeveralSaves_PicksTheLastPlayed()
        {
            Profile older = SampleProfile();
            Profile newer = SampleProfile();
            newer.LastPlayedUtc = Created.AddDays(1);
            _service.Save(0, SaveMapper.ToData(newer));
            _service.Save(2, SaveMapper.ToData(older));

            Assert.That(_service.FindMostRecentSlot(), Is.EqualTo(0));
        }

        [Test]
        public void FindMostRecentSlot_WithNoSaves_ReturnsMinusOne()
        {
            Assert.That(_service.FindMostRecentSlot(), Is.EqualTo(-1));
        }

        [Test]
        public void ToProfile_WithBrokenNumbers_ClampsThemToSafeValues()
        {
            SaveData data = new SaveData
            {
                Stardust = double.NaN,
                Elements = -5d,
                BestStage = 99,
                RunsPlayed = -1,
            };
            data.Nodes.Add(new SaveNodeLevel { Id = "reach", Level = 50 });
            data.Nodes.Add(new SaveNodeLevel { Id = "no-such-node", Level = 1 });
            data.Nodes.Add(null);

            Profile profile = SaveMapper.ToProfile(data, _definition);

            Assert.That(profile.Wallet.Stardust, Is.EqualTo(0d));
            Assert.That(profile.Wallet.Elements, Is.EqualTo(0d));
            Assert.That(profile.BestStage, Is.EqualTo(TestGame.StageCount - 1));
            Assert.That(profile.RunsPlayed, Is.EqualTo(0));
            Assert.That(profile.Tree.GetLevel("reach"), Is.EqualTo(3));
        }

        [Test]
        public void Migrator_WithAnOlderSave_UpgradesItOneVersionAtATime()
        {
            SaveMigrator migrator = new SaveMigrator(new ISaveMigration[] { new AddStardustMigration(1, 10d), new AddStardustMigration(2, 100d) }, 3);
            string text = _serializer.Serialize(new SaveData { Version = 1, Stardust = 1d });

            Assert.That(migrator.TryUpgrade(text, _serializer, out string upgraded), Is.True);
            Assert.That(_serializer.TryDeserialize(upgraded, out SaveData data), Is.True);
            Assert.That(data.Version, Is.EqualTo(3));
            Assert.That(data.Stardust, Is.EqualTo(111d), "Both steps ran, in order.");
        }

        [Test]
        public void Migrator_WithAMissingStep_Fails()
        {
            SaveMigrator migrator = new SaveMigrator(new ISaveMigration[] { new AddStardustMigration(2, 100d) }, 3);
            string text = _serializer.Serialize(new SaveData { Version = 1 });

            Assert.That(migrator.TryUpgrade(text, _serializer, out _), Is.False);
        }

        [Test]
        public void Migrator_WithTwoMigrationsFromOneVersion_Throws()
        {
            Assert.Throws<ArgumentException>(() =>
                new SaveMigrator(new ISaveMigration[] { new AddStardustMigration(1, 1d), new AddStardustMigration(1, 2d) }, 2));
        }

        private Profile SampleProfile()
        {
            Profile profile = new Profile(_definition.Tree, Created);
            profile.Wallet.Add(CurrencyType.Stardust, 1234.5d);
            profile.Wallet.Add(CurrencyType.Elements, 3d);
            profile.Tree.RestoreLevel("root", 1);
            profile.Tree.RestoreLevel("reach", 2);
            profile.BestStage = 2;
            profile.RunsPlayed = 17;
            profile.TotalPlaySeconds = 900d;
            profile.TotalStardustEarned = 5000d;
            profile.HasWon = true;
            profile.LastPlayedUtc = Created.AddHours(2);
            return profile;
        }

        /// <summary>What version 1 wrote: it knew nothing of lessons.</summary>
        private static string VersionOne(int bestStage, int runsPlayed)
        {
            return "{\"Version\":1,\"Stardust\":1234.5,\"Elements\":3.0,\"Nodes\":[{\"Id\":\"root\",\"Level\":1}],"
                + "\"BestStage\":" + bestStage.ToString(CultureInfo.InvariantCulture)
                + ",\"RunsPlayed\":" + runsPlayed.ToString(CultureInfo.InvariantCulture)
                + ",\"TotalPlaySeconds\":900.0,\"TotalStardustEarned\":5000.0,\"HasWon\":true,"
                + "\"CreatedUtcTicks\":1,\"LastPlayedUtcTicks\":2}";
        }

        private SaveData Upgraded(string versionOne)
        {
            SaveMigrator migrator = new SaveMigrator(new ISaveMigration[] { new LessonsMigration() }, 2);
            Assert.That(migrator.TryUpgrade(versionOne, _serializer, out string upgraded), Is.True);
            Assert.That(_serializer.TryDeserialize(upgraded, out SaveData data), Is.True);
            return data;
        }

        /// <summary>A stand-in migration: bumps the version and adds stardust, so the order of steps shows.</summary>
        private sealed class AddStardustMigration : ISaveMigration
        {
            private readonly double _amount;

            public AddStardustMigration(int fromVersion, double amount)
            {
                FromVersion = fromVersion;
                _amount = amount;
            }

            public int FromVersion { get; }

            public string Upgrade(string text, ISaveSerializer serializer)
            {
                serializer.TryDeserialize(text, out SaveData data);
                data.Version = FromVersion + 1;
                data.Stardust += _amount;
                return serializer.Serialize(data);
            }
        }
    }
}
