using System.Collections.Generic;
using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Definitions;

namespace IncrementalGalaxy.Core.Simulation.Systems
{
    /// <summary>
    /// Bodies in the player's orbit absorb the smaller free bodies they touch, and the mass goes
    /// to the player. It is the safe way to take matter in: the orbit does the touching, not the
    /// player's own body.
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
                if (bodies.Phase[i] == BodyPhase.Orbiting)
                {
                    _orbiters.Add(i);
                }
            }

            if (_orbiters.Count == 0)
            {
                return;
            }

            SimTuning tuning = ctx.Tuning;
            float absorbLimit = ctx.Stats.AbsorbRatio;
            for (int i = 0; i < bodies.Count; i++)
            {
                if (bodies.Phase[i] != BodyPhase.Free || bodies.Timer[i] > 0f)
                {
                    continue;
                }

                float radius = bodies.Rad[i];
                if (radius > absorbLimit)
                {
                    continue;
                }

                for (int o = 0; o < _orbiters.Count; o++)
                {
                    int orbiter = _orbiters[o];
                    float orbiterRadius = bodies.Rad[orbiter];
                    if (radius > orbiterRadius * tuning.OrbiterAbsorbRatio)
                    {
                        continue;
                    }

                    float reach = orbiterRadius + (radius * (1f - tuning.AbsorbContactDepth));
                    if ((bodies.Pos[i] - bodies.Pos[orbiter]).LengthSquared <= reach * reach)
                    {
                        ContactSystem.Absorb(ctx, i);
                        break;
                    }
                }
            }
        }
    }
}
