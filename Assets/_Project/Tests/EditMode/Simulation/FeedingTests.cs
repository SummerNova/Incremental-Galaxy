using System;
using IncrementalGalaxy.Core.Simulation;
using IncrementalGalaxy.Tests.EditMode.Support;
using NUnit.Framework;

namespace IncrementalGalaxy.Tests.EditMode.Simulation
{
    /// <summary>
    /// The feeding rate: what the player absorbs waits around it and becomes mass no faster than
    /// the rate allows, so a stage always takes a few seconds and evolutions never stack.
    /// </summary>
    public sealed class FeedingTests
    {
        private const int OneSecond = 60;

        [Test]
        public void Feeding_AHugeMeal_GrowsThePlayerNoFasterThanTheFeedingRate()
        {
            RunSimulation run = FedSlowly();
            float rate = run.Definition.Tuning.FeedingRate;

            // A hundred times its mass at once.
            run.Context.PendingMassGain = 99d;
            TestGame.Tick(run, OneSecond);

            Assert.That(run.Player.Mass, Is.EqualTo(Math.Exp(rate)).Within(0.01d));
            Assert.That(run.State.BankedGrowth, Is.EqualTo(Math.Log(100d) - rate).Within(0.01d));
        }

        [Test]
        public void Feeding_AMealWorthSeveralStages_EvolvesOneStageAtATime()
        {
            RunSimulation run = FedSlowly();

            // The test game's stages each need 4 times the mass, ln 4 = 1.39, so 3.08 seconds at 0.45.
            run.Context.PendingMassGain = 99d;
            TestGame.Tick(run, 3 * OneSecond);
            Assert.That(run.Player.Stage, Is.EqualTo(0), "Three seconds in, still feeding toward the first evolution.");

            TestGame.Tick(run, 12);
            Assert.That(run.Player.Stage, Is.EqualTo(1));
        }

        [Test]
        public void Feeding_NothingWaiting_LeavesThePlayerAsItIs()
        {
            RunSimulation run = FedSlowly();

            TestGame.Tick(run, OneSecond);

            Assert.That(run.Player.Mass, Is.EqualTo(1d));
            Assert.That(run.State.BankedGrowth, Is.EqualTo(0d));
        }

        [Test]
        public void Feeding_NoRateSet_GrowsAtOnce()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());

            run.Context.PendingMassGain = 1d;
            TestGame.Tick(run, 1);

            Assert.That(run.Player.Mass, Is.EqualTo(2d).Within(1e-9));
        }

        [Test]
        public void BankedProgress_HalfAStageWaiting_IsHalf()
        {
            RunSimulation run = FedSlowly();

            // Twice the mass is half of the four times a stage needs, counted in doublings.
            run.Context.PendingMassGain = 1d;
            TestGame.Tick(run, 1);

            Assert.That(run.BankedProgress + run.StageProgress, Is.EqualTo(0.5f).Within(0.001f));
        }

        [Test]
        public void MassLoss_WhileMatterIsStillFeedingIn_IsTakenOffAtOnce()
        {
            RunSimulation run = FedSlowly();
            run.Context.Player.Mass = 2d;

            // A hit breaks off a tenth of the player. It doesn't wait for the feeding rate.
            run.Context.PendingMassLoss = 0.1d;
            TestGame.Tick(run, 1);

            Assert.That(run.Player.Mass, Is.EqualTo(1.8d).Within(1e-6));
        }

        private static RunSimulation FedSlowly()
        {
            return TestGame.NewRun(TestGame.Create(growsAtOnce: false));
        }
    }
}
