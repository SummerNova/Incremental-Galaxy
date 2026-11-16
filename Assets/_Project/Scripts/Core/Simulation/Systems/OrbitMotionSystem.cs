using System;
using System.Collections.Generic;
using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Simulation.Orbits;

namespace IncrementalGalaxy.Core.Simulation.Systems
{
    /// <summary>
    /// Moves every body in a system along its orbit (ADR 0010). Each body holds a true Kepler
    /// ellipse around its parent: the player for bodies in its orbit, a host body for moons.
    /// Each step:
    /// - the player's changes of velocity kick the orbits, which stretches them into ellipses;
    /// - every orbit slowly rounds off again and drifts to its lane, where bodies even out;
    /// - the orbit advances, and the body's position and velocity are read from it.
    /// A body that reaches its parent's surface falls in. Nothing is flung away: a kick that
    /// would carry an orbit too far is scaled down.
    /// </summary>
    internal sealed class OrbitMotionSystem
    {
        /// <summary>How many times a kick is halved before it is given up as too strong.</summary>
        private const int MaxKickHalvings = 5;

        private readonly List<int> _orbiting = new List<int>(64);
        private readonly List<int> _moons = new List<int>(64);
        private readonly HostOrder _byHost = new HostOrder();
        private readonly OrbitLanes _lanes = new OrbitLanes();
        private int[] _depth = new int[256];
        private bool[] _sways = new bool[256];
        private Vec2 _followedVelocity;
        private bool _isFollowing;

        /// <summary>The lanes worked out in the last update, for the view and the camera.</summary>
        public OrbitLanes Lanes => _lanes;

        public void Update(SimContext ctx, float dt)
        {
            BodyStore bodies = ctx.Bodies;
            SimTuning tuning = ctx.Tuning;
            if (_depth.Length < bodies.Count)
            {
                _depth = new int[bodies.Count * 2];
                _sways = new bool[bodies.Count * 2];
            }

            int deepest = Collect(bodies);
            _lanes.Assign(ctx, _orbiting, _moons, _depth, deepest);
            ctx.State.OrbitReach = _lanes.Reach;

            Vec2 kick = PlayerKick(ctx, dt);
            PlayerState player = ctx.Player;
            Parent parent = new Parent(player.Position, player.Velocity, 1f, OrbitRings.PlayerGravity(tuning));
            float reachLimit = MathF.Max(_lanes.Reach, OrbitRings.CaptureRadius(ctx)) * tuning.OrbitReachFactor;
            for (int k = 0; k < _orbiting.Count; k++)
            {
                int index = _orbiting[k];
                if (bodies.Phase[index] != BodyPhase.Orbiting)
                {
                    // Taken in earlier in this step, to make room after another body grew.
                    continue;
                }

                _sways[index] = true;
                Move(ctx, index, parent, kick, reachLimit, dt);
            }

            // Moons go a level at a time, so each host has already moved when its moons do.
            Vec2 moonKick = kick * tuning.OrbitMoonSway;
            for (int depth = 1; depth <= deepest; depth++)
            {
                for (int k = 0; k < _moons.Count; k++)
                {
                    int index = _moons[k];
                    if (_depth[index] == depth)
                    {
                        MoveMoon(ctx, index, moonKick, dt);
                    }
                }
            }
        }

        /// <summary>Sorts the bodies in systems out, and returns the deepest moon level found.</summary>
        private int Collect(BodyStore bodies)
        {
            _orbiting.Clear();
            _moons.Clear();
            int deepest = 0;
            for (int i = 0; i < bodies.Count; i++)
            {
                _sways[i] = false;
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

            // Sorted by host, so the moons of one host sit together for the lanes.
            _byHost.Bodies = bodies;
            _moons.Sort(_byHost);
            return deepest;
        }

        /// <summary>
        /// The kick the player's steering gives its orbits this step. The orbits follow the
        /// player's velocity, but only up to a limited acceleration, and only by the grip's share.
        /// A dash or a bounce is spread over a few steps, so its start and end cancel out and it
        /// leaves a wobble.
        /// </summary>
        private Vec2 PlayerKick(SimContext ctx, float dt)
        {
            Vec2 velocity = ctx.Player.Velocity;
            if (!_isFollowing)
            {
                _followedVelocity = velocity;
                _isFollowing = true;
                return Vec2.Zero;
            }

            Vec2 change = (velocity - _followedVelocity).ClampLength(ctx.Tuning.OrbitFollowAcceleration * dt);
            _followedVelocity += change;
            return change * -(1f - ctx.Tuning.OrbitGrip);
        }

        private void MoveMoon(SimContext ctx, int index, Vec2 kick, float dt)
        {
            BodyStore bodies = ctx.Bodies;
            SimTuning tuning = ctx.Tuning;
            if (bodies.Phase[index] != BodyPhase.Moon)
            {
                // It stopped being a moon earlier in this step, when its host fell in or grew.
                return;
            }

            int host = bodies.Host[index];
            BodyPhase hostPhase = host == BodyStore.NoHost ? BodyPhase.Removed : bodies.Phase[host];
            if (hostPhase != BodyPhase.Orbiting && hostPhase != BodyPhase.Moon && hostPhase != BodyPhase.Free)
            {
                OrbitRings.ReleaseMoon(ctx, index);
                bodies.Phase[index] = BodyPhase.Free;
                return;
            }

            // Only the player's steering shakes an orbit, so the systems of free bodies stay calm.
            float hostRadius = bodies.Rad[host];
            _sways[index] = _sways[host];
            Parent parent = new Parent(bodies.Pos[host], bodies.Vel[host], hostRadius, OrbitRings.HostGravity(tuning, hostRadius));
            float reachLimit = hostRadius * tuning.MoonLaneRadius * tuning.OrbitReachFactor;
            Move(ctx, index, parent, _sways[index] ? kick : Vec2.Zero, reachLimit, dt);
        }

        /// <summary>Kicks, steers and advances one body's orbit, places the body on it, and checks whether it fell in.</summary>
        private void Move(SimContext ctx, int index, in Parent parent, Vec2 kick, float reachLimit, float dt)
        {
            BodyStore bodies = ctx.Bodies;
            SimTuning tuning = ctx.Tuning;
            bodies.Timer[index] = MathF.Max(0f, bodies.Timer[index] - dt);
            bodies.Transit[index] = MathF.Max(0f, bodies.Transit[index] - dt);
            if (bodies.Orbit[index].SemiMajorAxis <= 0f)
            {
                // A body put into a system without an orbit gets the one its place and motion describe.
                OrbitRings.Seat(ctx, index);
            }

            KeplerOrbit orbit = bodies.Orbit[index];
            float safeHeight = parent.Radius + bodies.Rad[index] + (tuning.OrbitSafeGap * parent.Radius);
            if (kick.LengthSquared > 0f)
            {
                orbit = Kicked(orbit, parent.Gravity, kick, tuning.OrbitMaxEccentricity, safeHeight, reachLimit);
            }

            // The size drifts to its lane, and the eccentricity fades. An orbit about to hit its
            // parent rounds off faster: it tries not to crash.
            float size = orbit.SemiMajorAxis + ((_lanes.TargetSize(index) - orbit.SemiMajorAxis) * Blend(dt, tuning.OrbitMigrationSeconds));
            float roundingSeconds = orbit.Periapsis < safeHeight
                ? tuning.OrbitRoundingSeconds / MathF.Max(tuning.OrbitRescueRate, 1f)
                : tuning.OrbitRoundingSeconds;
            Vec2 eccentricity = orbit.EccentricityVector * (1f - Blend(dt, roundingSeconds));
            orbit = orbit.WithShape(size, eccentricity).Advanced(parent.Gravity, dt);
            bodies.Orbit[index] = orbit;

            orbit.GetState(parent.Gravity, out Vec2 offset, out Vec2 velocity);
            bodies.Pos[index] = parent.Position + offset;
            bodies.Vel[index] = parent.Velocity + velocity;
            if (offset.Length < parent.Radius + (bodies.Rad[index] * (1f - tuning.AbsorbContactDepth)))
            {
                FallIn(ctx, index);
            }
        }

        /// <summary>
        /// The orbit after a kick. A kick that would unbind the orbit, reverse it, stretch it past
        /// its limits or drop its lowest point below the safe height is halved until it doesn't.
        /// This is the tether: moving never throws a body away, or into its parent.
        /// </summary>
        private static KeplerOrbit Kicked(KeplerOrbit orbit, float gravity, Vec2 kick, float maxEccentricity, float safeHeight, float reachLimit)
        {
            for (int attempt = 0; attempt < MaxKickHalvings; attempt++)
            {
                bool holds = orbit.TryKick(gravity, kick, out KeplerOrbit kicked)
                    && kicked.Eccentricity <= MathF.Max(maxEccentricity, orbit.Eccentricity)
                    && kicked.Apoapsis <= MathF.Max(reachLimit, orbit.Apoapsis)
                    && kicked.Periapsis >= MathF.Min(safeHeight, orbit.Periapsis);
                if (holds)
                {
                    return kicked;
                }

                kick *= 0.5f;
            }

            return orbit;
        }

        /// <summary>The share of a gap closed in "dt" by something that closes about two thirds of it in "seconds".</summary>
        private static float Blend(float dt, float seconds)
        {
            return seconds <= 0f ? 1f : MathUtil.SmoothingFactor(1f / seconds, dt);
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

        /// <summary>What a body orbits, as its orbit sees it.</summary>
        private readonly struct Parent
        {
            public readonly Vec2 Position;
            public readonly Vec2 Velocity;
            public readonly float Radius;
            public readonly float Gravity;

            public Parent(Vec2 position, Vec2 velocity, float radius, float gravity)
            {
                Position = position;
                Velocity = velocity;
                Radius = radius;
                Gravity = gravity;
            }
        }
    }
}
