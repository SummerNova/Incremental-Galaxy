using System;
using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Simulation.Orbits;
using NUnit.Framework;

namespace IncrementalGalaxy.Tests.EditMode.Simulation
{
    public sealed class OrbitShapeTests
    {
        private const float Tolerance = 0.0001f;
        private const float InnerRadius = 2f;

        [Test]
        public void Shape_PlainRegime_IsRoundAndLeavesPlacesAndPullAlone()
        {
            OrbitShape shape = new OrbitShape(new OrbitRegime(), InnerRadius, 12f);

            Assert.That(shape.RestingEccentricity, Is.EqualTo(Vec2.Zero));
            Assert.That(shape.Nearest, Is.EqualTo(1f));
            Assert.That(shape.Furthest, Is.EqualTo(1f));
            Assert.That(shape.Warp(new Vec2(3f, 1f), 3f), Is.EqualTo(new Vec2(3f, 1f)));
            Assert.That(shape.Gravity(46f, 7f), Is.EqualTo(46f));
        }

        [Test]
        public void RestingEccentricity_WithPrecession_TurnsWithTheClock()
        {
            OrbitRegime regime = new OrbitRegime { Eccentricity = 0.3f, Precession = 0.25f };

            OrbitShape atStart = new OrbitShape(regime, InnerRadius, 0f);
            OrbitShape later = new OrbitShape(regime, InnerRadius, 4f);

            Assert.That(atStart.RestingEccentricity.X, Is.EqualTo(0.3f).Within(Tolerance));
            Assert.That(atStart.RestingEccentricity.Y, Is.EqualTo(0f).Within(Tolerance));
            Assert.That(later.ApsisAngle, Is.EqualTo(1f).Within(Tolerance), "0.25 radians a second for 4 seconds.");
            Assert.That(later.RestingEccentricity.Length, Is.EqualTo(0.3f).Within(Tolerance));
        }

        [Test]
        public void NearestAndFurthest_EccentricRegime_AreTheEllipsesEnds()
        {
            OrbitShape shape = new OrbitShape(new OrbitRegime { Eccentricity = 0.2f }, InnerRadius, 0f);

            Assert.That(shape.Nearest, Is.EqualTo(0.8f).Within(Tolerance));
            Assert.That(shape.Furthest, Is.EqualTo(1.2f).Within(Tolerance));
        }

        [Test]
        public void Crowding_EccentricRegime_IsTheSpeedAtTheFarEndAgainstACircle()
        {
            OrbitShape round = new OrbitShape(new OrbitRegime(), InnerRadius, 0f);
            OrbitShape eccentric = new OrbitShape(new OrbitRegime { Eccentricity = 0.6f }, InnerRadius, 0f);

            // Kepler's second law: speed at the far end is sqrt((1 - e) / (1 + e)) of a circle's. For 0.6 that is a half.
            Assert.That(round.Crowding, Is.EqualTo(1f));
            Assert.That(eccentric.Crowding, Is.EqualTo(0.5f).Within(Tolerance));
        }

        [Test]
        public void Warp_OvalRegime_StretchesAlongTheLongAxisAndSqueezesAcrossIt()
        {
            OrbitShape shape = new OrbitShape(new OrbitRegime { Oval = 0.1f }, InnerRadius, 0f);

            Vec2 along = shape.Warp(new Vec2(InnerRadius, 0f), InnerRadius);
            Vec2 across = shape.Warp(new Vec2(0f, InnerRadius), InnerRadius);

            // Kalnajs's oval: r = a * (1 + eps * cos(2 * psi)), psi measured from the long axis.
            Assert.That(along.X, Is.EqualTo(2.2f).Within(Tolerance));
            Assert.That(across.Y, Is.EqualTo(1.8f).Within(Tolerance));
        }

        [Test]
        public void Unwarp_TwistedOvals_GivesTheSpotThatWarpsBackToThePlace()
        {
            // The galaxy's own ovals: stretched 12% and twisted 2.75 radians for every e-fold of size.
            OrbitShape shape = new OrbitShape(new OrbitRegime { Oval = 0.12f, Twist = 2.75f, PatternSpeed = 0.05f }, InnerRadius, 7f);

            for (int i = 0; i < 48; i++)
            {
                Vec2 place = Vec2.FromAngle(MathUtil.Tau * i / 48f) * (2f + (0.19f * i));

                Vec2 spot = shape.Unwarp(place);
                Vec2 back = shape.Warp(spot, spot.Length);

                Assert.That((back - place).Length, Is.LessThan(0.001f), "At " + place.Length + " from the centre.");
            }
        }

        [Test]
        public void Unwarp_RoundRegime_LeavesThePlaceAlone()
        {
            OrbitShape shape = new OrbitShape(new OrbitRegime(), InnerRadius, 0f);

            Assert.That(shape.Unwarp(new Vec2(3f, 1f)), Is.EqualTo(new Vec2(3f, 1f)));
        }

        [Test]
        public void OvalAngle_WithTwist_TurnsEachOvalBackByTheLogOfItsSize()
        {
            OrbitShape shape = new OrbitShape(new OrbitRegime { Oval = 0.09f, Twist = 2.75f }, InnerRadius, 0f);

            // phi(a) = phi0 - K * ln(a / a0): an oval e times wider is turned back by K radians.
            Assert.That(shape.OvalAngle(InnerRadius), Is.EqualTo(0f).Within(Tolerance));
            Assert.That(shape.OvalAngle(InnerRadius * MathF.E), Is.EqualTo(-2.75f).Within(0.001f));
        }

        [Test]
        public void OvalAngle_WithPatternSpeed_TurnsTheWholeSpiral()
        {
            OrbitShape shape = new OrbitShape(new OrbitRegime { Oval = 0.09f, Twist = 2.75f, PatternSpeed = 0.05f }, InnerRadius, 10f);

            Assert.That(shape.OvalAngle(InnerRadius), Is.EqualTo(0.5f).Within(Tolerance));
        }

        [Test]
        public void Gravity_BeyondTheHalo_KeepsOrbitalSpeedTheSame()
        {
            OrbitShape shape = new OrbitShape(new OrbitRegime { HaloRadius = 2.5f }, InnerRadius, 0f);

            // A circular orbit's speed is sqrt(gravity / radius). A flat rotation curve keeps it constant.
            float SpeedAt(float radius) => MathF.Sqrt(shape.Gravity(46f, radius) / radius);

            Assert.That(shape.Gravity(46f, 2f), Is.EqualTo(46f), "Inside the halo radius the pull is the plain one.");
            Assert.That(SpeedAt(5f), Is.EqualTo(SpeedAt(2.5f)).Within(0.001f));
            Assert.That(SpeedAt(9f), Is.EqualTo(SpeedAt(2.5f)).Within(0.001f));
        }

        [Test]
        public void Gravity_StageWithAStrongerPull_ScalesIt()
        {
            OrbitShape shape = new OrbitShape(new OrbitRegime { Pull = 1.8f }, InnerRadius, 0f);

            Assert.That(shape.Gravity(10f, 3f), Is.EqualTo(18f).Within(Tolerance));
        }

        [Test]
        public void LaneEllipse_EccentricRegime_HasThePlayerAtItsFocus()
        {
            OrbitShape shape = new OrbitShape(new OrbitRegime { Eccentricity = 0.6f }, InnerRadius, 0f);

            shape.LaneEllipse(5f, out Vec2 center, out float semiMajor, out float semiMinor, out float angle);

            // The closest point is at angle 0, so the centre sits 5 * 0.6 behind it, and b = a * sqrt(1 - e^2).
            Assert.That(center.X, Is.EqualTo(-3f).Within(Tolerance));
            Assert.That(center.Y, Is.EqualTo(0f).Within(Tolerance));
            Assert.That(semiMajor, Is.EqualTo(5f).Within(Tolerance));
            Assert.That(semiMinor, Is.EqualTo(4f).Within(Tolerance));
            Assert.That(angle, Is.EqualTo(0f).Within(Tolerance));
        }

        [Test]
        public void LaneEllipse_OvalRegime_IsCentredOnThePlayer()
        {
            OrbitShape shape = new OrbitShape(new OrbitRegime { Oval = 0.1f }, InnerRadius, 0f);

            shape.LaneEllipse(4f, out Vec2 center, out float semiMajor, out float semiMinor, out _);

            Assert.That(center, Is.EqualTo(Vec2.Zero));
            Assert.That(semiMajor, Is.EqualTo(4.4f).Within(Tolerance));
            Assert.That(semiMinor, Is.EqualTo(3.6f).Within(Tolerance));
        }

        [Test]
        public void Constructor_NoRegime_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => _ = new OrbitShape(null, InnerRadius, 0f));
        }
    }
}
