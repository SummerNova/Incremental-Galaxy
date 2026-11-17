using System;
using System.Collections.Generic;
using IncrementalGalaxy.Core.Stats;

namespace IncrementalGalaxy.Core.Definitions
{
    /// <summary>
    /// One growth stage, such as Asteroid or Star.
    /// </summary>
    public sealed class StageDef
    {
        public string Id { get; init; } = string.Empty;

        public string Name { get; init; } = string.Empty;

        /// <summary>One line on what changes at this stage, shown when the player evolves.</summary>
        public string TraitText { get; init; } = string.Empty;

        /// <summary>The "new material" the player discovers by reaching this stage.</summary>
        public string MaterialName { get; init; } = string.Empty;

        /// <summary>Real-world mass at the start of the stage, in kilograms. Display only.</summary>
        public double RealMassStartKg { get; init; } = 1d;

        /// <summary>Real-world mass at the end of the stage, in kilograms. Display only.</summary>
        public double RealMassEndKg { get; init; } = 10d;

        /// <summary>How many times its starting mass the player must reach to evolve.</summary>
        public float MassFactor { get; init; } = 100f;

        /// <summary>
        /// How much matter growth takes at this stage, compared with the first one. At 4, each body
        /// the player absorbs adds a quarter of the mass it would add to an asteroid. This is what
        /// makes every stage a bigger task than the last, and what the skill tree is spent to overcome.
        /// </summary>
        public float GrowthCost { get; init; } = 1f;

        /// <summary>Elements awarded for evolving into this stage.</summary>
        public int ElementsAward { get; init; }

        /// <summary>
        /// The galaxy the player must gather around it in this stage to win, scored by
        /// <c>GalaxyScore</c>. Zero unless it's the last stage.
        /// </summary>
        public int GalaxyTarget { get; init; }

        /// <summary>
        /// From the first stage with this set, the player's orbit slots grow with every doubling of
        /// its mass, and keep growing in every later stage.
        /// </summary>
        public bool GrowsOrbitSlots { get; init; }

        /// <summary>The most moons each rock of this stage spawns with, so space holds whole systems to capture.</summary>
        public int SystemMoons { get; init; }

        /// <summary>How the player's system is laid out and moves at this stage.</summary>
        public OrbitRegime Orbits { get; init; } = new OrbitRegime();

        /// <summary>How many bigger, dangerous bodies to keep around the player.</summary>
        public float HazardCount { get; init; } = 3f;

        /// <summary>How many bodies of the player's own size to keep around.</summary>
        public float RivalCount { get; init; } = 6f;

        /// <summary>Stat changes that apply while the player is in this stage.</summary>
        public IReadOnlyList<StatModifier> Traits { get; init; } = Array.Empty<StatModifier>();

        public IReadOnlyList<SpawnEntryDef> Spawns { get; init; } = Array.Empty<SpawnEntryDef>();
    }
}
