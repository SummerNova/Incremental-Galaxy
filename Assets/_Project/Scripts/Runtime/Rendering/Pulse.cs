using IncrementalGalaxy.Runtime.Config;
using UnityEngine;

namespace IncrementalGalaxy.Runtime.Rendering
{
    /// <summary>
    /// A ring or a glow that grows and fades: a capture ping, a shockwave, an evolution burst,
    /// the flash of an impact.
    /// </summary>
    public struct Pulse
    {
        public Vector2 Position;
        public float StartRadius;
        public float EndRadius;
        public float Duration;

        /// <summary>Seconds since it began. Below zero it is still waiting to begin.</summary>
        public float Age;

        /// <summary>What it is drawn as: a ring or a glow.</summary>
        public BodyLook Look;

        /// <summary>A ring's thickness as a share of its radius, or how sharply a glow falls off.</summary>
        public float Shape;

        /// <summary>The colour it begins with.</summary>
        public Color Color;

        /// <summary>The colour it has turned to by the end.</summary>
        public Color EndColor;

        /// <summary>How far through its life the pulse is, from 0 to 1.</summary>
        public float Progress => Duration > 0f ? Mathf.Clamp01(Age / Duration) : 1f;
    }
}
