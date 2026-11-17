using IncrementalGalaxy.Core.Common;

namespace IncrementalGalaxy.Core.Simulation.Events
{
    /// <summary>
    /// A body lost pieces, or broke apart completely.
    /// </summary>
    public readonly struct ShatterEvent
    {
        /// <summary>Where it broke: the point of impact, or the body's middle for a blast or a split.</summary>
        public readonly Vec2 Position;

        /// <summary>The body's radius before it broke.</summary>
        public readonly float Radius;

        public readonly int Type;

        /// <summary>
        /// For an impact, the way out of the body at the point it was struck. For a blast, the
        /// way the pieces were thrown. For a split, the line the two halves part along.
        /// </summary>
        public readonly Vec2 Direction;

        /// <summary>True when nothing of the body is left.</summary>
        public readonly bool Destroyed;

        public readonly ShatterKind Kind;

        /// <summary>How fast the two bodies of an impact met. 0 for a blast or a split.</summary>
        public readonly float Speed;

        /// <summary>The area that broke off, in player areas.</summary>
        public readonly float Broken;

        public ShatterEvent(Vec2 position, float radius, int type, Vec2 direction, bool destroyed, ShatterKind kind, float speed, float broken)
        {
            Position = position;
            Radius = radius;
            Type = type;
            Direction = direction;
            Destroyed = destroyed;
            Kind = kind;
            Speed = speed;
            Broken = broken;
        }
    }
}
