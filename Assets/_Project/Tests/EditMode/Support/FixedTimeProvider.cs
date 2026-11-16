using System;
using IncrementalGalaxy.Core.Common;

namespace IncrementalGalaxy.Tests.EditMode.Support
{
    /// <summary>
    /// A clock tests can set.
    /// </summary>
    internal sealed class FixedTimeProvider : ITimeProvider
    {
        public FixedTimeProvider(DateTime utcNow)
        {
            UtcNow = utcNow;
        }

        public DateTime UtcNow { get; set; }
    }
}
