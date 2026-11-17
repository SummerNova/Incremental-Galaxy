using UnityEngine;

namespace IncrementalGalaxy.Runtime.Rendering
{
    /// <summary>
    /// How an impact on one kind of body looks: the light it gives off, what it throws out,
    /// and the rings that spread from it. Placeholder looks (ADR 0014).
    /// </summary>
    internal sealed class ImpactStyle
    {
        /// <summary>How bright the flash at the point of impact is. 0 for none.</summary>
        public float Flash { get; init; }

        /// <summary>The colour of the flash, and how far it goes over to the colour of the body.</summary>
        public Color FlashColor { get; init; } = Color.white;

        public float FlashBodyShare { get; init; }

        /// <summary>The most debris particles one impact throws. 0 for none.</summary>
        public int Debris { get; init; }

        /// <summary>
        /// The angle, in degrees, between the way out of the body and each of the two sprays
        /// of debris. 45 is the curtain a solid surface throws. 0 is one jet straight out.
        /// </summary>
        public float DebrisAngle { get; init; }

        /// <summary>How far, in degrees, debris strays to either side of its spray.</summary>
        public float DebrisSpread { get; init; }

        /// <summary>How fast debris leaves, as a share of the speed of the impact.</summary>
        public float DebrisSpeed { get; init; }

        /// <summary>The size of a debris particle, in player radii, for the smallest and the biggest impact.</summary>
        public float DebrisSizeMin { get; init; }

        public float DebrisSizeMax { get; init; }

        public float DebrisSeconds { get; init; }

        /// <summary>How far the debris goes from the colour of the body to white.</summary>
        public float Whiten { get; init; }

        /// <summary>Fast, long-lived streaks, which draw the rays around a crater.</summary>
        public int Rays { get; init; }

        /// <summary>Slow, soft particles that hang where the body was struck: vapour.</summary>
        public int Vapour { get; init; }

        /// <summary>Puffs of glowing gas that rise from where the body was struck, and how bright they are against the body.</summary>
        public int Plume { get; init; }

        public float PlumeBrightness { get; init; }

        /// <summary>Rings that spread from the impact, the colour they begin with and the one they turn to.</summary>
        public int Ripples { get; init; }

        public Color RippleColor { get; init; }

        public Color RippleEndColor { get; init; }

        /// <summary>How thick a ripple is, as a share of its radius, and how long it lasts.</summary>
        public float RippleThickness { get; init; }

        public float RippleSeconds { get; init; }
    }
}
