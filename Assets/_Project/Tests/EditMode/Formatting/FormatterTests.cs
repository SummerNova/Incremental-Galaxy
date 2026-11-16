using IncrementalGalaxy.Core.Formatting;
using IncrementalGalaxy.Core.Settings;
using NUnit.Framework;

namespace IncrementalGalaxy.Tests.EditMode.Formatting
{
    public sealed class FormatterTests
    {
        [TestCase(0d, "0")]
        [TestCase(7d, "7")]
        [TestCase(7.25d, "7.25")]
        [TestCase(42.5d, "42.5")]
        [TestCase(532d, "532")]
        [TestCase(999.4d, "999")]
        [TestCase(1000d, "1.00K")]
        [TestCase(12345d, "12.3K")]
        [TestCase(999999d, "999K")]
        [TestCase(4560000d, "4.56M")]
        [TestCase(7.8e9d, "7.80B")]
        [TestCase(1.5e12d, "1.50T")]
        [TestCase(1.23e15d, "1.23e15")]
        [TestCase(9.999e20d, "1.00e21")]
        [TestCase(-2500d, "-2.50K")]
        public void Format_Standard_UsesLettersThenScientific(double value, string expected)
        {
            Assert.That(NumberFormatter.Format(value), Is.EqualTo(expected));
        }

        [TestCase(532d, "532")]
        [TestCase(12345d, "1.23e4")]
        [TestCase(4560000d, "4.56e6")]
        public void Format_Scientific_SwitchesAtAThousand(double value, string expected)
        {
            Assert.That(NumberFormatter.Format(value, NumberNotation.Scientific), Is.EqualTo(expected));
        }

        [Test]
        public void Format_RoundingDown_NeverShowsMoreThanThePlayerHas()
        {
            Assert.That(NumberFormatter.Format(1999d), Is.EqualTo("1.99K"));
            Assert.That(NumberFormatter.Format(19990d), Is.EqualTo("19.9K"));
        }

        [TestCase(0.25d, "+25%")]
        [TestCase(-0.2d, "-20%")]
        [TestCase(0.075d, "+7.5%")]
        public void FormatPercent_ShowsTheSign(double fraction, string expected)
        {
            Assert.That(NumberFormatter.FormatPercent(fraction), Is.EqualTo(expected));
        }

        [TestCase(3.2e18d, "3.20e18 kg")]
        [TestCase(7.342e22d, "1 Moon")]
        [TestCase(3e23d, "4.09 Moons")]
        [TestCase(1.2e24d, "0.2 Earths")]
        [TestCase(5.972e24d, "1 Earth")]
        [TestCase(1.898e27d, "1 Jupiter")]
        [TestCase(1.989e30d, "1 Sun")]
        [TestCase(8.5e36d, "4.27M Suns")]
        public void MassFormat_PicksTheMostFamiliarUnit(double kilograms, string expected)
        {
            Assert.That(MassFormatter.Format(kilograms), Is.EqualTo(expected));
        }

        [TestCase(125f, "2:05")]
        [TestCase(60f, "1:00")]
        [TestCase(59.2f, "1:00")]
        [TestCase(10f, "0:10")]
        [TestCase(9.99f, "9.9")]
        [TestCase(0.04f, "0.0")]
        [TestCase(-3f, "0.0")]
        public void Clock_ShowsTenthsOnlyInTheFinalSeconds(float seconds, string expected)
        {
            Assert.That(TimeFormatter.Clock(seconds), Is.EqualTo(expected));
        }

        [TestCase(0d, "0m")]
        [TestCase(2520d, "42m")]
        [TestCase(11220d, "3h 07m")]
        public void PlayTime_UsesHoursOnceThereAreAny(double seconds, string expected)
        {
            Assert.That(TimeFormatter.PlayTime(seconds), Is.EqualTo(expected));
        }
    }
}
