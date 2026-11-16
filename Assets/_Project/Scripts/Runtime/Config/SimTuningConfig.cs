using IncrementalGalaxy.Core.Definitions;
using UnityEngine;

namespace IncrementalGalaxy.Runtime.Config
{
    /// <summary>
    /// Holds the simulation's tuning values as an asset. Edits made in the inspector during
    /// play mode take effect at once, which makes it the place to tune the feel.
    /// </summary>
    [CreateAssetMenu(menuName = "Incremental Galaxy/Sim Tuning", fileName = "SimTuning")]
    public sealed class SimTuningConfig : ScriptableObject
    {
        [SerializeField] private SimTuning _tuning = new SimTuning();

        public SimTuning Tuning => _tuning;

#if UNITY_EDITOR
        internal void Configure(SimTuning tuning)
        {
            _tuning = tuning;
        }
#endif
    }
}
