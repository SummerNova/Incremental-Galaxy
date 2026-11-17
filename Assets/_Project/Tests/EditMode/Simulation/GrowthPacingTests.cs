using System;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Simulation;
using IncrementalGalaxy.Tests.EditMode.Support;
using NUnit.Framework;

namespace IncrementalGalaxy.Tests.EditMode.Simulation
{
    /// <summary>
    /// The two rules that set the game's length: each stage makes growth cost more matter, and
    /// income multiplies by a fixed amount per stage.
    /// </summary>
    public sealed class GrowthPacingTests
    {
        private const double Tolerance = 1e-5;
        private const float IncomePerStage = 3f;

        [Test]
        public void Absorb_AtAStageWithGrowthCost_AddsThatManyTimesLessMass()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create(growthCost: 4f));
            TestGame.AddBody(run, 1f, 0f, 0.1f);

            TestGame.Tick(run, 1);

            Assert.That(run.Player.Mass, Is.EqualTo(1.0025d).Within(1e-6), "A body of radius 0.1 adds 1%, and a growth cost of 4 leaves a quarter of that.");
        }

        [Test]
        public void Validate_StageWithoutAGrowthCost_ReportsIt()
        {
            GameDefinition definition = TestGame.Create(growthCost: 0f);

            Assert.That(DefinitionValidator.Validate(definition), Has.Some.Contains("growth cost"));
        }

        [Test]
        public void EconomyScale_AtTheStartOfARun_IsOne()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create(tuning: Tuning()));

            Assert.That(run.Context.EconomyScale, Is.EqualTo(1d).Within(Tolerance));
        }

        [Test]
        public void EconomyScale_HalfwayThroughAStage_IsTheSquareRootOfIncomePerStage()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create(tuning: Tuning()));

            // Growth is counted in doublings, so halfway is the square root of the mass factor.
            run.Context.PendingMassGain = Math.Sqrt(TestGame.MassFactor) - 1d;
            TestGame.Tick(run, 1);

            Assert.That(run.Player.Stage, Is.EqualTo(0));
            Assert.That(run.Context.EconomyScale, Is.EqualTo(Math.Sqrt(IncomePerStage)).Within(Tolerance));
        }

        [Test]
        public void EconomyScale_OnEnteringTheNextStage_IsIncomePerStage()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create(tuning: Tuning()));

            run.Context.PendingMassGain = TestGame.MassFactor - 1d;
            TestGame.Tick(run, 1);

            Assert.That(run.Player.Stage, Is.EqualTo(1));
            Assert.That(run.Context.EconomyScale, Is.EqualTo(IncomePerStage).Within(Tolerance), "Income carries over an evolution without a jump.");
        }

        private static SimTuning Tuning()
        {
            return new SimTuning { DustCount = 0, RockCount = 0, IncomePerStage = IncomePerStage, BaseOrbitValue = 1f };
        }
    }
}
