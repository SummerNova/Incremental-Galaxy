using IncrementalGalaxy.Core.Common;

namespace IncrementalGalaxy.Core.Simulation.Events
{
    /// <summary>
    /// The player used an ability.
    /// </summary>
    public readonly struct AbilityEvent
    {
        public readonly AbilityId Ability;
        public readonly Vec2 Position;
        public readonly Vec2 Direction;

        public AbilityEvent(AbilityId ability, Vec2 position, Vec2 direction)
        {
            Ability = ability;
            Position = position;
            Direction = direction;
        }
    }
}
