using System;
using IncrementalGalaxy.Core.Formatting;
using IncrementalGalaxy.Core.Stats;
using NUnit.Framework;

namespace IncrementalGalaxy.Tests.EditMode.Formatting
{
    /// <summary>
    /// How a stat is named and written on the skill tree's detail card.
    /// </summary>
    public sealed class StatFormatterTests
    {
        [Test]
        public void Name_EveryStat_HasOne()
        {
            foreach (StatId stat in Enum.GetValues(typeof(StatId)))
            {
                Assert.That(StatFormatter.Name(stat), Is.Not.Null.And.Not.Empty, $"{stat} has no name for the player.");
            }
        }

        [Test]
        public void Format_ADistance_IsWrittenInRadii()
        {
            Assert.That(StatFormatter.Format(StatId.GravityReach, 3.5f, 3.2f), Is.EqualTo("3.5 radii"));
        }

        [Test]
        public void Format_ADuration_DropsTheDecimalOfAWholeSecond()
        {
            Assert.That(StatFormatter.Format(StatId.RunDuration, 66f, 60f), Is.EqualTo("66 s"));
            Assert.That(StatFormatter.Format(StatId.DashCooldown, 3.5f, 4f), Is.EqualTo("3.5 s"));
        }

        [Test]
        public void Format_AShare_IsAPercentage()
        {
            Assert.That(StatFormatter.Format(StatId.AbsorbRatio, 0.64f, 0.6f), Is.EqualTo("64%"));
            Assert.That(StatFormatter.Format(StatId.OrbitIncome, 1.2f, 1f), Is.EqualTo("120%"));
        }

        [Test]
        public void Format_ANumberThatMeansNothingAlone_IsAShareOfWhatItStartsAt()
        {
            // A pull of 13.8 says nothing to a player. 115% of the pull they began with does.
            Assert.That(StatFormatter.Format(StatId.GravityPull, 13.8f, 12f), Is.EqualTo("115%"));
            Assert.That(StatFormatter.Format(StatId.MassGain, 2.5f, 2.5f), Is.EqualTo("100%"));
        }

        [Test]
        public void Format_ACount_IsAWholeNumber()
        {
            Assert.That(StatFormatter.Format(StatId.OrbitSlots, 4f, 3f), Is.EqualTo("4"));
        }
    }
}
