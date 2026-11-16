namespace IncrementalGalaxy.Core.Persistence
{
    /// <summary>
    /// Turns data objects into text and back. Core can't use Unity's JSON, so Runtime supplies this.
    /// </summary>
    public interface ISaveSerializer
    {
        string Serialize<T>(T data)
            where T : class;

        /// <summary>Returns false, without throwing, when the text is empty or malformed.</summary>
        bool TryDeserialize<T>(string text, out T data)
            where T : class;
    }
}
