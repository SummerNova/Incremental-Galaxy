using System;
using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Simulation.Events;

namespace IncrementalGalaxy.Core.Simulation.Systems
{
    /// <summary>
    /// What happens to a body in the player's system when it grows: it climbs the body ladder
    /// (a gas giant grown to a star's size becomes a star), and past its size limit it splits
    /// into two halves that both stay. A system pushed over its slots by a split takes in its
    /// smallest body. Merging and falling in both grow bodies through here.
    /// </summary>
    internal static class SystemShaping
    {
        private const float MinDirection = 0.0001f;

        /// <summary>Room kept free in the body store, so a split never fills it.</summary>
        private const int BodyHeadroom = 32;

        /// <summary>Sets a body of the player's to a new, bigger radius, then evolves, splits or revalues it.</summary>
        public static void Grow(SimContext ctx, int index, float radius)
        {
            BodyStore bodies = ctx.Bodies;
            bodies.Rad[index] = radius;
            Evolve(ctx, index);
            if (radius > OrbitRings.SizeLimit(ctx, index))
            {
                Split(ctx, index);
                return;
            }

            UpdateValue(ctx, index);
            ctx.Lanes.NoteResized(ctx, index, OrbitRings.FootprintAt(ctx, index, radius));
        }

        /// <summary>Takes a body out of its system for good.</summary>
        public static void Remove(SimContext ctx, int index)
        {
            BodyStore bodies = ctx.Bodies;
            if (bodies.Phase[index] == BodyPhase.Orbiting)
            {
                OrbitRings.Release(ctx, index);
            }
            else if (bodies.Phase[index] == BodyPhase.Moon)
            {
                OrbitRings.ReleaseMoon(ctx, index);
            }

            bodies.Phase[index] = BodyPhase.Removed;
        }

        /// <summary>Re-reads what a body earns from its size and kind.</summary>
        public static void UpdateValue(SimContext ctx, int index)
        {
            BodyStore bodies = ctx.Bodies;
            double value = OrbitRings.ValueOf(ctx, index);
            bodies.OrbitValue[index] = bodies.Phase[index] == BodyPhase.Moon ? value * ctx.Tuning.MoonValueShare : value;
        }

        /// <summary>
        /// Checks whether a body of the player's has grown into the next kind of body, now that
        /// the player has grown. It keeps its size against the player, so its real size grew too.
        /// </summary>
        public static void Reconsider(SimContext ctx, int index)
        {
            BodyStore bodies = ctx.Bodies;
            int before = bodies.Type[index];
            Evolve(ctx, index);
            if (bodies.Type[index] != before)
            {
                UpdateValue(ctx, index);
            }
        }

        /// <summary>Moves a body up the ladder to the kind of body its size now is, if it has grown into one.</summary>
        private static void Evolve(SimContext ctx, int index)
        {
            BodyStore bodies = ctx.Bodies;
            int type = bodies.Type[index];
            bool isRich = ctx.Definition.BodyTypes[type].IsRich;
            bodies.Type[index] = ctx.Ladder.TypeFor(type, bodies.Rad[index], ctx.Player.LogScale, isRich);
        }

        /// <summary>
        /// An overgrown body splits into two halves of equal area, side by side along its orbit,
        /// and both stay where it was in the system. They can't merge again for a moment, so the
        /// crowd's pressure can move them apart. If that leaves the system with more bodies than
        /// it has room for, the smallest is taken in to make room, which can be one of the halves.
        /// </summary>
        private static void Split(SimContext ctx, int index)
        {
            BodyStore bodies = ctx.Bodies;
            bool isMoon = bodies.Phase[index] == BodyPhase.Moon;
            float radius = bodies.Rad[index];
            float half = radius / MathF.Sqrt(2f);

            // The two halves take the place of the one body. The first half keeps its moons, so
            // it still needs the room of their lane.
            float kept = OrbitRings.FootprintAt(ctx, index, half);
            bool hasRoom = bodies.Count < ctx.Tuning.MaxBodies - BodyHeadroom
                && (isMoon || ctx.Lanes.HasRoomToSplit(ctx, index, kept, half));
            if (!hasRoom)
            {
                // No room for a second body, in the store or in the lanes: it stays whole, at its size limit.
                float limit = OrbitRings.SizeLimit(ctx, index);
                bodies.Rad[index] = limit;
                UpdateValue(ctx, index);
                ctx.Lanes.NoteResized(ctx, index, OrbitRings.FootprintAt(ctx, index, limit));
                return;
            }

            int host = isMoon ? bodies.Host[index] : BodyStore.NoHost;
            Vec2 parent = isMoon ? bodies.Pos[host] : ctx.Player.Position;
            Vec2 center = bodies.Pos[index];
            Vec2 outward = center - parent;
            Vec2 direction = outward.LengthSquared > MinDirection ? outward.Normalized : Vec2.Right;
            Vec2 along = new Vec2(-direction.Y, direction.X);
            float spacing = half * ctx.Tuning.SplitSpacing;

            bodies.Rad[index] = half;
            bodies.Pos[index] = center - (along * spacing);
            int twin = bodies.Add(center + (along * spacing), bodies.Vel[index], half, bodies.Type[index], ctx.Random.NextFloat());
            if (isMoon)
            {
                OrbitRings.Attach(ctx, twin, host);
            }
            else
            {
                bodies.Phase[twin] = BodyPhase.Orbiting;
                ctx.State.OrbitCount++;
                ctx.Lanes.NoteJoined(ctx, twin, half);
            }

            // The lanes are told at once, so nothing else that asks in this step counts the
            // body at its old size, or misses its twin.
            ctx.Lanes.NoteResized(ctx, index, kept);

            // Each half takes the orbit its new place describes, so they start side by side on the same lane.
            OrbitRings.Seat(ctx, index);
            OrbitRings.Seat(ctx, twin);
            bodies.Timer[index] = ctx.Tuning.SplitGraceSeconds;
            bodies.Timer[twin] = ctx.Tuning.SplitGraceSeconds;
            UpdateValue(ctx, index);
            UpdateValue(ctx, twin);
            ctx.Events.Add(new ShatterEvent(center, radius, bodies.Type[index], along, false));
            MakeRoom(ctx, host);
        }

        /// <summary>Takes in the smallest bodies of a system until it fits its slots again.</summary>
        private static void MakeRoom(SimContext ctx, int host)
        {
            BodyStore bodies = ctx.Bodies;
            if (host == BodyStore.NoHost)
            {
                while (ctx.State.OrbitCount > ctx.OrbitSlots)
                {
                    int smallest = OrbitRings.FindSmallest(bodies, BodyStore.NoHost);
                    if (smallest < 0)
                    {
                        return;
                    }

                    OrbitRings.Release(ctx, smallest);
                    ContactSystem.Absorb(ctx, smallest);

                    // Its moons can't join a full orbit, so they fly free.
                    OrbitRings.HandOverMoons(ctx, smallest, BodyStore.NoHost);
                }

                return;
            }

            while (bodies.MoonCount[host] > ctx.Tuning.MoonSlots)
            {
                int smallest = OrbitRings.FindSmallest(bodies, host);
                if (smallest < 0)
                {
                    return;
                }

                bodies.Rad[host] = MathF.Sqrt((bodies.Rad[host] * bodies.Rad[host]) + (bodies.Rad[smallest] * bodies.Rad[smallest]));
                ctx.Events.Add(new AbsorbEvent(bodies.Pos[smallest], bodies.Rad[smallest], bodies.Type[smallest], 0f));
                OrbitRings.HandOverMoons(ctx, smallest, host);
                Remove(ctx, smallest);
            }
        }
    }
}
