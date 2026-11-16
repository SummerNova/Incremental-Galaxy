using System;
using System.Collections.Generic;
using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Definitions;

namespace IncrementalGalaxy.Core.Simulation.Systems
{
    /// <summary>
    /// The bookkeeping of the rings that captured bodies circle on. Ring 0 is the belt, which all
    /// small bodies share. Every ring outside it belongs to big bodies, a set number to a ring,
    /// like planets around a sun.
    /// </summary>
    internal static class OrbitRings
    {
        public const int BeltRing = 0;

        public static float RingRadius(SimTuning tuning, int ring)
        {
            return tuning.FirstRingRadius + (ring * tuning.MajorRingSpacing);
        }

        /// <summary>True when a body this big takes a ring of its own instead of joining the belt.</summary>
        public static bool IsMajor(SimTuning tuning, float radius)
        {
            return radius >= tuning.MajorOrbiterRatio;
        }

        /// <summary>The ring a captured body of this size would join.</summary>
        public static int RingFor(SimContext ctx, float radius)
        {
            if (!IsMajor(ctx.Tuning, radius))
            {
                return BeltRing;
            }

            List<int> counts = ctx.RingCounts;
            int perRing = Math.Max(1, ctx.Tuning.BodiesPerMajorRing);
            for (int ring = BeltRing + 1; ring < counts.Count; ring++)
            {
                if (counts[ring] < perRing)
                {
                    return ring;
                }
            }

            return Math.Max(BeltRing + 1, counts.Count);
        }

        /// <summary>
        /// A body this close to the player can be captured. Every body is caught just outside the
        /// belt, and big ones then move out to their own ring.
        /// </summary>
        public static float CaptureRadius(SimContext ctx)
        {
            return ctx.Tuning.FirstRingRadius + ctx.Tuning.CaptureMargin;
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

        /// <summary>Puts a free body into the player's orbit, on the ring its size belongs to.</summary>
        public static void Place(SimContext ctx, int index, double value)
        {
            BodyStore bodies = ctx.Bodies;
            int ring = RingFor(ctx, bodies.Rad[index]);
            while (ctx.RingCounts.Count <= ring)
            {
                ctx.RingCounts.Add(0);
            }

            ctx.RingCounts[ring]++;
            Vec2 offset = bodies.Pos[index] - ctx.Player.OrbitCenter;
            bodies.Phase[index] = BodyPhase.Orbiting;
            bodies.OrbitAngle[index] = MathF.Atan2(offset.Y, offset.X);
            bodies.OrbitRadius[index] = offset.Length;
            bodies.OrbitRing[index] = ring;
            bodies.OrbitValue[index] = value;
            ctx.State.OrbitCount++;
        }

        /// <summary>Frees the ring place of a body that is leaving the player's orbit.</summary>
        public static void Release(SimContext ctx, int index)
        {
            int ring = ctx.Bodies.OrbitRing[index];
            if (ring < ctx.RingCounts.Count && ctx.RingCounts[ring] > 0)
            {
                ctx.RingCounts[ring]--;
            }

            ctx.State.OrbitCount = Math.Max(0, ctx.State.OrbitCount - 1);
        }

        /// <summary>Makes a free body the moon of a host.</summary>
        public static void PlaceMoon(SimContext ctx, int index, int host, double value)
        {
            BodyStore bodies = ctx.Bodies;
            Vec2 offset = bodies.Pos[index] - bodies.Pos[host];
            bodies.Phase[index] = BodyPhase.Moon;
            bodies.Host[index] = host;
            bodies.OrbitAngle[index] = MathF.Atan2(offset.Y, offset.X);
            bodies.OrbitRadius[index] = offset.Length;
            bodies.OrbitValue[index] = value;
            bodies.MoonCount[host]++;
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
