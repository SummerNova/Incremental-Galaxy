using System;
using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Definitions;

namespace IncrementalGalaxy.Core.Simulation.Systems
{
    /// <summary>
    /// The bookkeeping of the player's orbit: who may join it, what each body earns, and joining
    /// and leaving. How each body then moves is <see cref="OrbitPhysicsSystem"/>'s job.
    /// </summary>
    internal static class OrbitRings
    {
        /// <summary>The longest chain of hosts walked, a guard against a broken chain looping.</summary>
        private const int MaxChain = 16;

        /// <summary>A body this close to the player's centre can be captured.</summary>
        public static float CaptureRadius(SimContext ctx)
        {
            return 1f + ctx.Tuning.CaptureReach;
        }

        /// <summary>Stardust per second a body would earn in orbit, before the player's multipliers.</summary>
        public static double ValueOf(SimContext ctx, int index)
        {
            BodyStore bodies = ctx.Bodies;
            BodyTypeDef type = ctx.Definition.BodyTypes[bodies.Type[index]];
            float radius = bodies.Rad[index];
            double relativeMass = type.Density * radius * radius;
            return ctx.Tuning.BaseOrbitValue * (relativeMass / ctx.Tuning.ReferenceOrbitMass) * type.OrbitValue * ctx.EconomyScale;
        }

        /// <summary>Puts a free body into the player's orbit, on a circular orbit from where it is.</summary>
        public static void Place(SimContext ctx, int index, double value)
        {
            BodyStore bodies = ctx.Bodies;
            bodies.Phase[index] = BodyPhase.Orbiting;
            bodies.OrbitValue[index] = value;
            OrbitPhysicsSystem.SetCircularOrbit(bodies, index, ctx.Player.Position, ctx.Player.Velocity, ctx.Tuning.OrbitGravity);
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
                }
                else if (ctx.State.OrbitCount < ctx.OrbitSlots)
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
            OrbitPhysicsSystem.SetCircularOrbit(bodies, index, bodies.Pos[host], bodies.Vel[host], OrbitPhysicsSystem.GravityOf(ctx.Tuning, bodies.Rad[host]));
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
