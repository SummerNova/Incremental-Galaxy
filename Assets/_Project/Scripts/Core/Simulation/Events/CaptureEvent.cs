using IncrementalGalaxy.Core.Common;

namespace IncrementalGalaxy.Core.Simulation.Events
{
    /// <summary>
    /// A body was captured into the player's orbit.
    /// </summary>
    public readonly struct CaptureEvent
    {
        public readonly Vec2 Position;
        public readonly float Radius;
        public readonly int Type;

        /// <summary>Stardust per second the body earns, before the player's multipliers.</summary>
        public readonly double Value;

        public CaptureEvent(Vec2 position, float radius, int type, double value)
        {
            Position = position;
            Radius = radius;
            Type = type;
            Value = value;
        }
    }
}
