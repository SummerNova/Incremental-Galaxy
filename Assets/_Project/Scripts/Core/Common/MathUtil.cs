using System;

namespace IncrementalGalaxy.Core.Common
{
    /// <summary>
    /// Small math helpers Core needs without UnityEngine.Mathf.
    /// </summary>
    public static class MathUtil
    {
        public const float Tau = MathF.PI * 2f;

        public static float Clamp(float value, float min, float max)
        {
            return value < min ? min : (value > max ? max : value);
        }

        public static float Clamp01(float value)
        {
            return value < 0f ? 0f : (value > 1f ? 1f : value);
        }

        public static double Clamp01(double value)
        {
            return value < 0d ? 0d : (value > 1d ? 1d : value);
        }

        public static float Lerp(float a, float b, float t)
        {
            return a + ((b - a) * t);
        }

        /// <summary>Wraps an angle in radians into [0, Tau).</summary>
        public static float WrapAngle(float radians)
        {
            float wrapped = radians % Tau;
            return wrapped < 0f ? wrapped + Tau : wrapped;
        }

        /// <summary>
        /// The blend factor that moves a value toward its target at the given rate, whatever the step size.
        /// </summary>
        public static float SmoothingFactor(float ratePerSecond, float deltaSeconds)
        {
            return 1f - MathF.Exp(-ratePerSecond * deltaSeconds);
        }
    }
}
