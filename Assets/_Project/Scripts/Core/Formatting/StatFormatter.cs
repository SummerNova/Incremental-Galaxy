using System;
using System.Globalization;
using IncrementalGalaxy.Core.Stats;

namespace IncrementalGalaxy.Core.Formatting
{
    /// <summary>
    /// Says what a stat is called and writes its value the way a player reads it: "3.5 radii",
    /// "66 s", "115%". The skill tree uses it to show what a level changes.
    /// </summary>
    public static class StatFormatter
    {
        private const float MinStart = 0.0001f;

        private static readonly Entry[] Entries = BuildEntries();

        /// <summary>The stat's name in the player's words, starting with a capital.</summary>
        public static string Name(StatId stat)
        {
            return Entries[(int)stat].Name;
        }

        /// <summary>
        /// The value as a player reads it.
        /// </summary>
        /// <param name="startValue">
        /// What the stat is with nothing bought. Stats whose number means nothing by itself,
        /// such as the strength of the pull, are written as a share of it.
        /// </param>
        public static string Format(StatId stat, float value, float startValue)
        {
            switch (Entries[(int)stat].Unit)
            {
                case Unit.Count:
                    return MathF.Round(value).ToString("0", CultureInfo.InvariantCulture);

                case Unit.Radii:
                    return value.ToString("0.0", CultureInfo.InvariantCulture) + " radii";

                case Unit.Seconds:
                    return value.ToString("0.#", CultureInfo.InvariantCulture) + " s";

                case Unit.ShareOfStart:
                    return Percent(value / MathF.Max(MathF.Abs(startValue), MinStart));

                default:
                    return Percent(value);
            }
        }

        private static string Percent(float fraction)
        {
            return MathF.Round(fraction * 100f).ToString("0", CultureInfo.InvariantCulture) + "%";
        }

        private static Entry[] BuildEntries()
        {
            Entry[] entries = new Entry[Enum.GetValues(typeof(StatId)).Length];
            entries[(int)StatId.MoveSpeed] = new Entry("Top speed", Unit.ShareOfStart);
            entries[(int)StatId.GravityReach] = new Entry("Pull reach", Unit.Radii);
            entries[(int)StatId.GravityPull] = new Entry("Pull strength", Unit.ShareOfStart);
            entries[(int)StatId.MassGain] = new Entry("Mass from what you absorb", Unit.ShareOfStart);
            entries[(int)StatId.AbsorbRatio] = new Entry("Biggest body you can absorb, against your size", Unit.Percent);
            entries[(int)StatId.OrbitSlots] = new Entry("Orbit slots", Unit.Count);
            entries[(int)StatId.OrbitIncome] = new Entry("Stardust from orbiting bodies", Unit.Percent);
            entries[(int)StatId.RecallReach] = new Entry("Reach for winning bodies back", Unit.Percent);
            entries[(int)StatId.RunDuration] = new Entry("Clock at the start", Unit.Seconds);
            entries[(int)StatId.EvolveTimeBonus] = new Entry("Time back at each evolution", Unit.Seconds);
            entries[(int)StatId.EvolveEffort] = new Entry("Growth each stage needs", Unit.Percent);
            entries[(int)StatId.MatterDensity] = new Entry("Matter in space", Unit.Percent);
            entries[(int)StatId.RichMatterChance] = new Entry("Chance of rich matter", Unit.Percent);
            entries[(int)StatId.ImpactTimeLoss] = new Entry("Time a hit costs", Unit.Seconds);
            entries[(int)StatId.StardustGain] = new Entry("All stardust", Unit.Percent);
            entries[(int)StatId.DashCooldown] = new Entry("Dash recharge", Unit.Seconds);
            entries[(int)StatId.SurgeCooldown] = new Entry("Surge recharge", Unit.Seconds);
            entries[(int)StatId.SurgeDuration] = new Entry("Surge length", Unit.Seconds);
            entries[(int)StatId.ShockwaveCooldown] = new Entry("Shockwave recharge", Unit.Seconds);
            entries[(int)StatId.ShockwaveRadius] = new Entry("Shockwave reach", Unit.Radii);
            entries[(int)StatId.ShieldCharges] = new Entry("Hits that cost nothing, each run", Unit.Count);
            entries[(int)StatId.CometTimeBonus] = new Entry("Time from a comet", Unit.Seconds);
            entries[(int)StatId.HazardPull] = new Entry("Pull of bigger bodies on you", Unit.Percent);
            entries[(int)StatId.MoonDepth] = new Entry("Levels of moons around your bodies", Unit.Count);
            entries[(int)StatId.SalvageSeconds] = new Entry("Stardust for breaking a rival, as seconds of an orbiter's income", Unit.Seconds);
            entries[(int)StatId.EvolveTimePerOrbiter] = new Entry("Time back at each evolution, for each body in orbit", Unit.Seconds);
            return entries;
        }

        private enum Unit
        {
            /// <summary>A share of one, written as a percentage.</summary>
            Percent = 0,

            /// <summary>A whole number of things.</summary>
            Count = 1,

            /// <summary>A distance in player radii.</summary>
            Radii = 2,

            Seconds = 3,

            /// <summary>A number that means nothing by itself, written as a share of what it starts at.</summary>
            ShareOfStart = 4,
        }

        private readonly struct Entry
        {
            public readonly string Name;
            public readonly Unit Unit;

            public Entry(string name, Unit unit)
            {
                Name = name;
                Unit = unit;
            }
        }
    }
}
