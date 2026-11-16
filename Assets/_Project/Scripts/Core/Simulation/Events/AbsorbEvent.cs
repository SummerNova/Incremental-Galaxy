using IncrementalGalaxy.Core.Common;

namespace IncrementalGalaxy.Core.Simulation.Events
{
    /// <summary>
    /// The player absorbed a body.
    /// </summary>
    public readonly struct AbsorbEvent
    {
        public readonly Vec2 Position;
        public readonly float Radius;
        public readonly int Type;

        /// <summary>The fraction of its own mass the player gained.</summary>
        public readonly float MassGain;

        public AbsorbEvent(Vec2 position, float radius, int type, float massGain)
        {
            Position = position;
            Radius = radius;
            Type = type;
            MassGain = massGain;
        }
    }
}
