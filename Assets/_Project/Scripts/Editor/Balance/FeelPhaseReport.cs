using System;
using System.Collections.Generic;
using System.Globalization;

namespace IncrementalGalaxy.Editor.Balance
{
    /// <summary>
    /// What the player's orbit did during one stretch of a probed run, such as resting or
    /// weaving. Distances are in player radii. The geometry numbers only look at bodies that
    /// orbit the player directly.
    /// </summary>
    public sealed class FeelPhaseReport
    {
        private readonly Dictionary<float, Track> _tracks = new Dictionary<float, Track>();
        private int _samples;
        private int _bodySamples;
        private int _outside;
        private int _overlapping;
        private double _distanceSum;
        private double _reachShareSum;
        private double _lopsidedSum;

        public FeelPhaseReport(string name)
        {
            Name = name;
        }

        public string Name { get; }

        public float Seconds { get; set; }

        /// <summary>Bodies the player owned, moons of moons included, when the phase began and ended.</summary>
        public int OwnedAtStart { get; set; }

        public int OwnedAtEnd { get; set; }

        /// <summary>Bodies captured during the phase, by the player or by one of its moons.</summary>
        public int Gained { get; set; }

        /// <summary>Times a bigger body hit the player.</summary>
        public int Hits { get; set; }

        /// <summary>Bodies a rival or bigger body took from the player during the phase, carried off or knocked loose.</summary>
        public int Taken { get; set; }

        /// <summary>Taken bodies the player won back during the phase.</summary>
        public int WonBack { get; set; }

        /// <summary>The furthest any orbiting body's far edge got from the player.</summary>
        public float MaxReach { get; private set; }

        /// <summary>Owned bodies that went missing: merged, absorbed, stolen, destroyed or escaped.</summary>
        public int Lost => Math.Max(0, OwnedAtStart + Gained - OwnedAtEnd);

        public float MeanDistance => _bodySamples == 0 ? 0f : (float)(_distanceSum / _bodySamples);

        /// <summary>Share of body samples that were partly or fully outside the camera's view.</summary>
        public float OutsideViewShare => _bodySamples == 0 ? 0f : (float)_outside / _bodySamples;

        /// <summary>How far the orbit reaches, as a share of the view's half height. Above 1, it leaves the screen.</summary>
        public float ReachShare => _samples == 0 ? 0f : (float)(_reachShareSum / _samples);

        /// <summary>Share of body samples in which the body overlapped another orbiting body.</summary>
        public float OverlapShare => _bodySamples == 0 ? 0f : (float)_overlapping / _bodySamples;

        /// <summary>0 when the bodies surround the player evenly, 1 when they all sit on one side.</summary>
        public float Lopsidedness => _samples == 0 ? 0f : (float)(_lopsidedSum / _samples);

        /// <summary>
        /// How much a body's distance from the player swings, as a share of its mean distance,
        /// averaged over the bodies that stayed long enough to judge. 0 is a perfect circle.
        /// </summary>
        public float RadialSwing
        {
            get
            {
                double sum = 0d;
                int count = 0;
                foreach (Track track in _tracks.Values)
                {
                    if (track.Samples < Track.MinSamples)
                    {
                        continue;
                    }

                    double mean = track.DistanceSum / track.Samples;
                    double variance = Math.Max(0d, (track.DistanceSquaredSum / track.Samples) - (mean * mean));
                    sum += Math.Sqrt(variance) / Math.Max(mean, 0.0001d);
                    count++;
                }

                return count == 0 ? 0f : (float)(sum / count);
            }
        }

        /// <summary>Mean number of times a body went round the player during the phase.</summary>
        public float Turns
        {
            get
            {
                double sum = 0d;
                int count = 0;
                foreach (Track track in _tracks.Values)
                {
                    if (track.Samples < Track.MinSamples)
                    {
                        continue;
                    }

                    sum += Math.Abs(track.Turned) / (2d * Math.PI);
                    count++;
                }

                return count == 0 ? 0f : (float)(sum / count);
            }
        }

        /// <summary>Adds one body's place in one sample. "id" must stay the same for a body across samples.</summary>
        public void AddBody(float id, float distance, float angle, float radius, bool isOutsideView, bool isOverlapping)
        {
            if (!_tracks.TryGetValue(id, out Track track))
            {
                track = new Track { LastAngle = angle };
                _tracks[id] = track;
            }

            double turn = angle - track.LastAngle;
            if (turn > Math.PI)
            {
                turn -= 2d * Math.PI;
            }
            else if (turn < -Math.PI)
            {
                turn += 2d * Math.PI;
            }

            track.Turned += turn;
            track.LastAngle = angle;
            track.Samples++;
            track.DistanceSum += distance;
            track.DistanceSquaredSum += (double)distance * distance;

            _bodySamples++;
            _distanceSum += distance;
            MaxReach = Math.Max(MaxReach, distance + radius);
            if (isOutsideView)
            {
                _outside++;
            }

            if (isOverlapping)
            {
                _overlapping++;
            }
        }

        /// <summary>Closes one sample of the whole orbit.</summary>
        public void AddSample(float reach, float viewHalfHeight, float lopsidedness)
        {
            _samples++;
            _reachShareSum += reach / Math.Max(viewHalfHeight, 0.0001f);
            _lopsidedSum += lopsidedness;
        }

        public string Line()
        {
            return string.Format(
                CultureInfo.InvariantCulture,
                "  {0,-8} {1,5:0.0}s  owned {2,3}->{3,-3} +{4,-3} -{5,-3} taken {15,-3} back {16,-3} hits {6,-2} dist {7,4:0.0} reach {8,5:0.0}  of view {9,4:0.00}  outside {10,4:0%}  swing {11,4:0.00}  overlap {12,4:0%}  lopsided {13,4:0.00}  turns {14,4:0.0}",
                Name,
                Seconds,
                OwnedAtStart,
                OwnedAtEnd,
                Gained,
                Lost,
                Hits,
                MeanDistance,
                MaxReach,
                ReachShare,
                OutsideViewShare,
                RadialSwing,
                OverlapShare,
                Lopsidedness,
                Turns,
                Taken,
                WonBack);
        }

        private sealed class Track
        {
            /// <summary>A body seen fewer times than this left too soon to say how its orbit behaved.</summary>
            public const int MinSamples = 10;

            public int Samples { get; set; }

            public double DistanceSum { get; set; }

            public double DistanceSquaredSum { get; set; }

            public double LastAngle { get; set; }

            public double Turned { get; set; }
        }
    }
}
