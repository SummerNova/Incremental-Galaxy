using System;
using IncrementalGalaxy.Core.Definitions;

namespace IncrementalGalaxy.Core.Simulation.Systems
{
    /// <summary>
    /// The size of the galaxy the player has gathered: every body in its system counts, moons
    /// and moons of moons included, and bigger bodies count a little more (1, 3 or 5).
    /// </summary>
    internal static class GalaxyCount
    {
        public const int SmallWorth = 1;
        public const int MediumWorth = 3;
        public const int LargeWorth = 5;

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
        /// A body's worth by its size. Size is measured against the player as it was when it
        /// entered its stage, so the player growing doesn't shrink the count.
        /// </summary>
        public static int WorthOf(SimContext ctx, float radius)
        {
            SimTuning tuning = ctx.Tuning;
            PlayerState player = ctx.Player;
            float scale = (float)Math.Sqrt(player.Mass / Math.Max(player.StageStartMass, 1e-9d));
            float share = radius * scale / Math.Max(ctx.Stats.AbsorbRatio, 0.01f);
            if (share >= tuning.GalaxyLargeShare)
            {
                return LargeWorth;
            }

            return share >= tuning.GalaxyMediumShare ? MediumWorth : SmallWorth;
        }
    }
}
