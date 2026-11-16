using System;
using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Simulation.Events;

namespace IncrementalGalaxy.Core.Simulation.Systems
{
    /// <summary>
    /// Breaks pieces off bodies. The pieces are always small enough for the player to absorb,
    /// so ramming things pays off.
    /// </summary>
    internal static class Fragments
    {
        private const int MaxFragments = 12;
        private const float FullShatterThreshold = 0.999f;
        private const float EdibleMargin = 0.9f;
        private const int BodyHeadroom = 32;
        private const float ChipSpread = 1.2f;
        private const float MinSpeedFactor = 0.5f;
        private const float MaxSpeedFactor = 1.25f;

        /// <summary>
        /// Breaks a fraction of a body's mass off as fragments flying roughly along "direction".
        /// Returns true when nothing of the body is left.
        /// </summary>
        public static bool Chip(SimContext ctx, int index, float fraction, Vec2 direction)
        {
            BodyStore bodies = ctx.Bodies;
            SimTuning tuning = ctx.Tuning;
            float radius = bodies.Rad[index];
            float area = radius * radius;
            bool destroyed = fraction >= FullShatterThreshold;
            float chipArea = destroyed ? area : area * MathUtil.Clamp01(fraction);

            // Enough pieces that each one is small enough to absorb.
            float maxFragmentRadius = ctx.Stats.AbsorbRatio * EdibleMargin;
            int wanted = destroyed ? tuning.ChipFragments * 2 : tuning.ChipFragments;
            int needed = (int)MathF.Ceiling(chipArea / (maxFragmentRadius * maxFragmentRadius));
            int count = Math.Clamp(Math.Max(wanted, needed), 1, MaxFragments);
            float fragmentRadius = MathF.Min(MathF.Sqrt(chipArea / count), maxFragmentRadius);

            int type = bodies.Type[index];
            Vec2 origin = bodies.Pos[index];
            Vec2 baseVelocity = bodies.Vel[index];
            Vec2 forward = direction.LengthSquared > 0.0001f ? direction.Normalized : Vec2.Right;
            float baseAngle = MathF.Atan2(forward.Y, forward.X);

            bool hasRoom = bodies.Count + count < tuning.MaxBodies - BodyHeadroom;
            if (hasRoom && fragmentRadius >= tuning.MinBodyRadius)
            {
                for (int k = 0; k < count; k++)
                {
                    float spread = destroyed ? ctx.Random.Range(-MathF.PI, MathF.PI) : ctx.Random.Range(-ChipSpread, ChipSpread);
                    Vec2 fragmentDirection = Vec2.FromAngle(baseAngle + spread);
                    float speed = tuning.FragmentSpeed * ctx.Random.Range(MinSpeedFactor, MaxSpeedFactor);
                    Vec2 position = origin + (fragmentDirection * (radius * ctx.Random.Range(0.3f, 0.9f)));
                    bodies.Add(position, baseVelocity + (fragmentDirection * speed), fragmentRadius, type, ctx.Random.NextFloat());
                }
            }

            if (destroyed)
            {
                bodies.Phase[index] = BodyPhase.Removed;
            }
            else
            {
                bodies.Rad[index] = MathF.Sqrt(area - chipArea);
            }

            ctx.State.Shattered++;
            ctx.Events.Add(new ShatterEvent(origin, radius, type, forward, destroyed));
            return destroyed;
        }
    }
}
