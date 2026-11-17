using IncrementalGalaxy.Core.Common;

namespace IncrementalGalaxy.Core.Simulation.Events
{
    /// <summary>
    /// A body that had been taken from the player's system is back in it.
    /// </summary>
    public readonly struct MoonReturnedEvent
    {
        public readonly Vec2 Position;
        public readonly float Radius;
        public readonly int Type;

        public MoonReturnedEvent(Vec2 position, float radius, int type)
        {
            Position = position;
            Radius = radius;
            Type = type;
        }
    }
}
