namespace IncrementalGalaxy.Core.Definitions
{
    /// <summary>
    /// The simulation's tuning values that the skill tree doesn't change.
    /// Distances are in player radii and times in seconds. All of it is placeholder balance.
    /// </summary>
    public sealed class SimTuning
    {
        // ---- Player movement
        /// <summary>How fast the player loses speed. Higher feels tighter.</summary>
        public float MoveDrag { get; init; } = 8f;

        // ---- The player's pull
        /// <summary>How fast pulled bodies lose their sideways speed, so they fall in rather than slingshot.</summary>
        public float FieldDrag { get; init; } = 2.2f;

        /// <summary>Shape of the pull's falloff with distance. 1 is linear, and higher is weaker at the edge.</summary>
        public float PullFalloffPower { get; init; } = 1.5f;

        /// <summary>The least pull, as a fraction, that a body too big to absorb still feels.</summary>
        public float HeavyPullFloor { get; init; } = 0.12f;

        // ---- Size rules
        /// <summary>How deep, as a fraction of its radius, a body must sink into the player to be absorbed.</summary>
        public float AbsorbContactDepth { get; init; } = 0.4f;

        /// <summary>The smallest body, as a fraction of the player's radius, that can be captured into orbit.</summary>
        public float CaptureMinRatio { get; init; } = 0.17f;

        /// <summary>Bodies at least this many times the player's radius are lethal.</summary>
        public float HazardMinRatio { get; init; } = 1.25f;

        /// <summary>Bodies smaller than this are removed, as they are too small to see.</summary>
        public float MinBodyRadius { get; init; } = 0.035f;

        /// <summary>How long a body takes to sink into the player once absorbed.</summary>
        public float AbsorbAnimationTime { get; init; } = 0.14f;

        // ---- Orbits
        public float FirstRingRadius { get; init; } = 1.9f;

        public float RingSpacing { get; init; } = 0.62f;

        /// <summary>Arc length each orbiting body takes up on its ring.</summary>
        public float SlotArc { get; init; } = 1.05f;

        /// <summary>Angular speed on the first ring, in radians per second. Outer rings turn slower.</summary>
        public float OrbitAngularSpeed { get; init; } = 1.7f;

        /// <summary>How fast a captured body settles onto its ring.</summary>
        public float OrbitSettleRate { get; init; } = 5f;

        /// <summary>How far outside the first ring a body can be and still get captured.</summary>
        public float CaptureMargin { get; init; } = 0.35f;

        // ---- Economy
        /// <summary>Stardust per second from a standard orbiting body at the start of a run.</summary>
        public float BaseOrbitValue { get; init; } = 1f;

        /// <summary>The relative mass of a "standard" orbiting body.</summary>
        public float ReferenceOrbitMass { get; init; } = 0.1f;

        /// <summary>Income grows with the player's mass raised to this power.</summary>
        public float EconomyExponent { get; init; } = 0.45f;

        /// <summary>Stardust per second, in standard-orbiter units, for orbiting a bigger body.</summary>
        public float SlingshotValue { get; init; } = 2.5f;

        /// <summary>
        /// The player earns from a bigger body while the gap between their surfaces is at least this.
        /// It keeps the earning band clear of the lethal contact distance.
        /// </summary>
        public float SlingshotGapMin { get; init; } = 0.35f;

        /// <summary>The widest gap between the surfaces at which the player still earns.</summary>
        public float SlingshotGapMax { get; init; } = 3.6f;

        /// <summary>How much more the inner edge of the band pays than the outer edge.</summary>
        public float SlingshotClosenessBonus { get; init; } = 1.5f;

        // ---- Bigger bodies
        /// <summary>Pull on the player at a bigger body's surface.</summary>
        public float HazardSurfaceGravity { get; init; } = 15f;

        /// <summary>How far a bigger body's pull reaches, in its own radii.</summary>
        public float HazardInfluence { get; init; } = 5f;

        public float HazardSpeedMin { get; init; } = 0.25f;

        public float HazardSpeedMax { get; init; } = 1.0f;

        // ---- Rivals
        /// <summary>Impact speed needed to break pieces off a rival.</summary>
        public float ShatterSpeed { get; init; } = 2.4f;

        /// <summary>Impact speed at which two big bodies knock pieces off each other.</summary>
        public float LargeBodyShatterSpeed { get; init; } = 0.9f;

        /// <summary>The least speed the player bounces away with after hitting something it survives.</summary>
        public float MinBounceSpeed { get; init; } = 5f;

        /// <summary>A new body must earn this many times the weakest orbiting one to replace it.</summary>
        public float OrbitReplaceMargin { get; init; } = 1.2f;

        /// <summary>Fraction of its mass a rival loses per hit.</summary>
        public float ChipFraction { get; init; } = 0.4f;

        public int ChipFragments { get; init; } = 4;

        /// <summary>How bouncy collisions are. 0 is a dead stop and 1 is a perfect bounce.</summary>
        public float Restitution { get; init; } = 0.55f;

        public float FragmentSpeed { get; init; } = 3.2f;

        // ---- Abilities
        public float DashSpeed { get; init; } = 26f;

        public float DashDuration { get; init; } = 0.16f;

        public float SurgeReachMultiplier { get; init; } = 2.6f;

        public float SurgePullMultiplier { get; init; } = 3.5f;

        public float SurgeHalfAngleDegrees { get; init; } = 34f;

        public float ShockwavePush { get; init; } = 10f;

        public float EvolveInvulnerability { get; init; } = 1.6f;

        /// <summary>Seconds of safety after a bigger body hits the player.</summary>
        public float HitInvulnerability { get; init; } = 1.5f;

        // ---- Run clock and evolving
        /// <summary>No run lasts longer than this, however much time is added.</summary>
        public float MaxRunSeconds { get; init; } = 300f;

        /// <summary>Stardust paid on every evolution, in seconds of a standard orbiter's income.</summary>
        public float EvolveStardustSeconds { get; init; } = 8f;

        // ---- Spawning
        /// <summary>Bodies appear no closer than this, which is just outside the view.</summary>
        public float SpawnInnerRadius { get; init; } = 19.5f;

        public float SpawnOuterRadius { get; init; } = 28f;

        public float DespawnRadius { get; init; } = 34f;

        /// <summary>Nothing dangerous starts a run closer than this.</summary>
        public float SafeRadius { get; init; } = 6f;

        public int DustCount { get; init; } = 190;

        public int RockCount { get; init; } = 46;

        public float DustMinRadius { get; init; } = 0.06f;

        public float DustMaxRadius { get; init; } = 0.15f;

        public float RockMinRadius { get; init; } = 0.2f;

        public float RockMaxRadius { get; init; } = 0.55f;

        public float RivalMinRadius { get; init; } = 0.75f;

        public float RivalMaxRadius { get; init; } = 1.15f;

        public float HazardMinRadius { get; init; } = 1.6f;

        public float HazardMaxRadius { get; init; } = 3.4f;

        public float DriftSpeedMax { get; init; } = 0.9f;

        public float SpawnInterval { get; init; } = 0.2f;

        public int MaxBodies { get; init; } = 4096;

        public float CometInterval { get; init; } = 13f;

        public float CometSpeed { get; init; } = 8.5f;

        public float CometRadius { get; init; } = 0.32f;
    }
}
