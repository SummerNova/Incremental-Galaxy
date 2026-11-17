using System;
using IncrementalGalaxy.Editor.Balance;
using NUnit.Framework;

namespace IncrementalGalaxy.Tests.EditMode.Balance
{
    public sealed class FeelPhaseReportTests
    {
        private const float Tolerance = 0.001f;
        private const float BodyId = 0.25f;

        [Test]
        public void RadialSwing_BodyOnACircle_IsZero()
        {
            FeelPhaseReport report = new FeelPhaseReport("rest");
            for (int i = 0; i < 20; i++)
            {
                report.AddBody(BodyId, 2f, i * 0.1f, 0.2f, false, false);
            }

            Assert.That(report.RadialSwing, Is.EqualTo(0f).Within(Tolerance));
            Assert.That(report.MeanDistance, Is.EqualTo(2f).Within(Tolerance));
        }

        [Test]
        public void RadialSwing_DistanceSwingsBetweenOneAndThree_IsHalfItsMean()
        {
            FeelPhaseReport report = new FeelPhaseReport("rest");
            for (int i = 0; i < 20; i++)
            {
                report.AddBody(BodyId, i % 2 == 0 ? 1f : 3f, 0f, 0.2f, false, false);
            }

            // Mean 2, standard deviation 1.
            Assert.That(report.RadialSwing, Is.EqualTo(0.5f).Within(Tolerance));
        }

        [Test]
        public void RadialSwing_BodySeenTooBriefly_IsLeftOut()
        {
            FeelPhaseReport report = new FeelPhaseReport("rest");
            for (int i = 0; i < 5; i++)
            {
                report.AddBody(BodyId, i % 2 == 0 ? 1f : 3f, 0f, 0.2f, false, false);
            }

            Assert.That(report.RadialSwing, Is.EqualTo(0f));
        }

        [Test]
        public void Turns_OneFullCircle_IsOne()
        {
            FeelPhaseReport report = new FeelPhaseReport("rest");
            const int Samples = 41;
            for (int i = 0; i < Samples; i++)
            {
                // Angles as Atan2 gives them, wrapping from pi to -pi half way round.
                double angle = 2d * Math.PI * i / (Samples - 1);
                float wrapped = (float)Math.Atan2(Math.Sin(angle), Math.Cos(angle));
                report.AddBody(BodyId, 2f, wrapped, 0.2f, false, false);
            }

            Assert.That(report.Turns, Is.EqualTo(1f).Within(0.01f));
        }

        [Test]
        public void Lost_OwnedPlusGainedExceedsWhatIsLeft_IsTheDifference()
        {
            FeelPhaseReport report = new FeelPhaseReport("cruise") { OwnedAtStart = 5, Gained = 3, OwnedAtEnd = 6 };

            Assert.That(report.Lost, Is.EqualTo(2));
        }

        [Test]
        public void OutsideAndOverlap_HalfTheSamplesFlagged_AreHalf()
        {
            FeelPhaseReport report = new FeelPhaseReport("rest");
            report.AddBody(BodyId, 2f, 0f, 0.2f, true, false);
            report.AddBody(BodyId, 2f, 0f, 0.2f, false, true);

            Assert.That(report.OutsideViewShare, Is.EqualTo(0.5f).Within(Tolerance));
            Assert.That(report.OverlapShare, Is.EqualTo(0.5f).Within(Tolerance));
            Assert.That(report.MaxReach, Is.EqualTo(2.2f).Within(Tolerance));
        }

        [Test]
        public void ReachShare_OrbitReachingTheEdgeOfTheView_IsOne()
        {
            FeelPhaseReport report = new FeelPhaseReport("rest");
            report.AddSample(9f, 9f, 0.4f);

            Assert.That(report.ReachShare, Is.EqualTo(1f).Within(Tolerance));
            Assert.That(report.Lopsidedness, Is.EqualTo(0.4f).Within(Tolerance));
        }
    }
}
