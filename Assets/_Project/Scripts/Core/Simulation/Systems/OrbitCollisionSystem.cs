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
        private readonly List<int> _owned = new List<int>(64);
        private readonly List<int> _near = new List<int>(64);
        private bool[] _isOwned = new bool[256];

        /// <summary>
        /// Checks each of the player's bodies against the bodies near it, found through the grid,
        /// and against the few bodies too big to absorb, which can be anywhere in reach.
        /// </summary>
        public void Update(SimContext ctx)
        {
            BodyStore bodies = ctx.Bodies;
            CollectOwned(bodies);
            float smallReach = ctx.Stats.AbsorbRatio;
            List<int> large = ctx.LargeBodies;
            for (int o = 0; o < _owned.Count; o++)
            {
                int moon = _owned[o];
                ctx.Grid.FindNear(bodies.Pos[moon], bodies.Rad[moon] + smallReach, _near);
                for (int k = 0; k < _near.Count && IsLive(bodies, moon); k++)
                {
                    TryCollide(ctx, moon, _near[k]);
                }

                for (int k = 0; k < large.Count && IsLive(bodies, moon); k++)
                {
                    TryCollide(ctx, moon, large[k]);
                }
            }
        }

        /// <summary>The player's bodies at the start of the pass, worked out once rather than for every pair.</summary>
        private void CollectOwned(BodyStore bodies)
        {
            if (_isOwned.Length < bodies.Count)
            {
                _isOwned = new bool[bodies.Count * 2];
            }

            _owned.Clear();
            for (int i = 0; i < bodies.Count; i++)
            {
                _isOwned[i] = OrbitRings.IsPlayers(bodies, i);
                if (_isOwned[i])
                {
                    _owned.Add(i);
                }
            }
        }

        /// <summary>False once a body has been taken or merged away earlier in this pass.</summary>
        private static bool IsLive(BodyStore bodies, int index)
        {
            BodyPhase phase = bodies.Phase[index];
            return phase == BodyPhase.Orbiting || phase == BodyPhase.Moon;
        }

        private void TryCollide(SimContext ctx, int moon, int other)
        {
            BodyStore bodies = ctx.Bodies;
            if (!CanCollide(ctx, moon, other) || !Overlaps(bodies, moon, other))
            {
                return;
            }

            // Two of the player's bodies only meet when their orbits cross, which takes rough
            // steering. Bodies sharing a lane never combine: like real co-orbital bodies, they
            // trade places without touching. Nor does one still travelling to its lane.
            bool isSpared = SharesLane(bodies, moon, other) || bodies.Transit[moon] > 0f || bodies.Transit[other] > 0f;
            if (_isOwned[other] && isSpared)
            {
                return;
            }

            Merge(ctx, moon, other);
        }

        /// <summary>True for two bodies on the same lane around the same parent.</summary>
        private static bool SharesLane(BodyStore bodies, int a, int b)
        {
            return bodies.Phase[a] == bodies.Phase[b] && bodies.Host[a] == bodies.Host[b] && bodies.Lane[a] == bodies.Lane[b];
        }

        private bool CanCollide(SimContext ctx, int moon, int other)
        {
            BodyStore bodies = ctx.Bodies;
            if (other == moon || bodies.Timer[other] > 0f || bodies.Timer[moon] > 0f)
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

            // Two of the player's moons meet once, not twice, and a body never hits its own host or moon.
            if (_isOwned[other] && other < moon)
            {
                return false;
            }

            return !OrbitRings.AreRelated(bodies, moon, other);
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

            // The loser's moons go to whoever took it, so no system is flung loose.
            Vec2 lost = bodies.Pos[loser];
            float lostRadius = bodies.Rad[loser];
            int lostType = bodies.Type[loser];
            OrbitRings.HandOverMoons(ctx, loser, winner);
            SystemShaping.Remove(ctx, loser);
            ctx.Events.Add(new AbsorbEvent(lost, lostRadius, lostType, 0f));

            if (!winnerIsPlayers)
            {
                bodies.Rad[winner] = grown;
                return;
            }

            SystemShaping.Grow(ctx, winner, grown);
        }
    }
}
