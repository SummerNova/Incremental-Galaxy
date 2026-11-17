using System;
using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Stats;

namespace IncrementalGalaxy.Core.Simulation
{
    /// <summary>
    /// A simple stand-in for a player: it chases the best matter in reach and steers away from
    /// bigger bodies. The balance tests use it to play whole runs, and the main menu uses it to
    /// show the game playing behind the buttons.
    /// </summary>
    public sealed class AutoPilot
    {
        /// <summary>It starts steering away from a bigger body once the gap is this small.</summary>
        private const float AvoidGap = 4f;
        private const float AvoidStrength = 3f;
        private const float DashWhenAvoidAbove = 1.6f;
        private const float RivalCrowdDistance = 2.5f;
        private const int RivalsForShockwave = 2;
        private const float DistanceBias = 0.5f;
        private const float RivalAvoidGap = 1.5f;
        private const float RivalAvoidStrength = 1.5f;

        private readonly bool _avoidsDanger;

        /// <param name="avoidsDanger">
        /// False makes a careless pilot that only chases matter. Comparing it with the careful one
        /// shows how much of the game's danger a player can avoid by steering.
        /// </param>
        public AutoPilot(bool avoidsDanger = true)
        {
            _avoidsDanger = avoidsDanger;
        }

        public PlayerIntent Decide(RunSimulation simulation)
        {
            if (simulation == null)
            {
                throw new ArgumentNullException(nameof(simulation));
            }

            PlayerState player = simulation.Player;
            BodyStore bodies = simulation.Bodies;
            ReadOnlySpan<Vec2> positions = bodies.Positions;
            ReadOnlySpan<float> radii = bodies.Radii;
            ReadOnlySpan<BodyPhase> phases = bodies.Phases;
            float absorbRatio = simulation.Stats.AbsorbRatio;
            float hazardRatio = simulation.Definition.Tuning.HazardMinRatio;

            Vec2 avoid = Vec2.Zero;
            Vec2 target = Vec2.Zero;
            float bestScore = 0f;
            int rivalsNear = 0;
            float orbitReach = OrbitReach(simulation);

            for (int i = 0; i < positions.Length; i++)
            {
                if (phases[i] != BodyPhase.Free)
                {
                    continue;
                }

                Vec2 offset = positions[i] - player.Position;
                float distance = MathF.Max(offset.Length, 0.001f);
                float radius = radii[i];

                if (radius >= hazardRatio)
                {
                    // Keep the whole orbit clear, not just the player's body: bigger bodies take moons.
                    float gap = distance - radius - orbitReach;
                    if (_avoidsDanger && gap < AvoidGap)
                    {
                        float urgency = (AvoidGap - MathF.Max(gap, 0f)) / AvoidGap;
                        avoid -= offset * (urgency * urgency * AvoidStrength / distance);
                    }

                    continue;
                }

                if (radius > absorbRatio)
                {
                    if (distance - radius < RivalCrowdDistance)
                    {
                        rivalsNear++;
                    }

                    // Rivals take moons too, so the orbit gives them a smaller berth.
                    float rivalGap = distance - radius - orbitReach;
                    if (_avoidsDanger && rivalGap < RivalAvoidGap)
                    {
                        float urgency = (RivalAvoidGap - MathF.Max(rivalGap, 0f)) / RivalAvoidGap;
                        avoid -= offset * (urgency * urgency * RivalAvoidStrength / distance);
                    }

                    continue;
                }

                // Bigger and closer matter is worth more of the pilot's attention.
                float score = radius * radius / (distance + DistanceBias);
                if (score > bestScore)
                {
                    bestScore = score;
                    target = offset / distance;
                }
            }

            Vec2 move = (target + avoid).ClampLength(1f);
            bool dash = avoid.Length > DashWhenAvoidAbove && simulation.HasFeature(FeatureId.Dash) && player.DashCooldownLeft <= 0f;
            bool surge = bestScore > 0f && simulation.HasFeature(FeatureId.Surge) && player.SurgeCooldownLeft <= 0f;
            bool shockwave = rivalsNear >= RivalsForShockwave && simulation.HasFeature(FeatureId.Shockwave) && player.ShockwaveCooldownLeft <= 0f;
            return new PlayerIntent(move, target, dash, surge, shockwave);
        }

        /// <summary>How far the player's orbit reaches from its centre: its body, or its outermost moon.</summary>
        private static float OrbitReach(RunSimulation simulation)
        {
            BodyStore bodies = simulation.Bodies;
            ReadOnlySpan<Vec2> positions = bodies.Positions;
            ReadOnlySpan<float> radii = bodies.Radii;
            ReadOnlySpan<BodyPhase> phases = bodies.Phases;
            Vec2 center = simulation.Player.Position;
            float reach = 1f;
            for (int i = 0; i < positions.Length; i++)
            {
                if (phases[i] == BodyPhase.Orbiting)
                {
                    reach = MathF.Max(reach, (positions[i] - center).Length + radii[i]);
                }
            }

            return reach;
        }
    }
}
