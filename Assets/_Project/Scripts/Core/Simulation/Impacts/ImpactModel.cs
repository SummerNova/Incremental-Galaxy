using System;

namespace IncrementalGalaxy.Core.Simulation.Impacts
{
    /// <summary>
    /// What an impact between two bodies held together by their own gravity breaks off
    /// (ADR 0014). The formulas are Leinhardt and Stewart's, as collected in
    /// Docs/Prototype/Research/Astrophysics-Orbits-and-Collisions.md, F2. Mass is area here,
    /// as everywhere in the game, and any unit of speed does as long as it is the same one.
    /// </summary>
    public static class ImpactModel
    {
        /// <summary>Past this many times the disruption energy, the largest remnant falls away as a power law.</summary>
        private const float SuperCatastrophicRatio = 1.8f;

        /// <summary>The share of the mass the largest remnant holds at that point.</summary>
        private const float SuperCatastrophicRemnant = 0.1f;

        /// <summary>The power the remnant falls with beyond it.</summary>
        private const float SuperCatastrophicSlope = -1.5f;

        private const float MinMass = 0.000001f;

        /// <summary>
        /// The reduced mass of a pair: m1 * m2 / (m1 + m2). For a small body against a large
        /// one it is the small body's own mass.
        /// </summary>
        public static float ReducedMass(float massA, float massB)
        {
            return massA * massB / MathF.Max(massA + massB, MinMass);
        }

        /// <summary>The energy of an impact for each unit of the pair's mass: Q_R = 0.5 * m_red * v^2 / M_tot.</summary>
        public static float SpecificEnergy(float massA, float massB, float speed)
        {
            return 0.5f * ReducedMass(massA, massB) * speed * speed / MathF.Max(massA + massB, MinMass);
        }

        /// <summary>
        /// The disruption energy Q*_RD, the energy for each unit of mass that leaves half of a
        /// pair in pieces, for bodies of which two equal ones do that to each other at
        /// "shatterSpeed". Two equal bodies meet with Q_R = v^2 / 8.
        /// </summary>
        public static float DisruptionEnergy(float shatterSpeed)
        {
            return shatterSpeed * shatterSpeed / 8f;
        }

        /// <summary>
        /// The share of a pair's mass still in one piece after an impact (Leinhardt and Stewart,
        /// equation 5): 1 - 0.5 * Q_R / Q*_RD, down to a tenth at 1.8 times the disruption
        /// energy, and falling as the power -1.5 of the energy beyond that.
        /// </summary>
        public static float LargestRemnantShare(float specificEnergy, float disruptionEnergy)
        {
            float ratio = MathF.Max(specificEnergy, 0f) / MathF.Max(disruptionEnergy, MinMass);
            if (ratio <= SuperCatastrophicRatio)
            {
                return 1f - (0.5f * ratio);
            }

            return SuperCatastrophicRemnant * MathF.Pow(ratio / SuperCatastrophicRatio, SuperCatastrophicSlope);
        }

        /// <summary>
        /// The mass an impact breaks off its target: what the pair loses to pieces, and never
        /// more than the target holds. The body that strikes is left whole, which is the
        /// game's rule and not the physics'. For a striker much smaller than its target this is
        /// twice the striker's mass at the shatter speed, and goes with the square of the speed.
        /// </summary>
        public static float BrokenMass(float strikerMass, float targetMass, float speed, float shatterSpeed)
        {
            if (strikerMass <= 0f || targetMass <= 0f || speed <= 0f)
            {
                return 0f;
            }

            float remnant = LargestRemnantShare(SpecificEnergy(strikerMass, targetMass, speed), DisruptionEnergy(shatterSpeed));
            return MathF.Min(targetMass, (1f - remnant) * (strikerMass + targetMass));
        }
    }
}
