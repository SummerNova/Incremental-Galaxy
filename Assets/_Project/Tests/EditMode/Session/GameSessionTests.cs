using System;
using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Economy;
using IncrementalGalaxy.Core.Session;
using IncrementalGalaxy.Core.Simulation;
using IncrementalGalaxy.Tests.EditMode.Support;
using NUnit.Framework;

namespace IncrementalGalaxy.Tests.EditMode.Session
{
    public sealed class GameSessionTests
    {
        private static readonly DateTime Start = new DateTime(2026, 11, 16, 8, 0, 0, DateTimeKind.Utc);

        private GameDefinition _definition;
        private FixedTimeProvider _time;
        private GameSession _session;

        [SetUp]
        public void SetUp()
        {
            _definition = TestGame.Create();
            _time = new FixedTimeProvider(Start);
            _session = new GameSession(_definition, new Profile(_definition.Tree, Start), _time);
        }

        [Test]
        public void StartRun_WithOwnedNodes_AppliesThemToTheRun()
        {
            _session.Profile.Wallet.Add(CurrencyType.Stardust, 100d);
            Assert.That(_session.TryBuy(Node("root")), Is.True);
            Assert.That(_session.TryBuy(Node("slots")), Is.True);

            RunSimulation run = _session.StartRun(new XorShiftRandom(1u));

            Assert.That(run.Stats.MassGain, Is.EqualTo(1.5f).Within(0.0001f));
            Assert.That(run.Stats.OrbitSlots, Is.EqualTo(3));
        }

        [Test]
        public void CompleteRun_BanksEarningsAndUpdatesRecords()
        {
            _time.UtcNow = Start.AddMinutes(5);
            RunResult result = new RunResult
            {
                Reason = RunEndReason.TimeUp, Stardust = 120d, Elements = 2d, StageReached = 1, Duration = 61f,
            };

            RunOutcome outcome = _session.CompleteRun(result);

            Profile profile = _session.Profile;
            Assert.That(profile.Wallet.Stardust, Is.EqualTo(120d));
            Assert.That(profile.Wallet.Elements, Is.EqualTo(2d));
            Assert.That(profile.BestStage, Is.EqualTo(1));
            Assert.That(profile.RunsPlayed, Is.EqualTo(1));
            Assert.That(profile.TotalPlaySeconds, Is.EqualTo(61d).Within(0.001d));
            Assert.That(profile.TotalStardustEarned, Is.EqualTo(120d));
            Assert.That(profile.LastPlayedUtc, Is.EqualTo(Start.AddMinutes(5)));
            Assert.That(outcome.IsNewBestStage, Is.True);
            Assert.That(outcome.PreviousBestStage, Is.EqualTo(0));
            Assert.That(outcome.IsFirstVictory, Is.False);
        }

        [Test]
        public void CompleteRun_WhenDestroyed_StillKeepsEverythingEarned()
        {
            RunResult result = new RunResult { Reason = RunEndReason.Destroyed, Stardust = 75d };

            _session.CompleteRun(result);

            Assert.That(_session.Profile.Wallet.Stardust, Is.EqualTo(75d));
        }

        [Test]
        public void CompleteRun_WithAVictory_FlagsOnlyTheFirstOne()
        {
            RunResult win = new RunResult { Reason = RunEndReason.Victory, StageReached = 2 };

            RunOutcome first = _session.CompleteRun(win);
            RunOutcome second = _session.CompleteRun(win);

            Assert.That(first.IsFirstVictory, Is.True);
            Assert.That(second.IsFirstVictory, Is.False);
            Assert.That(_session.Profile.HasWon, Is.True);
        }

        [Test]
        public void CompleteRun_WithAWorseRun_KeepsTheBestStage()
        {
            _session.CompleteRun(new RunResult { Reason = RunEndReason.TimeUp, StageReached = 2 });

            RunOutcome outcome = _session.CompleteRun(new RunResult { Reason = RunEndReason.TimeUp, StageReached = 0 });

            Assert.That(_session.Profile.BestStage, Is.EqualTo(2));
            Assert.That(outcome.IsNewBestStage, Is.False);
        }

        [Test]
        public void StartRun_AfterReachingAStage_AwardsItsElementsOnlyOnce()
        {
            _session.CompleteRun(new RunResult { Reason = RunEndReason.TimeUp, StageReached = 1, Elements = TestGame.SecondStageElements });

            RunSimulation run = _session.StartRun(new XorShiftRandom(1u));
            run.Context.PendingMassGain = TestGame.MassFactor;
            TestGame.Tick(run, 1);

            Assert.That(run.Player.Stage, Is.EqualTo(1));
            Assert.That(run.State.ElementsEarned, Is.EqualTo(0d), "The material was already discovered in an earlier run.");
            Assert.That(run.State.StardustEarned, Is.GreaterThan(0d), "Repeat evolutions still pay stardust.");
        }

        [Test]
        public void Changed_FiresOnPurchaseAndOnBankedRun()
        {
            int changes = 0;
            _session.Changed += () => changes++;
            _session.Profile.Wallet.Add(CurrencyType.Stardust, 100d);

            _session.TryBuy(Node("root"));
            _session.TryBuy(Node("far"));
            _session.CompleteRun(new RunResult { Reason = RunEndReason.TimeUp });

            Assert.That(changes, Is.EqualTo(2), "The failed purchase must not trigger a save.");
        }

        private SkillNodeDef Node(string id)
        {
            Assert.That(_definition.Tree.TryGet(id, out SkillNodeDef node), Is.True);
            return node;
        }
    }
}
