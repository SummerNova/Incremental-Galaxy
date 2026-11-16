using System;
using System.Collections.Generic;

namespace IncrementalGalaxy.Core.Definitions
{
    /// <summary>
    /// All the skill nodes, with lookup by id.
    /// </summary>
    public sealed class SkillTreeDef
    {
        private readonly List<SkillNodeDef> _nodes;
        private readonly Dictionary<string, SkillNodeDef> _byId;

        public SkillTreeDef(IEnumerable<SkillNodeDef> nodes)
        {
            if (nodes == null)
            {
                throw new ArgumentNullException(nameof(nodes));
            }

            _nodes = new List<SkillNodeDef>(nodes);
            _byId = new Dictionary<string, SkillNodeDef>(_nodes.Count, StringComparer.Ordinal);
            foreach (SkillNodeDef node in _nodes)
            {
                // Duplicate ids are reported by the definition validator, so the first one wins here.
                if (!_byId.ContainsKey(node.Id))
                {
                    _byId.Add(node.Id, node);
                }
            }
        }

        public IReadOnlyList<SkillNodeDef> Nodes => _nodes;

        public bool TryGet(string id, out SkillNodeDef node)
        {
            return _byId.TryGetValue(id ?? string.Empty, out node);
        }
    }
}
