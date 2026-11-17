using System;
using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Definitions;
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

        /// <summary>True when the player's orbit can take this body: a slot is free, and the lanes have room for it.</summary>
        public static bool CanTake(SimContext ctx, int index)
        {
            return HasFreeSlot(ctx) && ctx.Lanes.HasRoomFor(ctx, FootprintOf(ctx, index));
        }

        /// <summary>
        /// How much room a body would take in a lane of the player's system: its own radius, or
        /// the reach of its moons' lane when it brings moons. Its biggest moon can't be told
        /// without looking for it, so the biggest a moon may be stands in.
        /// </summary>
        public static float FootprintOf(SimContext ctx, int index)
        {
            BodyStore bodies = ctx.Bodies;
            float radius = bodies.Rad[index];
            return bodies.MoonCount[index] > 0 ? MoonLaneReach(ctx.Tuning, radius) + (radius * ctx.Tuning.MoonMaxRatio) : radius;
        }

        /// <summary>
        /// True when a body could take a moon of this size without the player's system running
        /// out of room. A moon widens the room its host needs, and with it the room of the body
        /// in the player's orbit that the host belongs to. A body outside the player's system
        /// can always take one: the player's lanes don't have to hold it.
        /// </summary>
        public static bool HasRoomForMoon(SimContext ctx, int host, float moonRadius)
        {
            BodyStore bodies = ctx.Bodies;
            int root = RootOf(bodies, host);
            if (root == BodyStore.NoHost || bodies.Phase[root] != BodyPhase.Orbiting)
            {
                return true;
            }

            float held = FootprintOf(ctx, root);
            float withMoon = MoonLaneReach(ctx.Tuning, bodies.Rad[host]) + moonRadius;
            float needed = root == host ? MathF.Max(held, withMoon) : held + withMoon;
            return needed <= held || ctx.Lanes.HasRoomToGrow(ctx, root, needed);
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
            ParentOf(ctx, index, out Vec2 position, out Vec2 velocity, out float radius, out float gravity);
            bool isUsable = KeplerOrbit.TryFromState(bodies.Pos[index] - position, bodies.Vel[index] - velocity, gravity, out KeplerOrbit orbit)
                && orbit.Eccentricity <= ctx.Tuning.OrbitMaxEccentricity
                && orbit.Periapsis >= radius + bodies.Rad[index];
            if (isUsable)
            {
                bodies.Orbit[index] = orbit;
                bodies.Lane[index] = BodyStore.NoLane;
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
            ParentOf(ctx, index, out Vec2 position, out Vec2 velocity, out float radius, out float gravity);
            Vec2 offset = bodies.Pos[index] - position;
            float distance = offset.Length;
            float angle = distance > MinDistance ? MathF.Atan2(offset.Y, offset.X) : bodies.Seed[index] * 2f * MathF.PI;
            float clear = radius + bodies.Rad[index] + (ctx.Tuning.OrbitLaneGap * radius);
            KeplerOrbit orbit = KeplerOrbit.Circular(MathF.Max(distance, clear), angle);
            bodies.Orbit[index] = orbit;
            bodies.Lane[index] = BodyStore.NoLane;

            orbit.GetState(gravity, out Vec2 seated, out Vec2 orbital);
            bodies.Pos[index] = position + seated;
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
            ctx.Lanes.NoteJoined(FootprintOf(ctx, index));
            bodies.Phase[index] = BodyPhase.Orbiting;
            bodies.Host[index] = BodyStore.NoHost;
            bodies.OrbitValue[index] = value;
            SeatCircular(ctx, index);
            ctx.State.OrbitCount++;

            // A captured system brings its moons, and from now on they earn for the player.
            RevalueMoons(ctx, index);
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
                    bodies.Phase[i] = BodyPhase.Moon;
                    bodies.Host[i] = to;
                    bodies.MoonCount[to]++;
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
            BodyStore bodies = ctx.Bodies;
            bodies.Phase[index] = BodyPhase.Moon;
            bodies.Host[index] = host;
            bodies.OrbitValue[index] = value;
            bodies.MoonCount[host]++;
            SeatCircular(ctx, index);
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

        /// <summary>How far the lane of a host's moons reaches from the host's centre, with the play a lane allows.</summary>
        private static float MoonLaneReach(SimTuning tuning, float hostRadius)
        {
            return hostRadius * tuning.MoonLaneRadius * (1f + tuning.OrbitPhaseLift);
        }

        /// <summary>What a body orbits: its host for a moon, the player for everything else.</summary>
        private static void ParentOf(SimContext ctx, int index, out Vec2 position, out Vec2 velocity, out float radius, out float gravity)
        {
            BodyStore bodies = ctx.Bodies;
            int host = bodies.Host[index];
            if (bodies.Phase[index] == BodyPhase.Moon && host != BodyStore.NoHost)
            {
                position = bodies.Pos[host];
                velocity = bodies.Vel[host];
                radius = bodies.Rad[host];
                gravity = HostGravity(ctx.Tuning, radius);
                return;
            }

            position = ctx.Player.Position;
            velocity = ctx.Player.Velocity;
            radius = 1f;
            gravity = PlayerGravity(ctx, (bodies.Pos[index] - position).Length);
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
