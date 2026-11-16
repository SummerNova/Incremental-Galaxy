using System;

namespace IncrementalGalaxy.Core.Economy
{
    /// <summary>
    /// The named cost formulas of the game.
    /// </summary>
    public static class CostFormula
    {
        private const int CostSignificantDigits = 2;

        /// <summary>
        /// Node Cost: baseCost x growth^level, rounded to two significant digits so prices read cleanly.
        /// "level" is the level the player has now, so the first purchase costs the base cost.
        /// </summary>
        public static double NodeCost(double baseCost, double growth, int level)
        {
            double raw = baseCost * Math.Pow(growth, Math.Max(0, level));
            return RoundToSignificantDigits(raw, CostSignificantDigits);
        }

        public static double RoundToSignificantDigits(double value, int digits)
        {
            if (value <= 0d)
            {
                return 0d;
            }

            // Halves round up. C#'s default rounds them to the nearest even digit, which would turn 22.5 into 22.
            double magnitude = Math.Pow(10d, Math.Floor(Math.Log10(value)) - (digits - 1));
            return Math.Max(1d, Math.Round(value / magnitude, MidpointRounding.AwayFromZero) * magnitude);
        }
    }
}
