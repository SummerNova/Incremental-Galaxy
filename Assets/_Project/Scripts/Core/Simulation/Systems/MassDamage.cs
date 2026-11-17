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
        /// <summary>Guards against a body type with no density.</summary>
        private const float MinDensity = 0.01f;
        private const float MinDirection = 0.0001f;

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
        /// Takes a fraction of the player's mass off in a collision in which the two bodies met
        /// at "speed". The lost mass sprays out from the point of impact to both sides, across
        /// the line of the hit ("normal"). Returns the fraction actually lost, which is less
        /// when the player is close to the start of its stage.
        /// </summary>
        public static double Lose(SimContext ctx, double fraction, Vec2 impact, Vec2 normal, float speed)
        {
            PlayerState player = ctx.Player;
            if (fraction <= 0d || player.Mass <= 0d)
            {
                return 0d;
            }

            // It comes first out of what the player has just taken in, then off the player itself,
            // which never drops below the mass it entered its stage with.
            double fromGain = Math.Min(fraction, Math.Max(0d, ctx.PendingMassGain));
            double room = Math.Max(0d, ((player.Mass * (1d - ctx.PendingMassLoss)) - player.StageStartMass) / player.Mass);
            double fromBody = Math.Min(fraction - fromGain, room);
            double lost = fromGain + fromBody;
            if (lost <= 0d)
            {
                return 0d;
            }

            ctx.PendingMassGain -= fromGain;
            ctx.PendingMassLoss += fromBody;

            // The player's area is 1, so a fraction of its mass is that much area of fragments.
            int type = Fragments.PlayerFragmentType(ctx);
            BodyTypeDef typeDef = ctx.Definition.BodyTypes[type];
            float area = (float)(lost / Math.Max(MinDensity, typeDef.Density));
            Fragments.EjectSideways(ctx, impact, player.Velocity, area, type, normal, true);

            // The way out of the player where it was struck: the impact sits on its surface.
            Vec2 outward = impact - player.Position;
            outward = outward.LengthSquared > MinDirection ? outward.Normalized : Vec2.Right;
            ctx.Events.Add(new ShatterEvent(impact, 1f, type, outward, false, ShatterKind.Impact, speed, area));
            return lost;
        }
    }
}
