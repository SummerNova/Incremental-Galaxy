using System;
using IncrementalGalaxy.Core.Definitions;

namespace IncrementalGalaxy.Core.Simulation.Systems
{
    /// <summary>
    /// The size of the galaxy the player has gathered: every body in its system counts, moons
    /// and moons of moons included, and bigger bodies count a little more (small, medium or large
    /// worth, from the tuning).
    /// </summary>
    internal static class GalaxyCount
    {
        /// <summary>Guards against dividing by zero for a zero absorb limit.</summary>
        private const float MinAbsorbRatio = 0.01f;

        public static int Score(SimContext ctx)
        {
            BodyStore bodies = ctx.Bodies;
            int score = 0;
            for (int i = 0; i < bodies.Count; i++)
            {
                if (OrbitRings.IsPlayers(bodies, i))
                {
                    score += WorthOf(ctx, bodies.Rad[i]);
                }
            }

            return score;
        }

        /// <summary>
        /// A body's worth by its size against the player. The player's bodies keep that size as
        /// it grows, so growing never shrinks the count.
        /// </summary>
        public static int WorthOf(SimContext ctx, float radius)
        {
            SimTuning tuning = ctx.Tuning;
            float share = radius / Math.Max(ctx.Stats.AbsorbRatio, MinAbsorbRatio);
            if (share >= tuning.GalaxyLargeShare)
            {
                return tuning.GalaxyLargeWorth;
            }

            return share >= tuning.GalaxyMediumShare ? tuning.GalaxyMediumWorth : tuning.GalaxySmallWorth;
        }
    }
}
