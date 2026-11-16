using System;
using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Definitions;

namespace IncrementalGalaxy.Core.Simulation.Systems
{
    /// <summary>
    /// Moves every body: free ones feel the player's pull and the pull of bigger bodies,
    /// captured ones follow their rings, moons circle their hosts, and absorbed ones sink into the player.
    /// </summary>
    internal sealed class BodySystem
    {
        private const float MinDistance = 0.0001f;
        private const float AbsorbSinkRate = 16f;
        private const float AbsorbShrinkRate = 9f;

        /// <summary>Small bodies fall into a bigger one once they are this deep inside it.</summary>
        private const float HazardSwallowDepth = 0.85f;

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
            SimTuning tuning = ctx.Tuning;
            float settle = MathUtil.SmoothingFactor(tuning.OrbitSettleRate, dt);
            float spring = MathUtil.SmoothingFactor(tuning.OrbitSpringRate, dt);
            float sink = MathUtil.SmoothingFactor(AbsorbSinkRate, dt);
            float shrink = MathUtil.SmoothingFactor(AbsorbShrinkRate, dt);

            for (int i = 0; i < bodies.Count; i++)
            {
                switch (bodies.Phase[i])
                {
                    case BodyPhase.Free:
                        UpdateFree(ctx, i, dt);
                        break;

                    case BodyPhase.Orbiting:
                        UpdateOrbiting(ctx, i, settle, spring, dt);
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

            // Moons move after every host has, so they circle where their host is now.
            for (int i = 0; i < bodies.Count; i++)
            {
                if (bodies.Phase[i] == BodyPhase.Moon)
                {
                    UpdateMoon(ctx, i, settle, dt);
                }
            }
        }

        /// <summary>
        /// Moves a body in the player's orbit toward its place on its ring. The rings trail the
        /// player, and the body is only sprung toward its place, so a sudden move can tear it away.
        /// </summary>
        private static void UpdateOrbiting(SimContext ctx, int index, float settle, float spring, float dt)
        {
            BodyStore bodies = ctx.Bodies;
            SimTuning tuning = ctx.Tuning;
            float ringRadius = OrbitRings.RingRadius(tuning, bodies.OrbitRing[index]);
            bodies.OrbitRadius[index] += (ringRadius - bodies.OrbitRadius[index]) * settle;

            // Kepler's third law: outer rings turn slower.
            float angularSpeed = tuning.OrbitAngularSpeed * MathF.Pow(tuning.FirstRingRadius / ringRadius, 1.5f);
            bodies.OrbitAngle[index] = MathUtil.WrapAngle(bodies.OrbitAngle[index] + (angularSpeed * dt));
            Vec2 target = ctx.Player.OrbitCenter + (Vec2.FromAngle(bodies.OrbitAngle[index]) * bodies.OrbitRadius[index]);
            Vec2 old = bodies.Pos[index];
            Vec2 position = Vec2.Lerp(old, target, spring);
            bodies.Pos[index] = position;
            bodies.Vel[index] = (position - old) / dt;

            if ((target - position).LengthSquared > tuning.OrbitBreakDistance * tuning.OrbitBreakDistance)
            {
                OrbitRings.Release(ctx, index);
                bodies.Phase[index] = BodyPhase.Free;
            }
        }

        /// <summary>Moves a moon around its host. A moon whose host has stopped existing flies free.</summary>
        private static void UpdateMoon(SimContext ctx, int index, float settle, float dt)
        {
            BodyStore bodies = ctx.Bodies;
            SimTuning tuning = ctx.Tuning;
            int host = bodies.Host[index];
            BodyPhase hostPhase = host == BodyStore.NoHost ? BodyPhase.Removed : bodies.Phase[host];
            if (hostPhase != BodyPhase.Orbiting && hostPhase != BodyPhase.Free)
            {
                OrbitRings.ReleaseMoon(ctx, index);
                bodies.Phase[index] = BodyPhase.Free;
                return;
            }

            float moonRadius = bodies.Rad[host] * tuning.MoonRingFactor;
            bodies.OrbitRadius[index] += (moonRadius - bodies.OrbitRadius[index]) * settle;
            bodies.OrbitAngle[index] = MathUtil.WrapAngle(bodies.OrbitAngle[index] + (tuning.MoonAngularSpeed * dt));
            Vec2 position = bodies.Pos[host] + (Vec2.FromAngle(bodies.OrbitAngle[index]) * bodies.OrbitRadius[index]);
            bodies.Vel[index] = (position - bodies.Pos[index]) / dt;
            bodies.Pos[index] = position;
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

            if (player.IsAlive && !isHazard && !isEjected)
            {
                Vec2 toPlayer = player.Position - position;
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

            if (!isHazard && ApplyHazards(ctx, index, radius, position, ref velocity, dt))
            {
                bodies.Phase[index] = BodyPhase.Removed;
                return;
            }

            bodies.Vel[index] = velocity;
            bodies.Pos[index] = position + (velocity * dt);
        }

        /// <summary>
        /// Pulls a small body toward nearby bigger ones. Returns true when one of them swallowed it.
        /// </summary>
        private static bool ApplyHazards(SimContext ctx, int index, float radius, Vec2 position, ref Vec2 velocity, float dt)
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

                Vec2 offset = bodies.Pos[hazard] - position;
                float distance = offset.Length;
                if (distance > hazardRadius * tuning.HazardInfluence || distance < MinDistance)
                {
                    continue;
                }

                if (distance < hazardRadius * HazardSwallowDepth)
                {
                    return true;
                }

                float ratio = hazardRadius / MathF.Max(distance, hazardRadius);
                velocity += offset * (tuning.HazardSurfaceGravity * HazardPullOnMatter * ratio * ratio * dt / distance);
            }

            return false;
        }
    }
}
