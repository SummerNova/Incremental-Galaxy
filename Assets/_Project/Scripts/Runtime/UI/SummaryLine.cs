using System;

namespace IncrementalGalaxy.Runtime.UI
{
    /// <summary>
    /// One row of the run summary: a label and a number that counts up to its value.
    /// </summary>
    public readonly struct SummaryLine
    {
        public readonly string Label;
        public readonly double Value;
        public readonly Func<double, string> Format;

        public SummaryLine(string label, double value, Func<double, string> format)
        {
            Label = label;
            Value = value;
            Format = format;
        }
    }
}
