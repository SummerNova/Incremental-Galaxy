using System;
using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Simulation.Events;
using IncrementalGalaxy.Core.Stats;

namespace IncrementalGalaxy.Core.Simulation.Systems
{
    /// <summary>
    /// Moves the player: input, the pull of bigger bodies, and ability activation.
    /// </summary>
    internal sealed class PlayerSystem
    {
        private const float InputEpsilon = 0.0001f;

        public void Update(SimContext ctx, in PlayerIntent input, float dt)
        {
            PlayerState player = ctx.Player;
            player.PreviousPosition = player.Position;
            if (!player.IsAlive)
            {
                return;
            }

            SimTuning tuning = ctx.Tuning;
            player.DashCooldownLeft = MathF.Max(0f, player.DashCooldownLeft - dt);
            player.SurgeCooldownLeft = MathF.Max(0f, player.SurgeCooldownLeft - dt);
            player.ShockwaveCooldownLeft = MathF.Max(0f, player.ShockwaveCooldownLeft - dt);
            player.InvulnerableTime = MathF.Max(0f, player.InvulnerableTime - dt);

            Vec2 move = input.Move.ClampLength(1f);
            Vec2 aim = ResolveAim(input, move, player.Facing);
            player.Facing = aim;

            StartAbilities(ctx, input, move, aim);

            if (player.SurgeTimeLeft > 0f)
            {
                // The surge follows the aim while it lasts, so the player can sweep it.
                player.SurgeDirection = aim;
                player.SurgeTimeLeft = MathF.Max(0f, player.SurgeTimeLeft - dt);
            }

            // Thrust is scaled so that drag settles the player at exactly its top speed.
            Vec2 acceleration = (move * (ctx.Stats.MoveSpeed * tuning.MoveDrag)) + HazardGravity(ctx);
            Vec2 velocity = (player.Velocity + (acceleration * dt)) / (1f + (tuning.MoveDrag * dt));
            if (player.DashTimeLeft > 0f)
            {
                velocity = player.DashDirection * tuning.DashSpeed;
                player.DashTimeLeft = MathF.Max(0f, player.DashTimeLeft - dt);
            }

            player.Velocity = velocity;
            player.Position += velocity * dt;

            // The rings follow the player softly, so they trail behind it while it moves.
            player.PreviousOrbitCenter = player.OrbitCenter;
            player.OrbitCenter = Vec2.Lerp(player.OrbitCenter, player.Position, MathUtil.SmoothingFactor(tuning.OrbitFollowRate, dt));
        }

        private static Vec2 ResolveAim(in PlayerIntent input, Vec2 move, Vec2 facing)
        {
            if (input.Aim.LengthSquared > InputEpsilon)
            {
                return input.Aim.Normalized;
            }

            return move.LengthSquared > InputEpsilon ? move.Normalized : facing;
        }

        private static void StartAbilities(SimContext ctx, in PlayerIntent input, Vec2 move, Vec2 aim)
        {
            PlayerState player = ctx.Player;
            if (input.Dash && ctx.Features.Has(FeatureId.Dash) && player.DashCooldownLeft <= 0f)
            {
                Vec2 direction = move.LengthSquared > InputEpsilon ? move.Normalized : aim;
                player.DashDirection = direction;
                player.DashTimeLeft = ctx.Tuning.DashDuration;
                player.DashCooldownLeft = ctx.Stats.DashCooldown;
                ctx.Events.Add(new AbilityEvent(AbilityId.Dash, player.Position, direction));
            }

            if (input.Surge && ctx.Features.Has(FeatureId.Surge) && player.SurgeCooldownLeft <= 0f)
            {
                player.SurgeDirection = aim;
                player.SurgeTimeLeft = ctx.Stats.SurgeDuration;
                player.SurgeCooldownLeft = ctx.Stats.SurgeCooldown;
                ctx.Events.Add(new AbilityEvent(AbilityId.Surge, player.Position, aim));
            }

            if (input.Shockwave && ctx.Features.Has(FeatureId.Shockwave) && player.ShockwaveCooldownLeft <= 0f)
            {
                player.ShockwaveCooldownLeft = ctx.Stats.ShockwaveCooldown;
                ctx.PendingShockwave = true;
                ctx.Events.Add(new AbilityEvent(AbilityId.Shockwave, player.Position, aim));
            }
        }

        /// <summary>
        /// The pull of every bigger body in range. It follows an inverse-square law from the body's
        /// surface, so it is gentle at a distance and strong up close.
        /// </summary>
        private static Vec2 HazardGravity(SimContext ctx)
        {
            SimTuning tuning = ctx.Tuning;
            BodyStore bodies = ctx.Bodies;
            Vec2 position = ctx.Player.Position;
            Vec2 total = Vec2.Zero;
            float strength = tuning.HazardSurfaceGravity * ctx.Stats.HazardPull;
            for (int i = 0; i < ctx.Hazards.Count; i++)
            {
                int index = ctx.Hazards[i];
                float radius = bodies.Rad[index];
                Vec2 offset = bodies.Pos[index] - position;
                float distance = offset.Length;
                if (distance > radius * tuning.HazardInfluence || distance < InputEpsilon)
                {
                    continue;
                }

                float ratio = radius / MathF.Max(distance, radius);
                total += offset * (strength * ratio * ratio / distance);
            }

            return total;
        }
    }
}
