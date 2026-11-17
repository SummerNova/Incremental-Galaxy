using IncrementalGalaxy.Runtime.Rendering;
using NUnit.Framework;

namespace IncrementalGalaxy.Tests.EditMode.Rendering
{
    /// <summary>
    /// How much of a break reaches the player (ADR 0014): shake in proportion to what broke
    /// and how near it was, and a freeze only for the player's own impact.
    /// </summary>
    public sealed class ImpactDoseTests
    {
        private const float ViewHalfHeight = 10f;

        [Test]
        public void Shake_BiggerBreak_ShakesHarder()
        {
            float chip = ImpactDose.Shake(0.05f, 1f, ViewHalfHeight);
            float shatter = ImpactDose.Shake(1f, 1f, ViewHalfHeight);

            Assert.That(chip, Is.GreaterThan(0f));
            Assert.That(shatter, Is.GreaterThan(chip * 2f));
        }

        [Test]
        public void Shake_HugeBreak_StaysAMediumDose()
        {
            float star = ImpactDose.Shake(400f, 1f, ViewHalfHeight);

            // Being hit by a bigger body shakes at 0.5: nothing that merely breaks comes near it.
            Assert.That(star, Is.LessThanOrEqualTo(0.32f));
        }

        [Test]
        public void Shake_FurtherAway_ShakesLess()
        {
            float near = ImpactDose.Shake(1f, 1f, ViewHalfHeight);
            float mid = ImpactDose.Shake(1f, 6f, ViewHalfHeight);
            float far = ImpactDose.Shake(1f, 9f, ViewHalfHeight);

            Assert.That(mid, Is.LessThan(near));
            Assert.That(far, Is.LessThan(mid));
        }

        [Test]
        public void Shake_OutOfView_DoesNotShakeAtAll()
        {
            Assert.That(ImpactDose.Shake(1f, 11f, ViewHalfHeight), Is.EqualTo(0f));
            Assert.That(ImpactDose.Shake(1f, 500f, ViewHalfHeight), Is.EqualTo(0f));
        }

        [Test]
        public void Shake_NothingBroken_DoesNotShake()
        {
            // A body of the player's that splits in two breaks nothing off.
            Assert.That(ImpactDose.Shake(0f, 1f, ViewHalfHeight), Is.EqualTo(0f));
        }

        [Test]
        public void IsThePlayers_AtThePlayersSurface_IsAndFurtherOutIsNot()
        {
            // The player's surface is one radius from its middle, and an inner moon's lane well past that.
            Assert.That(ImpactDose.IsThePlayers(1f), Is.True);
            Assert.That(ImpactDose.IsThePlayers(1.6f), Is.False);
        }

        [Test]
        public void Freezes_ThePlayersOwnShatter_HoldsTheGame()
        {
            Assert.That(ImpactDose.Freezes(0.75f, false, 1f), Is.True);
            Assert.That(ImpactDose.Freezes(0.05f, true, 1f), Is.True, "A rival blown apart by a dash, however small.");
        }

        [Test]
        public void Freezes_ThePlayersOwnNudge_DoesNot()
        {
            Assert.That(ImpactDose.Freezes(0.05f, false, 1f), Is.False);
        }

        [Test]
        public void Freezes_SomethingElseBreaking_NeverHoldsTheGame()
        {
            // One of the player's moons ramming a rival, or two bigger bodies meeting, however hard.
            Assert.That(ImpactDose.Freezes(2f, true, 2.5f), Is.False);
            Assert.That(ImpactDose.Freezes(30f, true, 8f), Is.False);
        }
    }
}
