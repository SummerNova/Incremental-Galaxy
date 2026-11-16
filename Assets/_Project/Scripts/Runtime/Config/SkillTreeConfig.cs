using System.Collections.Generic;
using IncrementalGalaxy.Core.Definitions;
using UnityEngine;

namespace IncrementalGalaxy.Runtime.Config
{
    /// <summary>
    /// The whole skill tree as one asset.
    /// </summary>
    [CreateAssetMenu(menuName = "Incremental Galaxy/Skill Tree", fileName = "SkillTree")]
    public sealed class SkillTreeConfig : ScriptableObject
    {
        [SerializeField] private List<SkillNodeEntry> _nodes = new List<SkillNodeEntry>();

        public SkillTreeDef ToDefinition()
        {
            List<SkillNodeDef> nodes = new List<SkillNodeDef>(_nodes.Count);
            foreach (SkillNodeEntry entry in _nodes)
            {
                nodes.Add(entry.ToDefinition());
            }

            return new SkillTreeDef(nodes);
        }

#if UNITY_EDITOR
        internal void Configure(IEnumerable<SkillNodeDef> nodes)
        {
            _nodes = new List<SkillNodeEntry>();
            foreach (SkillNodeDef node in nodes)
            {
                _nodes.Add(SkillNodeEntry.From(node));
            }
        }
#endif
    }
}
