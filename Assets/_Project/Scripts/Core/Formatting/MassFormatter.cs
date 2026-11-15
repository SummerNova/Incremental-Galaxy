using IncrementalGalaxy.Core.Settings;

namespace IncrementalGalaxy.Core.Formatting
{
    /// <summary>
    /// Writes a mass in kilograms in the most familiar unit for its size: Moons, Earths,
    /// Jupiters or Suns.
    /// </summary>
    public static class MassFormatter
    {
        private const double MoonKg = 7.342e22;
        private const double EarthKg = 5.972e24;
        private const double JupiterKg = 1.898e27;
        private const double SunKg = 1.989e30;

        /// <summary>A mass below this share of a unit is written in the next smaller unit.</summary>
        private const double UnitFloor = 0.1d;

        public static string Format(double kilograms, NumberNotation notation = NumberNotation.Standard)
        {
            if (kilograms >= SunKg * UnitFloor)
            {
                return InUnit(kilograms, SunKg, "Sun", notation);
            }

            if (kilograms >= JupiterKg * UnitFloor)
            {
                return InUnit(kilograms, JupiterKg, "Jupiter", notation);
            }

            if (kilograms >= EarthKg * UnitFloor)
            {
                return InUnit(kilograms, EarthKg, "Earth", notation);
            }

            if (kilograms >= MoonKg * UnitFloor)
            {
                return InUnit(kilograms, MoonKg, "Moon", notation);
            }

            return NumberFormatter.Format(kilograms, NumberNotation.Scientific) + " kg";
        }

        private static string InUnit(double kilograms, double unitKg, string unitName, NumberNotation notation)
        {
            double amount = kilograms / unitKg;
            string text = NumberFormatter.Format(amount, notation);
            return text == "1" ? $"1 {unitName}" : $"{text} {unitName}s";
        }
    }
}
