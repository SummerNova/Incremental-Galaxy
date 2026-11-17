using System;
using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Session;
using IncrementalGalaxy.Core.Simulation;
using IncrementalGalaxy.Core.Simulation.Systems;
using IncrementalGalaxy.Core.Stats;
using IncrementalGalaxy.Tests.EditMode.Support;
using NUnit.Framework;

namespace IncrementalGalaxy.Tests.EditMode.Session
{
    /// <summary>
    /// What the game explains during a run, and when: each rule once for a save, while the
    /// thing it is about is there to see, one at a time and spread out.
    /// </summary>
    public sealed class RunTutorTests
    {
        /// <summary>Steps that take a run just past the 4.5 seconds a lesson stays up.</summary>
        private const int UntilRead = 280;

        /// <summary>Steps that take a run just past the 12 seconds of quiet between two lessons about how the game works.</summary>
        private const int UntilQuiet = 730;

        private static readonly DateTime Created = new DateTime(2026, 11, 17, 8, 0, 0, DateTimeKind.Utc);

        private GameDefinition _definition;
        private Profile _profile;
        private RunTutor _tutor;

        [SetUp]
        public void SetUp()
        {
            _definition = TestGame.Create();
            _profile = new Profile(_definition.Tree, Created);
            _tutor = new RunTutor(_profile, _definition.Lessons);
        }

        [Test]
        public void Next_AtTheStartOfTheVeryFirstRun_ExplainsFlying()
        {
            RunSimulation run = TestGame.NewRun(_definition);

            Lesson lesson = _tutor.Next(run);

            Assert.That(lesson.Id, Is.EqualTo(Lessons.Move));
            Assert.That(_profile.HasLearned(Lessons.Move), Is.True);
        }

        [Test]
        public void Next_OnASaveThatHasLearnedEverything_SaysNothing()
        {
            LearnAllBut();
            RunSimulation run = TestGame.NewRun(_definition);
            TestGame.Tick(run, UntilQuiet);

            Assert.That(_tutor.Next(run), Is.Null);
        }

        [Test]
        public void Next_InALaterRun_DoesNotRepeatWhatTheSaveHasLearned()
        {
            _tutor.Next(TestGame.NewRun(_definition));

            RunTutor later = new RunTutor(_profile, _definition.Lessons);

            Assert.That(later.Next(TestGame.NewRun(_definition)), Is.Null);
        }

        [Test]
        public void Next_WithABodyInOrbit_ExplainsTheOrbit()
        {
            LearnAllBut(Lessons.Capture);
            RunSimulation run = TestGame.NewRun(_definition);
            Assert.That(_tutor.Next(run), Is.Null, "Nothing orbits yet.");

            TestGame.AddBody(run, 2.1f, 0f, 0.3f);
            TestGame.Tick(run, 1);

            Assert.That(_tutor.Next(run).Id, Is.EqualTo(Lessons.Capture));
        }

        [Test]
        public void Next_WithABiggerBodyClose_ExplainsDanger()
        {
            LearnAllBut(Lessons.Danger);
            RunSimulation run = TestGame.NewRun(_definition);
            TestGame.AddBody(run, 30f, 0f, 3f);
            Assert.That(_tutor.Next(run), Is.Null, "It is still far off.");

            TestGame.AddBody(run, 8f, 0f, 3f);

            Assert.That(_tutor.Next(run).Id, Is.EqualTo(Lessons.Danger));
        }

        [Test]
        public void Next_WithABodyOfThePlayersOwnSizeClose_ExplainsRivals()
        {
            LearnAllBut(Lessons.Rival);
            RunSimulation run = TestGame.NewRun(_definition);
            TestGame.AddBody(run, 5f, 0f, 0.9f);

            Assert.That(_tutor.Next(run).Id, Is.EqualTo(Lessons.Rival));
        }

        [Test]
        public void Next_WithSomethingSmallEnoughToAbsorbClose_SeesNoRival()
        {
            LearnAllBut(Lessons.Rival);
            RunSimulation run = TestGame.NewRun(_definition);
            TestGame.AddBody(run, 5f, 0f, 0.3f);

            Assert.That(_tutor.Next(run), Is.Null);
        }

        [Test]
        public void Next_WithATakenBodyStillMarked_ExplainsHowToWinItBack()
        {
            LearnAllBut(Lessons.Taken);
            RunSimulation run = TestGame.NewRun(_definition);
            int body = TestGame.AddBody(run, 12f, 0f, 0.3f);
            Assert.That(_tutor.Next(run), Is.Null, "Nothing has been taken.");

            run.Bodies.Lost[body] = 5f;

            Assert.That(_tutor.Next(run).Id, Is.EqualTo(Lessons.Taken));
        }

        [Test]
        public void Next_AFewSecondsIntoARun_ExplainsThePull()
        {
            LearnAllBut(Lessons.Reach);
            RunSimulation run = TestGame.NewRun(_definition);
            TestGame.Settle(run);
            Assert.That(_tutor.Next(run), Is.Null, "Five seconds in is too soon to have seen the pull work.");

            TestGame.Tick(run, 90);

            Assert.That(_tutor.Next(run).Id, Is.EqualTo(Lessons.Reach));
        }

        [Test]
        public void Next_OnceTheStageBarHasMoved_ExplainsGrowing()
        {
            LearnAllBut(Lessons.Grow);
            RunSimulation run = TestGame.NewRun(_definition);
            Assert.That(_tutor.Next(run), Is.Null, "Nothing has been absorbed yet.");

            run.Context.PendingMassGain = 1d;
            TestGame.Tick(run, 1);

            Assert.That(_tutor.Next(run).Id, Is.EqualTo(Lessons.Grow));
        }

        [Test]
        public void Next_WithEverySlotTaken_ExplainsSlots()
        {
            LearnAllBut(Lessons.OrbitFull);
            RunSimulation run = TestGame.NewRun(_definition, stats => stats.SetBase(StatId.OrbitSlots, 1f));
            Assert.That(_tutor.Next(run), Is.Null, "The orbit is still empty.");

            TestGame.AddBody(run, 2.1f, 0f, 0.3f);
            TestGame.Tick(run, 1);

            Assert.That(_tutor.Next(run).Id, Is.EqualTo(Lessons.OrbitFull));
        }

        [Test]
        public void Next_RightAfterABodyWasTurnedAwayForRoom_ExplainsNoRoom()
        {
            LearnAllBut(Lessons.NoRoom);
            RunSimulation run = TestGame.NewRun(_definition);
            TestGame.Tick(run, 120);
            Assert.That(_tutor.Next(run), Is.Null, "Nothing has been turned away.");

            run.State.RoomRefusedAt = run.State.Elapsed;

            Assert.That(_tutor.Next(run).Id, Is.EqualTo(Lessons.NoRoom));
        }

        [Test]
        public void Next_WithAMoonAroundABodyInOrbit_ExplainsMoons()
        {
            LearnAllBut(Lessons.Moons);
            RunSimulation run = TestGame.NewRun(_definition);
            TestGame.AddBody(run, 2.1f, 0f, 0.3f);
            TestGame.Tick(run, 1);
            Assert.That(_tutor.Next(run), Is.Null, "A body in orbit is not a moon.");

            GiveTheOrbitingBodyAMoon(run);

            Assert.That(_tutor.Next(run).Id, Is.EqualTo(Lessons.Moons));
        }

        [Test]
        public void Next_WithAMoonBeforeBodiesCanCatchThem_DoesNotExplainMoons()
        {
            // A body that comes back from a taker can be seated as a moon at any stage.
            LearnAllBut(Lessons.Moons);
            RunSimulation run = TestGame.NewRun(_definition, stats => stats.SetBase(StatId.MoonDepth, 0f));
            TestGame.AddBody(run, 2.1f, 0f, 0.3f);
            TestGame.Tick(run, 1);

            GiveTheOrbitingBodyAMoon(run);

            Assert.That(_tutor.Next(run), Is.Null);
        }

        [Test]
        public void Next_WithTheClockRunningLow_ExplainsTheClock()
        {
            LearnAllBut(Lessons.Clock);
            RunSimulation run = TestGame.NewRun(_definition);
            Assert.That(_tutor.Next(run), Is.Null, "A minute is left.");

            run.State.TimeLeft = 12f;

            Assert.That(_tutor.Next(run).Id, Is.EqualTo(Lessons.Clock));
        }

        [Test]
        public void Next_AfterAStageIsReachedForTheFirstTime_LeavesElementsToTheCardForTheNewStage()
        {
            LearnAllBut(Lessons.Elements);
            RunSimulation run = TestGame.NewRun(_definition);
            run.Context.PendingMassGain = TestGame.MassFactor;
            TestGame.Tick(run, 1);

            Assert.That(run.State.ElementsEarned, Is.GreaterThan(0d), "The stage gave no elements.");
            Assert.That(_tutor.Next(run), Is.Null);
        }

        [Test]
        public void Next_WithTooLittleTimeLeftToReadALine_SaysNothing()
        {
            LearnAllBut(Lessons.Clock);
            RunSimulation run = TestGame.NewRun(_definition);
            run.State.TimeLeft = 3f;

            Assert.That(_tutor.Next(run), Is.Null);
            Assert.That(_profile.HasLearned(Lessons.Clock), Is.False, "It is kept for a run with time to read it.");
        }

        [Test]
        public void Next_WhileTheLastLessonIsStillBeingRead_SaysNothingHoweverPressing()
        {
            RunSimulation run = TestGame.NewRun(_definition);
            _tutor.Next(run);
            TestGame.Tick(run, 120);
            run.State.TimeLeft = 12f;

            Assert.That(_tutor.Next(run), Is.Null, "Two seconds in, the line about flying is still being read.");

            TestGame.Tick(run, UntilRead - 120);

            Assert.That(_tutor.Next(run).Id, Is.EqualTo(Lessons.Clock), "What is happening right now only waits for the last line to be read.");
        }

        [Test]
        public void Next_ALineAboutHowTheGameWorks_WaitsForQuietSinceTheLastSuchLine()
        {
            LearnAllBut(Lessons.Capture, Lessons.Reach);
            RunSimulation run = TestGame.NewRun(_definition);
            TestGame.AddBody(run, 2.1f, 0f, 0.3f);
            TestGame.Tick(run, 1);
            Assert.That(_tutor.Next(run).Id, Is.EqualTo(Lessons.Capture));

            // Nearly seven seconds in: the orbit's line has been read, and the pull's moment has come.
            TestGame.Tick(run, 400);
            Assert.That(_tutor.Next(run), Is.Null, "Two lines about how the game works do not come back to back.");

            TestGame.Tick(run, UntilQuiet - 400);

            Assert.That(_tutor.Next(run).Id, Is.EqualTo(Lessons.Reach));
        }

        [Test]
        public void Next_AfterALineAboutRightNow_HowTheGameWorksOnlyWaitsForItToBeRead()
        {
            RunSimulation run = TestGame.NewRun(_definition);
            Assert.That(_tutor.Next(run).Id, Is.EqualTo(Lessons.Move));
            TestGame.AddBody(run, 2.1f, 0f, 0.3f);
            TestGame.Tick(run, 120);

            Assert.That(run.State.OrbitCount, Is.EqualTo(1), "The body was not captured.");
            Assert.That(_tutor.Next(run), Is.Null, "The line about flying is still being read.");

            TestGame.Tick(run, UntilRead - 120);

            Assert.That(_tutor.Next(run).Id, Is.EqualTo(Lessons.Capture));
        }

        [Test]
        public void Next_WithSeveralThingsToExplain_StartsWithWhatIsHappeningToThePlayer()
        {
            LearnAllBut(Lessons.Capture, Lessons.Taken);
            RunSimulation run = TestGame.NewRun(_definition);
            TestGame.AddBody(run, 2.1f, 0f, 0.3f);
            TestGame.Tick(run, 1);
            int stray = TestGame.AddBody(run, 12f, 0f, 0.3f);
            run.Bodies.Lost[stray] = 30f;

            Assert.That(_tutor.Next(run).Id, Is.EqualTo(Lessons.Taken));

            TestGame.Tick(run, UntilRead);

            Assert.That(_tutor.Next(run).Id, Is.EqualTo(Lessons.Capture));
        }

        [Test]
        public void Next_AMomentThatHasPassed_IsLeftForTheNextTimeItComes()
        {
            LearnAllBut(Lessons.Move, Lessons.Clock);
            RunSimulation run = TestGame.NewRun(_definition);
            run.State.TimeLeft = 12f;
            Assert.That(_tutor.Next(run).Id, Is.EqualTo(Lessons.Move), "Flying comes first.");

            // The clock got time back while the line about flying was up.
            run.State.TimeLeft = 40f;
            TestGame.Tick(run, UntilRead);

            Assert.That(_tutor.Next(run), Is.Null, "The clock is no longer low, so there is nothing on screen to explain.");
            Assert.That(_profile.HasLearned(Lessons.Clock), Is.False);
        }

        [Test]
        public void Lessons_EveryId_IsUsedOnce()
        {
            for (int i = 0; i < Lessons.All.Count; i++)
            {
                Assert.That(Lessons.WithId(Lessons.All[i].Id), Is.SameAs(Lessons.All[i]), $"Two lessons share the id '{Lessons.All[i].Id}'.");
                Assert.That(Lessons.All[i].Text, Is.Not.Empty);
                Assert.That(Lessons.All[i].Title, Is.Not.Empty);
            }
        }

        [Test]
        public void Lessons_EveryPrompt_IsShortEnoughToReadWhileFlying()
        {
            for (int i = 0; i < Lessons.All.Count; i++)
            {
                // The longest the movement keys are ever written.
                string shown = Lessons.All[i].Prompt.Replace("{move}", "Left stick");
                int words = shown.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Length;

                Assert.That(words, Is.InRange(1, Lesson.MaxPromptWords), $"\"{shown}\"");
            }
        }

        /// <summary>The save has been taught every lesson except these.</summary>
        private void LearnAllBut(params string[] lessonIds)
        {
            for (int i = 0; i < Lessons.All.Count; i++)
            {
                if (Array.IndexOf(lessonIds, Lessons.All[i].Id) < 0)
                {
                    _profile.Learn(Lessons.All[i].Id);
                }
            }
        }

        private static void GiveTheOrbitingBodyAMoon(RunSimulation run)
        {
            int host = TestGame.TheOnly(run, BodyPhase.Orbiting);
            int moon = run.Bodies.Add(run.Bodies.Positions[host] + new Vec2(0.19f, 0f), Vec2.Zero, 0.04f, TestGame.PlainType, 0.5f);
            OrbitRings.PlaceMoon(run.Context, moon, host, 0d);
        }
    }
}
