using System;
using System.Collections.Generic;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Simulation.Orbits;

namespace IncrementalGalaxy.Core.Simulation.Systems
{
    /// <summary>
    /// Sorts the bodies around each parent into lanes, and works out the orbit size each body
    /// should drift to (ADR 0010).
    /// - Around the player, small bodies fill the inner lanes and share them like a belt. Bodies
    ///   with systems of their own need more room, so they end up in the outer lanes. A stage
    ///   can turn that round, so the heaviest sink to the middle.
    /// - Lane radii step out by a fixed ratio, and further when the bodies need the room.
    /// - Bodies sharing a lane keep their order round it and are dealt out along it by size. A
    ///   body aims a little above or below its lane to fall back or catch up to its place.
    /// - The stage's orbit regime says how many lanes there may be, how far they may reach and
    ///   what shape they rest in (ADR 0012). A body only joins a system it fits into.
    /// Moons share one lane around their host.
    /// </summary>
    internal sealed class OrbitLanes
    {
        private const float TwoPi = 2f * MathF.PI;
        private const float MinMeanMotion = 0.0001f;
        private const float MinFootprint = 0.0001f;
        private const float MinTightness = 0.1f;
        private const float MinLaneRatio = 1.01f;
        private const int NoBody = -1;

        /// <summary>Slack when comparing how much is squeezed in, so rounding never reads as "no room".</summary>
        private const float SqueezeSlack = 0.0001f;

        /// <summary>
        /// Seconds a body travelling to its place round its own lane stays unable to collide
        /// with the player's others after it last needed to. Long enough to come back onto its
        /// lane, and much shorter than the grace of a body moving to another lane.
        /// </summary>
        internal const float TravelGraceSeconds = 0.5f;

        private readonly List<float> _radii = new List<float>(16);
        private readonly List<int> _sorted = new List<int>(64);
        private readonly List<float> _widths = new List<float>(64);
        private readonly List<float> _joined = new List<float>(16);
        private readonly List<float> _trial = new List<float>(64);
        private readonly List<Lane> _lanes = new List<Lane>(16);
        private readonly List<int> _members = new List<int>(64);
        private readonly FootprintOrder _byFootprint = new FootprintOrder();
        private readonly LongitudeOrder _byLongitude = new LongitudeOrder();
        private float[] _footprint = new float[256];
        private float[] _target = new float[256];
        private float[] _errors = new float[64];
        private float _squeezed;
        private float _smallestMisfit = float.MaxValue;
        private float _smallestGrowthMisfit = float.MaxValue;

        /// <summary>The radii of the lanes around the player, innermost first.</summary>
        public IReadOnlyList<float> Radii => _radii;

        /// <summary>How far the player's system reaches from its centre when at rest: the outermost lane and what sits in it.</summary>
        public float Reach { get; private set; } = 1f;

        /// <summary>True when not even the smallest body the stage captures would fit into the player's system.</summary>
        public bool IsPacked { get; private set; }

        /// <summary>The orbit size a body should drift to. Valid for the bodies given to the last <see cref="Assign"/>.</summary>
        public float TargetSize(int index)
        {
            return _target[index];
        }

        /// <summary>How much room a body takes: its own radius, or the reach of its moons when it has any.</summary>
        public float Footprint(int index)
        {
            return _footprint[index];
        }

        /// <summary>
        /// The radius the innermost lane has when a system holds nothing big: the place the
        /// stage's orbit shape is measured from.
        /// </summary>
        public static float InnermostRadius(SimTuning tuning)
        {
            return tuning.OrbitFirstLane;
        }

        /// <param name="orbiting">The bodies in the player's orbit.</param>
        /// <param name="moons">Every moon, sorted by host.</param>
        /// <param name="depth">Each moon's depth in its system, by body index.</param>
        /// <param name="deepest">The greatest depth in "depth".</param>
        public void Assign(SimContext ctx, List<int> orbiting, List<int> moons, int[] depth, int deepest)
        {
            BodyStore bodies = ctx.Bodies;
            SimTuning tuning = ctx.Tuning;
            if (_footprint.Length < bodies.Count)
            {
                _footprint = new float[bodies.Count * 2];
                _target = new float[bodies.Count * 2];
            }

            MeasureFootprints(bodies, tuning, moons, depth, deepest);
            AssignPlayerLanes(ctx, orbiting);
            AssignMoonLanes(bodies, tuning, moons);
            IsPacked = !HasRoomFor(ctx, OrbitRings.SmallestCapture(ctx));
        }

        /// <summary>
        /// True when a body needing this much room would fit into the player's system without
        /// anything being squeezed in: along a lane, or on a new lane within the stage's reach.
        /// </summary>
        public bool HasRoomFor(SimContext ctx, float footprint)
        {
            // What is too big for the system stays too big until the lanes are next worked out.
            if (footprint >= _smallestMisfit)
            {
                return false;
            }

            bool fits = Fits(ctx, NoBody, footprint);
            if (!fits)
            {
                _smallestMisfit = footprint;
            }

            return fits;
        }

        /// <summary>
        /// True when a body in the player's orbit could come to need this much room, by gaining
        /// a moon say, without anything being squeezed in. It also answers whether a new body
        /// could take that body's place.
        /// </summary>
        public bool HasRoomToGrow(SimContext ctx, int body, float footprint)
        {
            // As for a new body: a size that did not fit is not tried again this step.
            if (footprint >= _smallestGrowthMisfit)
            {
                return false;
            }

            bool fits = Fits(ctx, body, footprint);
            if (!fits)
            {
                _smallestGrowthMisfit = footprint;
            }

            return fits;
        }

        /// <summary>Tells the lanes a body has joined the player's orbit since they were last worked out.</summary>
        public void NoteJoined(float footprint)
        {
            _joined.Add(footprint);
        }

        /// <summary>
        /// Packs the system again with one footprint added, or with one body's footprint
        /// changed, and compares what had to be squeezed in with what is squeezed in now.
        /// </summary>
        private bool Fits(SimContext ctx, int changed, float footprint)
        {
            OrbitRegime regime = ctx.CurrentStage.Orbits;
            _trial.Clear();
            for (int s = 0; s < _sorted.Count; s++)
            {
                if (_sorted[s] != changed)
                {
                    _trial.Add(_widths[s]);
                }
            }

            _trial.AddRange(_joined);
            _trial.Add(footprint);
            _trial.Sort();
            if (regime.HeaviestInside)
            {
                _trial.Reverse();
            }

            return Pack(regime, ctx.Tuning, ctx.OrbitShape, _trial, null) <= _squeezed + SqueezeSlack;
        }

        /// <summary>A host takes the room of its moons' lane, so the deepest moons are measured first.</summary>
        private void MeasureFootprints(BodyStore bodies, SimTuning tuning, List<int> moons, int[] depth, int deepest)
        {
            for (int i = 0; i < bodies.Count; i++)
            {
                _footprint[i] = bodies.Rad[i];
            }

            float laneReach = tuning.MoonLaneRadius * (1f + tuning.OrbitPhaseLift);
            for (int level = deepest; level >= 1; level--)
            {
                for (int k = 0; k < moons.Count; k++)
                {
                    int moon = moons[k];
                    int host = bodies.Host[moon];
                    if (depth[moon] == level && host != BodyStore.NoHost)
                    {
                        _footprint[host] = MathF.Max(_footprint[host], (bodies.Rad[host] * laneReach) + _footprint[moon]);
                    }
                }
            }
        }

        private void AssignPlayerLanes(SimContext ctx, List<int> orbiting)
        {
            BodyStore bodies = ctx.Bodies;
            SimTuning tuning = ctx.Tuning;
            OrbitRegime regime = ctx.CurrentStage.Orbits;
            OrbitShape shape = ctx.OrbitShape;
            _sorted.Clear();
            _sorted.AddRange(orbiting);
            _byFootprint.Set(bodies, _footprint, regime.HeaviestInside);
            _sorted.Sort(_byFootprint);
            _widths.Clear();
            for (int s = 0; s < _sorted.Count; s++)
            {
                _widths.Add(_footprint[_sorted[s]]);
            }

            _joined.Clear();
            _smallestMisfit = float.MaxValue;
            _smallestGrowthMisfit = float.MaxValue;
            _squeezed = Pack(regime, tuning, shape, _widths, _lanes);

            _radii.Clear();
            float reach = 1f;
            for (int l = 0; l < _lanes.Count; l++)
            {
                Lane lane = _lanes[l];
                _radii.Add(lane.Radius);
                reach = MathF.Max(reach, OuterEdge(tuning, shape, lane.Radius, lane.Largest));
                Space(bodies, tuning, _sorted, lane.Start, lane.End, l, lane.Radius, OrbitRings.PlayerGravity(ctx, lane.Radius));
            }

            Reach = reach;
        }

        /// <summary>
        /// Deals footprints, in the order given, out into lanes. Returns the total footprint
        /// that had to be squeezed into a lane with no room for it, and fills "lanes" when given.
        /// It reads nothing but its arguments, so it can also try out a change before it is made.
        /// </summary>
        private static float Pack(OrbitRegime regime, SimTuning tuning, in OrbitShape shape, List<float> widths, List<Lane> lanes)
        {
            lanes?.Clear();
            float previousRadius = 0f;
            float previousLargest = 0f;
            float radius = 0f;
            float largest = 0f;
            float used = 0f;
            float squeezed = 0f;
            int laneStart = 0;
            int closed = 0;
            int lastLane = Math.Max(1, regime.MaxLanes) - 1;
            float fill = tuning.OrbitLaneFill * shape.Crowding;
            for (int s = 0; s < widths.Count; s++)
            {
                // A body joins the lane being filled while there is room along it and the lane,
                // widened for it, stays within the system's reach.
                float footprint = widths[s];
                float widened = MathF.Max(largest, footprint);
                float widenedRadius = LaneRadius(regime, tuning, shape, previousRadius, previousLargest, widened);
                bool hasRoom = used + (2f * footprint) <= TwoPi * widenedRadius * fill;
                bool isInReach = OuterEdge(tuning, shape, widenedRadius, widened) <= regime.MaxReach;
                if (s == 0 || (hasRoom && isInReach))
                {
                    largest = widened;
                    radius = widenedRadius;
                    used += 2f * footprint;
                    continue;
                }

                // Otherwise it opens the next lane, if the system may have one and it stays in reach.
                float nextRadius = LaneRadius(regime, tuning, shape, radius, largest, footprint);
                if (closed < lastLane && OuterEdge(tuning, shape, nextRadius, footprint) <= regime.MaxReach)
                {
                    lanes?.Add(new Lane(laneStart, s, radius, largest));
                    closed++;
                    previousRadius = radius;
                    previousLargest = largest;
                    laneStart = s;
                    largest = footprint;
                    radius = nextRadius;
                    used = 2f * footprint;
                    continue;
                }

                // No room is left to grow into: it squeezes into the last lane as that stands.
                squeezed += footprint;
                used += 2f * footprint;
            }

            if (widths.Count > laneStart)
            {
                lanes?.Add(new Lane(laneStart, widths.Count, radius, largest));
            }

            return squeezed;
        }

        /// <summary>How far from the player the bodies of a lane reach at rest: the lane's furthest point, its play and its biggest body.</summary>
        private static float OuterEdge(SimTuning tuning, in OrbitShape shape, float radius, float largest)
        {
            return (radius * (1f + tuning.OrbitPhaseLift) * shape.Furthest) + largest;
        }

        /// <summary>
        /// A lane's radius: a fixed step out from the lane inside it, or further when the two
        /// lanes' biggest bodies would otherwise not clear each other. Each lane's bodies may
        /// sit off their lane by the spacing lift and the sway, so both are allowed for. Lanes
        /// that rest as ellipses or ovals come closer together at their near side, so they are
        /// spaced for that. The first lane clears the player's own surface.
        /// </summary>
        private static float LaneRadius(OrbitRegime regime, SimTuning tuning, in OrbitShape shape, float previousRadius, float previousLargest, float largest)
        {
            float play = tuning.OrbitPhaseLift + tuning.OrbitLaneSway;
            float inward = MathF.Max(1f - play, MinFootprint);
            float tightness = MathF.Max(shape.Nearest, MinTightness);
            if (previousRadius <= 0f)
            {
                // In a disc the lanes overlap anyway, so the innermost one is only pushed out
                // as far as the biggest loose rock needs, not for a body with moons of its own.
                float body = regime.KeepsLanesClear ? largest : MathF.Min(largest, tuning.RockMaxRadius);
                return MathF.Max(tuning.OrbitFirstLane, (1f + tuning.OrbitLaneGap + body) / (inward * tightness));
            }

            float byRatio = previousRadius * MathF.Max(regime.LaneRatio, MinLaneRatio);
            if (!regime.KeepsLanesClear)
            {
                return byRatio;
            }

            float clear = ((previousRadius * (1f + play)) + ((previousLargest + largest + tuning.OrbitLaneGap) / tightness)) / inward;
            return MathF.Max(byRatio, clear);
        }

        private void AssignMoonLanes(BodyStore bodies, SimTuning tuning, List<int> moons)
        {
            int start = 0;
            while (start < moons.Count)
            {
                int host = bodies.Host[moons[start]];
                int end = start + 1;
                while (end < moons.Count && bodies.Host[moons[end]] == host)
                {
                    end++;
                }

                if (host != BodyStore.NoHost)
                {
                    float hostRadius = bodies.Rad[host];
                    Space(bodies, tuning, moons, start, end, 0, hostRadius * tuning.MoonLaneRadius, OrbitRings.HostGravity(tuning, hostRadius));
                }

                start = end;
            }
        }

        /// <summary>
        /// Sets the target orbit size of the bodies sharing a lane. They keep the order they
        /// have round it, and each is given its place: the gaps between neighbours match their
        /// sizes, and the lane as a whole doesn't turn. To move ahead to its place a body has to
        /// turn faster, which means a smaller orbit, and to fall back a wider one.
        /// </summary>
        private void Space(BodyStore bodies, SimTuning tuning, List<int> source, int start, int end, int lane, float radius, float gravity)
        {
            _members.Clear();
            float totalFootprint = 0f;
            for (int s = start; s < end; s++)
            {
                int body = source[s];
                _members.Add(body);
                totalFootprint += _footprint[body];
                if (bodies.Lane[body] != lane)
                {
                    // A body that has just joined a lane can't collide with the player's others
                    // for a moment, while it travels there.
                    bodies.Lane[body] = lane;
                    bodies.Transit[body] = tuning.OrbitTransitSeconds;
                }
            }

            int count = end - start;
            if (count == 1)
            {
                _target[source[start]] = radius;
                return;
            }

            _byLongitude.Set(bodies);
            _members.Sort(_byLongitude);
            if (_errors.Length < count)
            {
                _errors = new float[count * 2];
            }

            // How far each body is from where it belongs, measured round the lane from the first.
            float sharePerFootprint = TwoPi / MathF.Max(2f * totalFootprint, MinFootprint);
            float first = bodies.Orbit[_members[0]].MeanLongitude;
            float wanted = 0f;
            float errorSum = 0f;
            for (int k = 0; k < count; k++)
            {
                int body = _members[k];
                if (k > 0)
                {
                    wanted += (_footprint[_members[k - 1]] + _footprint[body]) * sharePerFootprint;
                }

                _errors[k] = wanted - PositiveAngle(bodies.Orbit[body].MeanLongitude - first);
                errorSum += _errors[k];
            }

            // Taking off the average leaves the lane as a whole where it is: bodies only move against each other.
            float meanError = errorSum / count;
            float meanMotion = MathF.Max(KeplerOrbit.MeanMotion(gravity, radius), MinMeanMotion);
            for (int k = 0; k < count; k++)
            {
                int body = _members[k];
                float shift = _errors[k] - meanError;

                // Kepler's third law: turning faster by a share x takes an orbit smaller by two thirds of x.
                float lift = -(2f / 3f) * tuning.OrbitSpacingRate * shift / meanMotion;
                if (MathF.Abs(lift) > tuning.OrbitPhaseLift)
                {
                    // A body far from its place travels there on a phasing orbit, well off its
                    // lane. It crosses other lanes on the way, so until it arrives it can't
                    // collide with the player's other bodies.
                    bodies.Transit[body] = MathF.Max(bodies.Transit[body], TravelGraceSeconds);
                }

                float most = bodies.Transit[body] > 0f ? tuning.OrbitTransitLift : tuning.OrbitPhaseLift;
                _target[body] = radius * (1f + Math.Clamp(lift, -most, most));
            }
        }

        private static float PositiveAngle(float angle)
        {
            float wrapped = angle % TwoPi;
            return wrapped < 0f ? wrapped + TwoPi : wrapped;
        }

        /// <summary>One lane of the player's system: which of the sorted bodies it holds, its radius, and its biggest footprint.</summary>
        private readonly struct Lane
        {
            public readonly int Start;
            public readonly int End;
            public readonly float Radius;
            public readonly float Largest;

            public Lane(int start, int end, float radius, float largest)
            {
                Start = start;
                End = end;
                Radius = radius;
                Largest = largest;
            }
        }

        /// <summary>
        /// Smallest footprint first, or biggest first for a stage whose heaviest bodies sink to
        /// the middle. Ties go by the body's fixed seed, so the order doesn't flicker.
        /// </summary>
        private sealed class FootprintOrder : IComparer<int>
        {
            private BodyStore _bodies;
            private float[] _footprint;
            private int _direction = 1;

            public void Set(BodyStore bodies, float[] footprint, bool biggestFirst)
            {
                _bodies = bodies;
                _footprint = footprint;
                _direction = biggestFirst ? -1 : 1;
            }

            public int Compare(int a, int b)
            {
                int byFootprint = _footprint[a].CompareTo(_footprint[b]);
                if (byFootprint != 0)
                {
                    return byFootprint * _direction;
                }

                int bySeed = _bodies.Seed[a].CompareTo(_bodies.Seed[b]);
                return bySeed != 0 ? bySeed : a.CompareTo(b);
            }
        }

        /// <summary>By where each body is along its orbit.</summary>
        private sealed class LongitudeOrder : IComparer<int>
        {
            private BodyStore _bodies;

            public void Set(BodyStore bodies)
            {
                _bodies = bodies;
            }

            public int Compare(int a, int b)
            {
                int byLongitude = _bodies.Orbit[a].MeanLongitude.CompareTo(_bodies.Orbit[b].MeanLongitude);
                return byLongitude != 0 ? byLongitude : a.CompareTo(b);
            }
        }
    }
}
