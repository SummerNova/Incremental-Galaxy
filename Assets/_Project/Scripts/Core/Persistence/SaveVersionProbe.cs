using System;

namespace IncrementalGalaxy.Core.Persistence
{
    /// <summary>
    /// Reads only the version number out of a save file of any age.
    /// </summary>
    [Serializable]
    public sealed class SaveVersionProbe
    {
        public int Version;
    }
}
