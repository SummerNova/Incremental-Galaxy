using System.Runtime.InteropServices;
using UnityEngine;

namespace IncrementalGalaxy.Runtime.Rendering
{
    /// <summary>
    /// One thing for the body shader to draw. The layout must match "BodyInstance" in Bodies.shader.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    internal struct BodyInstance
    {
        public const int Stride = 64;

        public Vector2 Position;
        public float Radius;
        public float Seed;
        public Vector4 ColorA;
        public Vector4 ColorB;
        public float Look;
        public float Extent;
        public float Param;
        public float Alpha;
    }
}
