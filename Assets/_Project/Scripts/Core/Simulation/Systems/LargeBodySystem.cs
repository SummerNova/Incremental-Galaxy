using System;
using System.Collections.Generic;
using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Simulation.Impacts;

namespace IncrementalGalaxy.Core.Simulation.Systems
{
    /// <summary>
    /// Collisions between the big bodies. They bounce off each other, and a hit knocks pieces
    /// off the smaller one, more of them the harder it is, which leaves matter for the player
    /// to collect.
    /// </summary>
    internal sealed class LargeBodySystem
    {
        private const float MinDistanceSquared = 0.000001f;

        public void Update(SimContext ctx)
        {
            List<int> large = ctx.LargeBodies;
            BodyStore bodies = ctx.Bodies;
            SimTuning tuning = ctx.Tuning;

            // Fragments made here join the store but not this list, so the indices stay valid.
            int count = large.Count;
            for (int a = 0; a < count; a++)
            {
                int i = large[a];
                if (bodies.Phase[i] != BodyPhase.Free)
                {
                    continue;
                }

                for (int c = a + 1; c < count; c++)
                {
                    int j = large[c];
                    if (bodies.Phase[j] != BodyPhase.Free || bodies.Phase[i] != BodyPhase.Free)
                    {
                        continue;
                    }

                    Collide(ctx, i, j, tuning);
                }
            }
        }

        private static void Collide(SimContext ctx, int i, int j, SimTuning tuning)
        {
            BodyStore bodies = ctx.Bodies;
            Vec2 offset = bodies.Pos[j] - bodies.Pos[i];
            float minDistance = bodies.Rad[i] + bodies.Rad[j];
            float distanceSquared = offset.LengthSquared;
            if (distanceSquared >= minDistance * minDistance || distanceSquared < MinDistanceSquared)
            {
                return;
            }

            float distance = MathF.Sqrt(distanceSquared);
            Vec2 normal = offset / distance;
            float massI = bodies.Rad[i] * bodies.Rad[i];
            float massJ = bodies.Rad[j] * bodies.Rad[j];
            float totalMass = massI + massJ;
            float overlap = minDistance - distance;
            bodies.Pos[i] -= normal * (overlap * massJ / totalMass);
            bodies.Pos[j] += normal * (overlap * massI / totalMass);

            float closing = -Vec2.Dot(bodies.Vel[j] - bodies.Vel[i], normal);
            if (closing <= 0f)
            {
                return;
            }

            float impulse = (1f + tuning.Restitution) * closing / ((1f / massI) + (1f / massJ));
            bodies.Vel[i] -= normal * (impulse / massI);
            bodies.Vel[j] += normal * (impulse / massJ);

            if (closing < tuning.LargeBodyShatterSpeed)
            {
                return;
            }

            // The smaller of the two loses what the energy of the impact breaks off, and all
            // of it leaves as pieces (ADR 0014). A touch too light to break a piece off does nothing.
            bool iIsSmaller = massI <= massJ;
            float smallerMass = iIsSmaller ? massI : massJ;
            float broken = ImpactModel.BrokenMass(iIsSmaller ? massJ : massI, smallerMass, closing, tuning.ImpactShatterSpeed);
            if (!Fragments.CanBreakOff(ctx, broken))
            {
                return;
            }

            // The two meet on the line between them, at the surface of body i.
            Vec2 impact = bodies.Pos[i] + (normal * bodies.Rad[i]);
            Fragments.ChipAtImpact(ctx, iIsSmaller ? i : j, broken / smallerMass, impact, normal, closing);
        }
    }
}
