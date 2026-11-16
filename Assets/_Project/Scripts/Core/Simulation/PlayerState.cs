using IncrementalGalaxy.Core.Common;

namespace IncrementalGalaxy.Core.Simulation
{
    /// <summary>
    /// The player's body during a run. Its radius is always 1: when it grows, the world shrinks instead.
    /// </summary>
    public sealed class PlayerState
    {
        public Vec2 Position { get; internal set; }

        public Vec2 PreviousPosition { get; internal set; }

        public Vec2 Velocity { get; internal set; }

        /// <summary>The centre of the orbit rings. It trails the player, so the rings lag behind while it moves.</summary>
        public Vec2 OrbitCenter { get; internal set; }

        /// <summary>The ring centre one tick ago, for views to interpolate from.</summary>
        public Vec2 PreviousOrbitCenter { get; internal set; }

        /// <summary>The direction the player last moved or aimed in.</summary>
        public Vec2 Facing { get; internal set; } = Vec2.Right;

        /// <summary>Mass since the run began, where 1 is the starting asteroid.</summary>
        public double Mass { get; internal set; } = 1d;

        /// <summary>The mass the player had when it entered its current stage.</summary>
        public double StageStartMass { get; internal set; } = 1d;

        /// <summary>Natural log of how many times the player's radius has grown this run. Views zoom by it.</summary>
        public double LogScale { get; internal set; }

        /// <summary>Index of the current growth stage.</summary>
        public int Stage { get; internal set; }

        public bool IsAlive { get; internal set; } = true;

        /// <summary>Seconds left during which bigger bodies can't destroy the player.</summary>
        public float InvulnerableTime { get; internal set; }

        public int ShieldCharges { get; internal set; }

        public float DashCooldownLeft { get; internal set; }

        public float DashTimeLeft { get; internal set; }

        public Vec2 DashDirection { get; internal set; }

        public float SurgeCooldownLeft { get; internal set; }

        public float SurgeTimeLeft { get; internal set; }

        public Vec2 SurgeDirection { get; internal set; }

        public float ShockwaveCooldownLeft { get; internal set; }

        public bool IsDashing => DashTimeLeft > 0f;

        public bool IsSurging => SurgeTimeLeft > 0f;
    }
}
