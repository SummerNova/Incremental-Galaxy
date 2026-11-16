using System;
using System.Collections.Generic;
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
        private const float InnerSpawnDepth = 0.3f;
        private const float OuterSpawnDepth = 0.9f;

        /// <summary>Pieces broken off the player start just outside it, so they don't fall straight back in.</summary>
        private const float OutsideSpawnMin = 1.15f;
        private const float OutsideSpawnMax = 1.45f;

        /// <summary>
        /// Breaks a fraction of a body's mass off as fragments flying roughly along "direction".
        /// Returns true when nothing of the body is left.
        /// </summary>
        public static bool Chip(SimContext ctx, int index, float fraction, Vec2 direction)
        {
            BodyStore bodies = ctx.Bodies;
            float radius = bodies.Rad[index];
            float area = radius * radius;
            bool destroyed = fraction >= FullShatterThreshold;
            float chipArea = destroyed ? area : area * MathUtil.Clamp01(fraction);
            int type = bodies.Type[index];
            Vec2 origin = bodies.Pos[index];
            Vec2 forward = direction.LengthSquared > 0.0001f ? direction.Normalized : Vec2.Right;

            Eject(ctx, origin, radius, bodies.Vel[index], chipArea, type, forward, destroyed, false);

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

        /// <summary>
        /// Adds fragments with a total area of "area", each small enough to absorb. "allAround"
        /// scatters them in every direction instead of a cone along "direction". Pieces broken off
        /// the player or its orbit ("fromPlayer") start outside what broke and can't be absorbed for a moment.
        /// "speedScale" slows the pieces down, for breaks whose pieces should stay close.
        /// </summary>
        public static void Eject(SimContext ctx, Vec2 origin, float originRadius, Vec2 baseVelocity, float area, int type, Vec2 direction, bool allAround, bool fromPlayer, float speedScale = 1f)
        {
            BodyStore bodies = ctx.Bodies;
            SimTuning tuning = ctx.Tuning;
            float maxFragmentRadius = ctx.Stats.AbsorbRatio * EdibleMargin;
            int wanted = allAround ? tuning.ChipFragments * 2 : tuning.ChipFragments;
            int needed = (int)MathF.Ceiling(area / (maxFragmentRadius * maxFragmentRadius));
            int count = Math.Clamp(Math.Max(wanted, needed), 1, MaxFragments);
            float fragmentRadius = MathF.Min(MathF.Sqrt(area / count), maxFragmentRadius);
            bool hasRoom = bodies.Count + count < tuning.MaxBodies - BodyHeadroom;
            if (!hasRoom || fragmentRadius < tuning.MinBodyRadius)
            {
                return;
            }

            float minDepth = fromPlayer ? OutsideSpawnMin : InnerSpawnDepth;
            float maxDepth = fromPlayer ? OutsideSpawnMax : OuterSpawnDepth;
            Vec2 forward = direction.LengthSquared > 0.0001f ? direction.Normalized : Vec2.Right;
            float baseAngle = MathF.Atan2(forward.Y, forward.X);
            for (int k = 0; k < count; k++)
            {
                float spread = allAround ? ctx.Random.Range(-MathF.PI, MathF.PI) : ctx.Random.Range(-ChipSpread, ChipSpread);
                Vec2 fragmentDirection = Vec2.FromAngle(baseAngle + spread);
                float speed = tuning.FragmentSpeed * speedScale * ctx.Random.Range(MinSpeedFactor, MaxSpeedFactor);
                Vec2 position = origin + (fragmentDirection * (originRadius * ctx.Random.Range(minDepth, maxDepth)));
                int added = bodies.Add(position, baseVelocity + (fragmentDirection * speed), fragmentRadius, type, ctx.Random.NextFloat());
                if (fromPlayer)
                {
                    bodies.Timer[added] = tuning.EjectGraceSeconds;
                }
            }
        }

        /// <summary>
        /// The body type pieces broken off the player look like: the stage's rival type, which is
        /// the player's own kind of body.
        /// </summary>
        public static int PlayerFragmentType(SimContext ctx)
        {
            IReadOnlyList<SpawnEntryDef> spawns = ctx.CurrentStage.Spawns;
            for (int i = 0; i < spawns.Count; i++)
            {
                if (spawns[i].Category == SpawnCategory.Rival)
                {
                    return spawns[i].TypeIndex;
                }
            }

            return 0;
        }
    }
}
