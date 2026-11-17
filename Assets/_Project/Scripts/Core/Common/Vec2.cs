using System;

namespace IncrementalGalaxy.Core.Common
{
    /// <summary>
    /// A 2D vector for the simulation. Core cannot reference UnityEngine, so it has its own.
    /// </summary>
    public readonly struct Vec2 : IEquatable<Vec2>
    {
        public static readonly Vec2 Zero = new Vec2(0f, 0f);
        public static readonly Vec2 Right = new Vec2(1f, 0f);
        public static readonly Vec2 Up = new Vec2(0f, 1f);

        public readonly float X;
        public readonly float Y;

        public Vec2(float x, float y)
        {
            X = x;
            Y = y;
        }

        public float Length => MathF.Sqrt((X * X) + (Y * Y));

        public float LengthSquared => (X * X) + (Y * Y);

        /// <summary>The unit vector, or zero when the length is too small to normalize.</summary>
        public Vec2 Normalized
        {
            get
            {
                float length = Length;
                return length > 1e-6f ? new Vec2(X / length, Y / length) : Zero;
            }
        }

        /// <summary>This vector rotated a quarter turn counter-clockwise.</summary>
        public Vec2 Perpendicular => new Vec2(-Y, X);

        public static Vec2 operator +(Vec2 a, Vec2 b) => new Vec2(a.X + b.X, a.Y + b.Y);

        public static Vec2 operator -(Vec2 a, Vec2 b) => new Vec2(a.X - b.X, a.Y - b.Y);

        public static Vec2 operator -(Vec2 a) => new Vec2(-a.X, -a.Y);

        public static Vec2 operator *(Vec2 a, float scale) => new Vec2(a.X * scale, a.Y * scale);

        public static Vec2 operator *(float scale, Vec2 a) => new Vec2(a.X * scale, a.Y * scale);

        public static Vec2 operator /(Vec2 a, float divisor) => new Vec2(a.X / divisor, a.Y / divisor);

        public static bool operator ==(Vec2 a, Vec2 b) => a.Equals(b);

        public static bool operator !=(Vec2 a, Vec2 b) => !a.Equals(b);

        public static float Dot(Vec2 a, Vec2 b) => (a.X * b.X) + (a.Y * b.Y);

        public static float Distance(Vec2 a, Vec2 b) => (a - b).Length;

        public static Vec2 Lerp(Vec2 a, Vec2 b, float t) => new Vec2(a.X + ((b.X - a.X) * t), a.Y + ((b.Y - a.Y) * t));

        /// <summary>A unit vector pointing at the given angle in radians.</summary>
        public static Vec2 FromAngle(float radians) => new Vec2(MathF.Cos(radians), MathF.Sin(radians));

        /// <summary>This vector turned counter-clockwise by an angle in radians.</summary>
        public Vec2 Rotated(float radians)
        {
            if (radians == 0f)
            {
                return this;
            }

            float cos = MathF.Cos(radians);
            float sin = MathF.Sin(radians);
            return new Vec2((X * cos) - (Y * sin), (X * sin) + (Y * cos));
        }

        /// <summary>Clamps the length without changing the direction.</summary>
        public Vec2 ClampLength(float maxLength)
        {
            float lengthSquared = LengthSquared;
            if (lengthSquared <= maxLength * maxLength)
            {
                return this;
            }

            return this * (maxLength / MathF.Sqrt(lengthSquared));
        }

        public bool Equals(Vec2 other) => X.Equals(other.X) && Y.Equals(other.Y);

        public override bool Equals(object obj) => obj is Vec2 other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(X, Y);

        public override string ToString() => $"({X:0.###}, {Y:0.###})";
    }
}
