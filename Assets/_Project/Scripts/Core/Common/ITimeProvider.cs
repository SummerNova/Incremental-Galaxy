using System;

namespace IncrementalGalaxy.Core.Common
{
    /// <summary>
    /// The clock Core reads, so tests can control time.
    /// </summary>
    public interface ITimeProvider
    {
        DateTime UtcNow { get; }
    }
}
