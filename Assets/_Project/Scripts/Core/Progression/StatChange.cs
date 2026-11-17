using IncrementalGalaxy.Core.Stats;

namespace IncrementalGalaxy.Core.Progression
{
    /// <summary>
    /// One stat as a run starts with it now, and as it would with one more level of a skill node.
    /// </summary>
    public readonly struct StatChange
    {
        public readonly StatId Stat;

        public readonly float Now;

        /// <summary>The value with the next level bought. Equal to <see cref="Now"/> for a node at its top level.</summary>
        public readonly float Next;

        /// <summary>The value with nothing bought at all.</summary>
        public readonly float Start;

        public StatChange(StatId stat, float now, float next, float start)
        {
            Stat = stat;
            Now = now;
            Next = next;
            Start = start;
        }
    }
}
