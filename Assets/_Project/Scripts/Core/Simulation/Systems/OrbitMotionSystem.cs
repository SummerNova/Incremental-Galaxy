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
    /// - every orbit slowly settles back to the shape its stage rests in, and drifts to its
    ///   lane, where bodies even out (ADR 0012);
    /// - the orbit advances, and the body's position and velocity are read from it.
    /// A body that reaches its parent's surface falls in. Nothing is flung away: a kick that
    /// would carry an orbit too far is scaled down.
    /// </summary>
    internal sealed class OrbitMotionSystem
    {
        /// <summary>How many times a kick is halved before it is given up as too strong.</summary>
        private const int MaxKickHalvings = 5;

        /// <summary>An orbit this close to its resting shape is set to it exactly, which makes round orbits cheap to move.</summary>
        private const float SettledSquared = 0.0000000001f;

        private const int NoStage = -1;

        private readonly List<int> _orbiting = new List<int>(64);
        private readonly List<int> _moons = new List<int>(64);

        // Sorting through a delegate made once allocates nothing. Sorting through a comparer
        // object does: the list wraps it in a new delegate on every call.
        private readonly Comparison<int> _byHost;
        private BodyStore _sorting;
        private int[] _depth = new int[256];
        private bool[] _sways = new bool[256];
        private Vec2 _followedVelocity;
        private bool _isFollowing;
        private int _stage = NoStage;

        public OrbitMotionSystem()
        {
            _byHost = CompareHost;
        }

        public void Update(SimContext ctx, float dt)
        {
            BodyStore bodies = ctx.Bodies;
            SimTuning tuning = ctx.Tuning;
            if (_depth.Length < bodies.Count)
            {
                _depth = new int[bodies.Count * 2];
                _sways = new bool[bodies.Count * 2];
            }

            ctx.RefreshOrbitShape();
            int deepest = Collect(bodies);
            GiveWayOnNewStage(ctx);
            ctx.Lanes.Assign(ctx, _orbiting, _moons, _depth, deepest);
            ctx.State.OrbitReach = ctx.Lanes.Reach;

            // Around the player the orbits rest in the stage's shape, whose long axis may turn.
            OrbitShape shape = ctx.OrbitShape;
            Rest rest = new Rest(shape.RestingEccentricity, ctx.CurrentStage.Orbits.Precession * dt);
            Vec2 kick = PlayerKick(ctx, dt);
            PlayerState player = ctx.Player;
            float reachLimit = MathF.Max(ctx.Lanes.Reach, OrbitRings.CaptureRadius(ctx)) * tuning.OrbitReachFactor;
            for (int k = 0; k < _orbiting.Count; k++)
            {
                int index = _orbiting[k];
                if (bodies.Phase[index] != BodyPhase.Orbiting)
                {
                    // Taken in earlier in this step, to make room after another body grew.
                    continue;
                }

                // The pull is read at the orbit's own size, or at its lane for a body not yet seated.
                _sways[index] = true;
                float size = bodies.Orbit[index].SemiMajorAxis;
                float pullAt = size > 0f ? size : ctx.Lanes.TargetSize(index);
                Parent parent = new Parent(player.Position, player.Velocity, 1f, OrbitRings.PlayerGravity(ctx, pullAt));
                Move(ctx, index, parent, rest, kick, reachLimit, dt);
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
            _sorting = bodies;
            _moons.Sort(_byHost);
            return deepest;
        }

        /// <summary>
        /// A new stage lays the system out afresh: other lanes, and maybe another shape. While
        /// its bodies travel to their new places their paths cross, so for a moment they can't
        /// collide with each other.
        /// </summary>
        private void GiveWayOnNewStage(SimContext ctx)
        {
            int stage = ctx.Player.Stage;
            if (stage == _stage)
            {
                return;
            }

            bool isFirstStage = _stage == NoStage;
            _stage = stage;
            if (isFirstStage)
            {
                return;
            }

            BodyStore bodies = ctx.Bodies;
            float seconds = ctx.Tuning.OrbitTransitSeconds;
            for (int k = 0; k < _orbiting.Count; k++)
            {
                bodies.Transit[_orbiting[k]] = seconds;
            }

            for (int k = 0; k < _moons.Count; k++)
            {
                bodies.Transit[_moons[k]] = seconds;
            }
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

            // A thief the player has outgrown is too small to hold what it took, and lets it go.
            if (MoonTheft.LetGoIfOutgrown(ctx, index, host))
            {
                return;
            }

            // Only the player's steering shakes an orbit, so the systems of free bodies stay calm.
            // Moons rest on circles whatever shape the player's own lanes have.
            float hostRadius = bodies.Rad[host];
            _sways[index] = _sways[host];
            Parent parent = new Parent(bodies.Pos[host], bodies.Vel[host], hostRadius, OrbitRings.HostGravity(tuning, hostRadius));
            float reachLimit = hostRadius * tuning.MoonLaneRadius * tuning.OrbitReachFactor;
            Move(ctx, index, parent, default, _sways[index] ? kick : Vec2.Zero, reachLimit, dt);
        }

        /// <summary>Kicks, steers and advances one body's orbit, places the body on it, and checks whether it fell in.</summary>
        private void Move(SimContext ctx, int index, in Parent parent, in Rest rest, Vec2 kick, float reachLimit, float dt)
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

            // The size drifts to its lane, and the shape settles to the one the stage rests in.
            // An orbit about to hit its parent settles faster: it tries not to crash.
            float size = orbit.SemiMajorAxis + ((ctx.Lanes.TargetSize(index) - orbit.SemiMajorAxis) * Blend(dt, tuning.OrbitMigrationSeconds));
            float settlingSeconds = orbit.Periapsis < safeHeight
                ? tuning.OrbitRoundingSeconds / MathF.Max(tuning.OrbitRescueRate, 1f)
                : tuning.OrbitRoundingSeconds;
            Vec2 off = orbit.EccentricityVector.Rotated(rest.Turn) - rest.Eccentricity;
            Vec2 eccentricity = off.LengthSquared < SettledSquared
                ? rest.Eccentricity
                : rest.Eccentricity + (off * (1f - Blend(dt, settlingSeconds)));
            orbit = orbit.WithShape(size, eccentricity).Advanced(parent.Gravity, dt);
            bodies.Orbit[index] = orbit;

            orbit.GetState(parent.Gravity, out Vec2 offset, out Vec2 velocity);
            if (bodies.Phase[index] == BodyPhase.Orbiting)
            {
                // The stage may stretch the player's lanes into ovals, which draws spiral arms.
                offset = ctx.OrbitShape.Warp(offset, size);
            }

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
        private int CompareHost(int a, int b)
        {
            int byHost = _sorting.Host[a].CompareTo(_sorting.Host[b]);
            return byHost != 0 ? byHost : a.CompareTo(b);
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

        /// <summary>The shape an orbit settles to: round by default.</summary>
        private readonly struct Rest
        {
            /// <summary>The eccentricity vector the orbit settles to.</summary>
            public readonly Vec2 Eccentricity;

            /// <summary>How far that vector turned during this step, in radians, which the orbit turns with.</summary>
            public readonly float Turn;

            public Rest(Vec2 eccentricity, float turn)
            {
                Eccentricity = eccentricity;
                Turn = turn;
            }
        }
    }
}
