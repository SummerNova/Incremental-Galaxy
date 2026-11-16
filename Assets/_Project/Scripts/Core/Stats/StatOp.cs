namespace IncrementalGalaxy.Core.Stats
{
    /// <summary>
    /// How a modifier changes a stat.
    /// </summary>
    public enum StatOp
    {
        /// <summary>Adds the value to the base.</summary>
        Add = 0,

        /// <summary>Multiplies by (1 + value). A value of 0.25 means +25%, and -0.2 means -20%.</summary>
        Multiply = 1,
    }
}
