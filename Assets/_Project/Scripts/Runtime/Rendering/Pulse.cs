using UnityEngine;

namespace IncrementalGalaxy.Runtime.Rendering
{
    /// <summary>
    /// A ring that expands and fades: a capture ping, a shockwave, an evolution burst.
    /// </summary>
    public struct Pulse
    {
        public Vector2 Position;
        public float StartRadius;
        public float EndRadius;
        public float Duration;
        public float Age;
        public float Thickness;
        public Color Color;

        /// <summary>How far through its life the pulse is, from 0 to 1.</summary>
        public float Progress => Duration > 0f ? Mathf.Clamp01(Age / Duration) : 1f;
    }
}
