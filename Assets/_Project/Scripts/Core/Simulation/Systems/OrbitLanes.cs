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
        /// <summary>Stands for "no body" where a body's index is asked for.</summary>
        internal const int NoBody = -1;

        private const float TwoPi = 2f * MathF.PI;
        private const float MinMeanMotion = 0.0001f;
        private const float MinFootprint = 0.0001f;
        private const float MinTightness = 0.1f;
        private const float MinLaneRatio = 1.01f;
        private const float NoFootprint = -1f;

        /// <summary>Slack when comparing how much does not fit, so rounding never reads as "no room".</summary>
        private const float FitSlack = 0.0001f;

        /// <summary>The longest chain of hosts walked, a guard against a broken chain looping.</summary>
        private const int MaxChain = 16;

        private readonly List<float> _radii = new List<float>(16);
        private readonly List<int> _sorted = new List<int>(64);
        private readonly List<float> _widths = new List<float>(64);
        private readonly List<float> _trial = new List<float>(64);
        private readonly List<Lane> _lanes = new List<Lane>(16);
        private readonly List<int> _members = new List<int>(64);

        // Sorting through a delegate made once allocates nothing. Sorting through a comparer
        // object does: the list wraps it in a new delegate on every call.
        private readonly Comparison<int> _byFootprint;
        private readonly Comparison<int> _byLongitude;
        private BodyStore _sorting;
        private int _footprintDirection = 1;
        private float[] _footprint = new float[256];
        private int[] _height = new int[256];
        private float[] _target = new float[256];
        private float[] _errors = new float[64];
        private int _measured;
        private int _sweepsWhenAssigned;
        private float _overflow;
        private float _discMisfit = float.MaxValue;

        public OrbitLanes()
        {
            _byFootprint = CompareFootprint;
            _byLongitude = CompareLongitude;
        }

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

        /// <summary>
        /// How much room a body takes by the lanes' own measure: its radius, or the reach of its
        /// moons when it has any. It is measured when the lanes are worked out and kept up to
        /// date as bodies gain moons or change size in the same step. False for a body added
        /// since, and after a sweep has moved the bodies about.
        /// </summary>
        public bool TryMeasured(BodyStore bodies, int index, out float footprint)
        {
            bool isKnown = IsKnown(bodies, index);
            footprint = isKnown ? _footprint[index] : 0f;
            return isKnown;
        }

        /// <summary>
        /// How many levels of moons sit under a body, by the same measure and under the same
        /// conditions as <see cref="TryMeasured"/>.
        /// </summary>
        public bool TryMeasuredHeight(BodyStore bodies, int index, out int height)
        {
            bool isKnown = IsKnown(bodies, index);
            height = isKnown ? _height[index] : 0;
            return isKnown;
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
                _height = new int[bodies.Count * 2];
                _target = new float[bodies.Count * 2];
            }

            _sweepsWhenAssigned = bodies.Sweeps;
            MeasureFootprints(bodies, tuning, moons, depth, deepest);
            AssignPlayerLanes(ctx, orbiting);
            AssignMoonLanes(bodies, tuning, moons);
            _discMisfit = float.MaxValue;
            IsPacked = !HasRoomFor(ctx, OrbitRings.SmallestCapture(ctx));
        }

        /// <summary>
        /// True when one more body needing this much room would fit into the player's system:
        /// along a lane, or on a new lane within the stage's reach.
        /// </summary>
        public bool HasRoomFor(SimContext ctx, float footprint)
        {
            // In a disc the lanes sit by their ratio whatever is on them, so a disc with no room
            // for a body has none for a bigger one. It is not tried again until the lanes are
            // next worked out: a full disc has hundreds of bodies, and as many pass through it
            // every step. Where lanes are kept clear every body is tried, because there a big
            // body pushes its lane outward, and the longer lane can hold what the short one could not.
            bool isDisc = !ctx.CurrentStage.Orbits.KeepsLanesClear;
            if (isDisc && footprint >= _discMisfit)
            {
                return false;
            }

            bool fits = Fits(ctx, NoBody, NoBody, footprint, NoFootprint);
            if (isDisc && !fits)
            {
                _discMisfit = footprint;
            }

            return fits;
        }

        /// <summary>
        /// True when a body in the player's orbit could come to need this much room, by gaining
        /// a moon say. It also answers whether a new body could take that body's place.
        /// "leaving" is a body that leaves the player's orbit in the same move, such as a
        /// sibling that becomes the moon.
        /// </summary>
        public bool HasRoomToGrow(SimContext ctx, int body, float footprint, int leaving = NoBody)
        {
            return Fits(ctx, body, leaving, footprint, NoFootprint);
        }

        /// <summary>True when a body in the player's orbit could become two bodies that need this much room each.</summary>
        public bool HasRoomToSplit(SimContext ctx, int body, float oneHalf, float otherHalf)
        {
            return Fits(ctx, body, NoBody, oneHalf, otherHalf);
        }

        /// <summary>
        /// Tells the lanes a body has joined the player's orbit since they were last worked out.
        /// It has no place in them yet, only a share of the room.
        /// </summary>
        public void NoteJoined(SimContext ctx, int body, float footprint)
        {
            Insert(body, footprint, ctx.CurrentStage.Orbits.HeaviestInside);
        }

        /// <summary>
        /// Tells the lanes that one of the player's bodies has changed size since they were last
        /// worked out, and now needs this much room. For a moon the change is carried up to the
        /// body in the player's orbit that it belongs to.
        /// </summary>
        public void NoteResized(SimContext ctx, int body, float footprint)
        {
            BodyStore bodies = ctx.Bodies;
            if (!IsKnown(bodies, body))
            {
                return;
            }

            _footprint[body] = footprint;
            if (bodies.Phase[body] == BodyPhase.Orbiting)
            {
                Resize(body, footprint, ctx.CurrentStage.Orbits.HeaviestInside);
            }
            else if (bodies.Phase[body] == BodyPhase.Moon)
            {
                CarryUp(ctx, bodies.Host[body], footprint, _height[body]);
            }
        }

        /// <summary>
        /// Tells the lanes that a host has been given a moon since they were last worked out.
        /// The room and the depth they measured are carried up the chain of hosts, so every
        /// later question in the same step counts the moon.
        /// </summary>
        public void NoteMoonGiven(SimContext ctx, int host, int moon)
        {
            BodyStore bodies = ctx.Bodies;
            bool isKnown = IsKnown(bodies, moon);
            CarryUp(ctx, host, isKnown ? _footprint[moon] : bodies.Rad[moon], isKnown ? _height[moon] : 0);
        }

        /// <summary>True for a body the lanes measured when they were last worked out, while its index can still be trusted.</summary>
        private bool IsKnown(BodyStore bodies, int index)
        {
            return index >= 0 && index < _measured && bodies.Sweeps == _sweepsWhenAssigned;
        }

        /// <summary>
        /// Makes a host's measured room and depth cover a child of this size and depth, then
        /// does the same for each host above it. The body at the top of the chain, if it is in
        /// the player's orbit, takes its new place among the widths.
        /// </summary>
        private void CarryUp(SimContext ctx, int host, float childFootprint, int childHeight)
        {
            BodyStore bodies = ctx.Bodies;
            float laneReach = ctx.Tuning.MoonLaneRadius * (1f + ctx.Tuning.OrbitPhaseLift);
            for (int step = 0; step <= MaxChain && IsKnown(bodies, host); step++)
            {
                _footprint[host] = MathF.Max(_footprint[host], (bodies.Rad[host] * laneReach) + childFootprint);
                _height[host] = Math.Max(_height[host], childHeight + 1);
                if (bodies.Phase[host] != BodyPhase.Moon)
                {
                    if (bodies.Phase[host] == BodyPhase.Orbiting)
                    {
                        Resize(host, _footprint[host], ctx.CurrentStage.Orbits.HeaviestInside);
                    }

                    return;
                }

                childFootprint = _footprint[host];
                childHeight = _height[host];
                host = bodies.Host[host];
            }
        }

        /// <summary>Gives a body in the player's orbit a new width, and moves it to its new place in packing order.</summary>
        private void Resize(int body, float footprint, bool biggestFirst)
        {
            int at = _sorted.IndexOf(body);
            if (at < 0 || _widths[at] == footprint)
            {
                return;
            }

            _sorted.RemoveAt(at);
            _widths.RemoveAt(at);
            Insert(body, footprint, biggestFirst);
        }

        /// <summary>Puts a body's width among the others, at its place in packing order.</summary>
        private void Insert(int body, float footprint, bool biggestFirst)
        {
            int at = 0;
            while (at < _widths.Count && !IsBefore(footprint, _widths[at], biggestFirst))
            {
                at++;
            }

            _widths.Insert(at, footprint);
            _sorted.Insert(at, body);
        }

        /// <summary>
        /// Packs the system again with up to two bodies' footprints taken out and up to two
        /// footprints put in, and compares what does not fit with what did not fit when the
        /// lanes were worked out. Bodies that have left the player's orbit since are left out.
        /// </summary>
        private bool Fits(SimContext ctx, int without, int alsoWithout, float first, float second)
        {
            OrbitRegime regime = ctx.CurrentStage.Orbits;
            BodyStore bodies = ctx.Bodies;
            bool biggestFirst = regime.HeaviestInside;
            if (second != NoFootprint && IsBefore(second, first, biggestFirst))
            {
                (first, second) = (second, first);
            }

            // After a sweep the indices kept here may point at other bodies, so none is trusted,
            // and every footprint stays in until the lanes are next worked out.
            bool canTellWhoIsWho = bodies.Sweeps == _sweepsWhenAssigned;
            _trial.Clear();
            for (int s = 0; s < _sorted.Count; s++)
            {
                int body = _sorted[s];
                bool isOut = canTellWhoIsWho && (bodies.Phase[body] != BodyPhase.Orbiting || body == without || body == alsoWithout);
                if (isOut)
                {
                    continue;
                }

                // The widths are in packing order already, so the new ones are slipped in as it passes their place.
                float width = _widths[s];
                while (first != NoFootprint && IsBefore(first, width, biggestFirst))
                {
                    _trial.Add(first);
                    first = second;
                    second = NoFootprint;
                }

                _trial.Add(width);
            }

            if (first != NoFootprint)
            {
                _trial.Add(first);
            }

            if (second != NoFootprint)
            {
                _trial.Add(second);
            }

            return Pack(regime, ctx.Tuning, ctx.OrbitShape, _trial, null) <= _overflow + FitSlack;
        }

        private static bool IsBefore(float footprint, float other, bool biggestFirst)
        {
            return biggestFirst ? footprint > other : footprint < other;
        }

        /// <summary>A host takes the room of its moons' lane, so the deepest moons are measured first.</summary>
        private void MeasureFootprints(BodyStore bodies, SimTuning tuning, List<int> moons, int[] depth, int deepest)
        {
            _measured = bodies.Count;
            for (int i = 0; i < bodies.Count; i++)
            {
                _footprint[i] = bodies.Rad[i];
                _height[i] = 0;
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
                        _height[host] = Math.Max(_height[host], _height[moon] + 1);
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
            _sorting = bodies;
            _footprintDirection = regime.HeaviestInside ? -1 : 1;
            _sorted.Sort(_byFootprint);
            _widths.Clear();
            for (int s = 0; s < _sorted.Count; s++)
            {
                _widths.Add(_footprint[_sorted[s]]);
            }

            _overflow = Pack(regime, tuning, shape, _widths, _lanes);

            _radii.Clear();
            float reach = 1f;
            for (int l = 0; l < _lanes.Count; l++)
            {
                Lane lane = _lanes[l];
                _radii.Add(lane.Radius);
                reach = MathF.Max(reach, OuterEdge(tuning, shape, lane.Radius, lane.Biggest));
                Space(bodies, tuning, _sorted, lane.Start, lane.End, l, lane.Radius, OrbitRings.PlayerGravity(ctx, lane.Radius));
            }

            Reach = reach;
        }

        /// <summary>
        /// Deals footprints, in the order given, out into lanes, and fills "lanes" when given.
        /// Returns how much does not fit, which is 0 when everything does:
        /// - how far a lane's first body pokes past the system's reach;
        /// - the footprint of any other body its lane could not widen for without passing it;
        /// - half of what a lane holds beyond the share of its length it may fill.
        /// It reads nothing but its arguments, so it can also try out a change before it is made.
        /// </summary>
        private static float Pack(OrbitRegime regime, SimTuning tuning, in OrbitShape shape, List<float> widths, List<Lane> lanes)
        {
            lanes?.Clear();
            int lastLane = Math.Max(1, regime.MaxLanes) - 1;
            float fill = tuning.OrbitLaneFill * shape.Crowding;
            float previousRadius = 0f;
            float previousLargest = 0f;
            float overflow = 0f;
            int start = 0;
            for (int lane = 0; start < widths.Count; lane++)
            {
                // The last lane the system may have takes everything that is left.
                bool isLastLane = lane >= lastLane;
                float radius = 0f;
                float largest = 0f;
                float biggest = 0f;
                float used = 0f;
                int next = start;
                for (; next < widths.Count; next++)
                {
                    // A body joins the lane while there is room along it and the lane, widened
                    // for it, stays within the system's reach.
                    float footprint = widths[next];
                    bool isFirst = next == start;
                    float widened = MathF.Max(largest, footprint);
                    float widenedRadius = LaneRadius(regime, tuning, shape, previousRadius, previousLargest, widened);
                    float edge = OuterEdge(tuning, shape, widenedRadius, widened);
                    bool isInReach = edge <= regime.MaxReach;
                    bool hasRoom = used + (2f * footprint) <= TwoPi * widenedRadius * fill;
                    bool fitsHere = hasRoom && isInReach;
                    bool pushesTheLaneOut = widenedRadius > radius;
                    if (!isFirst && !isLastLane && (!fitsHere || pushesTheLaneOut))
                    {
                        // Otherwise it opens the next lane, if that one stays in reach. If not,
                        // it has to stay here. A smaller body after it may still open that lane.
                        // A body that fits here but pushes this lane outward opens the next one
                        // too, when a lane pushed out that far would leave no room for another
                        // beyond it. The bodies after it would then all have to crowd in here.
                        float nextRadius = LaneRadius(regime, tuning, shape, radius, largest, footprint);
                        bool canOpenNext = OuterEdge(tuning, shape, nextRadius, footprint) <= regime.MaxReach;
                        if (canOpenNext && (!fitsHere || !LeavesALaneBeyond(regime, tuning, shape, widenedRadius, widened)))
                        {
                            break;
                        }
                    }

                    if (isInReach || isFirst)
                    {
                        // A lane sits where its first body needs it, whatever that reaches.
                        largest = widened;
                        radius = widenedRadius;
                        overflow += MathF.Max(0f, edge - regime.MaxReach);
                    }
                    else
                    {
                        // The lane can't widen for it, so it sits on the lane as that stands.
                        overflow += footprint;
                    }

                    biggest = MathF.Max(biggest, footprint);
                    used += 2f * footprint;
                }

                // One body alone always has room on its lane, however short the lane is.
                if (next - start > 1)
                {
                    overflow += MathF.Max(0f, (used - (TwoPi * radius * fill)) * 0.5f);
                }

                lanes?.Add(new Lane(start, next, radius, biggest));
                previousRadius = radius;
                previousLargest = largest;
                start = next;
            }

            return overflow;
        }

        /// <summary>
        /// True when a lane of this radius, whose biggest body takes this much room, still
        /// leaves room inside the system's reach for another lane of such bodies beyond it.
        /// </summary>
        private static bool LeavesALaneBeyond(OrbitRegime regime, SimTuning tuning, in OrbitShape shape, float radius, float largest)
        {
            float beyond = LaneRadius(regime, tuning, shape, radius, largest, largest);
            return OuterEdge(tuning, shape, beyond, largest) <= regime.MaxReach;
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
                // In a disc no lane moves for a body, the innermost included: it sits where the
                // biggest loose rock clears the player, whatever is on it. If it moved, every
                // lane beyond it would, and a bigger body could fit where a smaller one could not.
                float body = regime.KeepsLanesClear ? largest : tuning.RockMaxRadius;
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

            _sorting = bodies;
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
                    bodies.Transit[body] = MathF.Max(bodies.Transit[body], tuning.OrbitTravelGraceSeconds);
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

        /// <summary>
        /// Smallest footprint first, or biggest first for a stage whose heaviest bodies sink to
        /// the middle. Ties go by the body's fixed seed, so the order doesn't flicker.
        /// </summary>
        private int CompareFootprint(int a, int b)
        {
            int byFootprint = _footprint[a].CompareTo(_footprint[b]);
            if (byFootprint != 0)
            {
                return byFootprint * _footprintDirection;
            }

            int bySeed = _sorting.Seed[a].CompareTo(_sorting.Seed[b]);
            return bySeed != 0 ? bySeed : a.CompareTo(b);
        }

        /// <summary>By where each body is along its orbit.</summary>
        private int CompareLongitude(int a, int b)
        {
            int byLongitude = _sorting.Orbit[a].MeanLongitude.CompareTo(_sorting.Orbit[b].MeanLongitude);
            return byLongitude != 0 ? byLongitude : a.CompareTo(b);
        }

        /// <summary>One lane of the player's system: which of the sorted bodies it holds, its radius, and the biggest footprint on it.</summary>
        private readonly struct Lane
        {
            public readonly int Start;
            public readonly int End;
            public readonly float Radius;
            public readonly float Biggest;

            public Lane(int start, int end, float radius, float biggest)
            {
                Start = start;
                End = end;
                Radius = radius;
                Biggest = biggest;
            }
        }
    }
}
