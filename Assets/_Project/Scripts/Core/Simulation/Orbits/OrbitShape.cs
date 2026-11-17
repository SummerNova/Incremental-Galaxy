using System;
using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Definitions;

namespace IncrementalGalaxy.Core.Simulation.Orbits
{
    /// <summary>
    /// The shape the orbits around the player rest in at one moment, worked out from the
    /// stage's <see cref="OrbitRegime"/> and the run's clock (ADR 0012). The simulation moves
    /// bodies by it, and the view draws lanes by it, so the two always agree.
    /// - Round lanes: the default.
    /// - Ellipses sharing one long axis that slowly turns: orbits close to a black hole.
    /// - Ovals centred on the player, each turned a little more than the one inside it: the
    ///   ovals crowd along two spiral arms (Kalnajs's kinematic density waves).
    /// </summary>
    public readonly struct OrbitShape
    {
        private const float MinRadius = 0.0001f;

        /// <summary>Newton steps taken to undo a warp. Each roughly squares the error, so six leave none to see.</summary>
        private const int UnwarpSteps = 6;

        /// <summary>The least slope a Newton step divides by, so ovals stretched close to crossing can't throw it off.</summary>
        private const float MinSlope = 0.1f;

        private readonly float _twist;
        private readonly float _patternAngle;
        private readonly float _innerRadius;
        private readonly float _haloRadius;
        private readonly float _pull;

        /// <param name="regime">The stage's orbit rules.</param>
        /// <param name="innerRadius">The innermost lane's radius, which the spiral's twist is measured from.</param>
        /// <param name="elapsedSeconds">Seconds since the run began. The long axis and the spiral turn with it.</param>
        public OrbitShape(OrbitRegime regime, float innerRadius, float elapsedSeconds)
        {
            if (regime == null)
            {
                throw new ArgumentNullException(nameof(regime));
            }

            Eccentricity = Math.Clamp(regime.Eccentricity, 0f, OrbitRegime.MaxEccentricity);
            ApsisAngle = KeplerOrbit.WrapAngle(regime.Precession * elapsedSeconds);
            Oval = Math.Clamp(regime.Oval, 0f, OrbitRegime.MaxOval);
            _twist = regime.Twist;
            _patternAngle = KeplerOrbit.WrapAngle(regime.PatternSpeed * elapsedSeconds);
            _innerRadius = MathF.Max(innerRadius, MinRadius);
            _haloRadius = MathF.Max(regime.HaloRadius, 0f);
            _pull = MathF.Max(regime.Pull, 0f);
        }

        /// <summary>The eccentricity every orbit around the player rests at. 0 for round lanes.</summary>
        public float Eccentricity { get; }

        /// <summary>The direction, from the player, of every resting orbit's closest point.</summary>
        public float ApsisAngle { get; }

        /// <summary>How far each lane is stretched into an oval, as a share of its radius. 0 for none.</summary>
        public float Oval { get; }

        /// <summary>The eccentricity vector an orbit around the player settles to.</summary>
        public Vec2 RestingEccentricity => Vec2.FromAngle(ApsisAngle) * Eccentricity;

        /// <summary>The closest a body on a lane comes to the player at rest, as a share of the lane's radius.</summary>
        public float Nearest => (1f - Eccentricity) * (1f - Oval);

        /// <summary>The furthest a body on a lane goes from the player at rest, as a share of the lane's radius.</summary>
        public float Furthest => (1f + Eccentricity) * (1f + Oval);

        /// <summary>
        /// How much closer together than on a round lane the bodies sharing a lane come at their
        /// tightest. On an ellipse they bunch up at its far end, where they move slowest (by
        /// Kepler's second law, the square root of nearest over furthest). On an oval they
        /// bunch where it is narrowest. A lane holds this share of what a round one would.
        /// </summary>
        public float Crowding => MathF.Sqrt((1f - Eccentricity) / (1f + Eccentricity)) * (1f - Oval);

        /// <summary>The direction of the long axis of the oval of an orbit of this size.</summary>
        public float OvalAngle(float size)
        {
            return _patternAngle - (_twist * MathF.Log(MathF.Max(size, MinRadius) / _innerRadius));
        }

        /// <summary>
        /// Stretches a body's place on its orbit into its oval: further out along the oval's
        /// long axis, closer in across it. "offset" is from the player, "size" the orbit's size.
        /// </summary>
        public Vec2 Warp(Vec2 offset, float size)
        {
            if (Oval <= 0f)
            {
                return offset;
            }

            float fromLongAxis = MathF.Atan2(offset.Y, offset.X) - OvalAngle(size);
            return offset * (1f + (Oval * MathF.Cos(2f * fromLongAxis)));
        }

        /// <summary>
        /// The reverse of <see cref="Warp"/> for a round orbit: where on its orbit a body seen
        /// at "place" sits, so that warping that spot puts it back at "place". A body caught
        /// where it is seen is seated there, so it doesn't jump when its oval is first applied.
        /// </summary>
        public Vec2 Unwarp(Vec2 place)
        {
            float distance = place.Length;
            if (Oval <= 0f || distance < MinRadius)
            {
                return place;
            }

            // Solves size * (1 + oval * cos(2 * (angle - OvalAngle(size)))) = distance for the
            // orbit's size by Newton's method. Ovals that don't cross make the left side rise
            // with size, so there is one answer, and it lies between the oval's two extremes.
            float angle = MathF.Atan2(place.Y, place.X);
            float smallest = distance / (1f + Oval);
            float largest = distance / (1f - Oval);
            float size = distance;
            for (int step = 0; step < UnwarpSteps; step++)
            {
                float fromLongAxis = 2f * (angle - OvalAngle(size));
                float stretch = 1f + (Oval * MathF.Cos(fromLongAxis));
                float slope = stretch - (2f * Oval * _twist * MathF.Sin(fromLongAxis));
                size -= ((size * stretch) - distance) / MathF.Max(slope, MinSlope);
                size = Math.Clamp(size, smallest, largest);
            }

            return place * (size / distance);
        }

        /// <summary>
        /// The player's pull on an orbit of this size, from its normal pull. A stage can pull
        /// harder throughout, and a halo holds the pull up at range: inside the halo radius it
        /// is the normal pull, and beyond it the pull grows with distance, as the mass enclosed
        /// by an orbit does in a galaxy. Orbital speed then stays the same at every distance.
        /// </summary>
        public float Gravity(float gravity, float size)
        {
            float scaled = gravity * _pull;
            return _haloRadius > 0f && size > _haloRadius ? scaled * size / _haloRadius : scaled;
        }

        /// <summary>
        /// The ellipse a lane of this radius draws at rest: its centre from the player, its two
        /// half-axes, and the direction of its long axis.
        /// </summary>
        public void LaneEllipse(float radius, out Vec2 center, out float semiMajor, out float semiMinor, out float angle)
        {
            if (Oval > 0f)
            {
                center = Vec2.Zero;
                semiMajor = radius * (1f + Oval);
                semiMinor = radius * (1f - Oval);
                angle = OvalAngle(radius);
                return;
            }

            // A Kepler ellipse has the player at one focus, so its centre sits behind the closest point.
            center = Vec2.FromAngle(ApsisAngle) * (-radius * Eccentricity);
            semiMajor = radius;
            semiMinor = radius * MathF.Sqrt(1f - (Eccentricity * Eccentricity));
            angle = ApsisAngle;
        }
    }
}
