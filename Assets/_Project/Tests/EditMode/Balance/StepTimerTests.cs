using System;
using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Simulation;
using IncrementalGalaxy.Core.Stats;
using IncrementalGalaxy.Editor.Balance;
using IncrementalGalaxy.Tests.EditMode.Support;
using NUnit.Framework;

namespace IncrementalGalaxy.Tests.EditMode.Balance
{
    public sealed class StepTimerTests
    {
        private static readonly StepPart[] Parts = (StepPart[])Enum.GetValues(typeof(StepPart));

        [Test]
        public void Report_AfterTimedSteps_CountsThemAndNamesEveryPart()
        {
            StepTimer timer = new StepTimer();
            for (int step = 0; step < 3; step++)
            {
                timer.BeginStep();
                foreach (StepPart part in Parts)
                {
                    timer.EndPart(part);
                }

                timer.CountBodies(10);
            }

            string report = timer.Report("three steps");

            Assert.That(timer.Steps, Is.EqualTo(3));
            Assert.That(timer.MillisecondsPerStep, Is.GreaterThanOrEqualTo(0d));
            Assert.That(report, Does.Contain("three steps"));
            Assert.That(report, Does.Contain("over 3 steps, 10 bodies on average"));
            foreach (StepPart part in Parts)
            {
                Assert.That(report, Does.Contain(part.ToString()));
            }
        }

        [Test]
        public void Report_NothingTimed_IsAllZeros()
        {
            StepTimer timer = new StepTimer();

            Assert.That(timer.Steps, Is.EqualTo(0));
            Assert.That(timer.MillisecondsPerStep, Is.EqualTo(0d));
            Assert.That(timer.Report("empty"), Does.Contain("over 0 steps, 0 bodies on average"));
        }

        [Test]
        public void Tick_RunStartedWithAProfiler_MarksEveryPartOnceAStep()
        {
            CountingProfiler profiler = new CountingProfiler();
            RunWithProfiler(profiler, 5);

            Assert.That(profiler.Steps, Is.EqualTo(5));
            foreach (StepPart part in Parts)
            {
                Assert.That(profiler.Ended[(int)part], Is.EqualTo(5), part + " is marked once in every step.");
            }
        }

        [Test]
        public void Tick_RunStartedWithoutAProfiler_StillRuns()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());

            TestGame.Tick(run, 5);

            Assert.That(run.State.Elapsed, Is.EqualTo(5f * TestGame.Step).Within(0.0001f));
        }

        private static void RunWithProfiler(IStepProfiler profiler, int steps)
        {
            GameDefinition definition = TestGame.Create();
            RunSimulation run = new RunSimulation(definition, definition.CreateBaseStats(), new FeatureSet(), new XorShiftRandom(1u), 0, profiler);
            TestGame.Tick(run, steps);
        }

        private sealed class CountingProfiler : IStepProfiler
        {
            public int Steps { get; private set; }

            public int[] Ended { get; } = new int[Parts.Length];

            public void BeginStep()
            {
                Steps++;
            }

            public void EndPart(StepPart part)
            {
                Ended[(int)part]++;
            }
        }
    }
}
