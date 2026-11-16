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

        public void Update(SimContext ctx)
        {
            // Moons only catch moons of their own once the player's orbit is full. Before that,
            // what passes belongs to the player's own capture, which earns in full.
            if (!ctx.Player.IsAlive || ctx.State.OrbitCount < ctx.OrbitSlots)
            {
                return;
            }

            BodyStore bodies = ctx.Bodies;
            _hosts.Clear();
            for (int i = 0; i < bodies.Count; i++)
            {
                // Any body in the player's system can host moons, down to the deepest level allowed.
                bool canHost = OrbitRings.IsPlayers(bodies, i) && OrbitRings.DepthOf(bodies, i) < ctx.Tuning.MaxMoonDepth;
                if (canHost && bodies.MoonCount[i] < ctx.Tuning.MoonSlots)
                {
                    _hosts.Add(i);
                }
            }

            if (_hosts.Count == 0)
            {
                return;
            }

            float absorbLimit = ctx.Stats.AbsorbRatio;
            for (int i = 0; i < bodies.Count; i++)
            {
                if (bodies.Phase[i] != BodyPhase.Free || bodies.Timer[i] > 0f || bodies.Rad[i] > absorbLimit)
                {
                    continue;
                }

                for (int h = 0; h < _hosts.Count; h++)
                {
                    if (TryCaptureMoon(ctx, _hosts[h], i))
                    {
                        break;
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

            double value = OrbitRings.ValueOf(ctx, body) * tuning.MoonValueShare;
            OrbitRings.PlaceMoon(ctx, body, host, value);
            ctx.State.Captured++;
            ctx.Events.Add(new CaptureEvent(bodies.Pos[body], radius, bodies.Type[body], value));
            return true;
        }
    }
}
