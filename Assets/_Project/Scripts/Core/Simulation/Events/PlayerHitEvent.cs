using IncrementalGalaxy.Core.Common;

namespace IncrementalGalaxy.Core.Simulation.Events
{
    /// <summary>
    /// A bigger body hit the player.
    /// </summary>
    public readonly struct PlayerHitEvent
    {
        public readonly Vec2 Position;

        /// <summary>The type of the body that hit.</summary>
        public readonly int Type;

        /// <summary>Seconds the hit took off the clock. Zero when a shield absorbed it.</summary>
        public readonly float TimeLost;

        /// <summary>The share of its mass the player lost, from 0 to 1. Zero when a shield absorbed it.</summary>
        public readonly double MassLost;

        /// <summary>True when the hit emptied the clock and ended the run.</summary>
        public readonly bool Destroyed;

        public PlayerHitEvent(Vec2 position, int type, float timeLost, double massLost, bool destroyed)
        {
            Position = position;
            Type = type;
            TimeLost = timeLost;
            MassLost = massLost;
            Destroyed = destroyed;
        }
    }
}
