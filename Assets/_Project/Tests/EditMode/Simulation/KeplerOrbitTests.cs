using System;
using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Simulation.Orbits;
using NUnit.Framework;

namespace IncrementalGalaxy.Tests.EditMode.Simulation
{
    public sealed class KeplerOrbitTests
    {
        private const float Tolerance = 0.001f;

        [Test]
        public void TryFromState_CircularSpeedAcrossTheRadius_IsACircle()
        {
            bool isBound = KeplerOrbit.TryFromState(new Vec2(2f, 0f), new Vec2(0f, 2f), 8f, out KeplerOrbit orbit);

            Assert.That(isBound, Is.True);
            Assert.That(orbit.SemiMajorAxis, Is.EqualTo(2f).Within(Tolerance));
            Assert.That(orbit.Eccentricity, Is.EqualTo(0f).Within(Tolerance));
            Assert.That(orbit.MeanLongitude, Is.EqualTo(0f).Within(Tolerance));
        }

        [Test]
        public void TryFromState_FasterThanCircularAtTheClosestPoint_IsAnEllipsePointingThere()
        {
            // Gravity 1, radius 1: circular speed is 1. At 1.2 the orbit is e = r v^2 / mu - 1 = 0.44.
            KeplerOrbit.TryFromState(new Vec2(1f, 0f), new Vec2(0f, 1.2f), 1f, out KeplerOrbit orbit);

            Assert.That(orbit.SemiMajorAxis, Is.EqualTo(1f / 0.56f).Within(Tolerance));
            Assert.That(orbit.EccentricityVector.X, Is.EqualTo(0.44f).Within(Tolerance));
            Assert.That(orbit.EccentricityVector.Y, Is.EqualTo(0f).Within(Tolerance));
            Assert.That(orbit.Periapsis, Is.EqualTo(1f).Within(Tolerance));
            Assert.That(orbit.Apoapsis, Is.EqualTo(1.44f / 0.56f).Within(0.01f));
        }

        [Test]
        public void TryFromState_ResearchExampleAtGeostationaryRadius_MatchesItsNumbers()
        {
            // Docs/Prototype/Research/Astrophysics-Orbits-and-Collisions.md, A2: 3.5 km/s sideways
            // at 42,164 km from Earth (mu = 398,600) gives a = 59,900 km and e = 0.30.
            KeplerOrbit.TryFromState(new Vec2(42164f, 0f), new Vec2(0f, 3.5f), 398600f, out KeplerOrbit orbit);

            Assert.That(orbit.SemiMajorAxis, Is.EqualTo(59900f).Within(150f));
            Assert.That(orbit.Eccentricity, Is.EqualTo(0.30f).Within(0.005f));
        }

        [Test]
        public void TryFromState_EscapeSpeedOrMore_IsNotAnOrbit()
        {
            // Escape speed at radius 1 under gravity 1 is the square root of 2.
            Assert.That(KeplerOrbit.TryFromState(new Vec2(1f, 0f), new Vec2(0f, 1.5f), 1f, out _), Is.False);
        }

        [Test]
        public void TryFromState_GoingRoundTheOtherWay_IsNotAnOrbit()
        {
            Assert.That(KeplerOrbit.TryFromState(new Vec2(1f, 0f), new Vec2(0f, -1f), 1f, out _), Is.False);
        }

        [Test]
        public void GetState_OfAnOrbitReadFromAState_GivesThatStateBack()
        {
            Vec2[] offsets = { new Vec2(1.7f, 0.4f), new Vec2(-0.9f, 2.1f), new Vec2(0.3f, -1.4f) };
            Vec2[] velocities = { new Vec2(-0.6f, 1.9f), new Vec2(-1.2f, -0.9f), new Vec2(2.4f, 0.9f) };
            for (int i = 0; i < offsets.Length; i++)
            {
                Assert.That(KeplerOrbit.TryFromState(offsets[i], velocities[i], 8f, out KeplerOrbit orbit), Is.True, "case " + i);

                orbit.GetState(8f, out Vec2 offset, out Vec2 velocity);

                Assert.That((offset - offsets[i]).Length, Is.LessThan(0.002f), "position, case " + i);
                Assert.That((velocity - velocities[i]).Length, Is.LessThan(0.002f), "velocity, case " + i);
            }
        }

        [Test]
        public void Advanced_ByOnePeriod_ReturnsToTheSamePlace()
        {
            KeplerOrbit orbit = new KeplerOrbit(2f, new Vec2(0.3f, 0.2f), 1f);
            float period = 2f * MathF.PI / KeplerOrbit.MeanMotion(8f, 2f);

            KeplerOrbit later = orbit.Advanced(8f, period);

            Assert.That((later.Position() - orbit.Position()).Length, Is.LessThan(0.002f));
        }

        [Test]
        public void GetState_AtClosestAndFurthestPoints_MovesFasterWhenCloser()
        {
            // Equal areas in equal times: speed at the closest point over speed at the furthest is (1 + e) / (1 - e).
            KeplerOrbit closest = new KeplerOrbit(2f, new Vec2(0.5f, 0f), 0f);
            KeplerOrbit furthest = new KeplerOrbit(2f, new Vec2(0.5f, 0f), MathF.PI);

            closest.GetState(8f, out Vec2 near, out Vec2 fast);
            furthest.GetState(8f, out Vec2 far, out Vec2 slow);

            Assert.That(near.Length, Is.EqualTo(1f).Within(Tolerance));
            Assert.That(far.Length, Is.EqualTo(3f).Within(Tolerance));
            Assert.That(fast.Length / slow.Length, Is.EqualTo(3f).Within(0.01f));
        }

        [Test]
        public void MeanMotion_OrbitFourTimesAsWide_TurnsEightTimesSlower()
        {
            // Kepler's third law: the period grows with the size to the power 1.5.
            Assert.That(KeplerOrbit.MeanMotion(8f, 1f) / KeplerOrbit.MeanMotion(8f, 4f), Is.EqualTo(8f).Within(Tolerance));
        }

        [Test]
        public void TryKick_ForwardPushOnACircle_RaisesTheFarSideAndLengthensThePeriod()
        {
            // A forward push does not make a body go round faster: it widens the orbit.
            KeplerOrbit circle = KeplerOrbit.Circular(2f, 0f);

            bool isBound = circle.TryKick(8f, new Vec2(0f, 0.2f), out KeplerOrbit kicked);

            Assert.That(isBound, Is.True);
            Assert.That(kicked.SemiMajorAxis, Is.GreaterThan(2f));
            Assert.That(kicked.Periapsis, Is.EqualTo(2f).Within(0.01f), "It is still at the same place, now the closest point.");
            Assert.That(KeplerOrbit.MeanMotion(8f, kicked.SemiMajorAxis), Is.LessThan(KeplerOrbit.MeanMotion(8f, 2f)));
        }

        [Test]
        public void TryKick_AnyKickThatHolds_LeavesTheBodyWhereItWas()
        {
            KeplerOrbit orbit = new KeplerOrbit(2f, new Vec2(0.1f, -0.2f), 2f);

            orbit.TryKick(8f, new Vec2(0.3f, -0.25f), out KeplerOrbit kicked);

            Assert.That((kicked.Position() - orbit.Position()).Length, Is.LessThan(0.002f));
        }

        [Test]
        public void Circular_AtAnAngle_PutsTheBodyThere()
        {
            Vec2 position = KeplerOrbit.Circular(3f, MathF.PI / 2f).Position();

            Assert.That(position.X, Is.EqualTo(0f).Within(Tolerance));
            Assert.That(position.Y, Is.EqualTo(3f).Within(Tolerance));
        }
    }
}
