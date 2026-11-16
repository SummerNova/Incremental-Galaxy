using System;
using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Simulation;
using IncrementalGalaxy.Core.Stats;
using IncrementalGalaxy.Tests.EditMode.Support;
using NUnit.Framework;

namespace IncrementalGalaxy.Tests.EditMode.Simulation
{
    public sealed class RunSimulationTests
    {
        private const float Tolerance = 0.001f;

        [Test]
        public void Tick_WithSameSeedAndInput_IsDeterministic()
        {
            GameDefinition definition = TestGame.Create(populated: true);
            RunSimulation first = TestGame.NewRun(definition, seed: 77u);
            RunSimulation second = TestGame.NewRun(definition, seed: 77u);
            PlayerIntent input = new PlayerIntent(new Vec2(1f, 0.3f), Vec2.Zero, false, false, false);

            TestGame.Tick(first, 600, input);
            TestGame.Tick(second, 600, input);

            Assert.That(second.Player.Position, Is.EqualTo(first.Player.Position));
            Assert.That(second.Player.Mass, Is.EqualTo(first.Player.Mass));
            Assert.That(second.Bodies.Count, Is.EqualTo(first.Bodies.Count));
            Assert.That(second.State.StardustEarned, Is.EqualTo(first.State.StardustEarned));
        }

        [Test]
        public void Tick_WhenClockRunsOut_EndsWithTimeUp()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create(), stats => stats.SetBase(StatId.RunDuration, 5f));

            TestGame.Tick(run, 301);

            Assert.That(run.State.HasEnded, Is.True);
            Assert.That(run.State.EndReason, Is.EqualTo(RunEndReason.TimeUp));
            Assert.That(run.State.TimeLeft, Is.EqualTo(0f));
        }

        [Test]
        public void Tick_AfterRunEnded_ChangesNothing()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            run.Abandon();
            float elapsed = run.State.Elapsed;

            TestGame.Tick(run, 10, new PlayerIntent(Vec2.Right, Vec2.Zero, false, false, false));

            Assert.That(run.State.EndReason, Is.EqualTo(RunEndReason.Abandoned));
            Assert.That(run.State.Elapsed, Is.EqualTo(elapsed));
            Assert.That(run.Player.Position, Is.EqualTo(Vec2.Zero));
        }

        [Test]
        public void Populate_AtRunStart_FillsSpaceButKeepsBigBodiesAway()
        {
            GameDefinition definition = TestGame.Create(populated: true);
            RunSimulation run = TestGame.NewRun(definition);
            SimTuning tuning = definition.Tuning;

            int hazards = 0;
            ReadOnlySpan<Vec2> positions = run.Bodies.Positions;
            ReadOnlySpan<float> radii = run.Bodies.Radii;
            for (int i = 0; i < positions.Length; i++)
            {
                float distance = positions[i].Length;
                Assert.That(distance, Is.GreaterThan(2f), "Nothing starts on top of the player.");
                if (radii[i] >= tuning.HazardMinRatio)
                {
                    hazards++;
                    Assert.That(distance, Is.GreaterThanOrEqualTo(tuning.SafeRadius), "Bigger bodies start outside the safe radius.");
                }
            }

            Assert.That(hazards, Is.EqualTo(3));
            Assert.That(run.Bodies.Count, Is.EqualTo(tuning.DustCount + tuning.RockCount + 6));
        }

        [Test]
        public void Contact_SmallBodyTouchingPlayer_IsAbsorbedAndPlayerGrows()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            TestGame.AddBody(run, 1f, 0f, 0.1f);

            TestGame.Tick(run, 1);

            Assert.That(run.State.Absorbed, Is.EqualTo(1));
            Assert.That(run.Events.Absorbs.Count, Is.EqualTo(1));
            Assert.That(run.Player.Mass, Is.EqualTo(1.01d).Within(1e-6), "Mass is area: a body of radius 0.1 adds 1%.");
        }

        [Test]
        public void Growth_AfterAbsorbing_ShrinksTheWorldAroundThePlayer()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            TestGame.AddBody(run, 1f, 0f, 0.1f);
            int far = TestGame.AddBody(run, 10f, 0f, 0.5f);

            TestGame.Tick(run, 1);

            float shrink = (float)Math.Sqrt(1d / 1.01d);
            Assert.That(run.Bodies.Radii[far], Is.EqualTo(0.5f * shrink).Within(Tolerance));
            Assert.That(run.Bodies.Positions[far].X, Is.EqualTo(10f * shrink).Within(Tolerance));
            Assert.That(run.Player.LogScale, Is.EqualTo(0.5d * Math.Log(1.01d)).Within(1e-6));
        }

        [Test]
        public void Contact_RockInCaptureZoneWithFreeSlot_IsCapturedIntoOrbit()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            int rock = TestGame.AddBody(run, 2.1f, 0f, 0.3f);

            TestGame.Tick(run, 1);

            Assert.That(run.Bodies.Phases[rock], Is.EqualTo(BodyPhase.Orbiting));
            Assert.That(run.State.OrbitCount, Is.EqualTo(1));
            Assert.That(run.State.Captured, Is.EqualTo(1));
            Assert.That(run.State.Absorbed, Is.EqualTo(0));
        }

        [Test]
        public void Income_WithOrbitingBody_PaysStardustEverySecond()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            TestGame.AddBody(run, 2.1f, 0f, 0.3f);

            TestGame.Tick(run, 60);

            // Orbit Value: base 1 x (relative mass 0.09 / reference 0.1) = 0.9 stardust per second.
            Assert.That(run.State.StardustEarned, Is.EqualTo(0.9d).Within(0.02d));
            Assert.That(run.State.IncomePerSecond, Is.EqualTo(0.9d).Within(0.01d));
        }

        [Test]
        public void Contact_RockWhenOrbitIsFull_IsAbsorbedInstead()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create(), stats => stats.SetBase(StatId.OrbitSlots, 0f));
            TestGame.AddBody(run, 2.1f, 0f, 0.3f);

            TestGame.Tick(run, 240);

            Assert.That(run.State.OrbitCount, Is.EqualTo(0));
            Assert.That(run.State.Absorbed, Is.EqualTo(1));
        }

        [Test]
        public void Contact_BetterRockWhenOrbitIsFull_ReplacesTheWeakestOrbiter()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create(), stats => stats.SetBase(StatId.OrbitSlots, 1f));
            TestGame.AddBody(run, 2.1f, 0f, 0.2f);
            TestGame.Tick(run, 1);

            TestGame.AddBody(run, -2.1f, 0f, 0.5f);
            TestGame.Tick(run, 1);

            Assert.That(run.State.OrbitCount, Is.EqualTo(1));
            Assert.That(run.State.Captured, Is.EqualTo(2));
            Assert.That(run.State.Absorbed, Is.EqualTo(1), "The weaker body falls in and is absorbed.");
        }

        [Test]
        public void Contact_SimilarRockWhenOrbitIsFull_LeavesTheOrbitAlone()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create(), stats => stats.SetBase(StatId.OrbitSlots, 1f));
            TestGame.AddBody(run, 2.1f, 0f, 0.3f);
            TestGame.Tick(run, 1);

            // Only clearly better bodies replace one in orbit, or the orbit would churn constantly.
            TestGame.AddBody(run, -2.1f, 0f, 0.31f);
            TestGame.Tick(run, 1);

            Assert.That(run.State.Captured, Is.EqualTo(1));
        }

        [Test]
        public void Contact_RivalHitHard_BouncesAndBreaksPiecesOff()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            TestGame.AddBody(run, 2.05f, 0f, 1f, velocityX: -6f);

            TestGame.Tick(run, 2);

            Assert.That(run.Events.Bounces.Count, Is.GreaterThanOrEqualTo(1));
            Assert.That(run.Events.Shatters.Count, Is.GreaterThanOrEqualTo(1));
            Assert.That(run.Bodies.Count, Is.GreaterThan(1), "The pieces are new bodies the player can absorb.");
            Assert.That(run.Player.Velocity.X, Is.LessThan(0f), "The player is knocked back.");
            Assert.That(run.Player.Mass, Is.GreaterThanOrEqualTo(1d), "Hitting an equal never costs mass.");
        }

        [Test]
        public void Contact_BiggerBody_CostsTimeInsteadOfEndingTheRun()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            TestGame.AddBody(run, 3.2f, 0f, 2f, velocityX: -6f);

            TestGame.Tick(run, 10);

            Assert.That(run.Events.PlayerHits.Count, Is.EqualTo(1), "The safety window stops repeat hits.");
            Assert.That(run.Events.PlayerHits[0].TimeLost, Is.EqualTo(8f).Within(Tolerance));
            Assert.That(run.Events.PlayerHits[0].Destroyed, Is.False);
            Assert.That(run.State.TimeLeft, Is.EqualTo(60f - 8f - (10 * TestGame.Step)).Within(0.01f));
            Assert.That(run.Player.IsAlive, Is.True);
            Assert.That(run.Player.InvulnerableTime, Is.GreaterThan(0f));
            Assert.That(run.State.HasEnded, Is.False);
        }

        [Test]
        public void Contact_BiggerBodyWhenClockIsLow_DestroysThePlayer()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create(), stats => stats.SetBase(StatId.RunDuration, 5f));
            TestGame.AddBody(run, 3.2f, 0f, 2f, velocityX: -6f);

            TestGame.Tick(run, 10);

            Assert.That(run.State.EndReason, Is.EqualTo(RunEndReason.Destroyed));
            Assert.That(run.Player.IsAlive, Is.False);
            Assert.That(run.Events.PlayerHits[0].Destroyed, Is.True);
        }

        [Test]
        public void Contact_BiggerBodyWithShield_CostsNoTime()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create(), stats => stats.SetBase(StatId.ShieldCharges, 1f));
            TestGame.AddBody(run, 3.2f, 0f, 2f, velocityX: -6f);

            TestGame.Tick(run, 10);

            Assert.That(run.Events.PlayerHits[0].TimeLost, Is.EqualTo(0f));
            Assert.That(run.Player.ShieldCharges, Is.EqualTo(0));
            Assert.That(run.State.TimeLeft, Is.EqualTo(60f - (10 * TestGame.Step)).Within(0.01f));
        }

        [Test]
        public void Hazard_OverTime_NeverSteersTowardThePlayer()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            int hazard = TestGame.AddBody(run, 10f, 5f, 2f, velocityX: 0f, velocityY: 1f);

            TestGame.Tick(run, 120);

            Assert.That(run.Bodies.Velocities[hazard].X, Is.EqualTo(0f).Within(Tolerance));
            Assert.That(run.Bodies.Velocities[hazard].Y, Is.EqualTo(1f).Within(Tolerance));
        }

        [Test]
        public void Slingshot_InsideTheBand_PaysAndBeyondItDoesNot()
        {
            RunSimulation near = TestGame.NewRun(TestGame.Create());
            TestGame.AddBody(near, 4f, 0f, 2f);
            RunSimulation far = TestGame.NewRun(TestGame.Create());
            TestGame.AddBody(far, 9f, 0f, 2f);

            TestGame.Tick(near, 1);
            TestGame.Tick(far, 1);

            Assert.That(near.State.IsSlingshotting, Is.True, "A gap of 1 radius is inside the earning band.");
            Assert.That(near.State.IncomePerSecond, Is.GreaterThan(0d));
            Assert.That(far.State.IsSlingshotting, Is.False);
            Assert.That(far.State.IncomePerSecond, Is.EqualTo(0d));
        }

        [Test]
        public void Slingshot_Band_StartsOutsideTheContactDistance()
        {
            SimTuning tuning = new SimTuning();

            Assert.That(tuning.SlingshotGapMin, Is.GreaterThan(0f), "Earning must never require touching the bigger body.");
            Assert.That(tuning.SlingshotGapMax, Is.GreaterThan(tuning.SlingshotGapMin));
        }

        [Test]
        public void Evolve_WhenMassReachesTheStageFactor_AdvancesStageAndPays()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            run.Context.PendingMassGain = TestGame.MassFactor - 0.5d;

            TestGame.Tick(run, 1);

            Assert.That(run.Player.Stage, Is.EqualTo(1));
            Assert.That(run.Events.Evolves.Count, Is.EqualTo(1));
            Assert.That(run.Events.Evolves[0].IsDiscovery, Is.True);
            Assert.That(run.Events.Evolves[0].Elements, Is.EqualTo(TestGame.SecondStageElements));
            Assert.That(run.Events.Evolves[0].Stardust, Is.GreaterThan(0d));
            Assert.That(run.State.ElementsEarned, Is.EqualTo(TestGame.SecondStageElements));
            Assert.That(run.State.TimeLeft, Is.EqualTo(60f + 8f - TestGame.Step).Within(0.01f));
            Assert.That(run.Player.InvulnerableTime, Is.GreaterThan(0f), "Evolving gives a moment of safety.");
            Assert.That(run.StageProgress, Is.EqualTo(0f).Within(Tolerance), "Progress restarts in the new stage.");
        }

        [Test]
        public void Evolve_IntoAStageReachedBefore_AwardsNoElements()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create(), bestStageBefore: 1);

            run.Context.PendingMassGain = TestGame.MassFactor;
            TestGame.Tick(run, 1);
            run.Context.PendingMassGain = TestGame.MassFactor;
            TestGame.Tick(run, 1);

            Assert.That(run.Player.Stage, Is.EqualTo(2));
            Assert.That(run.Events.Evolves[0].IsDiscovery, Is.False);
            Assert.That(run.Events.Evolves[0].Elements, Is.EqualTo(0d));
            Assert.That(run.Events.Evolves[1].IsDiscovery, Is.True);
            Assert.That(run.State.ElementsEarned, Is.EqualTo(TestGame.ThirdStageElements));
        }

        [Test]
        public void Evolve_WithLowerEvolveEffort_NeedsLessGrowth()
        {
            RunSimulation normal = TestGame.NewRun(TestGame.Create());
            RunSimulation eased = TestGame.NewRun(TestGame.Create(), stats => stats.SetBase(StatId.EvolveEffort, 0.5f));

            // Half the effort halves the doublings needed: a factor of 4 becomes a factor of 2.
            normal.Context.PendingMassGain = 1.1d;
            eased.Context.PendingMassGain = 1.1d;
            TestGame.Tick(normal, 1);
            TestGame.Tick(eased, 1);

            Assert.That(normal.Player.Stage, Is.EqualTo(0));
            Assert.That(eased.Player.Stage, Is.EqualTo(1));
        }

        [Test]
        public void AddTime_NearTheRunLimit_NeverExceedsTheMaximum()
        {
            GameDefinition definition = TestGame.Create(tuning: new SimTuning { DustCount = 0, RockCount = 0, MaxRunSeconds = 62f });
            RunSimulation run = TestGame.NewRun(definition);
            run.Context.PendingMassGain = TestGame.MassFactor;

            TestGame.Tick(run, 1);

            Assert.That(run.Player.Stage, Is.EqualTo(1));
            Assert.That(run.State.TimeLeft + run.State.Elapsed, Is.LessThanOrEqualTo(62f + Tolerance));
            Assert.That(run.Events.Evolves[0].TimeBonus, Is.LessThan(8f), "Only the time that fits is added.");
        }

        [Test]
        public void Victory_WhenTheGalaxyCountReachesTheTarget_EndsTheRunAsWon()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create(), stats => stats.SetBase(StatId.OrbitSlots, 5f));
            run.Context.Player.Stage = TestGame.StageCount - 1;
            run.Context.ResolveStats();
            TestGame.AddBody(run, 2.1f, 0f, 0.3f);
            TestGame.AddBody(run, -2.1f, 0f, 0.3f);
            TestGame.AddBody(run, 0f, 2.1f, 0.3f);

            TestGame.Tick(run, 1);

            Assert.That(run.State.EndReason, Is.EqualTo(RunEndReason.Victory));
            Assert.That(run.StageProgress, Is.EqualTo(1f));
        }

        [Test]
        public void Dash_ThroughARival_BreaksItApartCompletely()
        {
            GameDefinition definition = TestGame.Create();
            RunSimulation run = TestGame.NewRun(definition, features: new[] { FeatureId.Dash });
            TestGame.AddBody(run, 2.2f, 0f, 0.9f);

            TestGame.Tick(run, 1, new PlayerIntent(Vec2.Right, Vec2.Zero, true, false, false));
            TestGame.Tick(run, 8, new PlayerIntent(Vec2.Right, Vec2.Zero, false, false, false));

            bool destroyed = false;
            for (int i = 0; i < run.Events.Shatters.Count; i++)
            {
                destroyed |= run.Events.Shatters[i].Destroyed;
            }

            Assert.That(destroyed, Is.True);
            ReadOnlySpan<float> radii = run.Bodies.Radii;
            for (int i = 0; i < radii.Length; i++)
            {
                Assert.That(radii[i], Is.LessThanOrEqualTo(run.Stats.AbsorbRatio), "Every piece is small enough to absorb.");
            }
        }

        [Test]
        public void Dash_WithoutTheFeature_DoesNothing()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());

            TestGame.Tick(run, 1, new PlayerIntent(Vec2.Right, Vec2.Zero, true, false, false));

            Assert.That(run.Events.Abilities.Count, Is.EqualTo(0));
            Assert.That(run.Player.IsDashing, Is.False);
        }

        [Test]
        public void Shockwave_InRange_BreaksRivalsAndPushesBiggerBodiesAway()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create(), features: new[] { FeatureId.Shockwave });
            TestGame.AddBody(run, 3f, 0f, 0.9f);
            int hazard = TestGame.AddBody(run, 0f, 6f, 2f);

            TestGame.Tick(run, 1, new PlayerIntent(Vec2.Zero, Vec2.Zero, false, false, true));

            Assert.That(run.Bodies.Velocities[hazard].Y, Is.GreaterThan(0f), "The bigger body is shoved away.");
            Assert.That(run.Bodies.Radii[hazard], Is.LessThan(2f), "And it loses some pieces.");
            Assert.That(run.Events.Shatters.Count, Is.GreaterThanOrEqualTo(2));
            Assert.That(run.Player.ShockwaveCooldownLeft, Is.GreaterThan(0f));
        }

        [Test]
        public void Surge_AimedAtDistantMatter_PullsItFromBeyondNormalReach()
        {
            RunSimulation surging = TestGame.NewRun(TestGame.Create(), features: new[] { FeatureId.Surge });
            int pulled = TestGame.AddBody(surging, 6f, 0f, 0.1f);
            RunSimulation idle = TestGame.NewRun(TestGame.Create());
            int still = TestGame.AddBody(idle, 6f, 0f, 0.1f);

            TestGame.Tick(surging, 1, new PlayerIntent(Vec2.Zero, Vec2.Right, false, true, false));
            TestGame.Tick(surging, 29, new PlayerIntent(Vec2.Zero, Vec2.Right, false, false, false));
            TestGame.Tick(idle, 30);

            Assert.That(idle.Bodies.Positions[still].X, Is.EqualTo(6f).Within(Tolerance), "It is beyond the normal reach.");
            Assert.That(surging.Bodies.Positions[pulled].X, Is.LessThan(5.7f));
        }

        [Test]
        public void Movement_WithFullInput_SettlesAtTheMoveSpeedStat()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());

            TestGame.Tick(run, 120, new PlayerIntent(Vec2.Right, Vec2.Zero, false, false, false));

            Assert.That(run.Player.Velocity.X, Is.EqualTo(7f).Within(0.05f));
        }

        [Test]
        public void Movement_FromRest_ReachesMostOfItsSpeedWithinAQuarterSecond()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());

            TestGame.Tick(run, 15, new PlayerIntent(Vec2.Right, Vec2.Zero, false, false, false));

            Assert.That(run.Player.Velocity.X, Is.GreaterThan(7f * 0.8f), "Controls must feel direct, not floaty.");
        }

        [Test]
        public void BuildResult_AfterARun_ReportsWhatWasEarned()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            TestGame.AddBody(run, 2.1f, 0f, 0.3f);
            TestGame.Tick(run, 60);
            run.Abandon();

            RunResult result = run.BuildResult();

            Assert.That(result.Reason, Is.EqualTo(RunEndReason.Abandoned));
            Assert.That(result.Stardust, Is.EqualTo(run.State.StardustEarned));
            Assert.That(result.Captured, Is.EqualTo(1));
            Assert.That(result.Duration, Is.EqualTo(1f).Within(0.01f));
            Assert.That(result.FinalMassKg, Is.GreaterThan(0d));
        }
    }
}
