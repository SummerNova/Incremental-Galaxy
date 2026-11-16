using System;

namespace IncrementalGalaxy.Core.Persistence
{
    /// <summary>
    /// One owned skill node in a save file, by its stable id.
    /// </summary>
    [Serializable]
    public sealed class SaveNodeLevel
    {
        public string Id;
        public int Level;
    }
}
