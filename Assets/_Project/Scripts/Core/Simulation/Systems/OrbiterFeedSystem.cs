using System.Collections.Generic;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Simulation.Events;

namespace IncrementalGalaxy.Core.Simulation.Systems
{
    /// <summary>
    /// Once the player's orbit is full, bodies in it catch smaller free bodies that pass close as moons of their
    /// own, which earn too. What a moon touches instead is merged by <see cref="OrbitCollisionSystem"/>.
    /// </summary>
    internal sealed class OrbiterFeedSystem
    {
        private readonly List<int> _hosts = new List<int>(32);
        private readonly List<int> _near = new List<int>(64);

        public void Update(SimContext ctx)
        {
            // Moons only catch moons of their own once the player's orbit is full. Before that,
            // what passes belongs to the player's own capture, which earns in full.
            if (!ctx.Player.IsAlive || OrbitRings.HasFreeSlot(ctx))
            {
                return;
            }

            BodyStore bodies = ctx.Bodies;
            _hosts.Clear();
            for (int i = 0; i < bodies.Count; i++)
            {
                // Any body in the player's system can host moons, down to the deepest level allowed.
                bool canHost = OrbitRings.IsPlayers(bodies, i) && OrbitRings.DepthOf(bodies, i) < ctx.Stats.MoonDepth;
                if (canHost && bodies.MoonCount[i] < ctx.Tuning.MoonSlots)
                {
                    _hosts.Add(i);
                }
            }

            if (_hosts.Count == 0)
            {
                return;
            }

            // Each host looks only at the free bodies near it, through the grid.
            float absorbLimit = ctx.Stats.AbsorbRatio;
            for (int h = 0; h < _hosts.Count; h++)
            {
                int host = _hosts[h];
                ctx.Grid.FindNear(bodies.Pos[host], bodies.Rad[host] * ctx.Tuning.MoonCaptureReach, _near);
                for (int k = 0; k < _near.Count && bodies.MoonCount[host] < ctx.Tuning.MoonSlots; k++)
                {
                    int body = _near[k];
                    if (bodies.Phase[body] == BodyPhase.Free && bodies.Timer[body] <= 0f && bodies.Rad[body] <= absorbLimit)
                    {
                        TryCaptureMoon(ctx, host, body);
                    }
                }
            }
        }

        /// <summary>A body in the player's orbit with a free moon place catches a smaller body that comes close.</summary>
        private static bool TryCaptureMoon(SimContext ctx, int host, int body)
        {
            BodyStore bodies = ctx.Bodies;
            SimTuning tuning = ctx.Tuning;
            if (bodies.MoonCount[host] >= tuning.MoonSlots)
            {
                return false;
            }

            float hostRadius = bodies.Rad[host];
            float radius = bodies.Rad[body];
            if (radius < hostRadius * tuning.MoonMinRatio || radius > hostRadius * tuning.MoonMaxRatio)
            {
                return false;
            }

            float reach = hostRadius * tuning.MoonCaptureReach;
            if ((bodies.Pos[body] - bodies.Pos[host]).LengthSquared > reach * reach)
            {
                return false;
            }

            // The body comes with any moons of its own, which must not end up deeper than moons
            // may go. And a moon widens the room its host takes in the player's lanes, which
            // has to be there.
            if (!OrbitRings.CanNestUnder(ctx, host, body) || !OrbitRings.HasRoomForMoon(ctx, host, body))
            {
                return false;
            }

            double value = OrbitRings.ValueOf(ctx, body) * tuning.MoonValueShare;
            OrbitRings.PlaceMoon(ctx, body, host, value);
            ctx.State.Captured++;
            ctx.Events.Add(new CaptureEvent(bodies.Pos[body], radius, bodies.Type[body], value * ctx.EconomyScale));
            return true;
        }
    }
}
