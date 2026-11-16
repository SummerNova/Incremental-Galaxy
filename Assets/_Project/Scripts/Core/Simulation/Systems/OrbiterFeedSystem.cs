using System.Collections.Generic;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Simulation.Events;

namespace IncrementalGalaxy.Core.Simulation.Systems
{
    /// <summary>
    /// What the player's orbit does by itself. Bodies in it catch smaller free bodies as moons,
    /// which earn too, and absorb the ones they touch, for the player. It is the safe way to
    /// take matter in: the orbit does the touching, not the player's own body.
    /// </summary>
    internal sealed class OrbiterFeedSystem
    {
        private readonly List<int> _orbiters = new List<int>(32);

        public void Update(SimContext ctx)
        {
            if (!ctx.Player.IsAlive)
            {
                return;
            }

            BodyStore bodies = ctx.Bodies;
            _orbiters.Clear();
            for (int i = 0; i < bodies.Count; i++)
            {
                if (bodies.Phase[i] == BodyPhase.Orbiting || OrbitRings.IsPlayersMoon(bodies, i))
                {
                    _orbiters.Add(i);
                }
            }

            if (_orbiters.Count == 0)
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

                for (int o = 0; o < _orbiters.Count; o++)
                {
                    if (TryCaptureMoon(ctx, _orbiters[o], i) || TryAbsorb(ctx, _orbiters[o], i))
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
            if (bodies.Phase[host] != BodyPhase.Orbiting || bodies.MoonCount[host] >= tuning.MoonSlots)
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

        private static bool TryAbsorb(SimContext ctx, int orbiter, int body)
        {
            BodyStore bodies = ctx.Bodies;
            SimTuning tuning = ctx.Tuning;
            float orbiterRadius = bodies.Rad[orbiter];
            float radius = bodies.Rad[body];
            if (radius > orbiterRadius * tuning.OrbiterAbsorbRatio)
            {
                return false;
            }

            float reach = orbiterRadius + (radius * (1f - tuning.AbsorbContactDepth));
            if ((bodies.Pos[body] - bodies.Pos[orbiter]).LengthSquared > reach * reach)
            {
                return false;
            }

            ContactSystem.Absorb(ctx, body);
            return true;
        }
    }
}
