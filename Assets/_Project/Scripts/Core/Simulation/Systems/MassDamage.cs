using System;
using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Simulation.Events;

namespace IncrementalGalaxy.Core.Simulation.Systems
{
    /// <summary>
    /// Breaks mass off the player. The lost mass flies off as fragments the player can win back,
    /// and the player never drops below the mass it entered its stage with, so it never loses a stage.
    /// </summary>
    internal static class MassDamage
    {
        /// <summary>
        /// How risky absorbing a body of this radius by touch is: 0 at the safe size or below,
        /// rising to 1 at the absorb limit.
        /// </summary>
        public static float TouchRisk(SimContext ctx, float radius)
        {
            float safe = ctx.Tuning.SafeAbsorbRatio;
            float limit = ctx.Stats.AbsorbRatio;
            if (radius <= safe || limit <= safe)
            {
                return 0f;
            }

            return MathUtil.Clamp01((radius - safe) / (limit - safe));
        }

        /// <summary>
        /// Takes a fraction of the player's mass off. Returns the fraction actually lost, which is
        /// less when the player is close to the start of its stage.
        /// </summary>
        public static double Lose(SimContext ctx, double fraction, Vec2 direction)
        {
            PlayerState player = ctx.Player;
            if (fraction <= 0d || player.Mass <= 0d)
            {
                return 0d;
            }

            double massAfterPending = player.Mass * (1d + ctx.PendingMassGain);
            double room = Math.Max(0d, (massAfterPending - player.StageStartMass) / player.Mass);
            double lost = Math.Min(fraction, room);
            if (lost <= 0d)
            {
                return 0d;
            }

            ctx.PendingMassGain -= lost;

            // The player's area is 1, so a fraction of its mass is that much area of fragments.
            int type = Fragments.PlayerFragmentType(ctx);
            BodyTypeDef typeDef = ctx.Definition.BodyTypes[type];
            float area = (float)(lost / Math.Max(0.01f, typeDef.Density));
            Fragments.Eject(ctx, player.Position, 1f, player.Velocity, area, type, direction, false, true);
            ctx.Events.Add(new ShatterEvent(player.Position, 1f, type, direction, false));
            return lost;
        }
    }
}
