using System;
using System.IO;
using IncrementalGalaxy.Core.Persistence;

namespace IncrementalGalaxy.Runtime.Persistence
{
    /// <summary>
    /// Keeps save files in one folder on disk. Every write goes to a temporary file first and is
    /// then swapped in, so a crash mid-write can't destroy a save. The previous version stays
    /// next to it as a backup.
    /// </summary>
    public sealed class FileSaveStorage : ISaveStorage
    {
        private const string TempSuffix = ".tmp";
        private const string BackupSuffix = ".bak";
        private const string TrashSuffix = ".deleted";

        private readonly string _directory;

        public FileSaveStorage(string directory)
        {
            if (string.IsNullOrWhiteSpace(directory))
            {
                throw new ArgumentException("A save folder is required.", nameof(directory));
            }

            _directory = directory;
            Directory.CreateDirectory(_directory);
        }

        public bool Exists(string name)
        {
            return File.Exists(PathOf(name));
        }

        public bool TryRead(string name, out string contents)
        {
            return TryReadFile(PathOf(name), out contents);
        }

        public void Write(string name, string contents)
        {
            string path = PathOf(name);
            string temp = path + TempSuffix;
            File.WriteAllText(temp, contents);
            if (File.Exists(path))
            {
                File.Replace(temp, path, path + BackupSuffix);
            }
            else
            {
                File.Move(temp, path);
            }
        }

        public bool TryReadBackup(string name, out string contents)
        {
            return TryReadFile(PathOf(name) + BackupSuffix, out contents);
        }

        public void MoveToTrash(string name)
        {
            string path = PathOf(name);
            if (!File.Exists(path))
            {
                return;
            }

            string trash = path + TrashSuffix;
            File.Delete(trash);
            File.Move(path, trash);

            // The backup goes too. Otherwise the slot would quietly come back from it.
            File.Delete(path + BackupSuffix);
        }

        public bool ExistsInTrash(string name)
        {
            return File.Exists(PathOf(name) + TrashSuffix);
        }

        public bool TryRestoreFromTrash(string name)
        {
            string path = PathOf(name);
            string trash = path + TrashSuffix;
            if (!File.Exists(trash) || File.Exists(path))
            {
                return false;
            }

            File.Move(trash, path);
            return true;
        }

        private static bool TryReadFile(string path, out string contents)
        {
            contents = null;
            try
            {
                if (!File.Exists(path))
                {
                    return false;
                }

                contents = File.ReadAllText(path);
                return true;
            }
            catch (IOException)
            {
                return false;
            }
            catch (UnauthorizedAccessException)
            {
                return false;
            }
        }

        private string PathOf(string name)
        {
            return Path.Combine(_directory, name);
        }
    }
}
