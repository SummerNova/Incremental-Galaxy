using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Definitions;

namespace IncrementalGalaxy.Core.Simulation.Systems
{
    /// <summary>
    /// The shockwave ability: rivals in range break apart, and bigger bodies are shoved away
    /// and lose some pieces.
    /// </summary>
    internal sealed class ShockwaveSystem
    {
        private const float MinDistance = 0.0001f;

        /// <summary>The share of a normal chip a shockwave knocks off a bigger body.</summary>
        private const float HazardChipShare = 0.5f;

        public void Update(SimContext ctx)
        {
            if (!ctx.PendingShockwave)
            {
                return;
            }

            ctx.PendingShockwave = false;
            BodyStore bodies = ctx.Bodies;
            SimTuning tuning = ctx.Tuning;
            Vec2 origin = ctx.Player.Position;
            float reach = ctx.Stats.ShockwaveRadius;

            // Fragments made here are small enough to absorb, so the pass doesn't need to see them.
            int count = bodies.Count;
            for (int i = 0; i < count; i++)
            {
                if (bodies.Phase[i] != BodyPhase.Free)
                {
                    continue;
                }

                float radius = bodies.Rad[i];
                if (radius <= ctx.Stats.AbsorbRatio)
                {
                    continue;
                }

                Vec2 offset = bodies.Pos[i] - origin;
                float distance = offset.Length;
                if (distance - radius > reach)
                {
                    continue;
                }

                Vec2 away = distance > MinDistance ? offset / distance : Vec2.Right;
                if (radius >= tuning.HazardMinRatio)
                {
                    // Heavier bodies are harder to move. What they took from the player is shaken loose.
                    bodies.Vel[i] += away * (tuning.ShockwavePush / radius);
                    MoonTheft.ShakeLoose(ctx, i);
                    Fragments.Chip(ctx, i, tuning.ChipFraction * HazardChipShare, -away);
                }
                else
                {
                    Fragments.Chip(ctx, i, 1f, away);
                }
            }
        }
    }
}
