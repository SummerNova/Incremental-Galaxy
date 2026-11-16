using System;
using System.Collections.Generic;
using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Simulation.Events;

namespace IncrementalGalaxy.Core.Simulation.Systems
{
    /// <summary>
    /// Collisions of the player's moons. When a moon touches another moon or any body outside the
    /// orbit, the two combine into one moon. A moon that grows past the player's
    /// absorb limit breaks apart into pieces near the orbit. A body too big to absorb that
    /// hits a moon takes it, so steering the orbit clear of big bodies keeps the moons.
    /// </summary>
    internal sealed class OrbitCollisionSystem
    {
        private const float MinDirection = 0.0001f;

        /// <summary>How far apart the halves of a split start, centre to centre, in half radii either side.</summary>
        private const float SplitSpacing = 1.05f;

        private readonly List<int> _owned = new List<int>(32);

        public void Update(SimContext ctx)
        {
            BodyStore bodies = ctx.Bodies;
            _owned.Clear();
            for (int i = 0; i < bodies.Count; i++)
            {
                if (OrbitRings.IsPlayers(bodies, i))
                {
                    _owned.Add(i);
                }
            }

            for (int o = 0; o < _owned.Count; o++)
            {
                int moon = _owned[o];
                for (int other = 0; other < bodies.Count; other++)
                {
                    if (!OrbitRings.IsPlayers(bodies, moon))
                    {
                        // Taken or broken earlier in this pass.
                        break;
                    }

                    if (!CanCollide(ctx, moon, other) || !Overlaps(bodies, moon, other))
                    {
                        continue;
                    }

                    // Two of the player's own bodies only combine in a real impact. A gentle touch,
                    // as in a crowded orbit, just pushes them apart, so a galaxy can stay dense.
                    if (OrbitRings.IsPlayers(bodies, other) && ClosingSpeed(bodies, moon, other) < ctx.Tuning.MoonMergeSpeed)
                    {
                        PushApart(bodies, moon, other);
                        continue;
                    }

                    Merge(ctx, moon, other);
                }
            }
        }

        private static bool CanCollide(SimContext ctx, int moon, int other)
        {
            BodyStore bodies = ctx.Bodies;
            if (other == moon || bodies.Timer[other] > 0f || bodies.Timer[moon] > 0f || OrbitRings.AreRelated(bodies, moon, other))
            {
                return false;
            }

            BodyPhase phase = bodies.Phase[other];
            if (phase != BodyPhase.Free && phase != BodyPhase.Orbiting && phase != BodyPhase.Moon)
            {
                return false;
            }

            // Dust, too small to capture, drifts through the orbit to the player instead.
            if (phase == BodyPhase.Free && bodies.Rad[other] < ctx.Tuning.CaptureMinRatio)
            {
                return false;
            }

            // Two of the player's moons meet once, not twice.
            return !OrbitRings.IsPlayers(bodies, other) || other > moon;
        }

        /// <summary>How fast two bodies are coming together along the line between them. Negative when parting.</summary>
        private static float ClosingSpeed(BodyStore bodies, int a, int b)
        {
            Vec2 apart = bodies.Pos[b] - bodies.Pos[a];
            float distance = apart.Length;
            if (distance < MinDirection)
            {
                return float.MaxValue;
            }

            return -Vec2.Dot(bodies.Vel[b] - bodies.Vel[a], apart / distance);
        }

        /// <summary>Moves two touching bodies apart until they only just touch, the lighter one further.</summary>
        private static void PushApart(BodyStore bodies, int a, int b)
        {
            Vec2 apart = bodies.Pos[b] - bodies.Pos[a];
            float distance = apart.Length;
            if (distance < MinDirection)
            {
                return;
            }

            float overlap = bodies.Rad[a] + bodies.Rad[b] - distance;
            float massA = bodies.Rad[a] * bodies.Rad[a];
            float massB = bodies.Rad[b] * bodies.Rad[b];
            Vec2 normal = apart / distance;
            bodies.Pos[a] -= normal * (overlap * massB / (massA + massB));
            bodies.Pos[b] += normal * (overlap * massA / (massA + massB));
        }

        private static bool Overlaps(BodyStore bodies, int a, int b)
        {
            float reach = bodies.Rad[a] + bodies.Rad[b];
            return (bodies.Pos[a] - bodies.Pos[b]).LengthSquared < reach * reach;
        }

        /// <summary>
        /// Who takes whom. Between two of the player's moons, the bigger takes the smaller (the
        /// first on a tie). Against anything else, the moon takes it, unless it is a body too big
        /// for the player to absorb: those bigger bodies take the moon.
        /// </summary>
        private static void Merge(SimContext ctx, int moon, int other)
        {
            BodyStore bodies = ctx.Bodies;
            bool otherIsBig = bodies.Phase[other] == BodyPhase.Free && bodies.Rad[other] > ctx.Stats.AbsorbRatio;
            bool moonWins = OrbitRings.IsPlayers(bodies, other) ? bodies.Rad[moon] >= bodies.Rad[other] : !otherIsBig;
            int winner = moonWins ? moon : other;
            int loser = moonWins ? other : moon;
            float grown = MathF.Sqrt((bodies.Rad[winner] * bodies.Rad[winner]) + (bodies.Rad[loser] * bodies.Rad[loser]));
            bool winnerIsPlayers = OrbitRings.IsPlayers(bodies, winner);
            if (!winnerIsPlayers)
            {
                grown = MathF.Max(bodies.Rad[winner], MathF.Min(grown, ctx.Tuning.ForagerMaxRadius));
            }

            Remove(ctx, loser);
            bodies.Rad[winner] = grown;
            ctx.Events.Add(new AbsorbEvent(bodies.Pos[loser], bodies.Rad[loser], bodies.Type[loser], 0f));

            if (!winnerIsPlayers)
            {
                return;
            }

            if (grown > OrbitRings.SizeLimit(ctx, winner))
            {
                Split(ctx, winner);
                return;
            }

            UpdateValue(ctx, winner);
        }

        private static void UpdateValue(SimContext ctx, int index)
        {
            BodyStore bodies = ctx.Bodies;
            double value = OrbitRings.ValueOf(ctx, index);
            bodies.OrbitValue[index] = bodies.Phase[index] == BodyPhase.Moon ? value * ctx.Tuning.MoonValueShare : value;
        }

        private static void Remove(SimContext ctx, int index)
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
            int host = isMoon ? bodies.Host[index] : BodyStore.NoHost;
            Vec2 parent = isMoon ? bodies.Pos[host] : ctx.Player.Position;
            Vec2 center = bodies.Pos[index];
            Vec2 outward = center - parent;
            Vec2 direction = outward.LengthSquared > MinDirection ? outward.Normalized : Vec2.Right;
            Vec2 along = new Vec2(-direction.Y, direction.X);
            float radius = bodies.Rad[index];
            float half = radius / MathF.Sqrt(2f);

            bodies.Rad[index] = half;
            bodies.Pos[index] = center - (along * (half * SplitSpacing));
            int twin = bodies.Add(center + (along * (half * SplitSpacing)), bodies.Vel[index], half, bodies.Type[index], ctx.Random.NextFloat());
            if (isMoon)
            {
                bodies.Phase[twin] = BodyPhase.Moon;
                bodies.Host[twin] = host;
                bodies.MoonCount[host]++;
            }
            else
            {
                bodies.Phase[twin] = BodyPhase.Orbiting;
                ctx.State.OrbitCount++;
            }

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
                Remove(ctx, smallest);
            }
        }
    }
}
