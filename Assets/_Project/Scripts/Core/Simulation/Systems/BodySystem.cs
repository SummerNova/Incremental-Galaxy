using System;
using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Definitions;

namespace IncrementalGalaxy.Core.Simulation.Systems
{
    /// <summary>
    /// Moves every body: free ones feel the player's pull and the pull of bigger bodies,
    /// and absorbed ones sink into the player. Orbits and moons are moved by <see cref="OrbitMotionSystem"/>.
    /// </summary>
    internal sealed class BodySystem
    {
        private const float MinDistance = 0.0001f;
        private const float AbsorbSinkRate = 16f;
        private const float AbsorbShrinkRate = 9f;

        /// <summary>A bigger body only pulls on things this much smaller than itself.</summary>
        private const float HazardPreyRatio = 0.5f;

        /// <summary>The share of its normal strength a bigger body's pull has on loose matter.</summary>
        private const float HazardPullOnMatter = 0.35f;

        /// <summary>The least pull, as a fraction, a rival feels inside a gravity surge.</summary>
        private const float SurgeHeavyPullFloor = 0.55f;

        public void Update(SimContext ctx, float dt)
        {
            BodyStore bodies = ctx.Bodies;
            PlayerState player = ctx.Player;
            float sink = MathUtil.SmoothingFactor(AbsorbSinkRate, dt);
            float shrink = MathUtil.SmoothingFactor(AbsorbShrinkRate, dt);

            // Bodies in the player's orbit, and moons, are moved by the orbit layout system.
            for (int i = 0; i < bodies.Count; i++)
            {
                switch (bodies.Phase[i])
                {
                    case BodyPhase.Free:
                        UpdateFree(ctx, i, dt);
                        break;

                    case BodyPhase.Absorbing:
                        bodies.Timer[i] -= dt;
                        bodies.Pos[i] = Vec2.Lerp(bodies.Pos[i], player.Position, sink);
                        bodies.Rad[i] *= 1f - shrink;
                        if (bodies.Timer[i] <= 0f)
                        {
                            bodies.Phase[i] = BodyPhase.Removed;
                        }

                        break;
                }
            }
        }

        private static void UpdateFree(SimContext ctx, int index, float dt)
        {
            BodyStore bodies = ctx.Bodies;
            PlayerState player = ctx.Player;
            SimTuning tuning = ctx.Tuning;
            ResolvedStats stats = ctx.Stats;
            float radius = bodies.Rad[index];
            Vec2 position = bodies.Pos[index];
            Vec2 velocity = bodies.Vel[index];
            bool isHazard = radius >= tuning.HazardMinRatio;

            // Mass just broken off the player flies clear before the pull can take it back.
            bool isEjected = bodies.Timer[index] > 0f;
            if (isEjected)
            {
                bodies.Timer[index] = MathF.Max(0f, bodies.Timer[index] - dt);
            }

            // A body taken from the player and flying free again is only the player's to fetch for a while.
            if (bodies.Lost[index] > 0f)
            {
                bodies.Lost[index] = MathF.Max(0f, bodies.Lost[index] - dt);
            }

            // Most bodies are far outside the pull, so they are ruled out before any square root.
            Vec2 toPlayer = player.Position - position;
            float furthestPull = stats.GravityReach * (player.IsSurging ? MathF.Max(1f, tuning.SurgeReachMultiplier) : 1f);
            bool isInPull = toPlayer.LengthSquared < furthestPull * furthestPull;
            if (player.IsAlive && !isHazard && !isEjected && isInPull)
            {
                float distance = toPlayer.Length;
                float reach = stats.GravityReach;
                float pull = stats.GravityPull;
                bool inSurge = false;
                if (player.IsSurging && distance > MinDistance)
                {
                    float cosHalfAngle = MathF.Cos(tuning.SurgeHalfAngleDegrees * (MathF.PI / 180f));
                    Vec2 toBody = toPlayer * (-1f / distance);
                    if (Vec2.Dot(toBody, player.SurgeDirection) >= cosHalfAngle)
                    {
                        inSurge = true;
                        reach *= tuning.SurgeReachMultiplier;
                        pull *= tuning.SurgePullMultiplier;
                    }
                }

                if (distance < reach && distance > MinDistance)
                {
                    // 1 at the player's surface, falling to 0 at the edge of its reach.
                    float closeness = MathUtil.Clamp01((reach - distance) / MathF.Max(reach - 1f, MinDistance));
                    float weight = MathF.Pow(closeness, tuning.PullFalloffPower);
                    float resistance = 1f;
                    if (radius > stats.AbsorbRatio)
                    {
                        // Bodies too big to absorb barely move, unless a surge drags them.
                        resistance = MathF.Max(tuning.HeavyPullFloor, stats.AbsorbRatio / radius);
                        if (inSurge)
                        {
                            resistance = MathF.Max(resistance, SurgeHeavyPullFloor);
                        }
                    }

                    velocity += toPlayer * (pull * weight * resistance * dt / distance);

                    // Drag against the player's own motion makes matter fall in instead of whipping past.
                    Vec2 relative = velocity - player.Velocity;
                    relative /= 1f + (tuning.FieldDrag * weight * resistance * dt);
                    velocity = player.Velocity + relative;
                }
            }

            // A stray of the player's is left to drift clear of what held it, so it can be fetched.
            if (!isHazard && bodies.Lost[index] <= 0f)
            {
                ApplyHazards(ctx, index, radius, position, ref velocity, dt);
            }

            bodies.Vel[index] = velocity;
            bodies.Pos[index] = position + (velocity * dt);
        }

        /// <summary>
        /// Pulls a small body toward nearby bigger ones. Swallowing it is the forager system's job.
        /// </summary>
        private static void ApplyHazards(SimContext ctx, int index, float radius, Vec2 position, ref Vec2 velocity, float dt)
        {
            BodyStore bodies = ctx.Bodies;
            SimTuning tuning = ctx.Tuning;
            for (int h = 0; h < ctx.Hazards.Count; h++)
            {
                int hazard = ctx.Hazards[h];
                if (hazard == index)
                {
                    continue;
                }

                float hazardRadius = bodies.Rad[hazard];
                if (radius > hazardRadius * HazardPreyRatio)
                {
                    continue;
                }

                // Most bodies are outside a bigger body's pull, so they are ruled out before any square root.
                Vec2 offset = bodies.Pos[hazard] - position;
                float influence = hazardRadius * tuning.HazardInfluence;
                float distanceSquared = offset.LengthSquared;
                if (distanceSquared > influence * influence || distanceSquared < MinDistance * MinDistance)
                {
                    continue;
                }

                float distance = MathF.Sqrt(distanceSquared);
                float ratio = hazardRadius / MathF.Max(distance, hazardRadius);
                velocity += offset * (tuning.HazardSurfaceGravity * HazardPullOnMatter * ratio * ratio * dt / distance);
            }
        }
    }
}
