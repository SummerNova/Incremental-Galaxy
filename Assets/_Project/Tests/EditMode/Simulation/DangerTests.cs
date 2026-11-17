using System;
using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Simulation;
using IncrementalGalaxy.Core.Simulation.Impacts;
using IncrementalGalaxy.Core.Simulation.Systems;
using IncrementalGalaxy.Core.Stats;
using IncrementalGalaxy.Tests.EditMode.Support;
using NUnit.Framework;

namespace IncrementalGalaxy.Tests.EditMode.Simulation
{
    /// <summary>
    /// What rivals and bigger bodies do to the player's system (ADR 0013): a body they touch is
    /// carried off, never destroyed, and the player can win it back.
    /// </summary>
    public sealed class DangerTests
    {
        private const float Tolerance = 0.001f;
        private const float MoonRadius = 0.3f;
        private const float RivalRadius = 0.9f;
        private const float BiggerRadius = 3f;

        /// <summary>Far enough from a thief that the player's pull wins nothing back, and near enough that the thief stays in the field.</summary>
        private const float OutOfReach = 15f;

        [Test]
        public void Take_RivalTouchingAMoonSlowly_CarriesItOffAsItsOwnMoon()
        {
            // The moon goes round at 4.9 a second, under the 6 it takes to ram.
            RunSimulation run = OneMoonAtRest(Empty());
            int rival = PutInItsWay(run, RivalRadius);

            TestGame.Tick(run, 1);

            int taken = TestGame.TheOnly(run, BodyPhase.Moon);
            Assert.That(run.State.OrbitCount, Is.EqualTo(0));
            Assert.That(run.Bodies.Count, Is.EqualTo(2), "Nothing is destroyed.");
            Assert.That(run.Bodies.Hosts[taken], Is.EqualTo(rival));
            Assert.That(run.Bodies.Radii[rival], Is.EqualTo(RivalRadius).Within(Tolerance), "The rival does not eat it.");
            Assert.That(run.Bodies.LostMarks[taken], Is.GreaterThan(0f), "It stays marked as the player's.");
            Assert.That(run.State.MoonsLost, Is.EqualTo(1));
            Assert.That(run.Events.MoonsLost.Count, Is.EqualTo(1));
            Assert.That(run.State.IncomePerSecond, Is.EqualTo(0d), "A taken body earns nothing until it is back.");
        }

        [Test]
        public void Take_ThiefAlreadyHoldingItsFill_LeavesTheBodyInItsOrbit()
        {
            // The rival can hold one moon, and holds one of its own on its far side.
            SimTuning tuning = Empty();
            tuning.TakenMoonSlots = 1;
            RunSimulation run = OneMoonAtRest(tuning);
            int moon = TestGame.TheOnly(run, BodyPhase.Orbiting);
            Vec2 outward = (run.Bodies.Positions[moon] - run.Player.Position).Normalized;
            int rival = PutInItsWay(run, RivalRadius);
            int own = run.Bodies.Add(run.Bodies.Positions[rival] + (outward * 1.4f), Vec2.Zero, 0.2f, TestGame.PlainType, 0.5f);
            OrbitRings.PlaceMoon(run.Context, own, rival, 0d);

            TestGame.Tick(run, 1);

            Assert.That(run.State.OrbitCount, Is.EqualTo(1), "A thief that holds its fill takes no more.");
            Assert.That(run.Bodies.Phases[TheBodyOf(run, MoonRadius)], Is.EqualTo(BodyPhase.Orbiting));
            Assert.That(run.State.MoonsLost, Is.EqualTo(0));
        }

        [Test]
        public void Take_BodyNearlyTheThiefsSize_IsLeftInItsOrbit()
        {
            // A rival of 0.62 can hold bodies up to 0.8 of its size, which is just under 0.5.
            RunSimulation run = OneMoonAtRest(Empty(), moonRadius: 0.5f);
            PutInItsWay(run, 0.62f);

            TestGame.Tick(run, 1);

            Assert.That(run.Bodies.Phases[TheBodyOf(run, 0.5f)], Is.EqualTo(BodyPhase.Orbiting));
            Assert.That(run.State.MoonsLost, Is.EqualTo(0));
        }

        [Test]
        public void Take_BodyThePlayerHoldsHarderThanTheThiefCould_IsLeftInItsOrbit()
        {
            // Twice the recall reach wins a body back from 3.2 away. The moon orbits at 1.9.
            RunSimulation run = OneMoonAtRest(Empty(), recallReach: 2f);
            PutInItsWay(run, RivalRadius);

            TestGame.Tick(run, 1);

            Assert.That(run.State.OrbitCount, Is.EqualTo(1), "What the player would win back at once is not taken.");
            Assert.That(run.State.MoonsLost, Is.EqualTo(0));
        }

        [Test]
        public void Take_BodyWithAMoonOfItsOwn_GoesAndComesBackWithIt()
        {
            RunSimulation run = OneMoonAtRest(Empty(), moonRadius: 0.4f);
            int host = TestGame.TheOnly(run, BodyPhase.Orbiting);
            Vec2 outward = (run.Bodies.Positions[host] - run.Player.Position).Normalized;

            // Its own little moon sits on the side of it that faces the player, clear of the rival.
            int little = run.Bodies.Add(run.Bodies.Positions[host] - (outward * 0.76f), Vec2.Zero, 0.1f, TestGame.PlainType, 0.5f);
            OrbitRings.PlaceMoon(run.Context, little, host, 0d);
            int rival = PutInItsWay(run, RivalRadius);

            TestGame.Tick(run, 1);

            int taken = TheBodyOf(run, 0.4f);
            Assert.That(run.Bodies.Hosts[taken], Is.EqualTo(rival));
            Assert.That(run.Bodies.Hosts[TheBodyOf(run, 0.1f)], Is.EqualTo(taken), "Its moon goes with it.");
            Assert.That(run.State.MoonsLost, Is.EqualTo(1));

            // The player arrives beside it, on the side away from the thief.
            Vec2 away = (run.Bodies.Positions[taken] - run.Bodies.Positions[rival]).Normalized;
            run.Player.Position = run.Bodies.Positions[taken] + (away * 1.45f);
            TestGame.Tick(run, 2);

            int back = TestGame.TheOnly(run, BodyPhase.Orbiting);
            Assert.That(run.Bodies.Radii[back], Is.EqualTo(0.4f).Within(Tolerance));
            Assert.That(run.Bodies.Hosts[TheBodyOf(run, 0.1f)], Is.EqualTo(back), "And comes back with it.");
            Assert.That(run.State.MoonsReturned, Is.EqualTo(1));
        }

        [Test]
        public void Take_HeldBody_KeepsItsMarkFullWhileTheThiefHasIt()
        {
            RunSimulation run = OneMoonAtRest(Empty());
            PutInItsWay(run, RivalRadius);
            TestGame.Tick(run, 1);
            run.Player.Position += new Vec2(0f, OutOfReach);

            TestGame.Tick(run, 120);

            int taken = TestGame.TheOnly(run, BodyPhase.Moon);
            Assert.That(run.Bodies.LostMarks[taken], Is.EqualTo(run.Definition.Tuning.StraySeconds).Within(Tolerance));
        }

        [Test]
        public void Growth_PlayerGrowingAfterATake_TheTakenBodyKeepsItsSize()
        {
            RunSimulation run = OneMoonAtRest(Empty());
            PutInItsWay(run, RivalRadius);
            TestGame.Tick(run, 1);

            // The player grows to 2.56 times its mass, so what is not its own shrinks to 0.625 of its size.
            run.Context.PendingMassGain = 1.56d;
            TestGame.Tick(run, 1);

            int taken = TestGame.TheOnly(run, BodyPhase.Moon);
            Assert.That(run.Bodies.Radii[taken], Is.EqualTo(MoonRadius).Within(Tolerance), "It can still be won back, so it keeps its size, as the player's own bodies do.");
            Assert.That(run.Bodies.Radii[run.Bodies.Hosts[taken]], Is.EqualTo(RivalRadius * 0.625f).Within(Tolerance), "The thief shrinks with the rest of the world.");
        }

        [Test]
        public void Growth_PlayerOutgrowingTheThief_GetsTheBodyBack()
        {
            RunSimulation run = OneMoonAtRest(Empty());
            PutInItsWay(run, RivalRadius);
            TestGame.Tick(run, 1);
            Assert.That(run.State.OrbitCount, Is.EqualTo(0));

            // Nine times the mass: the rival shrinks to a third, 0.3, no bigger than what it
            // holds, and the world closes in on the player by as much.
            run.Context.PendingMassGain = 8d;
            TestGame.Tick(run, 5);

            int back = TestGame.TheOnly(run, BodyPhase.Orbiting);
            Assert.That(run.Bodies.Radii[back], Is.EqualTo(MoonRadius).Within(Tolerance));
            Assert.That(run.Bodies.LostMarks[back], Is.EqualTo(0f));
            Assert.That(run.State.MoonsReturned, Is.EqualTo(1), "A thief too small to hold it lets it go, and the player takes it back.");
        }

        [Test]
        public void Ram_MoonMeetingARivalFast_BreaksPiecesOffItAndKeepsItsOrbit()
        {
            // Rammed at anything over 3 a second, and the moon goes round at 4.9.
            SimTuning tuning = Empty();
            tuning.RamSpeed = 3f;
            RunSimulation run = OneMoonAtRest(tuning);
            PutInItsWay(run, RivalRadius);

            TestGame.Tick(run, 1);

            Assert.That(run.State.OrbitCount, Is.EqualTo(1), "The moon keeps its orbit.");
            Assert.That(run.State.MoonsLost, Is.EqualTo(0));
            Assert.That(run.Events.Shatters.Count, Is.EqualTo(1));
            Assert.That(run.Bodies.Radii[TheBiggestBody(run)], Is.LessThan(RivalRadius), "The rival lost pieces.");
        }

        [Test]
        public void Ram_PlayerFlyingTheWayTheMoonGoes_TurnsATakeIntoARam()
        {
            // At rest the moon meets the rival at 4.9 a second and is taken. Three more from
            // the player's own flight takes it over the 6 it needs to ram.
            RunSimulation run = OneMoonAtRest(Empty());
            int moon = TestGame.TheOnly(run, BodyPhase.Orbiting);
            Vec2 along = (run.Bodies.Velocities[moon] - run.Player.Velocity).Normalized;
            run.Player.Velocity = along * 3f;
            PutInItsWay(run, RivalRadius);

            TestGame.Tick(run, 1, new PlayerIntent(along, Vec2.Zero, false, false, false));

            Assert.That(run.State.OrbitCount, Is.EqualTo(1), "Flying at a rival makes the orbit a ram.");
            Assert.That(run.State.MoonsLost, Is.EqualTo(0));
            Assert.That(run.Events.Shatters.Count, Is.EqualTo(1));
        }

        [Test]
        public void Ram_MoonOnARival_BreaksOffWhatTheImpactRuleGives()
        {
            // The moon weighs a ninth of the rival, 0.09 against 0.81, and meets it at its orbital speed.
            SimTuning tuning = Empty();
            tuning.RamSpeed = 3f;
            RunSimulation run = OneMoonAtRest(tuning);
            int moon = TestGame.TheOnly(run, BodyPhase.Orbiting);
            float speed = run.Bodies.Velocities[moon].Length;
            PutInItsWay(run, RivalRadius);

            TestGame.Tick(run, 1);

            float broken = ImpactModel.BrokenMass(MoonRadius * MoonRadius, RivalRadius * RivalRadius, speed, tuning.ImpactShatterSpeed);
            float left = MathF.Sqrt((RivalRadius * RivalRadius) - broken);
            Assert.That(broken, Is.GreaterThan(0.03f), "A real piece, not a crumb.");
            Assert.That(run.Bodies.Radii[TheBiggestBody(run)], Is.EqualTo(left).Within(0.005f));
        }

        [Test]
        public void Ram_FasterMoon_BreaksOffMore()
        {
            SimTuning tuning = Empty();
            tuning.RamSpeed = 3f;
            RunSimulation slow = OneMoonAtRest(tuning);
            RunSimulation fast = OneMoonAtRest(tuning);
            PutInItsWay(slow, RivalRadius);

            // The same meeting with three more radii a second from the player's own flight.
            int moon = TestGame.TheOnly(fast, BodyPhase.Orbiting);
            Vec2 along = (fast.Bodies.Velocities[moon] - fast.Player.Velocity).Normalized;
            fast.Player.Velocity = along * 3f;
            PutInItsWay(fast, RivalRadius);

            TestGame.Tick(slow, 1);
            TestGame.Tick(fast, 1, new PlayerIntent(along, Vec2.Zero, false, false, false));

            Assert.That(fast.Bodies.Radii[TheBiggestBody(fast)], Is.LessThan(slow.Bodies.Radii[TheBiggestBody(slow)] - 0.01f), "A harder ram takes more off the rival.");
        }

        [Test]
        public void Ram_PiecesTooSmallToExist_CannotBeBrokenOff()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());

            // The smallest body there is has a radius of 0.035, which is an area of 0.0012.
            Assert.That(Fragments.CanBreakOff(run.Context, 0.09f), Is.True);
            Assert.That(Fragments.CanBreakOff(run.Context, 0.001f), Is.False, "A speck that rams a rival breaks nothing off it.");
        }

        [Test]
        public void Ram_BiggerBody_IsTooHeavyAndTakesTheMoonAtAnySpeed()
        {
            SimTuning tuning = Empty();
            tuning.RamSpeed = 0.1f;
            RunSimulation run = OneMoonAtRest(tuning);
            PutInItsWay(run, BiggerRadius);

            TestGame.Tick(run, 1);

            Assert.That(run.State.OrbitCount, Is.EqualTo(0));
            Assert.That(run.Events.Shatters.Count, Is.EqualTo(0));
            Assert.That(run.Bodies.Phases[TheBodyOf(run, MoonRadius)], Is.EqualTo(BodyPhase.Moon));
        }

        [Test]
        public void Stray_MarkedBodyInsideAForager_IsLeftAloneUntilItsMarkRunsOut()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            TestGame.AddBody(run, 12f, 0f, 2f);
            int stray = TestGame.AddBody(run, 12.5f, 0f, 0.4f);
            run.Bodies.Lost[stray] = 60f;

            // Eight steps always include one look around by the forager.
            TestGame.Tick(run, 8);
            Assert.That(run.Bodies.Count, Is.EqualTo(2), "A body the player can still win back is not food.");
            Assert.That(run.Bodies.Phases[TheBodyOf(run, 0.4f)], Is.EqualTo(BodyPhase.Free), "Nor is it caught as a moon.");

            run.Bodies.Lost[TheBodyOf(run, 0.4f)] = 0f;
            TestGame.Tick(run, 8);
            Assert.That(run.Bodies.Count, Is.EqualTo(1));
        }

        [Test]
        public void Stray_FlyingFree_LosesItsMarkAsTimePasses()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            int stray = TestGame.AddBody(run, 0f, 15f, 0.3f);
            run.Bodies.Lost[stray] = 0.5f;

            TestGame.Tick(run, 15);
            Assert.That(run.Bodies.LostMarks[stray], Is.EqualTo(0.25f).Within(0.02f), "A quarter of a second on, half of it is left.");

            TestGame.Tick(run, 45);
            Assert.That(run.Bodies.LostMarks[stray], Is.EqualTo(0f));
        }

        [Test]
        public void Stray_MarkedBodyTouchingOneOfThePlayersBodies_IsNotMergedAway()
        {
            // Both orbit slots are full, so the stray can't be captured, and it is worth less
            // than either body in orbit, so it takes no place from them.
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            TestGame.AddBody(run, 2.0f, 0f, MoonRadius);
            TestGame.AddBody(run, -2.0f, 0f, MoonRadius);
            TestGame.Settle(run);
            Assert.That(run.State.OrbitCount, Is.EqualTo(2));

            int orbiter = FirstOf(run, BodyPhase.Orbiting);
            Vec2 outward = (run.Bodies.Positions[orbiter] - run.Player.Position).Normalized;
            int stray = run.Bodies.Add(run.Bodies.Positions[orbiter] + (outward * 0.3f), run.Bodies.Velocities[orbiter], 0.2f, TestGame.PlainType, 0.5f);
            run.Bodies.Lost[stray] = 60f;

            TestGame.Tick(run, 3);

            Assert.That(run.Bodies.Count, Is.EqualTo(3), "The player's bodies pass a body that is there to be won back.");
            Assert.That(run.Bodies.Phases[TheBodyOf(run, 0.2f)], Is.EqualTo(BodyPhase.Free));
        }

        [Test]
        public void Return_MarkedBodyComingBackToAFullOrbit_TakesThePlaceOfAWeakerBody()
        {
            // Both slots are full. A body of 0.21 is worth 10% more than the one of 0.2, which is
            // not enough to take a place from it, unless it is one of the player's own coming back.
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            TestGame.AddBody(run, 2.0f, 0f, MoonRadius);
            TestGame.AddBody(run, -2.0f, 0f, 0.2f);
            TestGame.Settle(run);
            Assert.That(run.State.OrbitCount, Is.EqualTo(2));
            int returning = TestGame.AddBody(run, 0f, 1.8f, 0.21f);
            run.Bodies.Lost[returning] = 60f;

            TestGame.Tick(run, 1);

            int back = TheBodyOf(run, 0.21f);
            Assert.That(run.Bodies.Phases[back], Is.EqualTo(BodyPhase.Orbiting));
            Assert.That(run.Bodies.LostMarks[back], Is.EqualTo(0f));
            Assert.That(run.State.OrbitCount, Is.EqualTo(2), "The weakest body made way for it.");
        }

        [Test]
        public void Return_BodyTooSmallToOrbitThePlayer_GoesBackAsAMoonOfOneOfItsBodies()
        {
            // One of the player's small moons was taken, and is free again. At 0.1 it is under
            // the 0.17 a body needs to orbit the player itself, though the orbit has a slot free.
            RunSimulation run = OneMoonAtRest(Empty(), moonRadius: 0.4f);
            int small = TestGame.AddBody(run, 0f, 1.4f, 0.1f);
            run.Bodies.Lost[small] = 60f;

            TestGame.Tick(run, 1);

            int back = TheBodyOf(run, 0.1f);
            Assert.That(run.Bodies.Phases[back], Is.EqualTo(BodyPhase.Moon), "It is not absorbed as dust.");
            Assert.That(run.Bodies.Hosts[back], Is.EqualTo(TestGame.TheOnly(run, BodyPhase.Orbiting)));
            Assert.That(run.Bodies.LostMarks[back], Is.EqualTo(0f));
        }

        [Test]
        public void Return_BodyWorthLessThanAllInAFullOrbit_ComesBackAsAMoon()
        {
            // Both slots hold bodies of 0.5, each worth six times the one of 0.2 that comes back.
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            TestGame.AddBody(run, 2.0f, 0f, 0.5f);
            TestGame.AddBody(run, -2.0f, 0f, 0.5f);
            TestGame.Settle(run);
            Assert.That(run.State.OrbitCount, Is.EqualTo(2));
            int returning = TestGame.AddBody(run, 0f, 1.6f, 0.2f);
            run.Bodies.Lost[returning] = 60f;

            TestGame.Tick(run, 1);

            int back = TheBodyOf(run, 0.2f);
            Assert.That(run.Bodies.Phases[back], Is.EqualTo(BodyPhase.Moon), "With no place in the orbit, it joins the nearest body that can hold it.");
            Assert.That(run.State.OrbitCount, Is.EqualTo(2), "And takes no place from a better body.");
            Assert.That(run.State.MoonsReturned, Is.EqualTo(1));
        }

        [Test]
        public void Return_BodyWithNoPlaceLeftInTheSystem_IsAbsorbedWithoutHarm()
        {
            // Both slots hold bodies of 0.5. The one of 0.4 that comes back is worth less than
            // either, and too big to be a moon of either: a moon is at most half its host.
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            TestGame.AddBody(run, 2.0f, 0f, 0.5f);
            TestGame.AddBody(run, -2.0f, 0f, 0.5f);
            TestGame.Settle(run);
            int returning = TestGame.AddBody(run, 0f, 1.1f, 0.4f);
            run.Bodies.Lost[returning] = 60f;

            TestGame.Tick(run, 1);

            // Its mass, 0.16, is gained whole. A body of that size absorbed by touch would have broken some off.
            Assert.That(run.State.OrbitCount, Is.EqualTo(2));
            Assert.That(run.Player.Mass, Is.EqualTo(1.16d).Within(0.001d), "One of the player's own coming home does it no harm.");
        }

        [Test]
        public void Return_ThiefCapturedWithWhatItHolds_TakesTheMarkOff()
        {
            RunSimulation run = OneMoonAtRest(Empty());
            int rival = PutInItsWay(run, RivalRadius);
            TestGame.Tick(run, 1);
            int taken = TestGame.TheOnly(run, BodyPhase.Moon);

            // The rival has shrunk to something the player can capture, and still holds the
            // body. The player comes up on its far side, too far from the body to pull it free.
            run.Bodies.Rad[rival] = 0.45f;
            Vec2 farSide = (run.Bodies.Positions[rival] - run.Bodies.Positions[taken]).Normalized;
            run.Player.Position = run.Bodies.Positions[rival] + (farSide * 1.9f);
            TestGame.Tick(run, 1);

            int back = TheBodyOf(run, MoonRadius);
            Assert.That(run.State.OrbitCount, Is.EqualTo(1), "The rival is in the player's orbit now.");
            Assert.That(run.Bodies.Phases[back], Is.EqualTo(BodyPhase.Moon), "It came in with the rival, as its moon.");
            Assert.That(run.Bodies.LostMarks[back], Is.EqualTo(0f), "However a taken body comes back, its mark comes off.");
            Assert.That(run.State.MoonsReturned, Is.EqualTo(1));
        }

        [Test]
        public void Return_BodyJustBack_CannotBeTakenAgainAtOnce()
        {
            RunSimulation run = OneMoonAtRest(Empty());
            int rival = PutInItsWay(run, RivalRadius);
            TestGame.Tick(run, 1);
            int taken = TestGame.TheOnly(run, BodyPhase.Moon);
            Vec2 away = (run.Bodies.Positions[taken] - run.Bodies.Positions[rival]).Normalized;
            run.Player.Position = run.Bodies.Positions[taken] + (away * 1.45f);
            TestGame.Tick(run, 2);
            int back = TestGame.TheOnly(run, BodyPhase.Orbiting);

            // The rival is put right on top of it again.
            run.Bodies.Pos[TheBodyOf(run, RivalRadius)] = run.Bodies.Positions[back];
            TestGame.Tick(run, 1);

            Assert.That(run.State.OrbitCount, Is.EqualTo(1), "The player gets a moment to move it clear.");
            Assert.That(run.State.MoonsLost, Is.EqualTo(1));
        }

        [Test]
        public void Recall_PlayerComingCloseToAStolenMoon_PullsItFreeAndTakesItBack()
        {
            RunSimulation run = OneMoonAtRest(Empty());
            int rival = PutInItsWay(run, RivalRadius);
            TestGame.Tick(run, 1);
            int taken = TestGame.TheOnly(run, BodyPhase.Moon);

            // The player arrives beside the moon, on the side away from the thief.
            Vec2 away = (run.Bodies.Positions[taken] - run.Bodies.Positions[rival]).Normalized;
            run.Player.Position = run.Bodies.Positions[taken] + (away * 1.45f);
            TestGame.Tick(run, 2);

            Assert.That(run.State.OrbitCount, Is.EqualTo(1), "Pulled free of the thief, and captured again.");
            Assert.That(run.Bodies.LostMarks[TheBodyOf(run, MoonRadius)], Is.EqualTo(0f));
            Assert.That(run.State.MoonsReturned, Is.EqualTo(1));
            Assert.That(run.Events.MoonsReturned.Count, Is.EqualTo(1));
        }

        [Test]
        public void Recall_MoonOutOnItsThiefsLane_IsHeldAsHardAsWhenItWasTaken()
        {
            RunSimulation run = OneMoonAtRest(Empty());
            PutInItsWay(run, RivalRadius);
            TestGame.Tick(run, 1);

            // Left alone for four seconds, the moon moves out from where it was caught, 1.3
            // from the rival's centre, to the rival's lane at 1.7.
            run.Player.Position += new Vec2(0f, OutOfReach);
            TestGame.Tick(run, 240);
            int taken = TestGame.TheOnly(run, BodyPhase.Moon);
            int rival = run.Bodies.Hosts[taken];
            Assert.That((run.Bodies.Positions[taken] - run.Bodies.Positions[rival]).Length, Is.GreaterThan(1.6f));

            // The rival's own pull is weaker out there, but its hold is not: 1.75 away is still too far.
            Vec2 away = (run.Bodies.Positions[taken] - run.Bodies.Positions[rival]).Normalized;
            run.Player.Position = run.Bodies.Positions[taken] + (away * 1.75f);
            TestGame.Tick(run, 1);
            Assert.That(CountOf(run, BodyPhase.Moon), Is.EqualTo(1), "A body does not come back just because it swung out.");

            taken = TestGame.TheOnly(run, BodyPhase.Moon);
            rival = run.Bodies.Hosts[taken];
            away = (run.Bodies.Positions[taken] - run.Bodies.Positions[rival]).Normalized;
            run.Player.Position = run.Bodies.Positions[taken] + (away * 1.45f);
            TestGame.Tick(run, 1);
            Assert.That(CountOf(run, BodyPhase.Moon), Is.EqualTo(0), "It takes coming as close as when it was taken.");
        }

        [Test]
        public void Recall_SurgeAimedAtAStolenMoon_PullsItFreeFromFurtherAway()
        {
            // From 2.4 away the player's pull loses to the thief's. A surge pulls 3.5 times as hard.
            RunSimulation plain = WithAStolenMoonAt(2.4f, out Vec2 _);
            RunSimulation surging = WithAStolenMoonAt(2.4f, out Vec2 toMoon);

            TestGame.Tick(plain, 1);
            TestGame.Tick(surging, 1, new PlayerIntent(Vec2.Zero, toMoon, false, true, false));

            Assert.That(CountOf(plain, BodyPhase.Moon), Is.EqualTo(1), "Out of reach without the surge.");
            Assert.That(CountOf(surging, BodyPhase.Moon), Is.EqualTo(0));
        }

        [Test]
        public void Recall_SurgeAimedAway_DoesNotReachTheMoon()
        {
            RunSimulation run = WithAStolenMoonAt(2.4f, out Vec2 toMoon);

            TestGame.Tick(run, 1, new PlayerIntent(Vec2.Zero, toMoon * -1f, false, true, false));

            Assert.That(CountOf(run, BodyPhase.Moon), Is.EqualTo(1), "Only what the surge is aimed at feels it.");
        }

        [Test]
        public void Recall_MoreRecallReach_WinsFromFurtherAway()
        {
            RunSimulation plain = WithAStolenMoonAt(2.4f, out Vec2 _);
            RunSimulation reaching = WithAStolenMoonAt(2.4f, out Vec2 _, 2f);

            TestGame.Tick(plain, 1);
            TestGame.Tick(reaching, 1);

            Assert.That(CountOf(plain, BodyPhase.Moon), Is.EqualTo(1));
            Assert.That(CountOf(reaching, BodyPhase.Moon), Is.EqualTo(0), "Twice the reach wins at twice the distance.");
        }

        [Test]
        public void Shockwave_BiggerBodyHoldingAStolenMoon_ShakesItLoose()
        {
            RunSimulation run = OneMoonAtRest(Empty());
            int thief = PutInItsWay(run, BiggerRadius);
            TestGame.Tick(run, 1);
            Assert.That(CountOf(run, BodyPhase.Moon), Is.EqualTo(1));

            // The player goes round to the far side of the thief, too far from the moon to pull
            // it free, and close enough for a shockwave to reach the thief's surface.
            int taken = TestGame.TheOnly(run, BodyPhase.Moon);
            Vec2 farSide = (run.Bodies.Positions[thief] - run.Bodies.Positions[taken]).Normalized;
            run.Player.Position = run.Bodies.Positions[thief] + (farSide * (BiggerRadius + 5f));
            run.Context.PendingShockwave = true;
            TestGame.Tick(run, 1);

            int stray = TheBodyOf(run, MoonRadius);
            Assert.That(run.Bodies.Phases[stray], Is.Not.EqualTo(BodyPhase.Moon));
            Assert.That(run.Bodies.LostMarks[stray], Is.GreaterThan(0f), "It is still the player's to fetch.");
        }

        [Test]
        public void AutoPilot_BodyHeldByABiggerBodyAndNoShockwave_IsLeftWhereItIs()
        {
            RunSimulation run = OneMoonAtRest(Empty());
            PutInItsWay(run, BiggerRadius);
            TestGame.Tick(run, 1);
            run.Player.Position += new Vec2(0f, OutOfReach);

            PlayerIntent careful = new AutoPilot().Decide(run);
            PlayerIntent careless = new AutoPilot(avoidsDanger: false).Decide(run);

            Vec2 toTaken = (run.Bodies.Positions[TestGame.TheOnly(run, BodyPhase.Moon)] - run.Player.Position).Normalized;
            Assert.That(careful.Move.Length, Is.LessThan(0.01f), "Only a hit gets it back without a shockwave, so a pilot that steers round danger leaves it.");
            Assert.That(Vec2.Dot(careless.Move, toTaken), Is.GreaterThan(0.9f), "A careless one flies straight at it.");
        }

        [Test]
        public void AutoPilot_BodyHeldByABiggerBodyWithTheShockwaveReady_GoesInAndFires()
        {
            RunSimulation run = OneMoonAtRest(Empty(), features: new[] { FeatureId.Shockwave });
            int thief = PutInItsWay(run, BiggerRadius);
            TestGame.Tick(run, 1);
            run.Player.Position += new Vec2(0f, OutOfReach);

            int taken = TestGame.TheOnly(run, BodyPhase.Moon);
            Vec2 toTaken = (run.Bodies.Positions[taken] - run.Player.Position).Normalized;
            PlayerIntent far = new AutoPilot().Decide(run);
            Assert.That(Vec2.Dot(far.Move, toTaken), Is.GreaterThan(0.9f));
            Assert.That(far.Shockwave, Is.False, "Not yet in reach.");

            // Five radii off the thief's surface, inside the shockwave's reach of six.
            Vec2 fromThief = (run.Player.Position - run.Bodies.Positions[thief]).Normalized;
            run.Player.Position = run.Bodies.Positions[thief] + (fromThief * (BiggerRadius + 5f));
            Assert.That(new AutoPilot().Decide(run).Shockwave, Is.True);
        }

        [Test]
        public void AutoPilot_ThatRams_ChargesARivalInSightWhereTheOthersDoNot()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create(), features: new[] { FeatureId.Dash });
            TestGame.AddBody(run, 3.5f, 0f, RivalRadius);
            TestGame.AddBody(run, 0f, 3f, 0.2f);

            PlayerIntent ramming = new AutoPilot(ramsRivals: true).Decide(run);
            PlayerIntent careless = new AutoPilot(avoidsDanger: false).Decide(run);

            Assert.That(ramming.Move.X, Is.GreaterThan(0.9f), "Straight at the rival.");
            Assert.That(ramming.Dash, Is.True, "From this close it dashes, which shatters a rival whatever the speed.");
            Assert.That(careless.Move.Y, Is.GreaterThan(0.9f), "The others go for the loose matter.");
            Assert.That(careless.Dash, Is.False);
        }

        [Test]
        public void AutoPilot_ThatRams_LeavesARivalOutOfSightAlone()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create(), features: new[] { FeatureId.Dash });
            TestGame.AddBody(run, 12f, 0f, RivalRadius);
            TestGame.AddBody(run, 0f, 3f, 0.2f);

            PlayerIntent ramming = new AutoPilot(ramsRivals: true).Decide(run);

            Assert.That(ramming.Move.Y, Is.GreaterThan(0.9f));
            Assert.That(ramming.Dash, Is.False);
        }

        [Test]
        public void Populate_BiggerBodies_StartARunOutOfView()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create(populated: true));
            SimTuning tuning = run.Definition.Tuning;
            int bigger = 0;
            for (int i = 0; i < run.Bodies.Count; i++)
            {
                float radius = run.Bodies.Radii[i];
                float distance = (run.Bodies.Positions[i] - run.Player.Position).Length;
                if (radius >= tuning.HazardMinRatio)
                {
                    bigger++;

                    // The corner of a 16:9 view is 2.04 times its half height from the middle.
                    Assert.That(distance - radius, Is.GreaterThan(tuning.ViewHalfHeight * 2.04f));
                }
                else if (radius > run.Stats.AbsorbRatio)
                {
                    Assert.That(distance - radius, Is.GreaterThanOrEqualTo(tuning.SafeRadius - Tolerance));
                }
            }

            Assert.That(bigger, Is.EqualTo(3));
        }

        [Test]
        public void Spawn_FieldTwiceAsWide_HoldsTwiceTheBiggerBodiesNotFourTimes()
        {
            // A view of 1.1 is half of what even a lone player's system asks for, so the field is twice as wide.
            SimTuning tuning = new SimTuning { BaseOrbitValue = 1f, ViewHalfHeight = 1.1f };
            // No orbit slots, so nothing is captured and the player's system never asks for more room than that.
            RunSimulation run = TestGame.NewRun(TestGame.Create(populated: true, tuning: tuning), stats => stats.SetBase(StatId.OrbitSlots, 0f));

            TestGame.Tick(run, 120);

            int bigger = 0;
            int rivals = 0;
            for (int i = 0; i < run.Bodies.Count; i++)
            {
                bool isFree = run.Bodies.Phases[i] == BodyPhase.Free;
                float radius = run.Bodies.Radii[i];
                bigger += isFree && radius >= tuning.HazardMinRatio ? 1 : 0;
                rivals += isFree && radius > run.Stats.AbsorbRatio && radius < tuning.HazardMinRatio ? 1 : 0;
            }

            Assert.That(bigger, Is.EqualTo(6), "Three for a field of normal width.");
            Assert.That(rivals, Is.InRange(5, 7));
        }

        /// <summary>Tuning with empty space, and one stardust a second for a standard body in orbit.</summary>
        private static SimTuning Empty()
        {
            return new SimTuning { DustCount = 0, RockCount = 0, BaseOrbitValue = 1f };
        }

        /// <summary>One body in the player's orbit, 0.3 unless told otherwise, long enough to have reached its lane.</summary>
        private static RunSimulation OneMoonAtRest(SimTuning tuning, float recallReach = 1f, float moonRadius = MoonRadius, FeatureId[] features = null)
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create(tuning: tuning), stats => stats.SetBase(StatId.RecallReach, recallReach), features ?? new[] { FeatureId.Surge });
            TestGame.AddBody(run, 2.0f, 0f, moonRadius);
            TestGame.Settle(run);
            return run;
        }

        /// <summary>Puts a body at rest just outside the player's one orbiting body, overlapping it, and returns its index.</summary>
        private static int PutInItsWay(RunSimulation run, float radius)
        {
            int moon = TestGame.TheOnly(run, BodyPhase.Orbiting);
            Vec2 outward = (run.Bodies.Positions[moon] - run.Player.Position).Normalized;
            return run.Bodies.Add(run.Bodies.Positions[moon] + (outward * (radius + 0.2f)), Vec2.Zero, radius, TestGame.PlainType, 0.5f);
        }

        /// <summary>
        /// A rival has just taken the player's moon, and the player now sits "distance" from
        /// that moon, on the side away from the rival. "toMoon" points from the player at it.
        /// </summary>
        private static RunSimulation WithAStolenMoonAt(float distance, out Vec2 toMoon, float recallReach = 1f)
        {
            // The rival is put in the moon's way before the reach is known to matter: a longer
            // reach would keep the moon from being taken at all.
            RunSimulation run = OneMoonAtRest(Empty());
            int rival = PutInItsWay(run, RivalRadius);
            TestGame.Tick(run, 1);
            int taken = TestGame.TheOnly(run, BodyPhase.Moon);
            Vec2 away = (run.Bodies.Positions[taken] - run.Bodies.Positions[rival]).Normalized;
            run.Player.Position = run.Bodies.Positions[taken] + (away * distance);
            run.Context.PlayerStats.SetBase(StatId.RecallReach, recallReach);
            run.Context.ResolveStats();
            toMoon = away * -1f;
            return run;
        }

        private static int CountOf(RunSimulation run, BodyPhase phase)
        {
            int count = 0;
            for (int i = 0; i < run.Bodies.Count; i++)
            {
                count += run.Bodies.Phases[i] == phase ? 1 : 0;
            }

            return count;
        }

        /// <summary>The index of the first body in a phase.</summary>
        private static int FirstOf(RunSimulation run, BodyPhase phase)
        {
            for (int i = 0; i < run.Bodies.Count; i++)
            {
                if (run.Bodies.Phases[i] == phase)
                {
                    return i;
                }
            }

            Assert.Fail("No body is " + phase + ".");
            return -1;
        }

        /// <summary>The index of the one body with this radius, found by what it is.</summary>
        private static int TheBodyOf(RunSimulation run, float radius)
        {
            int found = -1;
            for (int i = 0; i < run.Bodies.Count; i++)
            {
                if (MathF.Abs(run.Bodies.Radii[i] - radius) < Tolerance)
                {
                    Assert.That(found, Is.EqualTo(-1), "More than one body of radius " + radius + ".");
                    found = i;
                }
            }

            Assert.That(found, Is.GreaterThanOrEqualTo(0), "No body of radius " + radius + ". There are: " + Describe(run));
            return found;
        }

        /// <summary>Every body's size, phase and host, for the message of a failed lookup.</summary>
        private static string Describe(RunSimulation run)
        {
            System.Text.StringBuilder text = new System.Text.StringBuilder();
            for (int i = 0; i < run.Bodies.Count; i++)
            {
                text.Append('[').Append(i).Append(": ").Append(run.Bodies.Radii[i].ToString("0.###", System.Globalization.CultureInfo.InvariantCulture))
                    .Append(' ').Append(run.Bodies.Phases[i]).Append(" host ").Append(run.Bodies.Hosts[i]).Append("] ");
            }

            return text.ToString();
        }

        private static int TheBiggestBody(RunSimulation run)
        {
            int biggest = 0;
            for (int i = 1; i < run.Bodies.Count; i++)
            {
                biggest = run.Bodies.Radii[i] > run.Bodies.Radii[biggest] ? i : biggest;
            }

            return biggest;
        }
    }
}
