using System;
using IncrementalGalaxy.Core.Stats;
using UnityEngine;

namespace IncrementalGalaxy.Runtime.Config
{
    /// <summary>
    /// One stat change, as stored in a config asset.
    /// </summary>
    [Serializable]
    public struct StatModifierEntry
    {
        [SerializeField] private StatId _stat;
        [SerializeField] private StatOp _op;

        [Tooltip("Add: the amount added per level. Multiply: 0.25 means +25% per level, -0.1 means -10%.")]
        [SerializeField] private float _value;

        public StatModifierEntry(StatId stat, StatOp op, float value)
        {
            _stat = stat;
            _op = op;
            _value = value;
        }

        public StatModifier ToModifier()
        {
            return new StatModifier(_stat, _op, _value);
        }
    }
}
