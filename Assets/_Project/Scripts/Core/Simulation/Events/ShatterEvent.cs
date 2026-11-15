using IncrementalGalaxy.Core.Common;

namespace IncrementalGalaxy.Core.Simulation.Events
{
    /// <summary>
    /// A body lost pieces, or broke apart completely.
    /// </summary>
    public readonly struct ShatterEvent
    {
        public readonly Vec2 Position;
        public readonly float Radius;
        public readonly int Type;
        public readonly Vec2 Direction;

        /// <summary>True when nothing of the body is left.</summary>
        public readonly bool Destroyed;

        public ShatterEvent(Vec2 position, float radius, int type, Vec2 direction, bool destroyed)
        {
            Position = position;
            Radius = radius;
            Type = type;
            Direction = direction;
            Destroyed = destroyed;
        }
    }
}
