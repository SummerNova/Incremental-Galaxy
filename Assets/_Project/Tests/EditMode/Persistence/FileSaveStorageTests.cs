using System;
using System.IO;
using IncrementalGalaxy.Runtime.Persistence;
using NUnit.Framework;

namespace IncrementalGalaxy.Tests.EditMode.Persistence
{
    public sealed class FileSaveStorageTests
    {
        private const string FileName = "slot1.json";

        private string _directory;
        private FileSaveStorage _storage;

        [SetUp]
        public void SetUp()
        {
            _directory = Path.Combine(Path.GetTempPath(), "IncrementalGalaxyTests", Guid.NewGuid().ToString("N"));
            _storage = new FileSaveStorage(_directory);
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(_directory))
            {
                Directory.Delete(_directory, true);
            }
        }

        [Test]
        public void Write_ThenRead_ReturnsTheSameText()
        {
            _storage.Write(FileName, "first");

            Assert.That(_storage.Exists(FileName), Is.True);
            Assert.That(_storage.TryRead(FileName, out string contents), Is.True);
            Assert.That(contents, Is.EqualTo("first"));
            Assert.That(File.Exists(Path.Combine(_directory, FileName + ".tmp")), Is.False, "No temporary file is left behind.");
        }

        [Test]
        public void Write_OverAnExistingFile_KeepsThePreviousTextAsBackup()
        {
            _storage.Write(FileName, "first");
            _storage.Write(FileName, "second");

            Assert.That(_storage.TryRead(FileName, out string contents), Is.True);
            Assert.That(contents, Is.EqualTo("second"));
            Assert.That(_storage.TryReadBackup(FileName, out string backup), Is.True);
            Assert.That(backup, Is.EqualTo("first"));
        }

        [Test]
        public void TryRead_AMissingFile_ReturnsFalse()
        {
            Assert.That(_storage.TryRead("missing.json", out string contents), Is.False);
            Assert.That(contents, Is.Null);
            Assert.That(_storage.TryReadBackup("missing.json", out _), Is.False);
        }

        [Test]
        public void MoveToTrash_ThenRestore_BringsTheFileBack()
        {
            _storage.Write(FileName, "first");
            _storage.Write(FileName, "second");

            _storage.MoveToTrash(FileName);

            Assert.That(_storage.Exists(FileName), Is.False);
            Assert.That(_storage.TryReadBackup(FileName, out _), Is.False, "The backup must not survive a delete.");
            Assert.That(_storage.ExistsInTrash(FileName), Is.True);

            Assert.That(_storage.TryRestoreFromTrash(FileName), Is.True);
            Assert.That(_storage.TryRead(FileName, out string contents), Is.True);
            Assert.That(contents, Is.EqualTo("second"));
            Assert.That(_storage.ExistsInTrash(FileName), Is.False);
        }

        [Test]
        public void TryRestoreFromTrash_WhenANewFileExists_LeavesItAlone()
        {
            _storage.Write(FileName, "old");
            _storage.MoveToTrash(FileName);
            _storage.Write(FileName, "new");

            Assert.That(_storage.TryRestoreFromTrash(FileName), Is.False);
            Assert.That(_storage.TryRead(FileName, out string contents), Is.True);
            Assert.That(contents, Is.EqualTo("new"));
        }
    }
}
