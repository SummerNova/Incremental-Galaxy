using System;
using IncrementalGalaxy.Core.Stats;
using UnityEngine;

namespace IncrementalGalaxy.Runtime.Config
{
    /// <summary>
    /// The starting value of one stat, as stored in the game config.
    /// </summary>
    [Serializable]
    public struct StatValueEntry
    {
        [SerializeField] private StatId _stat;
        [SerializeField] private float _value;

        public StatValueEntry(StatId stat, float value)
        {
            _stat = stat;
            _value = value;
        }

        public StatId Stat => _stat;

        public float Value => _value;
    }
}
