namespace IncrementalGalaxy.Core.Persistence
{
    /// <summary>
    /// Upgrades save text by exactly one version.
    /// </summary>
    public interface ISaveMigration
    {
        /// <summary>The version this migration reads. It writes FromVersion + 1.</summary>
        int FromVersion { get; }

        string Upgrade(string text, ISaveSerializer serializer);
    }
}
