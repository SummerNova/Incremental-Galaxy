using System;
using System.Globalization;

namespace IncrementalGalaxy.Core.Formatting
{
    /// <summary>
    /// Writes durations for the run clock and the save-slot screen.
    /// </summary>
    public static class TimeFormatter
    {
        private const float TenthsBelowSeconds = 10f;

        /// <summary>The run clock: "1:05", and "7.3" with tenths in the final seconds.</summary>
        public static string Clock(float seconds)
        {
            float clamped = MathF.Max(0f, seconds);
            if (clamped < TenthsBelowSeconds)
            {
                return (MathF.Floor(clamped * 10f) / 10f).ToString("0.0", CultureInfo.InvariantCulture);
            }

            int whole = (int)MathF.Ceiling(clamped);
            return $"{whole / 60}:{whole % 60:00}";
        }

        /// <summary>Total play time: "42m" or "3h 07m".</summary>
        public static string PlayTime(double seconds)
        {
            long minutes = (long)(Math.Max(0d, seconds) / 60d);
            return minutes < 60 ? $"{minutes}m" : $"{minutes / 60}h {minutes % 60:00}m";
        }
    }
}
