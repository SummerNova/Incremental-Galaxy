using IncrementalGalaxy.Core.Common;

namespace IncrementalGalaxy.Core.Simulation.Events
{
    /// <summary>
    /// A rival or bigger body touched one of the player's bodies and carried it off as a moon
    /// of its own. The body still exists, and can be won back.
    /// </summary>
    public readonly struct MoonLostEvent
    {
        public readonly Vec2 Position;
        public readonly float Radius;
        public readonly int Type;

        public MoonLostEvent(Vec2 position, float radius, int type)
        {
            Position = position;
            Radius = radius;
            Type = type;
        }
    }
}
