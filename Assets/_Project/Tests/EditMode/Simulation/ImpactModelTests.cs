using IncrementalGalaxy.Core.Simulation.Impacts;
using NUnit.Framework;

namespace IncrementalGalaxy.Tests.EditMode.Simulation
{
    /// <summary>
    /// The impact rule against the worked examples in
    /// Docs/Prototype/Research/Astrophysics-Orbits-and-Collisions.md, F2.
    /// </summary>
    public sealed class ImpactModelTests
    {
        private const float Tolerance = 0.0001f;
        private const float ShatterSpeed = 8f;

        [Test]
        public void LargestRemnantShare_AtTheDisruptionEnergy_IsHalfTheMass()
        {
            // "At Q_R = Q'*_RD half the mass survives in one piece".
            Assert.That(ImpactModel.LargestRemnantShare(3f, 3f), Is.EqualTo(0.5f).Within(Tolerance));
        }

        [Test]
        public void LargestRemnantShare_AtHalfTheDisruptionEnergy_IsThreeQuarters()
        {
            // "at half that energy, 75%".
            Assert.That(ImpactModel.LargestRemnantShare(1.5f, 3f), Is.EqualTo(0.75f).Within(Tolerance));
        }

        [Test]
        public void LargestRemnantShare_AtOnePointEightTimesTheDisruptionEnergy_IsATenth()
        {
            // Where the straight line ends and the power law takes over, the two agree.
            Assert.That(ImpactModel.LargestRemnantShare(5.4f, 3f), Is.EqualTo(0.1f).Within(Tolerance));
        }

        [Test]
        public void LargestRemnantShare_BeyondThat_FallsAsThePowerMinusOnePointFive()
        {
            // Twice 1.8 times the disruption energy: 0.1 * 2^-1.5 = 0.0354.
            Assert.That(ImpactModel.LargestRemnantShare(10.8f, 3f), Is.EqualTo(0.035355f).Within(Tolerance));
        }

        [Test]
        public void LargestRemnantShare_NoEnergy_IsEverything()
        {
            Assert.That(ImpactModel.LargestRemnantShare(0f, 3f), Is.EqualTo(1f).Within(Tolerance));
        }

        [Test]
        public void SpecificEnergy_TwoEqualBodies_IsAnEighthOfTheSpeedSquared()
        {
            // m_red = m / 2 and M_tot = 2m, so Q_R = 0.5 * (m / 2) * v^2 / (2m) = v^2 / 8.
            Assert.That(ImpactModel.SpecificEnergy(5f, 5f, 4f), Is.EqualTo(2f).Within(Tolerance));
        }

        [Test]
        public void ReducedMass_SmallBodyAgainstALargeOne_IsNearlyTheSmallBodys()
        {
            Assert.That(ImpactModel.ReducedMass(0.01f, 100f), Is.EqualTo(0.01f).Within(0.00001f));
        }

        [Test]
        public void BrokenMass_TwoEqualBodiesAtTheShatterSpeed_IsHalfOfThePair()
        {
            // Half of the pair's mass of 2 is 1, which is all of the target: the striker is kept whole.
            Assert.That(ImpactModel.BrokenMass(1f, 1f, ShatterSpeed, ShatterSpeed), Is.EqualTo(1f).Within(Tolerance));
        }

        [Test]
        public void BrokenMass_SmallStrikerAtTheShatterSpeed_IsTwiceItsOwnMass()
        {
            Assert.That(ImpactModel.BrokenMass(0.01f, 100f, ShatterSpeed, ShatterSpeed), Is.EqualTo(0.02f).Within(0.0001f));
        }

        [Test]
        public void BrokenMass_AtHalfTheSpeed_IsAQuarterAsMuch()
        {
            float full = ImpactModel.BrokenMass(0.01f, 100f, ShatterSpeed, ShatterSpeed);
            float half = ImpactModel.BrokenMass(0.01f, 100f, ShatterSpeed * 0.5f, ShatterSpeed);

            Assert.That(half, Is.EqualTo(full * 0.25f).Within(0.00001f));
        }

        [Test]
        public void BrokenMass_HugeStriker_IsNeverMoreThanTheTarget()
        {
            Assert.That(ImpactModel.BrokenMass(50f, 2f, ShatterSpeed * 3f, ShatterSpeed), Is.EqualTo(2f).Within(Tolerance));
        }

        [Test]
        public void BrokenMass_BodiesAtRestAgainstEachOther_IsNothing()
        {
            Assert.That(ImpactModel.BrokenMass(1f, 1f, 0f, ShatterSpeed), Is.EqualTo(0f));
        }
    }
}
