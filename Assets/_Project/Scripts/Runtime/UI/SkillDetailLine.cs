namespace IncrementalGalaxy.Runtime.UI
{
    /// <summary>
    /// One number on the skill tree's detail card: what it is, what it is now, and what the
    /// next level makes it.
    /// </summary>
    public readonly struct SkillDetailLine
    {
        public readonly string Label;

        public readonly string Now;

        /// <summary>The value after the next level, or nothing when there is no next level.</summary>
        public readonly string Next;

        public SkillDetailLine(string label, string now, string next)
        {
            Label = label;
            Now = now;
            Next = next;
        }
    }
}
