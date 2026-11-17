using System;
using System.Collections.Generic;
using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Simulation.Events;

namespace IncrementalGalaxy.Core.Simulation.Systems
{
    /// <summary>
    /// Breaks pieces off bodies. The pieces are always small enough for the player to absorb,
    /// so ramming things pays off. They come as one big piece and a spray of smaller ones, and
    /// the smaller a piece is the faster it leaves, as in a real break-up (ADR 0014). Pieces
    /// from a collision start at the point of impact and fly out to both sides, across the
    /// line of the hit. Pieces from a blast fly away from it.
    /// </summary>
    internal static class Fragments
    {
        private const int MaxFragments = 12;
        private const float FullShatterThreshold = 0.999f;
        private const float EdibleMargin = 0.9f;
        private const int BodyHeadroom = 32;
        private const float ChipSpread = 1.2f;

        /// <summary>The biggest piece of a break leaves at this share of the fragment speed, and the smallest at the other.</summary>
        private const float SlowestFactor = 0.5f;
        private const float FastestFactor = 1.6f;

        /// <summary>How far a piece's speed may stray from its place in the series, either way.</summary>
        private const float SpeedJitter = 0.15f;
        private const float MinFalloff = 0.1f;

        /// <summary>Halvings used to find a falloff, which is far finer than a piece's size can show.</summary>
        private const int FalloffSearchSteps = 20;
        private const float InnerSpawnDepth = 0.3f;
        private const float OuterSpawnDepth = 0.9f;
        private const float MinDirection = 0.0001f;

        /// <summary>How widely, in radians, pieces fan out around each side of an impact.</summary>
        private const float SideSpread = 0.45f;

        /// <summary>How far from the impact point pieces start, in their own radii, so they don't overlap.</summary>
        private const float SideStartMin = 1f;
        private const float SideStartMax = 2.2f;

        /// <summary>
        /// Breaks a fraction of a body's mass off in a collision, in which the two bodies met at
        /// "speed". The pieces start at the point of impact and spray out to both sides, across
        /// the line of the hit ("normal"). Returns true when nothing of the body is left.
        /// </summary>
        public static bool ChipAtImpact(SimContext ctx, int index, float fraction, Vec2 impact, Vec2 normal, float speed)
        {
            BodyStore bodies = ctx.Bodies;
            float radius = bodies.Rad[index];
            float area = radius * radius;
            bool destroyed = fraction >= FullShatterThreshold;
            float chipArea = destroyed ? area : area * MathUtil.Clamp01(fraction);
            int type = bodies.Type[index];

            // The way out of the body where it was struck: its debris rises from there.
            Vec2 outward = impact - bodies.Pos[index];
            outward = outward.LengthSquared > MinDirection ? outward.Normalized : Vec2.Right;

            EjectSideways(ctx, impact, bodies.Vel[index], chipArea, type, normal, true);
            Shrink(ctx, index, area, chipArea, destroyed);
            ctx.Events.Add(new ShatterEvent(impact, radius, type, outward, destroyed, ShatterKind.Impact, speed, chipArea));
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
            ctx.Events.Add(new ShatterEvent(origin, radius, type, forward, destroyed, ShatterKind.Blast, 0f, chipArea));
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
            if (!TryPlan(ctx, area, false, out Pieces pieces))
            {
                return;
            }

            Vec2 across = Across(normal);
            float acrossAngle = MathF.Atan2(across.Y, across.X);
            for (int k = 0; k < pieces.Count; k++)
            {
                // Alternate sides, so the spray is even on both.
                float side = (k % 2) == 0 ? 0f : MathF.PI;
                float fragmentRadius = pieces.Radius(k);
                Vec2 direction = Vec2.FromAngle(acrossAngle + side + ctx.Random.Range(-SideSpread, SideSpread));
                float speed = tuning.FragmentSpeed * pieces.SpeedFactor(k) * ctx.Random.Range(1f - SpeedJitter, 1f + SpeedJitter);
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
            return TryPlan(ctx, area, false, out Pieces _);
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

        /// <summary>
        /// Plans the pieces an area breaks into: a falling series, each piece a share smaller
        /// than the one before. A bigger break makes more pieces. Where the biggest would still
        /// be too big to absorb, the sizes fall more slowly, so the pieces carry all of it, and
        /// where the smallest would be too small to exist there are fewer. Returns false when
        /// even one piece would be too small, or the body store has no room.
        /// </summary>
        private static bool TryPlan(SimContext ctx, float area, bool many, out Pieces pieces)
        {
            SimTuning tuning = ctx.Tuning;
            float biggestRadius = ctx.Stats.AbsorbRatio * EdibleMargin;
            float biggestAllowed = biggestRadius * biggestRadius;
            float smallestAllowed = tuning.MinBodyRadius * tuning.MinBodyRadius;

            // The fewest pieces that could carry it, and then the rest of the spray.
            int wanted = Math.Max(1, many ? tuning.ChipFragments * 2 : tuning.ChipFragments);
            int needed = Math.Max(1, (int)MathF.Ceiling(area / biggestAllowed));
            int count = Math.Clamp(needed + wanted - 1, 1, MaxFragments);

            float falloff = Math.Clamp(tuning.FragmentSizeFalloff, MinFalloff, 1f);
            float largest = Fit(area, biggestAllowed, count, ref falloff);
            while (count > 1 && largest * MathF.Pow(falloff, count - 1) < smallestAllowed)
            {
                count--;
                largest = Fit(area, biggestAllowed, count, ref falloff);
            }

            pieces = new Pieces(count, largest, falloff);
            bool hasRoom = ctx.Bodies.Count + count < tuning.MaxBodies - BodyHeadroom;
            return hasRoom && largest >= smallestAllowed;
        }

        /// <summary>
        /// The area of the biggest of "count" pieces that share "area". Where a series as steep
        /// as "falloff" would make it too big, the falloff is raised until it fits. Past that,
        /// with every piece at the biggest size, the rest of the area is lost.
        /// </summary>
        private static float Fit(float area, float biggestAllowed, int count, ref float falloff)
        {
            float largest = area / SeriesSum(falloff, count);
            if (largest <= biggestAllowed)
            {
                return largest;
            }

            falloff = FalloffFor(area / biggestAllowed, count, falloff);
            return MathF.Min(area / SeriesSum(falloff, count), biggestAllowed);
        }

        /// <summary>
        /// The falloff, no steeper than "steepest", at which "count" pieces in a falling series
        /// add up to "total" times the biggest of them.
        /// </summary>
        private static float FalloffFor(float total, int count, float steepest)
        {
            if (total >= count)
            {
                return 1f;
            }

            float low = steepest;
            float high = 1f;
            for (int step = 0; step < FalloffSearchSteps; step++)
            {
                float middle = (low + high) * 0.5f;
                if (SeriesSum(middle, count) < total)
                {
                    low = middle;
                }
                else
                {
                    high = middle;
                }
            }

            // The upper end, so the pieces never add up to less than is asked of them.
            return high;
        }

        /// <summary>1 + f + f^2 and so on, over "count" terms: how many times the biggest piece the whole series is.</summary>
        private static float SeriesSum(float falloff, int count)
        {
            float sum = 0f;
            float term = 1f;
            for (int k = 0; k < count; k++)
            {
                sum += term;
                term *= falloff;
            }

            return sum;
        }

        /// <summary>Pieces from a blast: a cone along "direction", or all around for a body blown apart.</summary>
        private static void EjectCone(SimContext ctx, Vec2 origin, float originRadius, Vec2 baseVelocity, float area, int type, Vec2 direction, bool allAround)
        {
            BodyStore bodies = ctx.Bodies;
            SimTuning tuning = ctx.Tuning;
            if (!TryPlan(ctx, area, allAround, out Pieces pieces))
            {
                return;
            }

            float baseAngle = MathF.Atan2(direction.Y, direction.X);
            for (int k = 0; k < pieces.Count; k++)
            {
                float spread = allAround ? ctx.Random.Range(-MathF.PI, MathF.PI) : ctx.Random.Range(-ChipSpread, ChipSpread);
                Vec2 fragmentDirection = Vec2.FromAngle(baseAngle + spread);
                float speed = tuning.FragmentSpeed * pieces.SpeedFactor(k) * ctx.Random.Range(1f - SpeedJitter, 1f + SpeedJitter);
                Vec2 position = origin + (fragmentDirection * (originRadius * ctx.Random.Range(InnerSpawnDepth, OuterSpawnDepth)));
                bodies.Add(position, baseVelocity + (fragmentDirection * speed), pieces.Radius(k), type, ctx.Random.NextFloat());
            }
        }

        /// <summary>The pieces of one break: how many, how big the biggest is, and how fast the sizes fall.</summary>
        private readonly struct Pieces
        {
            public readonly int Count;
            private readonly float _largestArea;
            private readonly float _falloff;

            public Pieces(int count, float largestArea, float falloff)
            {
                Count = count;
                _largestArea = largestArea;
                _falloff = falloff;
            }

            /// <summary>The radius of piece "k", counting from the biggest at 0.</summary>
            public float Radius(int k)
            {
                return MathF.Sqrt(_largestArea * MathF.Pow(_falloff, k));
            }

            /// <summary>How fast piece "k" leaves, against the fragment speed: the biggest slowest, the smallest fastest.</summary>
            public float SpeedFactor(int k)
            {
                float along = Count > 1 ? k / (float)(Count - 1) : 0.5f;
                return SlowestFactor + ((FastestFactor - SlowestFactor) * along);
            }
        }
    }
}
