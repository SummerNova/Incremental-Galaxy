using IncrementalGalaxy.Core.Common;
using UnityEngine;

namespace IncrementalGalaxy.Runtime.Common
{
    /// <summary>
    /// Converts between the simulation's vectors and Unity's.
    /// </summary>
    public static class VectorConversions
    {
        public static Vector2 ToVector2(this Vec2 value)
        {
            return new Vector2(value.X, value.Y);
        }

        public static Vector3 ToVector3(this Vec2 value)
        {
            return new Vector3(value.X, value.Y, 0f);
        }

        public static Vec2 ToVec2(this Vector2 value)
        {
            return new Vec2(value.x, value.y);
        }

        public static Vec2 ToVec2(this Vector3 value)
        {
            return new Vec2(value.x, value.y);
        }
    }
}
