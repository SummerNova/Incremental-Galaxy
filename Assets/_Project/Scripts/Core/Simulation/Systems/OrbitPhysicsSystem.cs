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
        private int[] _depth = new int[256];
        private readonly HostOrder _byHost = new HostOrder();
        private Vec2 _lastPlayerVelocity;
        private bool _hasLastPlayerVelocity;

        public void Update(SimContext ctx, float dt)
        {
            BodyStore bodies = ctx.Bodies;
            if (_push.Length < bodies.Count)
            {
                _push = new Vec2[bodies.Count * 2];
                _carried = new Vec2[bodies.Count * 2];
                _depth = new int[bodies.Count * 2];
            }

            int deepest = Collect(bodies);
            Vec2 playerShake = ParentShake(ctx, ctx.Player.Velocity - (_hasLastPlayerVelocity ? _lastPlayerVelocity : ctx.Player.Velocity), dt);
            _lastPlayerVelocity = ctx.Player.Velocity;
            _hasLastPlayerVelocity = true;

            AddPressure(ctx, _orbiting);
            AddPressure(ctx, _moons);

            Parent player = new Parent(ctx.Player.Position, ctx.Player.Velocity, 1f, ctx.Tuning.OrbitGravity, _orbiting.Count);
            for (int k = 0; k < _orbiting.Count; k++)
            {
                int index = _orbiting[k];
                Vec2 before = bodies.Vel[index];
                Integrate(ctx, index, player, playerShake, dt);
                _carried[index] = (bodies.Vel[index] - before) / dt;
            }

            // Moons go a level at a time, so each host has already moved when its moons do.
            for (int depth = 1; depth <= deepest; depth++)
            {
                for (int k = 0; k < _moons.Count; k++)
                {
                    int index = _moons[k];
                    if (_depth[index] == depth)
                    {
                        MoveMoon(ctx, index, dt);
                    }
                }
            }
        }

        private void MoveMoon(SimContext ctx, int index, float dt)
        {
            BodyStore bodies = ctx.Bodies;
            int host = bodies.Host[index];
            BodyPhase hostPhase = host == BodyStore.NoHost ? BodyPhase.Removed : bodies.Phase[host];
            if (hostPhase != BodyPhase.Orbiting && hostPhase != BodyPhase.Moon && hostPhase != BodyPhase.Free)
            {
                OrbitRings.ReleaseMoon(ctx, index);
                bodies.Phase[index] = BodyPhase.Free;
                return;
            }

            // A host that is itself orbiting is following its own orbit, so its moons are carried
            // along with all of its acceleration, as in patched conics. Only the player's own
            // steering shakes an orbit.
            float hostRadius = bodies.Rad[host];
            Vec2 hostShake = hostPhase == BodyPhase.Free ? Vec2.Zero : _carried[host];
            Parent parent = new Parent(bodies.Pos[host], bodies.Vel[host], hostRadius, GravityOf(ctx.Tuning, hostRadius), bodies.MoonCount[host]);
            Vec2 before = bodies.Vel[index];
            Integrate(ctx, index, parent, hostShake, dt);
            _carried[index] = (bodies.Vel[index] - before) / dt;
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

        /// <summary>Sorts the orbiting bodies out, and returns the deepest moon level found.</summary>
        private int Collect(BodyStore bodies)
        {
            _orbiting.Clear();
            _moons.Clear();
            int deepest = 0;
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
                    _depth[i] = Math.Max(1, OrbitRings.DepthOf(bodies, i));
                    deepest = Math.Max(deepest, _depth[i]);
                }
            }

            // Sorted by host, so the pressure between moons only pairs up moons of the same host.
            _byHost.Bodies = bodies;
            _moons.Sort(_byHost);
            return deepest;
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

                    // The group is sorted by host, so the first body with another host ends this run.
                    if (bodies.Host[i] != bodies.Host[j])
                    {
                        break;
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
        private void Integrate(SimContext ctx, int index, in Parent parent, Vec2 shake, float dt)
        {
            BodyStore bodies = ctx.Bodies;
            SimTuning tuning = ctx.Tuning;
            int steps = Math.Max(1, tuning.OrbitSubsteps);
            float h = dt / steps;
            Vec2 steady = _push[index] + shake;
            float armTurn = ctx.State.Elapsed * tuning.ArmPatternSpeed;
            bodies.Timer[index] = MathF.Max(0f, bodies.Timer[index] - dt);

            for (int s = 0; s < steps; s++)
            {
                // The parent has already moved this step, so its position is traced back along the step.
                Vec2 center = parent.Position - (parent.Velocity * (dt - (h * (s + 1))));
                Vec2 offset = bodies.Pos[index] - center;
                Vec2 relative = bodies.Vel[index] - parent.Velocity;
                Vec2 acceleration = steady
                    + Gravity(tuning, offset, parent.Gravity)
                    + Guidance(tuning, offset, relative, parent.Gravity, parent.Radius, parent.Radius + bodies.Rad[index])
                    + Tether(tuning, offset, relative, parent)
                    + Arms(tuning, offset, parent, armTurn);

                // Semi-implicit Euler: velocity first, then position with the new velocity. It is
                // symplectic, so orbits keep their energy instead of spiralling out.
                bodies.Vel[index] += acceleration * h;
                bodies.Pos[index] += bodies.Vel[index] * h;
            }

            Vec2 final = bodies.Pos[index] - parent.Position;
            float distance = final.Length;
            if (distance < parent.Radius + (bodies.Rad[index] * (1f - tuning.AbsorbContactDepth)))
            {
                FallIn(ctx, index);
            }
            else if (distance > parent.Radius * tuning.OrbitEscapeRadius)
            {
                Escape(ctx, index);
            }
        }

        /// <summary>
        /// The tether: past a distance that grows with the size of the orbit, a body is pulled
        /// back toward its parent, harder the further it strays, so moving can't fling it away.
        /// Out there its in-and-out speed is also damped, like a damped spring, so it comes back
        /// gently rather than falling straight into its parent.
        /// </summary>
        private static Vec2 Tether(SimTuning tuning, Vec2 offset, Vec2 relative, in Parent parent)
        {
            float start = parent.Radius * (tuning.TetherStart + (tuning.TetherStartPerBody * MathF.Sqrt(parent.Bodies)));
            float distance = offset.Length;
            if (distance <= start || distance < MinDistance)
            {
                return Vec2.Zero;
            }

            Vec2 outward = offset / distance;
            float beyond = (distance - start) / start;
            float pullAtStart = parent.Gravity / (start * start);
            float radialSpeed = Vec2.Dot(relative, outward);
            return outward * (-(tuning.TetherStrength * pullAtStart * beyond * beyond) - (tuning.TetherDamping * radialSpeed));
        }

        /// <summary>
        /// The galaxy shape. Around a crowded parent, bodies are nudged along their orbit toward
        /// the nearest of a few logarithmic spiral arms, whose pattern turns slower than the bodies
        /// do, as density waves do in real spiral galaxies. The nudge fades in with the crowd, so a
        /// small system stays round and a big one grows arms around a dense centre.
        /// </summary>
        private static Vec2 Arms(SimTuning tuning, Vec2 offset, in Parent parent, float patternTurn)
        {
            if (parent.Bodies < tuning.ArmMinBodies || tuning.ArmCount <= 0)
            {
                return Vec2.Zero;
            }

            float distance = offset.Length;
            if (distance <= parent.Radius)
            {
                return Vec2.Zero;
            }

            float span = MathF.Max(1f, tuning.ArmFullBodies - tuning.ArmMinBodies);
            float ramp = MathUtil.Clamp01((parent.Bodies - tuning.ArmMinBodies) / span);

            // A logarithmic spiral: the arm's angle grows with the log of the distance.
            float pitch = MathF.Max(1f, tuning.ArmPitchDegrees) * (MathF.PI / 180f);
            float armAngle = (MathF.Log(distance / parent.Radius) / MathF.Tan(pitch)) + patternTurn;
            float angle = MathF.Atan2(offset.Y, offset.X);
            float toward = -MathF.Sin(tuning.ArmCount * (angle - armAngle));

            Vec2 forward = new Vec2(-offset.Y, offset.X) / distance;
            float strength = tuning.ArmStrength * ramp * parent.Gravity / (distance * distance);
            return forward * (strength * toward);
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
                // Full strength at contact, fading to nothing at the safe height, like a floor.
                float band = MathF.Max(safe - contactDistance, MinDistance);
                force += outward * (tuning.OrbitKeepThrust * MathUtil.Clamp01((safe - distance) / band));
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
                OrbitRings.HandOverMoons(ctx, index, BodyStore.NoHost);
                return;
            }

            int host = bodies.Host[index];
            float grown = MathF.Sqrt((bodies.Rad[host] * bodies.Rad[host]) + (bodies.Rad[index] * bodies.Rad[index]));
            OrbitRings.ReleaseMoon(ctx, index);
            OrbitRings.HandOverMoons(ctx, index, host);
            bodies.Phase[index] = BodyPhase.Removed;
            if (bodies.Phase[host] == BodyPhase.Free)
            {
                bodies.Rad[host] = MathF.Min(grown, MathF.Max(bodies.Rad[host], ctx.Tuning.ForagerMaxRadius));
                return;
            }

            // A host of the player's grows by what falls into it, evolves, and splits if it grows too big.
            SystemShaping.Grow(ctx, host, grown);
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

        /// <summary>Orders moons by host, then by index, so the order is the same on every run.</summary>
        private sealed class HostOrder : IComparer<int>
        {
            public BodyStore Bodies { get; set; }

            public int Compare(int a, int b)
            {
                int byHost = Bodies.Host[a].CompareTo(Bodies.Host[b]);
                return byHost != 0 ? byHost : a.CompareTo(b);
            }
        }

        /// <summary>What a body orbits, as the forces on it see it.</summary>
        private readonly struct Parent
        {
            public readonly Vec2 Position;
            public readonly Vec2 Velocity;
            public readonly float Radius;
            public readonly float Gravity;

            /// <summary>How many bodies orbit this parent. The tether's reach and the galaxy arms grow with it.</summary>
            public readonly int Bodies;

            public Parent(Vec2 position, Vec2 velocity, float radius, float gravity, int bodyCount)
            {
                Position = position;
                Velocity = velocity;
                Radius = radius;
                Gravity = gravity;
                Bodies = bodyCount;
            }
        }
    }
}
