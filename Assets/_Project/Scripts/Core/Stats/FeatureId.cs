namespace IncrementalGalaxy.Core.Stats
{
    /// <summary>
    /// Things a skill node switches on, as opposed to numbers it changes.
    /// The values are saved by name in config assets, so add new ones at the end.
    /// </summary>
    public enum FeatureId
    {
        None = 0,

        /// <summary>The dash ability.</summary>
        Dash = 1,

        /// <summary>The gravity surge ability.</summary>
        Surge = 2,

        /// <summary>The shockwave ability.</summary>
        Shockwave = 3,

        /// <summary>Comets fly through space and add time when absorbed.</summary>
        Comets = 4,

        /// <summary>A full orbit swaps its least valuable body for a better one.</summary>
        OrbitUpgrade = 5,
    }
}
