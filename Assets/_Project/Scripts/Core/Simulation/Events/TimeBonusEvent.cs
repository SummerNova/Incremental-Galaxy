using IncrementalGalaxy.Core.Common;

namespace IncrementalGalaxy.Core.Simulation.Events
{
    /// <summary>
    /// Seconds were added to the run clock.
    /// </summary>
    public readonly struct TimeBonusEvent
    {
        public readonly Vec2 Position;
        public readonly float Seconds;

        public TimeBonusEvent(Vec2 position, float seconds)
        {
            Position = position;
            Seconds = seconds;
        }
    }
}
