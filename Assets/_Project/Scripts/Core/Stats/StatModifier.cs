namespace IncrementalGalaxy.Core.Stats
{
    /// <summary>
    /// One change to one stat. Skill nodes apply theirs once per level.
    /// </summary>
    public readonly struct StatModifier
    {
        public readonly StatId Stat;
        public readonly StatOp Op;
        public readonly float Value;

        public StatModifier(StatId stat, StatOp op, float value)
        {
            Stat = stat;
            Op = op;
            Value = value;
        }
    }
}
