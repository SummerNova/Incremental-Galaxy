using System;
using System.Collections.Generic;
using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Definitions;

namespace IncrementalGalaxy.Core.Simulation.Systems
{
    /// <summary>
    /// Moves every orbiting body by real orbital physics around its parent: the player for bodies
    /// in its orbit, a host body for moons of moons. Gravity is integrated, so orbits can be
    /// elliptical, run faster near the parent and slower far out, and stretch when the parent
    /// moves. On top of the physics:
    /// - siblings push each other apart like a gas, so they spread out on their own;
    /// - a slight drag lets bodies settle inward until that pressure holds them, so the orbit is
    ///   densest close to the parent;
    /// - each body gently thrusts forward when its orbit's lowest point would hit the parent, and
    ///   its in-and-out swing is damped, so orbits tend to round off instead of crashing.
    /// A body that still reaches its parent's surface falls in. One that gets too far escapes.
    /// </summary>
    internal sealed class OrbitPhysicsSystem
    {
        private const float MinDistance = 0.0001f;
        private const float MinGravity = 0.0001f;

        private readonly List<int> _orbiting = new List<int>(64);
        private readonly List<int> _moons = new List<int>(64);
        private Vec2[] _push = new Vec2[256];
        private Vec2[] _carried = new Vec2[256];
        private Vec2 _lastPlayerVelocity;
        private bool _hasLastPlayerVelocity;

        public void Update(SimContext ctx, float dt)
        {
            BodyStore bodies = ctx.Bodies;
            if (_push.Length < bodies.Count)
            {
                _push = new Vec2[bodies.Count * 2];
                _carried = new Vec2[bodies.Count * 2];
            }

            Collect(bodies);
            Vec2 playerShake = ParentShake(ctx, ctx.Player.Velocity - (_hasLastPlayerVelocity ? _lastPlayerVelocity : ctx.Player.Velocity), dt);
            _lastPlayerVelocity = ctx.Player.Velocity;
            _hasLastPlayerVelocity = true;

            AddPressure(ctx, _orbiting);
            AddPressure(ctx, _moons);

            for (int k = 0; k < _orbiting.Count; k++)
            {
                int index = _orbiting[k];
                Vec2 before = bodies.Vel[index];
                Integrate(ctx, index, ctx.Player.Position, ctx.Player.Velocity, 1f, ctx.Tuning.OrbitGravity, playerShake, dt);
                _carried[index] = (bodies.Vel[index] - before) / dt;
            }

            for (int k = 0; k < _moons.Count; k++)
            {
                int index = _moons[k];
                int host = bodies.Host[index];
                if (host == BodyStore.NoHost || (bodies.Phase[host] != BodyPhase.Orbiting && bodies.Phase[host] != BodyPhase.Free))
                {
                    OrbitRings.ReleaseMoon(ctx, index);
                    bodies.Phase[index] = BodyPhase.Free;
                    continue;
                }

                float hostRadius = bodies.Rad[host];
                // A host in the player's orbit is following its own orbit, so its moons are carried
                // along with all of its acceleration, as in patched conics. Only the player's own
                // steering shakes an orbit.
                Vec2 hostShake = bodies.Phase[host] == BodyPhase.Orbiting ? _carried[host] : Vec2.Zero;
                Integrate(ctx, index, bodies.Pos[host], bodies.Vel[host], hostRadius, GravityOf(ctx.Tuning, hostRadius), hostShake, dt);
            }
        }

        /// <summary>A body's gravity in orbit units. It scales with area, and the player's area is 1.</summary>
        public static float GravityOf(SimTuning tuning, float radius)
        {
            return tuning.OrbitGravity * radius * radius;
        }

        /// <summary>
        /// Sets a body moving on a circular orbit around a parent, going round the same way as
        /// every other orbit, so that orbits rarely meet head on.
        /// </summary>
        public static void SetCircularOrbit(BodyStore bodies, int index, Vec2 parentPosition, Vec2 parentVelocity, float gravity)
        {
            Vec2 offset = bodies.Pos[index] - parentPosition;
            float distance = MathF.Max(offset.Length, MinDistance);
            Vec2 prograde = new Vec2(-offset.Y, offset.X) / distance;
            bodies.Vel[index] = parentVelocity + (prograde * MathF.Sqrt(MathF.Max(gravity, MinGravity) / distance));
        }

        private void Collect(BodyStore bodies)
        {
            _orbiting.Clear();
            _moons.Clear();
            for (int i = 0; i < bodies.Count; i++)
            {
                _push[i] = Vec2.Zero;
                if (bodies.Phase[i] == BodyPhase.Orbiting)
                {
                    _orbiting.Add(i);
                }
                else if (bodies.Phase[i] == BodyPhase.Moon)
                {
                    _moons.Add(i);
                }
            }
        }

        /// <summary>
        /// How much a parent's acceleration moves its orbiting bodies. They follow it, except for
        /// the share they are not carried along with, which they feel as a push the other way. That
        /// push is capped, so a sudden move bends the orbit rather than throwing it away.
        /// </summary>
        private static Vec2 ParentShake(SimContext ctx, Vec2 velocityChange, float dt)
        {
            Vec2 acceleration = velocityChange / dt;
            Vec2 lag = (acceleration * (-(1f - ctx.Tuning.OrbitCarry))).ClampLength(ctx.Tuning.OrbitMaxShake);
            return acceleration + lag;
        }

        /// <summary>
        /// Siblings push each other apart. The push grows smoothly from nothing at the pressure
        /// range to full strength at contact, and the lighter of two bodies gives way more.
        /// </summary>
        private void AddPressure(SimContext ctx, List<int> group)
        {
            BodyStore bodies = ctx.Bodies;
            SimTuning tuning = ctx.Tuning;
            for (int a = 0; a < group.Count; a++)
            {
                int i = group[a];
                for (int b = a + 1; b < group.Count; b++)
                {
                    int j = group[b];
                    if (bodies.Host[i] != bodies.Host[j])
                    {
                        continue;
                    }

                    float reach = (bodies.Rad[i] + bodies.Rad[j]) * tuning.PressureRange;
                    Vec2 apart = bodies.Pos[i] - bodies.Pos[j];
                    float distance = apart.Length;
                    if (distance >= reach || distance < MinDistance)
                    {
                        continue;
                    }

                    float closeness = 1f - (distance / reach);
                    Vec2 push = apart * (tuning.PressureStrength * closeness * closeness / distance);
                    float massI = bodies.Rad[i] * bodies.Rad[i];
                    float massJ = bodies.Rad[j] * bodies.Rad[j];
                    float total = massI + massJ;
                    _push[i] += push * (2f * massJ / total);
                    _push[j] -= push * (2f * massI / total);
                }
            }
        }

        /// <summary>Steps one body's orbit around a parent, then checks whether it fell in or escaped.</summary>
        private void Integrate(SimContext ctx, int index, Vec2 parentPosition, Vec2 parentVelocity, float parentRadius, float gravity, Vec2 shake, float dt)
        {
            BodyStore bodies = ctx.Bodies;
            SimTuning tuning = ctx.Tuning;
            int steps = Math.Max(1, tuning.OrbitSubsteps);
            float h = dt / steps;
            Vec2 steady = _push[index] + shake;

            for (int s = 0; s < steps; s++)
            {
                // The parent has already moved this step, so its position is traced back along the step.
                Vec2 center = parentPosition - (parentVelocity * (dt - (h * (s + 1))));
                Vec2 offset = bodies.Pos[index] - center;
                Vec2 relative = bodies.Vel[index] - parentVelocity;
                Vec2 acceleration = steady + Gravity(tuning, offset, gravity) + Guidance(tuning, offset, relative, gravity, parentRadius, parentRadius + bodies.Rad[index]);

                // Semi-implicit Euler: velocity first, then position with the new velocity. It is
                // symplectic, so orbits keep their energy instead of spiralling out.
                bodies.Vel[index] += acceleration * h;
                bodies.Pos[index] += bodies.Vel[index] * h;
            }

            Vec2 final = bodies.Pos[index] - parentPosition;
            float distance = final.Length;
            if (distance < parentRadius + (bodies.Rad[index] * (1f - tuning.AbsorbContactDepth)))
            {
                FallIn(ctx, index);
            }
            else if (distance > parentRadius * tuning.OrbitEscapeRadius)
            {
                Escape(ctx, index);
            }
        }

        /// <summary>Softened inverse-square gravity toward the parent.</summary>
        private static Vec2 Gravity(SimTuning tuning, Vec2 offset, float gravity)
        {
            float soft = tuning.OrbitSoftening * tuning.OrbitSoftening;
            float squared = offset.LengthSquared + soft;
            return offset * (-gravity / (squared * MathF.Sqrt(squared)));
        }

        /// <summary>
        /// The small forces a body uses to keep a good orbit. From its position and velocity it
        /// works out its orbit's lowest point (periapsis). If that point is below a safe height
        /// (scaled to the parent's size), it speeds up toward the circular speed at its height,
        /// which lifts the low side of the orbit, and stops once it is there, so it never climbs
        /// away. Below the safe height itself it also pushes outward. On every orbit, its in-and-out
        /// motion is damped, which rounds the orbit off, and a slight drag lets it settle inward.
        /// </summary>
        private static Vec2 Guidance(SimTuning tuning, Vec2 offset, Vec2 relative, float gravity, float parentRadius, float contactDistance)
        {
            float distance = MathF.Max(offset.Length, MinDistance);
            Vec2 outward = offset / distance;
            float radialSpeed = Vec2.Dot(relative, outward);
            Vec2 tangential = relative - (outward * radialSpeed);
            Vec2 force = (outward * (-tuning.OrbitRounding * radialSpeed)) - (tangential * tuning.OrbitSettling);

            float safe = contactDistance + (tuning.SafePeriapsisGap * parentRadius);
            if (Periapsis(offset, relative, gravity) >= safe)
            {
                return force;
            }

            float angularMomentum = (offset.X * relative.Y) - (offset.Y * relative.X);
            Vec2 forward = new Vec2(-outward.Y, outward.X) * (angularMomentum >= 0f ? 1f : -1f);
            float circularSpeed = MathF.Sqrt(MathF.Max(gravity, MinGravity) / distance);
            float missing = circularSpeed - Vec2.Dot(tangential, forward);
            if (missing > 0f)
            {
                force += forward * MathF.Min(tuning.OrbitKeepThrust, missing * tuning.OrbitKeepGain);
            }

            if (distance < safe)
            {
                force += outward * (tuning.OrbitKeepThrust * MathUtil.Clamp01((safe - distance) / MathF.Max(safe, MinDistance)));
            }

            return force;
        }

        /// <summary>
        /// The closest an orbit comes to its parent: h^2 / (mu (1 + e)), from the specific angular
        /// momentum h, the gravity mu and the eccentricity e. True for every orbit shape.
        /// </summary>
        public static float Periapsis(Vec2 offset, Vec2 relative, float gravity)
        {
            float mu = MathF.Max(gravity, MinGravity);
            float distance = MathF.Max(offset.Length, MinDistance);
            float energy = (0.5f * relative.LengthSquared) - (mu / distance);
            float angularMomentum = (offset.X * relative.Y) - (offset.Y * relative.X);
            float squared = angularMomentum * angularMomentum;
            float eccentricity = MathF.Sqrt(MathF.Max(0f, 1f + (2f * energy * squared / (mu * mu))));
            return squared / (mu * (1f + eccentricity));
        }

        /// <summary>A body that reached its parent's surface falls in: the player absorbs it, a host grows by it.</summary>
        private static void FallIn(SimContext ctx, int index)
        {
            BodyStore bodies = ctx.Bodies;
            if (bodies.Phase[index] == BodyPhase.Orbiting)
            {
                OrbitRings.Release(ctx, index);
                ContactSystem.Absorb(ctx, index);
                return;
            }

            int host = bodies.Host[index];
            float grown = MathF.Sqrt((bodies.Rad[host] * bodies.Rad[host]) + (bodies.Rad[index] * bodies.Rad[index]));
            bodies.Rad[host] = bodies.Phase[host] == BodyPhase.Free ? MathF.Min(grown, MathF.Max(bodies.Rad[host], ctx.Tuning.ForagerMaxRadius)) : grown;
            OrbitRings.ReleaseMoon(ctx, index);
            bodies.Phase[index] = BodyPhase.Removed;
        }

        private static void Escape(SimContext ctx, int index)
        {
            BodyStore bodies = ctx.Bodies;
            if (bodies.Phase[index] == BodyPhase.Orbiting)
            {
                OrbitRings.Release(ctx, index);
            }
            else
            {
                OrbitRings.ReleaseMoon(ctx, index);
            }

            bodies.Phase[index] = BodyPhase.Free;
        }
    }
}
