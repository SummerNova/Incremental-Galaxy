using System;
using System.Collections.Generic;
using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Definitions;

namespace IncrementalGalaxy.Core.Simulation.Systems
{
    /// <summary>
    /// The bookkeeping of the rings that captured bodies circle on.
    /// Rings fill from the inside out, and each holds as many bodies as fit along it.
    /// </summary>
    internal static class OrbitRings
    {
        public static float RingRadius(SimTuning tuning, int ring)
        {
            return tuning.FirstRingRadius + (ring * tuning.RingSpacing);
        }

        public static int RingCapacity(SimTuning tuning, int ring)
        {
            return Math.Max(1, (int)(MathUtil.Tau * RingRadius(tuning, ring) / tuning.SlotArc));
        }

        /// <summary>The ring the next captured body would join.</summary>
        public static int NextRing(SimContext ctx)
        {
            List<int> counts = ctx.RingCounts;
            for (int ring = 0; ring < counts.Count; ring++)
            {
                if (counts[ring] < RingCapacity(ctx.Tuning, ring))
                {
                    return ring;
                }
            }

            return counts.Count;
        }

        /// <summary>A body this close to the player can be captured.</summary>
        public static float CaptureRadius(SimContext ctx)
        {
            return RingRadius(ctx.Tuning, NextRing(ctx)) + ctx.Tuning.CaptureMargin;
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

        /// <summary>Puts a free body into orbit on the next open ring.</summary>
        public static void Place(SimContext ctx, int index, double value)
        {
            BodyStore bodies = ctx.Bodies;
            int ring = NextRing(ctx);
            while (ctx.RingCounts.Count <= ring)
            {
                ctx.RingCounts.Add(0);
            }

            ctx.RingCounts[ring]++;
            Vec2 offset = bodies.Pos[index] - ctx.Player.Position;
            bodies.Phase[index] = BodyPhase.Orbiting;
            bodies.OrbitAngle[index] = MathF.Atan2(offset.Y, offset.X);
            bodies.OrbitRadius[index] = offset.Length;
            bodies.OrbitRing[index] = ring;
            bodies.OrbitValue[index] = value;
            ctx.State.OrbitCount++;
        }

        /// <summary>Frees the ring place of a body that is leaving orbit.</summary>
        public static void Release(SimContext ctx, int index)
        {
            int ring = ctx.Bodies.OrbitRing[index];
            if (ring < ctx.RingCounts.Count && ctx.RingCounts[ring] > 0)
            {
                ctx.RingCounts[ring]--;
            }

            ctx.State.OrbitCount = Math.Max(0, ctx.State.OrbitCount - 1);
        }

        /// <summary>The orbiting body that earns the least, or -1 when nothing orbits.</summary>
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
