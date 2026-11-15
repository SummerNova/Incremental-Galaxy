using System;
using System.Globalization;
using IncrementalGalaxy.Core.Settings;

namespace IncrementalGalaxy.Core.Formatting
{
    /// <summary>
    /// The one place every number shown to the player is turned into text.
    /// </summary>
    public static class NumberFormatter
    {
        private const double ThousandStep = 1000d;
        private const double ScientificFrom = 1e15;
        private const double FloorNudge = 1e-9;

        private static readonly string[] Suffixes = { "K", "M", "B", "T" };

        /// <summary>
        /// Formats a quantity to three significant digits: "532", "12.3K", "4.56M", "1.23e15".
        /// </summary>
        public static string Format(double value, NumberNotation notation = NumberNotation.Standard)
        {
            if (double.IsNaN(value))
            {
                return "0";
            }

            if (double.IsInfinity(value))
            {
                return value > 0d ? "∞" : "-∞";
            }

            if (value < 0d)
            {
                return "-" + Format(-value, notation);
            }

            if (value < ThousandStep)
            {
                return FormatSmall(value);
            }

            if (notation == NumberNotation.Scientific || value >= ScientificFrom)
            {
                return FormatScientific(value);
            }

            int tier = 0;
            double scaled = value / ThousandStep;
            while (scaled >= ThousandStep && tier < Suffixes.Length - 1)
            {
                scaled /= ThousandStep;
                tier++;
            }

            return ThreeDigits(scaled) + Suffixes[tier];
        }

        /// <summary>Formats a whole count, such as a number of bodies: "37" or "1.2K".</summary>
        public static string FormatCount(double value, NumberNotation notation = NumberNotation.Standard)
        {
            return value < ThousandStep
                ? Math.Floor(value).ToString("0", CultureInfo.InvariantCulture)
                : Format(value, notation);
        }

        /// <summary>Formats a multiplier or percentage change: 0.25 becomes "+25%".</summary>
        public static string FormatPercent(double fraction)
        {
            double percent = Math.Round(fraction * 100d, 1, MidpointRounding.AwayFromZero);
            string sign = percent > 0d ? "+" : string.Empty;
            return sign + percent.ToString("0.#", CultureInfo.InvariantCulture) + "%";
        }

        private static string FormatSmall(double value)
        {
            double rounded = Math.Round(value, MidpointRounding.AwayFromZero);
            if (value >= 100d || Math.Abs(value - rounded) < 0.05d)
            {
                return rounded.ToString("0", CultureInfo.InvariantCulture);
            }

            return value.ToString(value < 10d ? "0.##" : "0.#", CultureInfo.InvariantCulture);
        }

        private static string FormatScientific(double value)
        {
            int exponent = (int)Math.Floor(Math.Log10(value));
            double mantissa = value / Math.Pow(10d, exponent);

            // Rounding can push the mantissa to 10, which belongs to the next exponent.
            if (Math.Round(mantissa, 2, MidpointRounding.AwayFromZero) >= 10d)
            {
                mantissa /= 10d;
                exponent++;
            }

            return mantissa.ToString("0.00", CultureInfo.InvariantCulture) + "e" + exponent.ToString(CultureInfo.InvariantCulture);
        }

        private static string ThreeDigits(double scaled)
        {
            // Floor, not round, so the text never shows more than the player has. The small nudge
            // stops values like 4.56 from printing as 4.55 because of how doubles store them.
            if (scaled >= 100d)
            {
                return Math.Floor(scaled + FloorNudge).ToString("0", CultureInfo.InvariantCulture);
            }

            return scaled >= 10d
                ? (Math.Floor((scaled * 10d) + FloorNudge) / 10d).ToString("0.0", CultureInfo.InvariantCulture)
                : (Math.Floor((scaled * 100d) + FloorNudge) / 100d).ToString("0.00", CultureInfo.InvariantCulture);
        }
    }
}
