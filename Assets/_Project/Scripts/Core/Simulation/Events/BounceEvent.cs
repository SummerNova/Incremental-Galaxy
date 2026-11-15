using IncrementalGalaxy.Core.Common;

namespace IncrementalGalaxy.Core.Simulation.Events
{
    /// <summary>
    /// The player bounced off a body.
    /// </summary>
    public readonly struct BounceEvent
    {
        public readonly Vec2 Position;

        /// <summary>Closing speed at impact, in radii per second.</summary>
        public readonly float Impact;

        public BounceEvent(Vec2 position, float impact)
        {
            Position = position;
            Impact = impact;
        }
    }
}
