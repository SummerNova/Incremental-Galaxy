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

        /// <summary>True for a moon whose host is in the player's orbit, so it earns for the player.</summary>
        public static bool IsPlayersMoon(BodyStore bodies, int index)
        {
            int host = bodies.Host[index];
            return bodies.Phase[index] == BodyPhase.Moon && host != BodyStore.NoHost && bodies.Phase[host] == BodyPhase.Orbiting;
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
    }
}
