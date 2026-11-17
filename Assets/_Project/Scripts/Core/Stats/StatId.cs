namespace IncrementalGalaxy.Core.Stats
{
    /// <summary>
    /// Every number the skill tree and the growth stages can change.
    /// Distances are in player radii, because the simulation keeps the player at radius 1.
    /// The values are saved by name in config assets, so add new ones at the end.
    /// </summary>
    public enum StatId
    {
        /// <summary>Top speed, in radii per second.</summary>
        MoveSpeed = 0,

        /// <summary>How far the player's pull reaches, in radii from the centre.</summary>
        GravityReach = 1,

        /// <summary>Pull strength at the player's surface, in radii per second squared.</summary>
        GravityPull = 2,

        /// <summary>Multiplier on the mass gained from absorbing.</summary>
        MassGain = 3,

        /// <summary>The largest body the player can absorb, as a fraction of its own radius.</summary>
        AbsorbRatio = 4,

        /// <summary>How many bodies can orbit the player at once.</summary>
        OrbitSlots = 5,

        /// <summary>Multiplier on stardust earned from orbiting bodies.</summary>
        OrbitIncome = 6,

        /// <summary>
        /// How far the player's pull reaches when it wins a moon back from a rival or bigger body,
        /// as a multiplier on the distance. It took the place of the slingshot's income.
        /// </summary>
        RecallReach = 7,

        /// <summary>Seconds on the clock when a run starts.</summary>
        RunDuration = 8,

        /// <summary>Seconds restored each time the player evolves.</summary>
        EvolveTimeBonus = 9,

        /// <summary>Multiplier on the growth a stage needs, counted in doublings of mass. Lower is easier.</summary>
        EvolveEffort = 10,

        /// <summary>Multiplier on how much matter fills space.</summary>
        MatterDensity = 11,

        /// <summary>Chance, from 0 to 1, that a spawned body is a rich variant.</summary>
        RichMatterChance = 12,

        /// <summary>Seconds the clock loses when a bigger body hits the player.</summary>
        ImpactTimeLoss = 13,

        /// <summary>Multiplier on all stardust earned.</summary>
        StardustGain = 14,

        /// <summary>Seconds between dashes.</summary>
        DashCooldown = 15,

        /// <summary>Seconds between gravity surges.</summary>
        SurgeCooldown = 16,

        /// <summary>How long a gravity surge lasts, in seconds.</summary>
        SurgeDuration = 17,

        /// <summary>Seconds between shockwaves.</summary>
        ShockwaveCooldown = 18,

        /// <summary>How far a shockwave reaches, in radii.</summary>
        ShockwaveRadius = 19,

        /// <summary>Hits from bigger bodies the player survives per run.</summary>
        ShieldCharges = 20,

        /// <summary>Seconds a comet adds to the clock when absorbed.</summary>
        CometTimeBonus = 21,

        /// <summary>Multiplier on the pull bigger bodies have on the player. Lower is safer.</summary>
        HazardPull = 22,

        /// <summary>
        /// How deep the player's systems can nest. At 0 only the player holds bodies. At 1 a body
        /// in its orbit can hold moons of its own, at 2 those moons can too.
        /// </summary>
        MoonDepth = 23,

        /// <summary>
        /// Stardust paid when the player's own impact breaks pieces off a rival: seconds of a standard
        /// orbiter's income for every one of the player's own areas broken off.
        /// </summary>
        SalvageSeconds = 24,

        /// <summary>Seconds restored at each evolution for every body in the player's orbit.</summary>
        EvolveTimePerOrbiter = 25,
    }
}
