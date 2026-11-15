namespace IncrementalGalaxy.Core.Persistence
{
    /// <summary>
    /// Where save files live. Names are plain file names without a folder.
    /// </summary>
    public interface ISaveStorage
    {
        bool Exists(string name);

        bool TryRead(string name, out string contents);

        /// <summary>
        /// Replaces the file in one step, so a crash can't leave it half-written, and keeps the
        /// previous contents as a backup.
        /// </summary>
        void Write(string name, string contents);

        /// <summary>Reads the contents the file had before its last write.</summary>
        bool TryReadBackup(string name, out string contents);

        /// <summary>Moves the file aside instead of destroying it, so a delete can be undone.</summary>
        void MoveToTrash(string name);

        bool ExistsInTrash(string name);

        /// <summary>Puts a trashed file back. Returns false when there is nothing to restore.</summary>
        bool TryRestoreFromTrash(string name);
    }
}
