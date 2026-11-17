using System;
using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Simulation;
using IncrementalGalaxy.Core.Simulation.Systems;

namespace IncrementalGalaxy.Core.Session
{
    /// <summary>
    /// Decides what to explain during a run, and when. Each lesson is taught once per save,
    /// while the thing it is about is there to see: a body is in orbit, a rival is near, one
    /// of the player's bodies has been taken and can still be won back. A moment that has
    /// passed is left for the next time it comes, so a line never talks about something that
    /// is no longer on screen.
    /// Lessons come one at a time and spread out. A line about how the game works is held
    /// back until there has been some quiet since the last such line. One about what is
    /// happening to the player right now only waits for the last line to be read.
    /// Two rules are taught elsewhere, where the game already stops: what elements are for,
    /// on the card for a new stage, and the skill tree, on the first results screen.
    /// </summary>
    public sealed class RunTutor
    {
        /// <summary>How many lessons, from the top of <see cref="ByUrgency"/>, are about what is happening to the player right now.</summary>
        private const int UrgentCount = 4;

        /// <summary>The lessons a run can teach, the most pressing first.</summary>
        private static readonly string[] ByUrgency =
        {
            // Right now: the controls, a body just taken, a bigger body closing in, a clock about to run out.
            Lessons.Move, Lessons.Taken, Lessons.Danger, Lessons.Clock,

            // How the game works. These wait for a quiet moment.
            Lessons.Capture, Lessons.Rival, Lessons.Grow, Lessons.OrbitFull, Lessons.NoRoom, Lessons.Moons, Lessons.Reach,
        };

        private readonly Profile _profile;
        private readonly LessonTuning _tuning;
        private readonly bool[] _isThere = new bool[ByUrgency.Length];

        /// <summary>The run's clock when the last lesson was taught. Far in the past before the first.</summary>
        private float _lastTaughtAt = float.NegativeInfinity;

        /// <summary>The run's clock when the last lesson about how the game works was taught.</summary>
        private float _lastUnhurriedAt = float.NegativeInfinity;

        /// <summary>How many of the lessons a run can teach are still to be taught. At none, the tutor does no work.</summary>
        private int _leftToTeach;

        /// <summary>A tutor teaches one run. The profile remembers what has been taught from run to run.</summary>
        public RunTutor(Profile profile, LessonTuning tuning)
        {
            _profile = profile ?? throw new ArgumentNullException(nameof(profile));
            _tuning = tuning ?? throw new ArgumentNullException(nameof(tuning));
            for (int i = 0; i < ByUrgency.Length; i++)
            {
                _leftToTeach += IsToTeach(ByUrgency[i]) ? 1 : 0;
            }
        }

        /// <summary>
        /// The lesson to show now, or null when there is none. Call every frame of a run. The
        /// lesson is marked as taught.
        /// </summary>
        public Lesson Next(RunSimulation run)
        {
            if (run == null)
            {
                throw new ArgumentNullException(nameof(run));
            }

            if (_leftToTeach == 0)
            {
                return null;
            }

            RunState state = run.State;
            float now = state.Elapsed;

            // A line is never put up over one that is still being read, or so late that the
            // run would end before it could be.
            if (now - _lastTaughtAt < _tuning.ReadSeconds || state.TimeLeft < _tuning.ReadSeconds)
            {
                return null;
            }

            Look(run);
            int open = now - _lastUnhurriedAt >= _tuning.QuietSeconds ? ByUrgency.Length : UrgentCount;
            for (int i = 0; i < open; i++)
            {
                if (_isThere[i] && _profile.Learn(ByUrgency[i]))
                {
                    _leftToTeach--;
                    _lastTaughtAt = now;
                    if (i >= UrgentCount)
                    {
                        _lastUnhurriedAt = now;
                    }

                    return Lessons.WithId(ByUrgency[i]);
                }
            }

            return null;
        }

        /// <summary>Notes, for every lesson still to teach, whether the thing it is about is there right now.</summary>
        private void Look(RunSimulation run)
        {
            Array.Clear(_isThere, 0, _isThere.Length);
            RunState state = run.State;
            Mark(Lessons.Move, state.Elapsed <= _tuning.MoveWindowSeconds);
            Mark(Lessons.Clock, state.TimeLeft <= _tuning.ClockAtSeconds);
            Mark(Lessons.Capture, state.OrbitCount > 0);
            Mark(Lessons.Grow, run.StageProgress >= _tuning.GrowAtProgress);
            Mark(Lessons.OrbitFull, run.OrbitSlots > 0 && state.OrbitCount >= run.OrbitSlots);
            Mark(Lessons.NoRoom, state.Elapsed - state.RoomRefusedAt <= _tuning.NoRoomSeconds);
            Mark(Lessons.Reach, state.Elapsed >= _tuning.ReachAfterSeconds);

            // These four walk every body, so they are only looked for while one is still to teach.
            if (IsToTeach(Lessons.Taken) || IsToTeach(Lessons.Danger) || IsToTeach(Lessons.Rival) || IsToTeach(Lessons.Moons))
            {
                LookAtBodies(run);
            }
        }

        private void LookAtBodies(RunSimulation run)
        {
            BodyStore bodies = run.Bodies;
            ReadOnlySpan<Vec2> positions = bodies.Positions;
            ReadOnlySpan<float> radii = bodies.Radii;
            ReadOnlySpan<BodyPhase> phases = bodies.Phases;
            ReadOnlySpan<float> lostMarks = bodies.LostMarks;
            float absorbRatio = run.Stats.AbsorbRatio;
            float hazardRatio = run.Definition.Tuning.HazardMinRatio;
            Vec2 player = run.Player.Position;
            bool isOneTaken = false;
            bool isRivalNear = false;
            bool isDangerNear = false;
            bool hasMoons = false;
            for (int i = 0; i < positions.Length; i++)
            {
                // A taken body carries its mark for as long as it can be won back.
                isOneTaken |= lostMarks[i] > 0f;
                if (phases[i] == BodyPhase.Moon)
                {
                    hasMoons |= OrbitRings.IsPlayersMoon(bodies, i);
                    continue;
                }

                if (phases[i] != BodyPhase.Free || radii[i] <= absorbRatio)
                {
                    continue;
                }

                float gap = (positions[i] - player).Length - radii[i];
                bool isBigger = radii[i] >= hazardRatio;
                isDangerNear |= isBigger && gap < _tuning.DangerNearDistance;
                isRivalNear |= !isBigger && gap < _tuning.RivalNearDistance;
            }

            Mark(Lessons.Taken, isOneTaken);
            Mark(Lessons.Danger, isDangerNear);
            Mark(Lessons.Rival, isRivalNear);

            // A body that comes back from a taker can be seated as a moon at any stage. The
            // lesson is about bodies catching moons themselves, which a stage has to open.
            Mark(Lessons.Moons, hasMoons && run.Stats.MoonDepth > 0);
        }

        private bool IsToTeach(string lessonId)
        {
            return !_profile.HasLearned(lessonId);
        }

        private void Mark(string lessonId, bool isThere)
        {
            if (!isThere || !IsToTeach(lessonId))
            {
                return;
            }

            for (int i = 0; i < ByUrgency.Length; i++)
            {
                if (ByUrgency[i] == lessonId)
                {
                    _isThere[i] = true;
                    return;
                }
            }
        }
    }
}
