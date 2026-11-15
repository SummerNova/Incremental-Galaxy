using System;

namespace IncrementalGalaxy.Core.Common
{
    /// <summary>
    /// The real system clock.
    /// </summary>
    public sealed class SystemTimeProvider : ITimeProvider
    {
        public DateTime UtcNow => DateTime.UtcNow;
    }
}
