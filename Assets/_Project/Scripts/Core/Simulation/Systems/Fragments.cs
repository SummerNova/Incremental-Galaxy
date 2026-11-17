using System;
using System.Collections.Generic;
using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Simulation.Events;

namespace IncrementalGalaxy.Core.Simulation.Systems
{
    /// <summary>
    /// Breaks pieces off bodies. The pieces are always small enough for the player to absorb,
    /// so ramming things pays off. Pieces from a collision spray out from the point of impact to
    /// both sides, across the line of the hit. Pieces from a blast fly away from it.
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
        private const float MinDirection = 0.0001f;

        /// <summary>How widely, in radians, pieces fan out around each side of an impact.</summary>
        private const float SideSpread = 0.45f;

        /// <summary>How far from the impact point pieces start, in their own radii, so they don't overlap.</summary>
        private const float SideStartMin = 1f;
        private const float SideStartMax = 2.2f;

        /// <summary>
        /// Breaks a fraction of a body's mass off in a collision. The pieces start at the point of
        /// impact and spray out to both sides, across the line of the hit ("normal"). Returns true
        /// when nothing of the body is left.
        /// </summary>
        public static bool ChipAtImpact(SimContext ctx, int index, float fraction, Vec2 impact, Vec2 normal)
        {
            BodyStore bodies = ctx.Bodies;
            float radius = bodies.Rad[index];
            float area = radius * radius;
            bool destroyed = fraction >= FullShatterThreshold;
            float chipArea = destroyed ? area : area * MathUtil.Clamp01(fraction);
            int type = bodies.Type[index];
            Vec2 across = Across(normal);

            EjectSideways(ctx, impact, bodies.Vel[index], chipArea, type, normal, true);
            Shrink(ctx, index, area, chipArea, destroyed);
            ctx.Events.Add(new ShatterEvent(impact, radius, type, across, destroyed));
            return destroyed;
        }

        /// <summary>
        /// Breaks a fraction of a body's mass off in a blast, such as the shockwave. The pieces fly
        /// roughly along "direction", away from the blast. Returns true when nothing of the body is left.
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
            Vec2 forward = direction.LengthSquared > MinDirection ? direction.Normalized : Vec2.Right;

            EjectCone(ctx, origin, radius, bodies.Vel[index], chipArea, type, forward, destroyed);
            Shrink(ctx, index, area, chipArea, destroyed);
            ctx.Events.Add(new ShatterEvent(origin, radius, type, forward, destroyed));
            return destroyed;
        }

        /// <summary>
        /// Adds pieces with a total area of "area" at a point of impact, half spraying to each side
        /// across the line of the hit. "withGrace" pieces can't be absorbed for a moment: an impact
        /// next to the player would otherwise hand the pieces straight to it.
        /// </summary>
        public static void EjectSideways(SimContext ctx, Vec2 impact, Vec2 baseVelocity, float area, int type, Vec2 normal, bool withGrace)
        {
            BodyStore bodies = ctx.Bodies;
            SimTuning tuning = ctx.Tuning;
            if (!TrySize(ctx, area, false, out int count, out float fragmentRadius))
            {
                return;
            }

            Vec2 across = Across(normal);
            float acrossAngle = MathF.Atan2(across.Y, across.X);
            for (int k = 0; k < count; k++)
            {
                // Alternate sides, so the spray is even on both.
                float side = (k % 2) == 0 ? 0f : MathF.PI;
                Vec2 direction = Vec2.FromAngle(acrossAngle + side + ctx.Random.Range(-SideSpread, SideSpread));
                float speed = tuning.FragmentSpeed * ctx.Random.Range(MinSpeedFactor, MaxSpeedFactor);
                Vec2 position = impact + (direction * (fragmentRadius * ctx.Random.Range(SideStartMin, SideStartMax)));
                int added = bodies.Add(position, baseVelocity + (direction * speed), fragmentRadius, type, ctx.Random.NextFloat());
                if (withGrace)
                {
                    bodies.Timer[added] = tuning.EjectGraceSeconds;
                }
            }
        }

        /// <summary>True when this much area can leave a body as pieces: there is room for them, and they are not too small to exist.</summary>
        public static bool CanBreakOff(SimContext ctx, float area)
        {
            return TrySize(ctx, area, false, out int _, out float _);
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

        /// <summary>The direction across the line of a hit.</summary>
        private static Vec2 Across(Vec2 normal)
        {
            Vec2 along = normal.LengthSquared > MinDirection ? normal.Normalized : Vec2.Right;
            return new Vec2(-along.Y, along.X);
        }

        private static void Shrink(SimContext ctx, int index, float area, float chipArea, bool destroyed)
        {
            BodyStore bodies = ctx.Bodies;
            if (destroyed)
            {
                bodies.Phase[index] = BodyPhase.Removed;
            }
            else
            {
                bodies.Rad[index] = MathF.Sqrt(area - chipArea);
            }

            ctx.State.Shattered++;
        }

        /// <summary>How many pieces, and how big, so that each one is small enough to absorb.</summary>
        private static bool TrySize(SimContext ctx, float area, bool many, out int count, out float fragmentRadius)
        {
            SimTuning tuning = ctx.Tuning;
            float maxFragmentRadius = ctx.Stats.AbsorbRatio * EdibleMargin;
            int wanted = many ? tuning.ChipFragments * 2 : tuning.ChipFragments;
            int needed = (int)MathF.Ceiling(area / (maxFragmentRadius * maxFragmentRadius));
            count = Math.Clamp(Math.Max(wanted, needed), 1, MaxFragments);
            fragmentRadius = MathF.Min(MathF.Sqrt(area / count), maxFragmentRadius);
            bool hasRoom = ctx.Bodies.Count + count < tuning.MaxBodies - BodyHeadroom;
            return hasRoom && fragmentRadius >= tuning.MinBodyRadius;
        }

        /// <summary>Pieces from a blast: a cone along "direction", or all around for a body blown apart.</summary>
        private static void EjectCone(SimContext ctx, Vec2 origin, float originRadius, Vec2 baseVelocity, float area, int type, Vec2 direction, bool allAround)
        {
            BodyStore bodies = ctx.Bodies;
            SimTuning tuning = ctx.Tuning;
            if (!TrySize(ctx, area, allAround, out int count, out float fragmentRadius))
            {
                return;
            }

            float baseAngle = MathF.Atan2(direction.Y, direction.X);
            for (int k = 0; k < count; k++)
            {
                float spread = allAround ? ctx.Random.Range(-MathF.PI, MathF.PI) : ctx.Random.Range(-ChipSpread, ChipSpread);
                Vec2 fragmentDirection = Vec2.FromAngle(baseAngle + spread);
                float speed = tuning.FragmentSpeed * ctx.Random.Range(MinSpeedFactor, MaxSpeedFactor);
                Vec2 position = origin + (fragmentDirection * (originRadius * ctx.Random.Range(InnerSpawnDepth, OuterSpawnDepth)));
                bodies.Add(position, baseVelocity + (fragmentDirection * speed), fragmentRadius, type, ctx.Random.NextFloat());
            }
        }
    }
}
