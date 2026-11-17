using System;
using System.Collections.Generic;
using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Session;
using IncrementalGalaxy.Core.Simulation;
using IncrementalGalaxy.Core.Simulation.Events;

namespace IncrementalGalaxy.Editor.Balance
{
    /// <summary>
    /// Flies a run through a fixed routine (gather, rest, cruise, weave, circle) and measures what
    /// the player's orbit does in each part: how far it reaches against the camera's view, how
    /// round the orbits are, how evenly the bodies surround the player, and how many get lost.
    /// It turns "the orbit feels wrong" into numbers that can be compared before and after a
    /// change. It uses only Core, so it can run off the main thread.
    /// </summary>
    public sealed class FeelProbe
    {
        private const float Step = 1f / 60f;
        private const int SampleEveryTicks = 6;
        private const int MaxHostChain = 16;
        private const float ViewAspect = 16f / 9f;
        private const float WeaveFlipSeconds = 0.6f;
        private const float CircleSeconds = 4f;

        private static readonly Leg[] Routine =
        {
            new Leg("rest", Maneuver.Rest, 8f),
            new Leg("cruise", Maneuver.Cruise, 6f),
            new Leg("rest", Maneuver.Rest, 4f),
            new Leg("weave", Maneuver.Weave, 8f),
            new Leg("rest", Maneuver.Rest, 6f),
            new Leg("circle", Maneuver.Circle, 8f),
            new Leg("rest", Maneuver.Rest, 6f),
        };

        private readonly List<float> _evolvedAt = new List<float>(8);
        private readonly List<int> _orbiting = new List<int>(128);

        private enum Maneuver
        {
            Gather,
            GatherCarelessly,
            Rest,
            Cruise,
            Weave,
            Circle,
        }

        /// <summary>Seconds into the last flight at which the player evolved.</summary>
        public IReadOnlyList<float> EvolvedAt => _evolvedAt;

        /// <summary>The stage the last flight ended in.</summary>
        public int StageReached { get; private set; }

        /// <summary>
        /// Gathers with the autopilot for a while, then flies the routine by hand-written
        /// steering. Returns one report per part, the gathering first.
        /// </summary>
        public IReadOnlyList<FeelPhaseReport> FlyRoutine(GameSession session, uint seed, float gatherSeconds)
        {
            RunSimulation run = Start(session, seed);
            List<FeelPhaseReport> reports = new List<FeelPhaseReport>(Routine.Length + 1)
            {
                Fly(run, new Leg("gather", Maneuver.Gather, gatherSeconds)),
            };

            foreach (Leg leg in Routine)
            {
                if (run.State.HasEnded)
                {
                    break;
                }

                reports.Add(Fly(run, leg));
            }

            StageReached = run.Player.Stage;
            return reports;
        }

        /// <summary>
        /// Lets the autopilot play, either steering around bigger bodies or ignoring them. The
        /// gap between the two shows how much of the danger a careful player can avoid.
        /// </summary>
        public FeelPhaseReport FlyFreely(GameSession session, uint seed, float seconds, bool avoidsDanger)
        {
            RunSimulation run = Start(session, seed);
            Leg leg = avoidsDanger
                ? new Leg("careful", Maneuver.Gather, seconds)
                : new Leg("careless", Maneuver.GatherCarelessly, seconds);
            FeelPhaseReport report = Fly(run, leg);
            StageReached = run.Player.Stage;
            return report;
        }

        private RunSimulation Start(GameSession session, uint seed)
        {
            if (session == null)
            {
                throw new ArgumentNullException(nameof(session));
            }

            _evolvedAt.Clear();
            return session.StartRun(new XorShiftRandom(seed));
        }

        private FeelPhaseReport Fly(RunSimulation run, Leg leg)
        {
            AutoPilot careful = new AutoPilot();
            AutoPilot careless = new AutoPilot(avoidsDanger: false);
            FeelPhaseReport report = new FeelPhaseReport(leg.Name) { OwnedAtStart = CountOwned(run.Bodies) };
            int ticks = (int)MathF.Round(leg.Seconds / Step);
            int done = 0;
            for (; done < ticks && !run.State.HasEnded; done++)
            {
                float time = done * Step;
                PlayerIntent intent = leg.Maneuver switch
                {
                    Maneuver.Gather => careful.Decide(run),
                    Maneuver.GatherCarelessly => careless.Decide(run),
                    Maneuver.Cruise => Steer(Vec2.Right),
                    Maneuver.Weave => Steer((int)(time / WeaveFlipSeconds) % 2 == 0 ? Vec2.Right : new Vec2(-1f, 0f)),
                    Maneuver.Circle => Steer(Vec2.FromAngle(MathUtil.Tau * time / CircleSeconds)),
                    _ => PlayerIntent.None,
                };

                run.Tick(Step, in intent);
                ReadEvents(run, report);
                if (done % SampleEveryTicks == 0)
                {
                    Sample(run, report);
                }
            }

            report.Seconds = done * Step;
            report.OwnedAtEnd = CountOwned(run.Bodies);
            return report;
        }

        private static PlayerIntent Steer(Vec2 direction)
        {
            return new PlayerIntent(direction, Vec2.Zero, false, false, false);
        }

        private void ReadEvents(RunSimulation run, FeelPhaseReport report)
        {
            SimEvents events = run.Events;
            report.Gained += events.Captures.Count;
            report.Hits += events.PlayerHits.Count;
            report.Taken += events.MoonsLost.Count;
            report.WonBack += events.MoonsReturned.Count;
            for (int i = 0; i < events.Evolves.Count; i++)
            {
                _evolvedAt.Add(run.State.Elapsed);
            }

            events.Clear();
        }

        private void Sample(RunSimulation run, FeelPhaseReport report)
        {
            BodyStore bodies = run.Bodies;
            ReadOnlySpan<Vec2> positions = bodies.Positions;
            ReadOnlySpan<float> radii = bodies.Radii;
            ReadOnlySpan<BodyPhase> phases = bodies.Phases;
            ReadOnlySpan<float> seeds = bodies.Seeds;

            _orbiting.Clear();
            for (int i = 0; i < positions.Length; i++)
            {
                if (phases[i] == BodyPhase.Orbiting)
                {
                    _orbiting.Add(i);
                }
            }

            if (_orbiting.Count == 0)
            {
                return;
            }

            float halfHeight = ViewFraming.HalfHeight(run);
            float halfWidth = halfHeight * ViewAspect;
            Vec2 center = run.Player.Position;
            Vec2 offsetSum = Vec2.Zero;
            float distanceSum = 0f;
            float reach = 0f;
            for (int a = 0; a < _orbiting.Count; a++)
            {
                int i = _orbiting[a];
                Vec2 offset = positions[i] - center;
                float distance = offset.Length;
                float radius = radii[i];
                bool isOutside = MathF.Abs(offset.X) + radius > halfWidth || MathF.Abs(offset.Y) + radius > halfHeight;
                bool isOverlapping = false;
                for (int b = 0; b < _orbiting.Count && !isOverlapping; b++)
                {
                    int j = _orbiting[b];
                    float touching = radius + radii[j];
                    isOverlapping = j != i && (positions[j] - positions[i]).LengthSquared < touching * touching;
                }

                report.AddBody(seeds[i], distance, MathF.Atan2(offset.Y, offset.X), radius, isOutside, isOverlapping);
                offsetSum += offset;
                distanceSum += distance;
                reach = MathF.Max(reach, distance + radius);
            }

            float lopsidedness = offsetSum.Length / MathF.Max(distanceSum, 0.0001f);
            report.AddSample(reach, halfHeight, lopsidedness);
        }

        /// <summary>Every body in the player's system: those in its orbit, and the moons under them at any depth.</summary>
        private static int CountOwned(BodyStore bodies)
        {
            ReadOnlySpan<BodyPhase> phases = bodies.Phases;
            ReadOnlySpan<int> hosts = bodies.Hosts;
            int owned = 0;
            for (int i = 0; i < phases.Length; i++)
            {
                if (phases[i] == BodyPhase.Orbiting)
                {
                    owned++;
                    continue;
                }

                int host = phases[i] == BodyPhase.Moon ? hosts[i] : -1;
                for (int depth = 0; depth < MaxHostChain && host >= 0; depth++)
                {
                    if (phases[host] == BodyPhase.Orbiting)
                    {
                        owned++;
                        break;
                    }

                    host = phases[host] == BodyPhase.Moon ? hosts[host] : -1;
                }
            }

            return owned;
        }

        private readonly struct Leg
        {
            public readonly string Name;
            public readonly Maneuver Maneuver;
            public readonly float Seconds;

            public Leg(string name, Maneuver maneuver, float seconds)
            {
                Name = name;
                Maneuver = maneuver;
                Seconds = seconds;
            }
        }
    }
}
