using System;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using IncrementalGalaxy.Core.Simulation;

namespace IncrementalGalaxy.Editor.Balance
{
    /// <summary>
    /// Times every part of a run's simulation steps, and reports the average per step. It shows
    /// which system a slow step spends its time in.
    /// </summary>
    public sealed class StepTimer : IStepProfiler
    {
        private static readonly StepPart[] Parts = (StepPart[])Enum.GetValues(typeof(StepPart));

        private readonly long[] _ticks = new long[Parts.Length];
        private long _lastMark;
        private long _bodies;

        /// <summary>How many steps have been timed.</summary>
        public int Steps { get; private set; }

        /// <summary>The average time one step took, in milliseconds.</summary>
        public double MillisecondsPerStep
        {
            get
            {
                long total = 0L;
                foreach (long ticks in _ticks)
                {
                    total += ticks;
                }

                return Milliseconds(total);
            }
        }

        public void BeginStep()
        {
            Steps++;
            _lastMark = Stopwatch.GetTimestamp();
        }

        public void EndPart(StepPart part)
        {
            long now = Stopwatch.GetTimestamp();
            _ticks[(int)part] += now - _lastMark;
            _lastMark = now;
        }

        /// <summary>Adds the number of bodies alive after a step, for the average the report shows.</summary>
        public void CountBodies(int bodies)
        {
            _bodies += bodies;
        }

        /// <summary>One line with the total, then one line per part, slowest first.</summary>
        public string Report(string name)
        {
            StepPart[] order = (StepPart[])Parts.Clone();
            long[] ticks = (long[])_ticks.Clone();
            Array.Sort(ticks, order);
            Array.Reverse(ticks);
            Array.Reverse(order);

            StringBuilder text = new StringBuilder();
            long averageBodies = Steps > 0 ? _bodies / Steps : 0L;
            text.AppendLine(string.Format(
                CultureInfo.InvariantCulture,
                "{0}: {1:0.000} ms a step over {2} steps, {3} bodies on average",
                name,
                MillisecondsPerStep,
                Steps,
                averageBodies));
            for (int i = 0; i < order.Length; i++)
            {
                text.AppendLine(string.Format(CultureInfo.InvariantCulture, "  {0,-16} {1,7:0.000} ms", order[i], Milliseconds(ticks[i])));
            }

            return text.ToString();
        }

        private double Milliseconds(long ticks)
        {
            return Steps > 0 ? ticks * 1000d / Stopwatch.Frequency / Steps : 0d;
        }
    }
}
