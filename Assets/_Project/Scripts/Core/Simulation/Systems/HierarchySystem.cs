using System;
using System.Collections.Generic;
using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Definitions;

namespace IncrementalGalaxy.Core.Simulation.Systems
{
    /// <summary>
    /// Lets the player's systems rearrange themselves, as patched conics do: every body belongs to
    /// whichever parent's gravity holds it.
    /// - A body adopts a smaller sibling as its moon when the sibling sits inside the body's Hill
    ///   sphere (where its gravity wins over their shared parent's) and is bound to it.
    /// - A moon that drifts well outside its host's Hill sphere, no longer bound to it, steps up
    ///   to orbit its host's parent instead, where there is room.
    /// </summary>
    internal sealed class HierarchySystem
    {
        private const float MinDistance = 0.0001f;

        private readonly List<int> _owned = new List<int>(64);
        private readonly List<int> _near = new List<int>(64);

        public void Update(SimContext ctx)
        {
            if (!ctx.Player.IsAlive)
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
                int body = _owned[k];
                if (bodies.Phase[body] == BodyPhase.Moon && TryPromote(ctx, body))
                {
                    continue;
                }

                TryAdopt(ctx, body);
            }
        }

        /// <summary>Takes in, as moons, the smaller siblings bound to this body inside its Hill sphere.</summary>
        private void TryAdopt(SimContext ctx, int host)
        {
            BodyStore bodies = ctx.Bodies;
            SimTuning tuning = ctx.Tuning;
            if (!IsHeld(bodies, host) || bodies.Timer[host] > 0f || OrbitRings.DepthOf(bodies, host) >= tuning.MaxMoonDepth)
            {
                return;
            }

            ParentOf(ctx, host, out Vec2 parentPosition, out float parentRadius);
            float hill = OrbitRings.HillRadius((bodies.Pos[host] - parentPosition).Length, bodies.Rad[host], parentRadius);
            float hostGravity = OrbitPhysicsSystem.GravityOf(tuning, bodies.Rad[host]);
            ctx.Grid.FindNear(bodies.Pos[host], hill, _near);
            for (int k = 0; k < _near.Count && bodies.MoonCount[host] < tuning.MoonSlots; k++)
            {
                int sibling = _near[k];
                if (!IsSiblingOf(bodies, sibling, host) || bodies.Timer[sibling] > 0f)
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

                Adopt(ctx, sibling, host);
            }
        }

        /// <summary>
        /// Moves a moon out to its host's parent when it has left its host's Hill sphere by a
        /// margin and is no longer bound to it. Returns true when it moved.
        /// </summary>
        private static bool TryPromote(SimContext ctx, int moon)
        {
            BodyStore bodies = ctx.Bodies;
            SimTuning tuning = ctx.Tuning;
            int host = bodies.Host[moon];
            if (host == BodyStore.NoHost || !IsHeld(bodies, host) || bodies.Timer[moon] > 0f)
            {
                return false;
            }

            ParentOf(ctx, host, out Vec2 parentPosition, out float parentRadius);
            float hill = OrbitRings.HillRadius((bodies.Pos[host] - parentPosition).Length, bodies.Rad[host], parentRadius);
            Vec2 offset = bodies.Pos[moon] - bodies.Pos[host];
            float distance = offset.Length;
            if (distance < hill * tuning.PromoteMargin)
            {
                return false;
            }

            float hostGravity = OrbitPhysicsSystem.GravityOf(tuning, bodies.Rad[host]);
            float relativeSpeedSquared = (bodies.Vel[moon] - bodies.Vel[host]).LengthSquared;
            if (relativeSpeedSquared < 2f * hostGravity / MathF.Max(distance, MinDistance))
            {
                return false;
            }

            int grandparent = bodies.Phase[host] == BodyPhase.Moon ? bodies.Host[host] : BodyStore.NoHost;
            if (grandparent == BodyStore.NoHost)
            {
                if (ctx.State.OrbitCount >= ctx.OrbitSlots)
                {
                    return false;
                }

                OrbitRings.ReleaseMoon(ctx, moon);
                bodies.Phase[moon] = BodyPhase.Orbiting;
                ctx.State.OrbitCount++;
            }
            else
            {
                if (bodies.MoonCount[grandparent] >= tuning.MoonSlots)
                {
                    return false;
                }

                OrbitRings.ReleaseMoon(ctx, moon);
                bodies.Phase[moon] = BodyPhase.Moon;
                bodies.Host[moon] = grandparent;
                bodies.MoonCount[grandparent]++;
            }

            SystemShaping.UpdateValue(ctx, moon);
            return true;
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
            SystemShaping.UpdateValue(ctx, body);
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
