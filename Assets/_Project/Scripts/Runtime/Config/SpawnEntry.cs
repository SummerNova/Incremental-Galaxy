using System;
using IncrementalGalaxy.Core.Definitions;
using UnityEngine;

namespace IncrementalGalaxy.Runtime.Config
{
    /// <summary>
    /// One line of a stage's spawn table, as stored in a config asset.
    /// </summary>
    [Serializable]
    public struct SpawnEntry
    {
        [SerializeField] private BodyTypeConfig _type;
        [SerializeField] private SpawnCategory _category;

        [Tooltip("Relative chance among entries of the same category.")]
        [SerializeField] private float _weight;

        public SpawnEntry(BodyTypeConfig type, SpawnCategory category, float weight = 1f)
        {
            _type = type;
            _category = category;
            _weight = weight;
        }

        public BodyTypeConfig Type => _type;

        public SpawnCategory Category => _category;

        public float Weight => _weight;
    }
}
