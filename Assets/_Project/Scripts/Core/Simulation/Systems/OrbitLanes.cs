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
    ///   with systems of their own need more room, so they end up in the outer lanes.
    /// - Lane radii step out by a fixed ratio, and further when the bodies need the room.
    /// - Bodies sharing a lane aim a little above or below it, to fall back or catch up, until
    ///   the gaps between them match their sizes.
    /// Moons share one lane around their host.
    /// </summary>
    internal sealed class OrbitLanes
    {
        private const float TwoPi = 2f * MathF.PI;
        private const float MinMeanMotion = 0.0001f;
        private const float MinFootprint = 0.0001f;

        private readonly List<float> _radii = new List<float>(8);
        private readonly List<int> _sorted = new List<int>(64);
        private readonly List<int> _members = new List<int>(64);
        private readonly FootprintOrder _byFootprint = new FootprintOrder();
        private readonly LongitudeOrder _byLongitude = new LongitudeOrder();
        private float[] _footprint = new float[256];
        private float[] _target = new float[256];
        private float[] _gaps = new float[64];

        /// <summary>The radii of the lanes around the player, innermost first.</summary>
        public IReadOnlyList<float> Radii => _radii;

        /// <summary>How far the player's system reaches from its centre when at rest: the outermost lane and what sits in it.</summary>
        public float Reach { get; private set; } = 1f;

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
            AssignPlayerLanes(bodies, tuning, orbiting);
            AssignMoonLanes(bodies, tuning, moons);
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

        private void AssignPlayerLanes(BodyStore bodies, SimTuning tuning, List<int> orbiting)
        {
            _radii.Clear();
            _sorted.Clear();
            _sorted.AddRange(orbiting);
            _byFootprint.Set(bodies, _footprint);
            _sorted.Sort(_byFootprint);

            float gravity = OrbitRings.PlayerGravity(tuning);
            float previousRadius = 0f;
            float previousLargest = 0f;
            float radius = 0f;
            float largest = 0f;
            float used = 0f;
            int laneStart = 0;
            for (int s = 0; s < _sorted.Count; s++)
            {
                float footprint = _footprint[_sorted[s]];
                float widened = MathF.Max(largest, footprint);
                float widenedRadius = LaneRadius(tuning, previousRadius, previousLargest, widened);
                if (s > laneStart && used + (2f * footprint) > TwoPi * widenedRadius * tuning.OrbitLaneFill)
                {
                    // The lane is full. It is closed as it stood, and this body opens the next one.
                    _radii.Add(radius);
                    Space(bodies, tuning, _sorted, laneStart, s, _radii.Count - 1, radius, gravity);
                    previousRadius = radius;
                    previousLargest = largest;
                    laneStart = s;
                    used = 0f;
                    widened = footprint;
                    widenedRadius = LaneRadius(tuning, previousRadius, previousLargest, widened);
                }

                largest = widened;
                radius = widenedRadius;
                used += 2f * footprint;
            }

            if (_sorted.Count > laneStart)
            {
                _radii.Add(radius);
                Space(bodies, tuning, _sorted, laneStart, _sorted.Count, _radii.Count - 1, radius, gravity);
            }

            Reach = _radii.Count == 0 ? 1f : (radius * (1f + tuning.OrbitPhaseLift)) + largest;
        }

        /// <summary>
        /// A lane's radius: a fixed step out from the lane inside it, or further when the two
        /// lanes' biggest bodies would otherwise not clear each other. Each lane's bodies may
        /// sit off their lane by the spacing lift and the sway, so both are allowed for.
        /// The first lane clears the player's own surface.
        /// </summary>
        private static float LaneRadius(SimTuning tuning, float previousRadius, float previousLargest, float largest)
        {
            float play = tuning.OrbitPhaseLift + tuning.OrbitLaneSway;
            float inward = MathF.Max(1f - play, MinFootprint);
            if (previousRadius <= 0f)
            {
                return MathF.Max(tuning.OrbitFirstLane, (1f + tuning.OrbitLaneGap + largest) / inward);
            }

            float clear = ((previousRadius * (1f + play)) + previousLargest + largest + tuning.OrbitLaneGap) / inward;
            return MathF.Max(previousRadius * tuning.OrbitLaneRatio, clear);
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
        /// Sets the target orbit size of the bodies sharing a lane. Each compares the gap ahead of
        /// it and the gap behind it with what their sizes ask for. To move ahead a body has to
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
            if (_gaps.Length < count)
            {
                _gaps = new float[count * 2];
            }

            // The gap ahead of each body. The last one's is whatever is left of the circle, so
            // two bodies at the same place still see one gap of nothing and one of a full turn.
            float covered = 0f;
            for (int k = 0; k < count - 1; k++)
            {
                float gap = PositiveAngle(bodies.Orbit[_members[k + 1]].MeanLongitude - bodies.Orbit[_members[k]].MeanLongitude);
                _gaps[k] = gap;
                covered += gap;
            }

            _gaps[count - 1] = MathF.Max(0f, TwoPi - covered);

            float meanMotion = MathF.Max(KeplerOrbit.MeanMotion(gravity, radius), MinMeanMotion);
            float sharePerFootprint = TwoPi / MathF.Max(2f * totalFootprint, MinFootprint);
            for (int k = 0; k < count; k++)
            {
                int body = _members[k];
                int ahead = _members[(k + 1) % count];
                int behind = _members[(k + count - 1) % count];
                float wantedAhead = (_footprint[body] + _footprint[ahead]) * sharePerFootprint;
                float wantedBehind = (_footprint[behind] + _footprint[body]) * sharePerFootprint;
                float shift = 0.5f * ((_gaps[k] - wantedAhead) - (_gaps[(k + count - 1) % count] - wantedBehind));

                // Kepler's third law: turning faster by a share x takes an orbit smaller by two thirds of x.
                float lift = -(2f / 3f) * tuning.OrbitSpacingRate * shift / meanMotion;
                lift = MathF.Max(-tuning.OrbitPhaseLift, MathF.Min(tuning.OrbitPhaseLift, lift));
                _target[body] = radius * (1f + lift);
            }
        }

        private static float PositiveAngle(float angle)
        {
            float wrapped = angle % TwoPi;
            return wrapped < 0f ? wrapped + TwoPi : wrapped;
        }

        /// <summary>Smallest footprint first. Ties go by the body's fixed seed, so the order doesn't flicker.</summary>
        private sealed class FootprintOrder : IComparer<int>
        {
            private BodyStore _bodies;
            private float[] _footprint;

            public void Set(BodyStore bodies, float[] footprint)
            {
                _bodies = bodies;
                _footprint = footprint;
            }

            public int Compare(int a, int b)
            {
                int byFootprint = _footprint[a].CompareTo(_footprint[b]);
                if (byFootprint != 0)
                {
                    return byFootprint;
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
