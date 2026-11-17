using System;
using IncrementalGalaxy.Core.Common;

namespace IncrementalGalaxy.Core.Simulation.Orbits
{
    /// <summary>
    /// A bound orbit in the plane, going counter-clockwise around a parent at the origin: an exact
    /// Kepler ellipse with the parent at one focus. It is held as a size, an eccentricity vector
    /// and a mean longitude (equinoctial elements), which stay well defined for a circle, where
    /// "the closest point" has no direction. Lengths are in the caller's unit, angles in radians.
    /// </summary>
    public readonly struct KeplerOrbit
    {
        /// <summary>The most eccentric orbit this type will hold. Beyond it the maths loses precision.</summary>
        public const float EccentricityLimit = 0.98f;

        private const float MinSize = 0.0001f;
        private const float TwoPi = 2f * MathF.PI;

        /// <summary>Newton steps for Kepler's equation. Six reach float precision up to the eccentricity limit.</summary>
        private const int SolverSteps = 6;

        public KeplerOrbit(float semiMajorAxis, Vec2 eccentricityVector, float meanLongitude)
        {
            SemiMajorAxis = MathF.Max(semiMajorAxis, MinSize);
            EccentricityVector = eccentricityVector.ClampLength(EccentricityLimit);
            MeanLongitude = WrapAngle(meanLongitude);
        }

        /// <summary>Half the orbit's long axis: its size. The mean distance from the parent.</summary>
        public float SemiMajorAxis { get; }

        /// <summary>Points from the parent at the orbit's closest point. Its length is the eccentricity: 0 for a circle.</summary>
        public Vec2 EccentricityVector { get; }

        /// <summary>
        /// Where along the orbit the body is, as an angle that advances at a steady rate: the
        /// direction it would have on a circle with the same period.
        /// </summary>
        public float MeanLongitude { get; }

        public float Eccentricity => EccentricityVector.Length;

        /// <summary>The closest the orbit comes to its parent.</summary>
        public float Periapsis => SemiMajorAxis * (1f - Eccentricity);

        /// <summary>The furthest the orbit goes from its parent.</summary>
        public float Apoapsis => SemiMajorAxis * (1f + Eccentricity);

        /// <summary>Kepler's third law: the mean angular speed, in radians per second, of an orbit of this size.</summary>
        public static float MeanMotion(float gravity, float semiMajorAxis)
        {
            float size = MathF.Max(semiMajorAxis, MinSize);
            return MathF.Sqrt(MathF.Max(gravity, 0f) / (size * size * size));
        }

        /// <summary>A circle of the given radius, with the body at the given angle.</summary>
        public static KeplerOrbit Circular(float radius, float angle)
        {
            return new KeplerOrbit(radius, Vec2.Zero, angle);
        }

        /// <summary>
        /// The orbit of a body at "offset" from its parent, moving at "velocity" relative to it,
        /// under the parent's "gravity" (G times mass). False when that state is not a bound,
        /// counter-clockwise orbit within the eccentricity limit.
        /// </summary>
        public static bool TryFromState(Vec2 offset, Vec2 velocity, float gravity, out KeplerOrbit orbit)
        {
            orbit = default;
            float distance = offset.Length;
            if (distance < MinSize || gravity <= 0f)
            {
                return false;
            }

            // Vis-viva: energy sets the size. Angular momentum sets the direction of travel.
            float inverseSize = (2f / distance) - (velocity.LengthSquared / gravity);
            float angularMomentum = (offset.X * velocity.Y) - (offset.Y * velocity.X);
            if (inverseSize <= 0f || angularMomentum <= 0f)
            {
                return false;
            }

            float size = 1f / inverseSize;
            float k = (velocity.Y * angularMomentum / gravity) - (offset.X / distance);
            float h = (-velocity.X * angularMomentum / gravity) - (offset.Y / distance);
            float roundness = 1f - (k * k) - (h * h);
            if (roundness <= 1f - (EccentricityLimit * EccentricityLimit))
            {
                return false;
            }

            // The position gives the eccentric longitude F, and Kepler's equation turns it into
            // the mean longitude.
            float root = MathF.Sqrt(roundness);
            float beta = 1f / (1f + root);
            float x = (offset.X / size) + k;
            float y = (offset.Y / size) + h;
            float cosF = (((1f - (k * k * beta)) * x) - (h * k * beta * y)) / root;
            float sinF = (((1f - (h * h * beta)) * y) - (h * k * beta * x)) / root;
            float eccentricLongitude = MathF.Atan2(sinF, cosF);
            float meanLongitude = eccentricLongitude - (k * MathF.Sin(eccentricLongitude)) + (h * MathF.Cos(eccentricLongitude));
            orbit = new KeplerOrbit(size, new Vec2(k, h), meanLongitude);
            return true;
        }

        /// <summary>Where the body is, relative to its parent.</summary>
        public Vec2 Position()
        {
            GetState(1f, out Vec2 offset, out _);
            return offset;
        }

        /// <summary>The body's position and velocity relative to its parent, under the parent's "gravity".</summary>
        public void GetState(float gravity, out Vec2 offset, out Vec2 velocity)
        {
            float k = EccentricityVector.X;
            float h = EccentricityVector.Y;
            float eccentricLongitude = SolveEccentricLongitude(k, h, MeanLongitude);
            float sinF = MathF.Sin(eccentricLongitude);
            float cosF = MathF.Cos(eccentricLongitude);
            float beta = 1f / (1f + MathF.Sqrt(MathF.Max(0f, 1f - (k * k) - (h * h))));
            float size = SemiMajorAxis;

            float alongX = 1f - (h * h * beta);
            float alongY = 1f - (k * k * beta);
            float cross = h * k * beta;
            offset = new Vec2(
                size * ((alongX * cosF) + (cross * sinF) - k),
                size * ((alongY * sinF) + (cross * cosF) - h));

            // The eccentric longitude turns fastest where the body is closest to its parent.
            float distance = size * (1f - (k * cosF) - (h * sinF));
            float turning = MeanMotion(gravity, size) * size / MathF.Max(distance, MinSize);
            velocity = new Vec2(
                size * turning * ((cross * cosF) - (alongX * sinF)),
                size * turning * ((alongY * cosF) - (cross * sinF)));
        }

        /// <summary>The same orbit "seconds" later.</summary>
        public KeplerOrbit Advanced(float gravity, float seconds)
        {
            return new KeplerOrbit(SemiMajorAxis, EccentricityVector, MeanLongitude + (MeanMotion(gravity, SemiMajorAxis) * seconds));
        }

        /// <summary>An orbit of another size and shape, with the body the same way along it.</summary>
        public KeplerOrbit WithShape(float semiMajorAxis, Vec2 eccentricityVector)
        {
            return new KeplerOrbit(semiMajorAxis, eccentricityVector, MeanLongitude);
        }

        /// <summary>The same orbit, bigger or smaller.</summary>
        public KeplerOrbit Scaled(float scale)
        {
            return new KeplerOrbit(SemiMajorAxis * scale, EccentricityVector, MeanLongitude);
        }

        /// <summary>
        /// The orbit after a sudden change of velocity. The body stays where it is, and the new
        /// orbit follows from that place and the new velocity. False when the kick would leave no
        /// bound, counter-clockwise orbit.
        /// </summary>
        public bool TryKick(float gravity, Vec2 velocityChange, out KeplerOrbit kicked)
        {
            GetState(gravity, out Vec2 offset, out Vec2 velocity);
            return TryFromState(offset, velocity + velocityChange, gravity, out kicked);
        }

        /// <summary>Brings an angle into the range from minus pi to pi.</summary>
        public static float WrapAngle(float angle)
        {
            float wrapped = angle % TwoPi;
            if (wrapped > MathF.PI)
            {
                wrapped -= TwoPi;
            }
            else if (wrapped < -MathF.PI)
            {
                wrapped += TwoPi;
            }

            return wrapped;
        }

        /// <summary>
        /// Kepler's equation in the form that works for circles: F - k sin F + h cos F = mean
        /// longitude, solved for the eccentric longitude F by Newton's method.
        /// </summary>
        private static float SolveEccentricLongitude(float k, float h, float meanLongitude)
        {
            if (k == 0f && h == 0f)
            {
                // On a circle the two angles are the same.
                return meanLongitude;
            }

            float f = meanLongitude;
            for (int step = 0; step < SolverSteps; step++)
            {
                float sinF = MathF.Sin(f);
                float cosF = MathF.Cos(f);
                float error = f - (k * sinF) + (h * cosF) - meanLongitude;
                float slope = 1f - (k * cosF) - (h * sinF);
                f -= error / MathF.Max(slope, 0.01f);
            }

            return f;
        }
    }
}
