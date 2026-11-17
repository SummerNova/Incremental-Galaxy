using System.Collections.Generic;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Stats;
using UnityEngine;

namespace IncrementalGalaxy.Runtime.Config
{
    /// <summary>
    /// The root of the game's balance data. It points at every stage, body type, the skill tree
    /// and the tuning, and turns them into the definition the Core rules run on.
    /// </summary>
    [CreateAssetMenu(menuName = "Incremental Galaxy/Game Config", fileName = "GameConfig")]
    public sealed class GameConfig : ScriptableObject
    {
        [Tooltip("The growth stages, in order. The player starts every run in the first one.")]
        [SerializeField] private List<StageConfig> _stages = new List<StageConfig>();

        [Tooltip("Every body type any stage can spawn.")]
        [SerializeField] private List<BodyTypeConfig> _bodyTypes = new List<BodyTypeConfig>();
        [SerializeField] private SkillTreeConfig _skillTree;
        [SerializeField] private SimTuningConfig _tuning;

        [Tooltip("When the game explains its rules during a run: how long a line stays up, how much quiet follows it, and how close or how late a thing must be to be explained.")]
        [SerializeField] private LessonTuning _lessons = new LessonTuning();

        [Tooltip("Stat values before any skill node or stage trait applies.")]
        [SerializeField] private List<StatValueEntry> _baseStats = new List<StatValueEntry>();

        public IReadOnlyList<StageConfig> Stages => _stages;

        public IReadOnlyList<BodyTypeConfig> BodyTypes => _bodyTypes;

        public GameDefinition BuildDefinition()
        {
            BodyTypeDef[] bodyTypes = new BodyTypeDef[_bodyTypes.Count];
            for (int i = 0; i < bodyTypes.Length; i++)
            {
                bodyTypes[i] = _bodyTypes[i].ToDefinition();
            }

            StageDef[] stages = new StageDef[_stages.Count];
            for (int i = 0; i < stages.Length; i++)
            {
                stages[i] = _stages[i].ToDefinition(_bodyTypes);
            }

            Dictionary<StatId, float> baseStats = new Dictionary<StatId, float>(_baseStats.Count);
            foreach (StatValueEntry entry in _baseStats)
            {
                baseStats[entry.Stat] = entry.Value;
            }

            return new GameDefinition
            {
                Stages = stages,
                BodyTypes = bodyTypes,
                Tree = _skillTree != null ? _skillTree.ToDefinition() : new SkillTreeDef(new SkillNodeDef[0]),
                Tuning = _tuning != null ? _tuning.Tuning : new SimTuning(),
                Lessons = _lessons ?? new LessonTuning(),
                BaseStats = baseStats,
            };
        }

#if UNITY_EDITOR
        internal void Configure(List<StageConfig> stages, List<BodyTypeConfig> bodyTypes, SkillTreeConfig skillTree, SimTuningConfig tuning, LessonTuning lessons, List<StatValueEntry> baseStats)
        {
            _stages = stages;
            _bodyTypes = bodyTypes;
            _skillTree = skillTree;
            _tuning = tuning;
            _lessons = lessons;
            _baseStats = baseStats;
        }
#endif
    }
}
