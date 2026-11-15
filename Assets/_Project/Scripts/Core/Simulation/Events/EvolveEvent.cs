namespace IncrementalGalaxy.Core.Simulation.Events
{
    /// <summary>
    /// The player evolved into a new growth stage.
    /// </summary>
    public readonly struct EvolveEvent
    {
        /// <summary>Index of the stage the player is now in.</summary>
        public readonly int Stage;

        /// <summary>Seconds added to the clock.</summary>
        public readonly float TimeBonus;

        /// <summary>Stardust paid for evolving.</summary>
        public readonly double Stardust;

        /// <summary>Elements awarded. Zero unless this is the first time the player ever reached the stage.</summary>
        public readonly double Elements;

        /// <summary>True the first time the player ever reaches this stage, in any run.</summary>
        public readonly bool IsDiscovery;

        public EvolveEvent(int stage, float timeBonus, double stardust, double elements, bool isDiscovery)
        {
            Stage = stage;
            TimeBonus = timeBonus;
            Stardust = stardust;
            Elements = elements;
            IsDiscovery = isDiscovery;
        }
    }
}
