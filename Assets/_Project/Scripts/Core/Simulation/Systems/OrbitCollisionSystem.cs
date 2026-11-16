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

                    if (CanCollide(ctx, moon, other) && Overlaps(bodies, moon, other))
                    {
                        Merge(ctx, moon, other);
                    }
                }
            }
        }

        private static bool CanCollide(SimContext ctx, int moon, int other)
        {
            BodyStore bodies = ctx.Bodies;
            if (other == moon || bodies.Timer[other] > 0f || bodies.Host[moon] == other || bodies.Host[other] == moon)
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

            if (grown > ctx.Stats.AbsorbRatio)
            {
                BreakApart(ctx, winner);
                return;
            }

            double value = OrbitRings.ValueOf(ctx, winner);
            bodies.OrbitValue[winner] = bodies.Phase[winner] == BodyPhase.Moon ? value * ctx.Tuning.MoonValueShare : value;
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

        /// <summary>An overgrown moon leaves the orbit and breaks into pieces that drift near it.</summary>
        private static void BreakApart(SimContext ctx, int index)
        {
            BodyStore bodies = ctx.Bodies;
            Vec2 outward = bodies.Pos[index] - ctx.Player.Position;
            Vec2 direction = outward.LengthSquared > MinDirection ? outward.Normalized : Vec2.Right;
            float radius = bodies.Rad[index];
            int type = bodies.Type[index];
            Vec2 origin = bodies.Pos[index];
            Fragments.Eject(ctx, origin, radius, bodies.Vel[index], radius * radius, type, direction, true, true, ctx.Tuning.MergeBreakSpeed);
            Remove(ctx, index);
            ctx.Events.Add(new ShatterEvent(origin, radius, type, direction, true));
        }
    }
}
