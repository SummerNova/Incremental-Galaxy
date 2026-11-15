using System.Collections.Generic;

namespace IncrementalGalaxy.Core.Stats
{
    /// <summary>
    /// The features a player has unlocked.
    /// </summary>
    public sealed class FeatureSet
    {
        private readonly HashSet<FeatureId> _unlocked = new HashSet<FeatureId>();

        public void Unlock(FeatureId feature)
        {
            if (feature != FeatureId.None)
            {
                _unlocked.Add(feature);
            }
        }

        public bool Has(FeatureId feature)
        {
            return _unlocked.Contains(feature);
        }
    }
}
