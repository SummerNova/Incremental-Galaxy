using System;
using System.Collections.Generic;
using IncrementalGalaxy.Core.Stats;

namespace IncrementalGalaxy.Core.Definitions
{
    /// <summary>
    /// Everything the game's rules are tuned by, gathered from the config assets.
    /// </summary>
    public sealed class GameDefinition
    {
        public IReadOnlyList<StageDef> Stages { get; init; } = Array.Empty<StageDef>();

        public IReadOnlyList<BodyTypeDef> BodyTypes { get; init; } = Array.Empty<BodyTypeDef>();

        public SkillTreeDef Tree { get; init; } = new SkillTreeDef(Array.Empty<SkillNodeDef>());

        public SimTuning Tuning { get; init; } = new SimTuning();

        /// <summary>When the game explains its rules during a run.</summary>
        public LessonTuning Lessons { get; init; } = new LessonTuning();

        /// <summary>Stat values before any skill node or stage trait applies.</summary>
        public IReadOnlyDictionary<StatId, float> BaseStats { get; init; } = new Dictionary<StatId, float>();

        /// <summary>A fresh stat block holding only the base values.</summary>
        public StatBlock CreateBaseStats()
        {
            StatBlock block = new StatBlock();
            foreach (KeyValuePair<StatId, float> pair in BaseStats)
            {
                block.SetBase(pair.Key, pair.Value);
            }

            return block;
        }
    }
}
