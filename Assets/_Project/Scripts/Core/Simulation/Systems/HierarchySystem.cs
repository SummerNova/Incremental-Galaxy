using System.Collections.Generic;
using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Definitions;

namespace IncrementalGalaxy.Core.Simulation.Systems
{
    /// <summary>
    /// Lets the player's systems rearrange themselves, as patched conics do: every body belongs to
    /// whichever parent's gravity holds it. A body adopts a smaller sibling as its moon when the
    /// sibling sits inside the body's Hill sphere (where its gravity wins over their shared
    /// parent's) and is bound to it.
    /// On rails a moon never drifts out of its host's reach, so nothing moves the other way. A
    /// moon only leaves its host when the host is taken, and then it is handed over.
    /// </summary>
    internal sealed class HierarchySystem
    {
        private const float MinDistance = 0.0001f;

        private readonly List<int> _owned = new List<int>(64);
        private readonly List<int> _near = new List<int>(64);

        public void Update(SimContext ctx)
        {
            // In a stage whose bodies leave each other alone, such as a galaxy's stars, none adopts another.
            if (!ctx.Player.IsAlive || !ctx.CurrentStage.Orbits.BodiesCombine)
            {
                return;
            }

            BodyStore bodies = ctx.Bodies;
            _owned.Clear();
            for (int i = 0; i < bodies.Count; i++)
            {
                if (OrbitRings.IsPlayers(bodies, i))
                {
                    _owned.Add(i);
                }
            }

            for (int k = 0; k < _owned.Count; k++)
            {
                TryAdopt(ctx, _owned[k]);
            }
        }

        /// <summary>Takes in, as moons, the smaller siblings bound to this body inside its Hill sphere.</summary>
        private void TryAdopt(SimContext ctx, int host)
        {
            BodyStore bodies = ctx.Bodies;
            SimTuning tuning = ctx.Tuning;
            if (!IsHeld(bodies, host) || IsBusy(ctx, host) || OrbitRings.DepthOf(bodies, host) >= ctx.Stats.MoonDepth)
            {
                return;
            }

            ParentOf(ctx, host, out Vec2 parentPosition, out float parentRadius);
            float hill = OrbitRings.HillRadius((bodies.Pos[host] - parentPosition).Length, bodies.Rad[host], parentRadius);
            float hostGravity = OrbitRings.HostGravity(tuning, bodies.Rad[host]);
            ctx.Grid.FindNear(bodies.Pos[host], hill, _near);
            for (int k = 0; k < _near.Count && bodies.MoonCount[host] < tuning.MoonSlots; k++)
            {
                int sibling = _near[k];
                if (!IsSiblingOf(bodies, sibling, host) || IsBusy(ctx, sibling))
                {
                    continue;
                }

                float radius = bodies.Rad[sibling];
                if (radius < bodies.Rad[host] * tuning.MoonMinRatio || radius > bodies.Rad[host] * tuning.MoonMaxRatio)
                {
                    continue;
                }

                Vec2 offset = bodies.Pos[sibling] - bodies.Pos[host];
                float distance = offset.Length;
                if (distance > hill || distance < MinDistance)
                {
                    continue;
                }

                // Bound: its speed around the body is below the escape speed there.
                float relativeSpeedSquared = (bodies.Vel[sibling] - bodies.Vel[host]).LengthSquared;
                if (relativeSpeedSquared >= 2f * hostGravity / distance)
                {
                    continue;
                }

                // The sibling comes with any moons of its own, which must not end up deeper than
                // moons may go. And a moon widens the room its host takes in the player's lanes,
                // which has to be there.
                if (!OrbitRings.CanNestUnder(ctx, host, sibling) || !OrbitRings.HasRoomForMoon(ctx, host, sibling))
                {
                    continue;
                }

                Adopt(ctx, sibling, host);
            }
        }

        private static void Adopt(SimContext ctx, int body, int host)
        {
            BodyStore bodies = ctx.Bodies;
            if (bodies.Phase[body] == BodyPhase.Orbiting)
            {
                OrbitRings.Release(ctx, body);
            }
            else
            {
                OrbitRings.ReleaseMoon(ctx, body);
            }

            bodies.Phase[body] = BodyPhase.Moon;
            bodies.Host[body] = host;
            bodies.MoonCount[host]++;

            // It keeps moving as it was, now around its new parent.
            OrbitRings.Seat(ctx, body);
            SystemShaping.UpdateValue(ctx, body);
        }

        /// <summary>
        /// True for a body that has just split, or is still travelling to another lane. One that
        /// is only finding its place round its own lane can be adopted: that is when two bodies
        /// of a lane come close.
        /// </summary>
        private static bool IsBusy(SimContext ctx, int index)
        {
            BodyStore bodies = ctx.Bodies;
            return bodies.Timer[index] > 0f || bodies.Transit[index] > ctx.Tuning.OrbitTravelGraceSeconds;
        }

        /// <summary>True for a body still in a system: in the player's orbit, or a moon.</summary>
        private static bool IsHeld(BodyStore bodies, int index)
        {
            BodyPhase phase = bodies.Phase[index];
            return phase == BodyPhase.Orbiting || phase == BodyPhase.Moon;
        }

        /// <summary>True when two different bodies orbit the same parent.</summary>
        private static bool IsSiblingOf(BodyStore bodies, int a, int b)
        {
            if (a == b || !IsHeld(bodies, a))
            {
                return false;
            }

            if (bodies.Phase[a] == BodyPhase.Orbiting)
            {
                return bodies.Phase[b] == BodyPhase.Orbiting;
            }

            return bodies.Phase[b] == BodyPhase.Moon && bodies.Host[a] == bodies.Host[b];
        }

        /// <summary>Where a body's parent is, and how big: the player for a body in its orbit, the host for a moon.</summary>
        private static void ParentOf(SimContext ctx, int index, out Vec2 position, out float radius)
        {
            BodyStore bodies = ctx.Bodies;
            int host = bodies.Host[index];
            if (bodies.Phase[index] == BodyPhase.Moon && host != BodyStore.NoHost)
            {
                position = bodies.Pos[host];
                radius = bodies.Rad[host];
                return;
            }

            position = ctx.Player.Position;
            radius = 1f;
        }
    }
}
