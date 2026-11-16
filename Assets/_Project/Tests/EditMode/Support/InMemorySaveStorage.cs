using System.Collections.Generic;
using IncrementalGalaxy.Core.Persistence;

namespace IncrementalGalaxy.Tests.EditMode.Support
{
    /// <summary>
    /// Save storage that lives in memory, with the same backup and trash behaviour as the real one.
    /// </summary>
    internal sealed class InMemorySaveStorage : ISaveStorage
    {
        private readonly Dictionary<string, string> _files = new Dictionary<string, string>();
        private readonly Dictionary<string, string> _backups = new Dictionary<string, string>();
        private readonly Dictionary<string, string> _trash = new Dictionary<string, string>();

        public int WriteCount { get; private set; }

        public bool Exists(string name)
        {
            return _files.ContainsKey(name);
        }

        public bool TryRead(string name, out string contents)
        {
            return _files.TryGetValue(name, out contents);
        }

        public void Write(string name, string contents)
        {
            if (_files.TryGetValue(name, out string previous))
            {
                _backups[name] = previous;
            }

            _files[name] = contents;
            WriteCount++;
        }

        public bool TryReadBackup(string name, out string contents)
        {
            return _backups.TryGetValue(name, out contents);
        }

        public void MoveToTrash(string name)
        {
            if (!_files.TryGetValue(name, out string contents))
            {
                return;
            }

            _trash[name] = contents;
            _files.Remove(name);
            _backups.Remove(name);
        }

        public bool ExistsInTrash(string name)
        {
            return _trash.ContainsKey(name);
        }

        public bool TryRestoreFromTrash(string name)
        {
            if (_files.ContainsKey(name) || !_trash.TryGetValue(name, out string contents))
            {
                return false;
            }

            _files[name] = contents;
            _trash.Remove(name);
            return true;
        }

        /// <summary>Overwrites a file without making a backup, to simulate a damaged save.</summary>
        public void Corrupt(string name, string contents)
        {
            _files[name] = contents;
        }
    }
}
