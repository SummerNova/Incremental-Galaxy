using System;

namespace IncrementalGalaxy.Core.Definitions
{
    /// <summary>
    /// The simulation's tuning values that the skill tree doesn't change.
    /// Distances are in player radii and times in seconds. All of it is placeholder balance.
    /// A plain data object with public fields, so a config asset can hold it and the inspector can edit it.
    /// </summary>
    [Serializable]
    public sealed class SimTuning
    {
        // ---- Player movement
        /// <summary>How fast the player loses speed. Higher feels tighter.</summary>
        public float MoveDrag = 8f;

        // ---- The player's pull
        /// <summary>How fast pulled bodies lose their sideways speed, so they fall in rather than slingshot.</summary>
        public float FieldDrag = 2.2f;

        /// <summary>Shape of the pull's falloff with distance. 1 is linear, and higher is weaker at the edge.</summary>
        public float PullFalloffPower = 1.5f;

        /// <summary>The least pull, as a fraction, that a body too big to absorb still feels.</summary>
        public float HeavyPullFloor = 0.12f;

        // ---- Size rules
        /// <summary>How deep, as a fraction of its radius, a body must sink into the player to be absorbed.</summary>
        public float AbsorbContactDepth = 0.4f;

        /// <summary>The smallest body, as a fraction of the player's radius, that can be captured into orbit.</summary>
        public float CaptureMinRatio = 0.17f;

        /// <summary>Bodies at least this many times the player's radius are lethal.</summary>
        public float HazardMinRatio = 1.25f;

        /// <summary>Bodies smaller than this are removed, as they are too small to see.</summary>
        public float MinBodyRadius = 0.035f;

        /// <summary>How long a body takes to sink into the player once absorbed.</summary>
        public float AbsorbAnimationTime = 0.14f;

        // ---- Mass damage
        // DESIGN-TBD: which sizes are safe to absorb by touch, how much a risky touch costs, how much
        // mass a hit by a bigger body costs, and what an orbiting body can absorb.

        /// <summary>
        /// Food up to this size, in player radii, is safe: the player's pull takes it in without a
        /// touch, and touching it costs nothing. Bigger food still absorbs on touch, but chips mass off.
        /// </summary>
        public float SafeAbsorbRatio = 0.35f;

        /// <summary>Safe food this close to the player's centre is absorbed without touching it.</summary>
        public float PassiveAbsorbReach = 1.5f;

        /// <summary>
        /// Absorbing a body at the absorb limit by touch breaks off this share of the mass it gave.
        /// The share falls to nothing at the safe size.
        /// </summary>
        public float TouchDamageShare = 0.5f;

        /// <summary>
        /// A hit by a bigger body breaks this much mass off the pair, split so that the bigger of the
        /// two loses the smaller share of its own mass.
        /// </summary>
        public float HitMassLoss = 0.15f;

        /// <summary>A body in orbit absorbs free bodies up to this fraction of its own radius, for the player.</summary>
        public float OrbiterAbsorbRatio = 0.6f;

        /// <summary>Seconds before mass broken off the player can be pulled back in, so the loss is felt.</summary>
        public float EjectGraceSeconds = 1f;

        // ---- Orbits
        public float FirstRingRadius = 1.9f;

        public float RingSpacing = 0.62f;

        /// <summary>Arc length each orbiting body takes up on its ring.</summary>
        public float SlotArc = 1.05f;

        /// <summary>Angular speed on the first ring, in radians per second. Outer rings turn slower.</summary>
        public float OrbitAngularSpeed = 1.7f;

        /// <summary>How fast a captured body settles onto its ring.</summary>
        public float OrbitSettleRate = 5f;

        /// <summary>How far outside the first ring a body can be and still get captured.</summary>
        public float CaptureMargin = 0.35f;

        // ---- Economy
        /// <summary>Stardust per second from a standard orbiting body at the start of a run.</summary>
        public float BaseOrbitValue = 1f;

        /// <summary>The relative mass of a "standard" orbiting body.</summary>
        public float ReferenceOrbitMass = 0.1f;

        /// <summary>
        /// Income multiplies by this much over each growth stage. It rises smoothly as the player
        /// grows through a stage, so getting bigger always pays at once.
        /// </summary>
        public float IncomePerStage = 3f;

        /// <summary>Stardust per second, in standard-orbiter units, for orbiting a bigger body.</summary>
        public float SlingshotValue = 0.6f;

        /// <summary>
        /// While the player holds an orbit around a bigger body, its own orbiting bodies pay this
        /// much more, as a share of their income. It keeps the risk worth taking at every stage,
        /// because it grows with the orbit the player has built.
        /// </summary>
        public float SlingshotOrbitShare = 0.25f;

        /// <summary>
        /// The player earns from a bigger body while the gap between their surfaces is at least this.
        /// It keeps the earning band clear of the lethal contact distance.
        /// </summary>
        public float SlingshotGapMin = 0.35f;

        /// <summary>The widest gap between the surfaces at which the player still earns.</summary>
        public float SlingshotGapMax = 3.6f;

        /// <summary>How much more the inner edge of the band pays than the outer edge.</summary>
        public float SlingshotClosenessBonus = 1.5f;

        // ---- Bigger bodies
        /// <summary>Pull on the player at a bigger body's surface.</summary>
        public float HazardSurfaceGravity = 15f;

        /// <summary>How far a bigger body's pull reaches, in its own radii.</summary>
        public float HazardInfluence = 5f;

        public float HazardSpeedMin = 0.25f;

        public float HazardSpeedMax = 1.0f;

        // ---- Rivals
        /// <summary>Impact speed needed to break pieces off a rival.</summary>
        public float ShatterSpeed = 2.4f;

        /// <summary>Impact speed at which two big bodies knock pieces off each other.</summary>
        public float LargeBodyShatterSpeed = 0.9f;

        /// <summary>The least speed the player bounces away with after hitting something it survives.</summary>
        public float MinBounceSpeed = 5f;

        /// <summary>A new body must earn this many times the weakest orbiting one to replace it.</summary>
        public float OrbitReplaceMargin = 1.2f;

        /// <summary>Fraction of its mass a rival loses per hit.</summary>
        public float ChipFraction = 0.4f;

        public int ChipFragments = 4;

        /// <summary>How bouncy collisions are. 0 is a dead stop and 1 is a perfect bounce.</summary>
        public float Restitution = 0.55f;

        public float FragmentSpeed = 3.2f;

        // ---- Abilities
        public float DashSpeed = 26f;

        public float DashDuration = 0.16f;

        public float SurgeReachMultiplier = 2.6f;

        public float SurgePullMultiplier = 3.5f;

        public float SurgeHalfAngleDegrees = 34f;

        public float ShockwavePush = 10f;

        public float EvolveInvulnerability = 1.6f;

        /// <summary>Seconds of safety after a bigger body hits the player.</summary>
        public float HitInvulnerability = 1.5f;

        // ---- Run clock and evolving
        /// <summary>No run lasts longer than this, however much time is added.</summary>
        public float MaxRunSeconds = 300f;

        /// <summary>Stardust paid on every evolution, in seconds of a standard orbiter's income.</summary>
        public float EvolveStardustSeconds = 8f;

        // ---- Spawning
        /// <summary>Bodies appear no closer than this, which is just outside the view.</summary>
        public float SpawnInnerRadius = 19.5f;

        public float SpawnOuterRadius = 28f;

        public float DespawnRadius = 34f;

        /// <summary>Nothing dangerous starts a run closer than this.</summary>
        public float SafeRadius = 6f;

        public int DustCount = 190;

        public int RockCount = 46;

        public float DustMinRadius = 0.06f;

        public float DustMaxRadius = 0.15f;

        public float RockMinRadius = 0.2f;

        public float RockMaxRadius = 0.55f;

        public float RivalMinRadius = 0.75f;

        public float RivalMaxRadius = 1.15f;

        public float HazardMinRadius = 1.6f;

        public float HazardMaxRadius = 3.4f;

        public float DriftSpeedMax = 0.9f;

        public float SpawnInterval = 0.2f;

        public int MaxBodies = 4096;

        public float CometInterval = 13f;

        public float CometSpeed = 8.5f;

        public float CometRadius = 0.32f;
    }
}
