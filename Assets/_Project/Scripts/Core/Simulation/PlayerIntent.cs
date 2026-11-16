using IncrementalGalaxy.Core.Common;

namespace IncrementalGalaxy.Core.Simulation
{
    /// <summary>
    /// What the player asked for during one simulation tick.
    /// </summary>
    public readonly struct PlayerIntent
    {
        /// <summary>Movement direction. Its length is the stick tilt, from 0 to 1.</summary>
        public readonly Vec2 Move;

        /// <summary>Aim direction from the player. Zero means "aim where I'm moving".</summary>
        public readonly Vec2 Aim;

        public readonly bool Dash;
        public readonly bool Surge;
        public readonly bool Shockwave;

        public PlayerIntent(Vec2 move, Vec2 aim, bool dash, bool surge, bool shockwave)
        {
            Move = move;
            Aim = aim;
            Dash = dash;
            Surge = surge;
            Shockwave = shockwave;
        }

        public static PlayerIntent None => new PlayerIntent(Vec2.Zero, Vec2.Zero, false, false, false);
    }
}
