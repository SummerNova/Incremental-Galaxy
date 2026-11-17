using System;
using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Simulation.Events;
using IncrementalGalaxy.Core.Simulation.Orbits;

namespace IncrementalGalaxy.Core.Simulation.Systems
{
    /// <summary>
    /// The bookkeeping of the player's orbit: who may join it, what each body earns, and joining
    /// and leaving. How each body then moves is <see cref="OrbitMotionSystem"/>'s job.
    /// </summary>
    internal static class OrbitRings
    {
        /// <summary>The longest chain of hosts walked, a guard against a broken chain looping.</summary>
        private const int MaxChain = 16;

        private const float MinDistance = 0.0001f;

        /// <summary>
        /// True while the player's orbit has a slot free. A body also has to fit into the lanes:
        /// <see cref="CanTake"/> asks both.
        /// </summary>
        public static bool HasFreeSlot(SimContext ctx)
        {
            return ctx.State.OrbitCount < ctx.OrbitSlots;
        }

        /// <summary>
        /// True when the player's orbit can take this body: a slot is free, and the lanes have
        /// room for it. A body turned away for room alone is noted, so a view can say why.
        /// </summary>
        public static bool CanTake(SimContext ctx, int index)
        {
            if (!HasFreeSlot(ctx))
            {
                return false;
            }

            bool hasRoom = ctx.Lanes.HasRoomFor(ctx, FootprintOf(ctx, index));
            if (!hasRoom)
            {
                ctx.State.RoomRefusedAt = ctx.State.Elapsed;
            }

            return hasRoom;
        }

        /// <summary>
        /// How much room a body takes, or would take, in a lane of the player's system: its own
        /// radius, or the reach of its moons' lane when it has moons, however deep they go.
        /// That reach was measured when the lanes were last worked out. For a body that has
        /// gained its first moon since, the biggest a moon may be stands in.
        /// </summary>
        public static float FootprintOf(SimContext ctx, int index)
        {
            BodyStore bodies = ctx.Bodies;
            float radius = bodies.Rad[index];
            if (bodies.MoonCount[index] <= 0)
            {
                return radius;
            }

            bool isMeasured = ctx.Lanes.TryMeasured(bodies, index, out float measured) && measured > radius;
            return isMeasured ? measured : MoonLaneReach(ctx.Tuning, radius) + (radius * ctx.Tuning.MoonMaxRatio);
        }

        /// <summary>
        /// The room a body would take at another radius, with the moons it has now. Its moons
        /// are looked for one by one, so this is for the moment a body changes size, not for
        /// every step.
        /// </summary>
        public static float FootprintAt(SimContext ctx, int index, float radius)
        {
            BodyStore bodies = ctx.Bodies;
            if (bodies.MoonCount[index] <= 0)
            {
                return radius;
            }

            float widestMoon = 0f;
            for (int i = 0; i < bodies.Count; i++)
            {
                if (bodies.Phase[i] == BodyPhase.Moon && bodies.Host[i] == index)
                {
                    widestMoon = MathF.Max(widestMoon, FootprintOf(ctx, i));
                }
            }

            return MoonLaneReach(ctx.Tuning, radius) + widestMoon;
        }

        /// <summary>
        /// True when a body could take another as its moon without the player's system running
        /// out of room. A moon, with any moons it brings, widens the room its host needs, and
        /// with it the room of the body in the player's orbit that the host belongs to. A body
        /// outside the player's system can always take one: the player's lanes don't have to hold it.
        /// </summary>
        public static bool HasRoomForMoon(SimContext ctx, int host, int moon)
        {
            BodyStore bodies = ctx.Bodies;
            int root = RootOf(bodies, host);
            if (root == BodyStore.NoHost || bodies.Phase[root] != BodyPhase.Orbiting)
            {
                return true;
            }

            // The host's own room grows to its moons' lane plus the new moon. Every body above
            // it, up to the one in the player's orbit, grows by no more than the host did.
            float held = FootprintOf(ctx, root);
            float withMoon = MoonLaneReach(ctx.Tuning, bodies.Rad[host]) + FootprintOf(ctx, moon);
            float needed = root == host
                ? MathF.Max(held, withMoon)
                : held + MathF.Max(0f, withMoon - FootprintOf(ctx, host));
            if (needed <= held)
            {
                return true;
            }

            // A moon that comes from the player's own orbit gives its place there up.
            int leaving = bodies.Phase[moon] == BodyPhase.Orbiting ? moon : OrbitLanes.NoBody;
            return ctx.Lanes.HasRoomToGrow(ctx, root, needed, leaving);
        }

        /// <summary>
        /// True when a body, with any moons of its own, could become this host's moon without
        /// sitting deeper in the player's system than moons may go.
        /// </summary>
        public static bool CanNestUnder(SimContext ctx, int host, int moon)
        {
            // Most candidates bring no moons, and then only where the host sits decides.
            int depth = DepthOf(ctx.Bodies, host) + 1;
            int deepest = ctx.Stats.MoonDepth;
            if (depth > deepest)
            {
                return false;
            }

            return ctx.Bodies.MoonCount[moon] <= 0 || (depth < deepest && depth + HeightOf(ctx, moon) <= deepest);
        }

        /// <summary>
        /// How many levels of moons sit under a body: 0 with none, 1 with moons, 2 when one of
        /// those has moons of its own.
        /// </summary>
        public static int HeightOf(SimContext ctx, int index)
        {
            BodyStore bodies = ctx.Bodies;
            if (bodies.MoonCount[index] <= 0)
            {
                return 0;
            }

            // The lanes measure it once a step for every body, and keep it up to date.
            if (ctx.Lanes.TryMeasuredHeight(bodies, index, out int measured) && measured > 0)
            {
                return measured;
            }

            // For a body they have not measured, every moon is walked up its chain of hosts,
            // to see whether the chain passes through the body.
            int height = 0;
            for (int i = 0; i < bodies.Count; i++)
            {
                int current = i;
                for (int levels = 1; levels <= MaxChain && bodies.Phase[current] == BodyPhase.Moon; levels++)
                {
                    current = bodies.Host[current];
                    if (current == BodyStore.NoHost)
                    {
                        break;
                    }

                    if (current == index)
                    {
                        height = Math.Max(height, levels);
                        break;
                    }
                }
            }

            return height;
        }

        /// <summary>
        /// The player's gravity on a body orbiting it at this distance (G times mass), in orbit
        /// units. The stage's orbit regime can make it stronger, or hold it up at range.
        /// </summary>
        public static float PlayerGravity(SimContext ctx, float size)
        {
            return ctx.OrbitShape.Gravity(ctx.Tuning.OrbitGravity, size);
        }

        /// <summary>The smallest body the player's orbit takes at this stage, in player radii.</summary>
        public static float SmallestCapture(SimContext ctx)
        {
            return ctx.CurrentStage.Orbits.GathersDust ? ctx.Tuning.DustMinRadius : ctx.Tuning.CaptureMinRatio;
        }

        /// <summary>A host body's gravity on its moons. It scales with the host's area.</summary>
        public static float HostGravity(SimTuning tuning, float hostRadius)
        {
            return tuning.OrbitGravity * hostRadius * hostRadius * tuning.MoonGravityScale;
        }

        /// <summary>
        /// Reads a body's orbit from where it is and how it is moving, relative to its parent.
        /// Call it after putting a body of a system somewhere by hand. When its motion describes
        /// no usable orbit, it gets a circle from where it is.
        /// </summary>
        public static void Seat(SimContext ctx, int index)
        {
            BodyStore bodies = ctx.Bodies;
            ParentOf(ctx, index, out Vec2 position, out Vec2 velocity, out float radius);
            Vec2 offset = OnItsOrbit(ctx, index, bodies.Pos[index] - position);

            // The pull is read where the body sits on its orbit, which is the orbit's own size
            // for a round one. Where a halo makes the pull grow with distance, that matters.
            float gravity = PullOn(ctx, index, radius, offset.Length);
            bool isUsable = KeplerOrbit.TryFromState(offset, bodies.Vel[index] - velocity, gravity, out KeplerOrbit orbit)
                && orbit.Eccentricity <= ctx.Tuning.OrbitMaxEccentricity
                && orbit.Periapsis >= radius + bodies.Rad[index];
            if (isUsable)
            {
                bodies.Orbit[index] = orbit;
                StartTransit(ctx, index);
                return;
            }

            SeatCircular(ctx, index);
        }

        /// <summary>
        /// Puts a body on a circular orbit around its parent from where it is, going round the
        /// same way as every other orbit. A body inside its parent is moved out to its surface.
        /// </summary>
        public static void SeatCircular(SimContext ctx, int index)
        {
            BodyStore bodies = ctx.Bodies;
            ParentOf(ctx, index, out Vec2 position, out Vec2 velocity, out float radius);
            bool isOnTheShape = bodies.Phase[index] == BodyPhase.Orbiting;
            Vec2 offset = OnItsOrbit(ctx, index, bodies.Pos[index] - position);
            float distance = offset.Length;
            float angle = distance > MinDistance ? MathF.Atan2(offset.Y, offset.X) : bodies.Seed[index] * 2f * MathF.PI;
            float clear = radius + bodies.Rad[index] + (ctx.Tuning.OrbitLaneGap * radius);
            KeplerOrbit orbit = KeplerOrbit.Circular(MathF.Max(distance, clear), angle);
            bodies.Orbit[index] = orbit;
            StartTransit(ctx, index);

            // It is shown where its new orbit puts it: where it was, unless it had to move clear.
            float gravity = PullOn(ctx, index, radius, orbit.SemiMajorAxis);
            orbit.GetState(gravity, out Vec2 seated, out Vec2 orbital);
            bodies.Pos[index] = position + (isOnTheShape ? ctx.OrbitShape.Warp(seated, orbit.SemiMajorAxis) : seated);
            bodies.Vel[index] = velocity + orbital;
        }

        /// <summary>
        /// A body this close to the player's centre can be captured. A stage that captures at
        /// its system's edge takes anything that comes inside the system.
        /// </summary>
        public static float CaptureRadius(SimContext ctx)
        {
            float close = 1f + ctx.Tuning.CaptureReach;
            return ctx.CurrentStage.Orbits.CapturesAtItsEdge ? MathF.Max(close, ctx.State.OrbitReach) : close;
        }

        /// <summary>
        /// Stardust per second a body would earn in orbit at the start of a run, before the
        /// player's multipliers. What it pays now is this times the run's income scale, so a
        /// body kept in orbit keeps up with the player's growth.
        /// </summary>
        public static double ValueOf(SimContext ctx, int index)
        {
            BodyStore bodies = ctx.Bodies;
            BodyTypeDef type = ctx.Definition.BodyTypes[bodies.Type[index]];
            float radius = bodies.Rad[index];
            double relativeMass = type.Density * radius * radius;
            return ctx.Tuning.BaseOrbitValue * (relativeMass / ctx.Tuning.ReferenceOrbitMass) * type.OrbitValue;
        }

        /// <summary>Puts a free body into the player's orbit, on a circular orbit from where it is.</summary>
        public static void Place(SimContext ctx, int index, double value)
        {
            BodyStore bodies = ctx.Bodies;
            float footprint = FootprintOf(ctx, index);
            bodies.Phase[index] = BodyPhase.Orbiting;
            bodies.Host[index] = BodyStore.NoHost;
            bodies.OrbitValue[index] = value;
            SeatCircular(ctx, index);
            ctx.State.OrbitCount++;
            ctx.Lanes.NoteJoined(ctx, index, footprint);

            // A captured system brings its moons, and from now on they earn for the player.
            if (bodies.MoonCount[index] > 0)
            {
                RevalueMoons(ctx, index);
            }
        }

        /// <summary>Frees the place a body holds in a system: in the player's orbit, or among its host's moons.</summary>
        public static void Leave(SimContext ctx, int index)
        {
            BodyStore bodies = ctx.Bodies;
            if (bodies.Phase[index] == BodyPhase.Orbiting)
            {
                Release(ctx, index);
            }
            else if (bodies.Phase[index] == BodyPhase.Moon)
            {
                ReleaseMoon(ctx, index);
            }
        }

        /// <summary>Sets what every moon in a body's system earns, at any depth.</summary>
        public static void RevalueMoons(SimContext ctx, int root)
        {
            BodyStore bodies = ctx.Bodies;
            for (int i = 0; i < bodies.Count; i++)
            {
                if (bodies.Phase[i] == BodyPhase.Moon && RootOf(bodies, i) == root)
                {
                    bodies.OrbitValue[i] = ValueOf(ctx, i) * ctx.Tuning.MoonValueShare;
                }
            }
        }

        /// <summary>
        /// Hands a body's moons to another host, so taking a body in never flings its system loose.
        /// With no new host, they join the player's orbit where there is room, and fly free where not.
        /// </summary>
        public static void HandOverMoons(SimContext ctx, int from, int to)
        {
            BodyStore bodies = ctx.Bodies;
            for (int i = 0; i < bodies.Count; i++)
            {
                if (bodies.Phase[i] != BodyPhase.Moon || bodies.Host[i] != from)
                {
                    continue;
                }

                ReleaseMoon(ctx, i);
                if (to != BodyStore.NoHost)
                {
                    Attach(ctx, i, to);
                    Seat(ctx, i);
                }
                else if (CanTake(ctx, i))
                {
                    Place(ctx, i, ValueOf(ctx, i));
                }
                else
                {
                    bodies.Phase[i] = BodyPhase.Free;
                }
            }
        }

        /// <summary>
        /// The Hill radius: how far a body's own gravity wins over its parent's, so a smaller body
        /// inside it can orbit it. r_H = d * cbrt(m / 3M), with mass as area.
        /// </summary>
        public static float HillRadius(float distanceToParent, float radius, float parentRadius)
        {
            float massRatio = (radius * radius) / MathF.Max(parentRadius * parentRadius, 0.0001f);
            return distanceToParent * MathF.Pow(massRatio / 3f, 1f / 3f);
        }

        /// <summary>Frees the place of a body that is leaving the player's orbit.</summary>
        public static void Release(SimContext ctx, int index)
        {
            ctx.State.OrbitCount = Math.Max(0, ctx.State.OrbitCount - 1);
        }

        /// <summary>Makes a free body the moon of a host.</summary>
        public static void PlaceMoon(SimContext ctx, int index, int host, double value)
        {
            ctx.Bodies.OrbitValue[index] = value;
            Attach(ctx, index, host);
            SeatCircular(ctx, index);
        }

        /// <summary>
        /// True when one of the player's bodies may take a free body as its moon: it has a moon
        /// place free, the body is the right size for it, and the system has the depth and the
        /// room. How near the body has to be is the caller's rule.
        /// </summary>
        public static bool CanCatchMoon(SimContext ctx, int host, int body)
        {
            BodyStore bodies = ctx.Bodies;
            SimTuning tuning = ctx.Tuning;
            float hostRadius = bodies.Rad[host];
            float radius = bodies.Rad[body];
            if (bodies.MoonCount[host] >= tuning.MoonSlots || radius < hostRadius * tuning.MoonMinRatio || radius > hostRadius * tuning.MoonMaxRatio)
            {
                return false;
            }

            // The body comes with any moons of its own, which must not end up deeper than moons
            // may go. And a moon widens the room its host takes in the player's lanes, which
            // has to be there.
            return CanNestUnder(ctx, host, body) && HasRoomForMoon(ctx, host, body);
        }

        /// <summary>Makes a free body the moon of one of the player's bodies, where it earns a moon's share. It counts as a capture.</summary>
        public static void CatchMoon(SimContext ctx, int host, int body)
        {
            BodyStore bodies = ctx.Bodies;
            double value = ValueOf(ctx, body) * ctx.Tuning.MoonValueShare;
            PlaceMoon(ctx, body, host, value);
            ctx.State.Captured++;
            ctx.Events.Add(new CaptureEvent(bodies.Pos[body], bodies.Rad[body], bodies.Type[body], value * ctx.EconomyScale));
        }

        /// <summary>The nearest of the player's bodies that may take a free body as its moon, or -1 when none may.</summary>
        public static int NearestHostFor(SimContext ctx, int body)
        {
            BodyStore bodies = ctx.Bodies;
            Vec2 position = bodies.Pos[body];
            int nearest = BodyStore.NoHost;
            float nearestSquared = float.MaxValue;
            for (int i = 0; i < bodies.Count; i++)
            {
                if (i == body || !IsPlayers(bodies, i))
                {
                    continue;
                }

                float distanceSquared = (bodies.Pos[i] - position).LengthSquared;
                if (distanceSquared < nearestSquared && CanCatchMoon(ctx, i, body))
                {
                    nearestSquared = distanceSquared;
                    nearest = i;
                }
            }

            return nearest;
        }

        /// <summary>
        /// Makes a body the moon of a host. This is the one place that happens, so the host's
        /// count of moons, and the room and depth the lanes hold for its system, always follow.
        /// The caller seats the moon.
        /// </summary>
        public static void Attach(SimContext ctx, int moon, int host)
        {
            BodyStore bodies = ctx.Bodies;
            bodies.Phase[moon] = BodyPhase.Moon;
            bodies.Host[moon] = host;
            bodies.MoonCount[host]++;
            ctx.Lanes.NoteMoonGiven(ctx, host, moon);
        }

        /// <summary>
        /// True for a body still travelling to its lane, and for every moon it carries with it:
        /// a system on the move crosses other lanes as a whole.
        /// </summary>
        public static bool IsTravelling(BodyStore bodies, int index)
        {
            int current = index;
            for (int step = 0; step <= MaxChain; step++)
            {
                if (bodies.Transit[current] > 0f)
                {
                    return true;
                }

                if (bodies.Phase[current] != BodyPhase.Moon || bodies.Host[current] == BodyStore.NoHost)
                {
                    return false;
                }

                current = bodies.Host[current];
            }

            return false;
        }

        /// <summary>Frees a moon's place around its host.</summary>
        public static void ReleaseMoon(SimContext ctx, int index)
        {
            BodyStore bodies = ctx.Bodies;
            int host = bodies.Host[index];
            if (host != BodyStore.NoHost && bodies.MoonCount[host] > 0)
            {
                bodies.MoonCount[host]--;
            }

            bodies.Host[index] = BodyStore.NoHost;
        }

        /// <summary>
        /// The body at the top of a moon's chain of hosts: a body in the player's orbit, a free
        /// body, or -1 when the chain is broken. A body that isn't a moon is its own root.
        /// </summary>
        public static int RootOf(BodyStore bodies, int index)
        {
            int current = index;
            for (int step = 0; step <= MaxChain && bodies.Phase[current] == BodyPhase.Moon; step++)
            {
                current = bodies.Host[current];
                if (current == BodyStore.NoHost)
                {
                    return BodyStore.NoHost;
                }
            }

            return bodies.Phase[current] == BodyPhase.Moon ? BodyStore.NoHost : current;
        }

        /// <summary>How deep a body sits in its system: 0 for a body that isn't a moon, 1 for a moon, 2 for a moon's moon.</summary>
        public static int DepthOf(BodyStore bodies, int index)
        {
            int depth = 0;
            int current = index;
            while (depth <= MaxChain && bodies.Phase[current] == BodyPhase.Moon && bodies.Host[current] != BodyStore.NoHost)
            {
                current = bodies.Host[current];
                depth++;
            }

            return depth;
        }

        /// <summary>True when one body is a host of the other, at any depth.</summary>
        public static bool AreRelated(BodyStore bodies, int a, int b)
        {
            return IsAbove(bodies, a, b) || IsAbove(bodies, b, a);
        }

        /// <summary>True for a moon, at any depth, of a system whose root is in the player's orbit.</summary>
        public static bool IsPlayersMoon(BodyStore bodies, int index)
        {
            if (bodies.Phase[index] != BodyPhase.Moon)
            {
                return false;
            }

            int root = RootOf(bodies, index);
            return root != BodyStore.NoHost && bodies.Phase[root] == BodyPhase.Orbiting;
        }

        /// <summary>
        /// The biggest a body in a system may grow before it splits: the player's absorb limit for
        /// a body in its orbit, and the biggest moon its host can hold for a moon.
        /// </summary>
        public static float SizeLimit(SimContext ctx, int index)
        {
            BodyStore bodies = ctx.Bodies;
            int host = bodies.Host[index];
            if (bodies.Phase[index] == BodyPhase.Moon && host != BodyStore.NoHost)
            {
                return bodies.Rad[host] * ctx.Tuning.MoonMaxRatio;
            }

            return ctx.Stats.AbsorbRatio;
        }

        /// <summary>True for any body the player owns: one in its orbit, or a moon of one.</summary>
        public static bool IsPlayers(BodyStore bodies, int index)
        {
            return bodies.Phase[index] == BodyPhase.Orbiting || IsPlayersMoon(bodies, index);
        }

        /// <summary>The body in the player's orbit that earns the least, or -1 when nothing orbits.</summary>
        public static int FindLowestValue(SimContext ctx)
        {
            BodyStore bodies = ctx.Bodies;
            int lowest = -1;
            double lowestValue = double.MaxValue;
            for (int i = 0; i < bodies.Count; i++)
            {
                if (bodies.Phase[i] == BodyPhase.Orbiting && bodies.OrbitValue[i] < lowestValue)
                {
                    lowestValue = bodies.OrbitValue[i];
                    lowest = i;
                }
            }

            return lowest;
        }

        /// <summary>
        /// The smallest body orbiting a parent: a host's smallest moon, or with no host, the
        /// smallest body in the player's orbit. -1 when there is none.
        /// </summary>
        public static int FindSmallest(BodyStore bodies, int host)
        {
            BodyPhase phase = host == BodyStore.NoHost ? BodyPhase.Orbiting : BodyPhase.Moon;
            int smallest = -1;
            float smallestRadius = float.MaxValue;
            for (int i = 0; i < bodies.Count; i++)
            {
                bool belongs = phase == BodyPhase.Orbiting || bodies.Host[i] == host;
                if (bodies.Phase[i] == phase && belongs && bodies.Rad[i] < smallestRadius)
                {
                    smallestRadius = bodies.Rad[i];
                    smallest = i;
                }
            }

            return smallest;
        }

        /// <summary>
        /// The spot on its orbit that a body is drawn from, given where it is seen. Around the
        /// player a stage may stretch the lanes into ovals: a body is seen on its oval, and its
        /// orbit is the round one the oval is drawn from. Moons are seen where they are.
        /// </summary>
        private static Vec2 OnItsOrbit(SimContext ctx, int index, Vec2 seen)
        {
            return ctx.Bodies.Phase[index] == BodyPhase.Orbiting ? ctx.OrbitShape.Unwarp(seen) : seen;
        }

        /// <summary>
        /// A body given a new orbit has no lane yet. From this moment until the lanes have given
        /// it one and it has travelled there, it can't collide with the player's other bodies:
        /// not even in the step it arrives in, when it may land right on top of one.
        /// </summary>
        private static void StartTransit(SimContext ctx, int index)
        {
            ctx.Bodies.Lane[index] = BodyStore.NoLane;
            ctx.Bodies.Transit[index] = ctx.Tuning.OrbitTransitSeconds;
        }

        /// <summary>How far the lane of a host's moons reaches from the host's centre, with the play a lane allows.</summary>
        private static float MoonLaneReach(SimTuning tuning, float hostRadius)
        {
            return hostRadius * tuning.MoonLaneRadius * (1f + tuning.OrbitPhaseLift);
        }

        /// <summary>What a body orbits: its host for a moon, the player for everything else.</summary>
        private static void ParentOf(SimContext ctx, int index, out Vec2 position, out Vec2 velocity, out float radius)
        {
            BodyStore bodies = ctx.Bodies;
            int host = bodies.Host[index];
            if (HasHost(bodies, index))
            {
                position = bodies.Pos[host];
                velocity = bodies.Vel[host];
                radius = bodies.Rad[host];
                return;
            }

            position = ctx.Player.Position;
            velocity = ctx.Player.Velocity;
            radius = 1f;
        }

        /// <summary>
        /// The pull of a body's parent on an orbit of this size around it. A host's pull is the
        /// same at any size. The player's can depend on it: a stage with a halo holds its pull
        /// up at range.
        /// </summary>
        private static float PullOn(SimContext ctx, int index, float parentRadius, float size)
        {
            return HasHost(ctx.Bodies, index) ? HostGravity(ctx.Tuning, parentRadius) : PlayerGravity(ctx, size);
        }

        /// <summary>True for a moon whose host is still there.</summary>
        private static bool HasHost(BodyStore bodies, int index)
        {
            return bodies.Phase[index] == BodyPhase.Moon && bodies.Host[index] != BodyStore.NoHost;
        }

        /// <summary>True when "upper" is a host of "lower", at any depth.</summary>
        private static bool IsAbove(BodyStore bodies, int upper, int lower)
        {
            int current = lower;
            for (int step = 0; step <= MaxChain && bodies.Phase[current] == BodyPhase.Moon; step++)
            {
                current = bodies.Host[current];
                if (current == BodyStore.NoHost)
                {
                    return false;
                }

                if (current == upper)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
