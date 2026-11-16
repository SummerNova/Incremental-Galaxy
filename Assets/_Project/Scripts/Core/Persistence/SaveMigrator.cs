using System;
using System.Collections.Generic;

namespace IncrementalGalaxy.Core.Persistence
{
    /// <summary>
    /// Brings save text of any older version up to the current one, a version at a time.
    /// </summary>
    public sealed class SaveMigrator
    {
        private readonly Dictionary<int, ISaveMigration> _byVersion = new Dictionary<int, ISaveMigration>();
        private readonly int _currentVersion;

        public SaveMigrator(IEnumerable<ISaveMigration> migrations, int currentVersion)
        {
            _currentVersion = currentVersion;
            if (migrations == null)
            {
                return;
            }

            foreach (ISaveMigration migration in migrations)
            {
                if (_byVersion.ContainsKey(migration.FromVersion))
                {
                    throw new ArgumentException($"Two migrations start at version {migration.FromVersion}.", nameof(migrations));
                }

                _byVersion.Add(migration.FromVersion, migration);
            }
        }

        /// <summary>
        /// Upgrades the text to the current version. Returns false when the text can't be read, is
        /// from a newer build, or a step in the chain is missing.
        /// </summary>
        public bool TryUpgrade(string text, ISaveSerializer serializer, out string upgraded)
        {
            upgraded = text;
            if (!serializer.TryDeserialize(text, out SaveVersionProbe probe) || probe.Version <= 0)
            {
                return false;
            }

            int version = probe.Version;
            if (version > _currentVersion)
            {
                return false;
            }

            while (version < _currentVersion)
            {
                if (!_byVersion.TryGetValue(version, out ISaveMigration migration))
                {
                    return false;
                }

                upgraded = migration.Upgrade(upgraded, serializer);
                version++;
            }

            return true;
        }
    }
}
