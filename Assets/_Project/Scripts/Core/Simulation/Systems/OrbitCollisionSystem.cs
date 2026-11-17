using System;
using System.Collections.Generic;
using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Simulation.Events;

namespace IncrementalGalaxy.Core.Simulation.Systems
{
    /// <summary>
    /// Collisions of the player's moons. When a moon touches another moon or any body outside the
    /// orbit, the two combine into one moon. A moon that grows past the player's
    /// absorb limit splits in two. A body too big to absorb is another matter: a moon rams it,
    /// is taken by it, or passes it by (<see cref="MoonTheft"/>), so steering the orbit clear
    /// keeps the moons.
    /// </summary>
    internal sealed class OrbitCollisionSystem
    {
        private readonly List<int> _owned = new List<int>(64);
        private readonly List<int> _near = new List<int>(64);
        private readonly List<int> _largeInReach = new List<int>(16);
        private bool[] _isOwned = new bool[256];
        private float _ownedReach;

        /// <summary>
        /// Checks each of the player's bodies against the bodies near it, found through the grid,
        /// and against the few bodies too big to absorb that are close enough to touch the system.
        /// </summary>
        public void Update(SimContext ctx)
        {
            BodyStore bodies = ctx.Bodies;
            CollectOwned(ctx);
            if (_owned.Count == 0)
            {
                return;
            }

            CollectLargeInReach(ctx);

            // In a stage whose bodies leave each other alone, such as a galaxy's stars, they
            // pass through each other and through loose matter. Only big bodies still hit them.
            bool combines = ctx.CurrentStage.Orbits.BodiesCombine;
            float smallReach = ctx.Stats.AbsorbRatio;
            for (int o = 0; o < _owned.Count; o++)
            {
                // A body taken earlier in this pass has left the player's system, and its moons with it.
                int moon = _owned[o];
                _isOwned[moon] = _isOwned[moon] && OrbitRings.IsPlayers(bodies, moon);
                if (combines)
                {
                    ctx.Grid.FindNear(bodies.Pos[moon], bodies.Rad[moon] + smallReach, _near);
                    for (int k = 0; k < _near.Count && IsStillOurs(bodies, moon); k++)
                    {
                        TryCollide(ctx, moon, _near[k]);
                    }
                }

                for (int k = 0; k < _largeInReach.Count && IsStillOurs(bodies, moon); k++)
                {
                    TryCollide(ctx, moon, _largeInReach[k]);
                }
            }
        }

        /// <summary>
        /// The bodies too big to absorb that are close enough to the player to touch its system.
        /// Most are far away, so finding them once spares every body of the system the whole list.
        /// A body can only touch one of the player's if it comes within the furthest of them.
        /// </summary>
        private void CollectLargeInReach(SimContext ctx)
        {
            BodyStore bodies = ctx.Bodies;
            List<int> large = ctx.LargeBodies;
            Vec2 center = ctx.Player.Position;
            _largeInReach.Clear();
            for (int k = 0; k < large.Count; k++)
            {
                int index = large[k];
                float reach = _ownedReach + bodies.Rad[index];
                if ((bodies.Pos[index] - center).LengthSquared < reach * reach)
                {
                    _largeInReach.Add(index);
                }
            }
        }

        /// <summary>
        /// The player's bodies at the start of the pass, worked out once rather than for every
        /// pair, and how far the furthest of them reaches from the player.
        /// </summary>
        private void CollectOwned(SimContext ctx)
        {
            BodyStore bodies = ctx.Bodies;
            if (_isOwned.Length < bodies.Count)
            {
                _isOwned = new bool[bodies.Count * 2];
            }

            Vec2 center = ctx.Player.Position;
            _owned.Clear();
            _ownedReach = 0f;
            for (int i = 0; i < bodies.Count; i++)
            {
                _isOwned[i] = OrbitRings.IsPlayers(bodies, i);
                if (_isOwned[i])
                {
                    _owned.Add(i);
                    _ownedReach = MathF.Max(_ownedReach, (bodies.Pos[i] - center).Length + bodies.Rad[i]);
                }
            }
        }

        /// <summary>False once a body has been taken, or merged away, earlier in this pass.</summary>
        private bool IsStillOurs(BodyStore bodies, int index)
        {
            BodyPhase phase = bodies.Phase[index];
            return _isOwned[index] && (phase == BodyPhase.Orbiting || phase == BodyPhase.Moon);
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
            // trade places without touching. Nor does one still travelling to its lane, or a
            // moon carried along by one that is.
            if (_isOwned[other] && (SharesLane(bodies, moon, other) || OrbitRings.IsTravelling(bodies, moon) || OrbitRings.IsTravelling(bodies, other)))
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
            if (phase == BodyPhase.Free && bodies.Rad[other] < OrbitRings.SmallestCapture(ctx))
            {
                return false;
            }

            // A body taken from the player is not matter to merge with: it is there to be won
            // back whole, so the player's bodies pass it by, in a thief's orbit or flying free.
            if (bodies.Lost[other] > 0f)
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
        /// first on a tie). Against anything else the moon takes it, unless it is a body too big
        /// for the player to absorb. <see cref="MoonTheft"/> says what happens then.
        /// </summary>
        private void Merge(SimContext ctx, int moon, int other)
        {
            BodyStore bodies = ctx.Bodies;
            bool otherIsBig = bodies.Phase[other] == BodyPhase.Free && bodies.Rad[other] > ctx.Stats.AbsorbRatio;
            if (otherIsBig)
            {
                // A body too big to absorb is not merged with: it is rammed, it takes the moon,
                // or the moon passes it by.
                _isOwned[moon] = MoonTheft.Meet(ctx, moon, other);
                return;
            }

            bool moonWins = !OrbitRings.IsPlayers(bodies, other) || bodies.Rad[moon] >= bodies.Rad[other];
            int winner = moonWins ? moon : other;
            int loser = moonWins ? other : moon;
            float grown = MathF.Sqrt((bodies.Rad[winner] * bodies.Rad[winner]) + (bodies.Rad[loser] * bodies.Rad[loser]));

            // The loser's moons go to whoever took it, so no system is flung loose.
            Vec2 lost = bodies.Pos[loser];
            float lostRadius = bodies.Rad[loser];
            int lostType = bodies.Type[loser];
            OrbitRings.HandOverMoons(ctx, loser, winner);
            SystemShaping.Remove(ctx, loser);
            ctx.Events.Add(new AbsorbEvent(lost, lostRadius, lostType, 0f));
            SystemShaping.Grow(ctx, winner, grown);
        }
    }
}
