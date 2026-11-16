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

        /// <summary>
        /// Seconds the two halves of a split moon can't merge again, so the crowd's pressure has
        /// time to move them apart.
        /// </summary>
        // DESIGN-TBD: how long split halves stay apart.
        public float SplitGraceSeconds = 1f;

        /// <summary>How far each half of a split starts from where the body was, in the halves' radii.</summary>
        public float SplitSpacing = 1.05f;

        /// <summary>
        /// Two of the player's bodies only combine when they meet at least this fast. Slower touches,
        /// as in a crowded orbit, just push them apart, so a galaxy can stay dense.
        /// </summary>
        // DESIGN-TBD: how hard a hit makes moons combine.
        public float MoonMergeSpeed = 3f;

        /// <summary>Seconds before mass broken off the player can be pulled back in, so the loss is felt.</summary>
        public float EjectGraceSeconds = 1f;

        // ---- Orbits
        // Every captured body really orbits what it was captured by: gravity is integrated each
        // step, so orbits can be elliptical, speed up near their parent and slow down far out, and
        // bend when the parent moves. On top of the physics, bodies push each other apart like a
        // gas, and each one gently steers so its orbit doesn't crash into its parent.
        // DESIGN-TBD: every orbit value here.

        /// <summary>A body whose surface comes this close to the player's surface can be captured.</summary>
        public float CaptureReach = 1.2f;

        /// <summary>
        /// The player's gravity in orbit units (G times mass). A circular orbit at radius r turns at
        /// sqrt(this / r^3) radians a second. A body's own gravity scales with its area.
        /// </summary>
        public float OrbitGravity = 46f;

        /// <summary>Softening length that keeps gravity finite very close to the centre.</summary>
        public float OrbitSoftening = 0.15f;

        /// <summary>Physics steps per simulation step for orbits, so close, fast orbits stay accurate.</summary>
        public int OrbitSubsteps = 2;

        /// <summary>
        /// The share of the parent's own acceleration its orbiting bodies are carried along with.
        /// 1 moves them rigidly with it. Lower lets the orbit swing and stretch when the parent moves.
        /// </summary>
        public float OrbitCarry = 0.85f;

        /// <summary>The most the parent's movement can push its orbit, per second squared, so a dash bends it but doesn't throw it away.</summary>
        public float OrbitMaxShake = 12f;

        /// <summary>Bodies closer than this many times their summed radii push each other apart.</summary>
        public float PressureRange = 2.2f;

        /// <summary>How hard bodies push apart at contact. It fades to nothing at the pressure range.</summary>
        public float PressureStrength = 8f;

        /// <summary>The gap above the parent's surface an orbit's lowest point tries to keep, in the parent's radii.</summary>
        public float SafePeriapsisGap = 0.25f;

        /// <summary>The most a body can thrust to raise a low orbit, per second squared.</summary>
        public float OrbitKeepThrust = 14f;

        /// <summary>How quickly a low orbit closes the gap to circular speed, per second.</summary>
        public float OrbitKeepGain = 5f;

        /// <summary>How fast an orbit's in-and-out motion is damped, which slowly rounds ellipses off.</summary>
        public float OrbitRounding = 0.4f;

        /// <summary>
        /// A slight drag on each orbit, so bodies settle inward until the crowd's pressure holds
        /// them. It makes the orbit densest close to its parent.
        /// </summary>
        public float OrbitSettling = 0.03f;

        /// <summary>
        /// A body further than this from its parent, in the parent's radii, has escaped and flies
        /// free. The tether's pull makes this rare: it is a safety net, not a rule of play.
        /// </summary>
        public float OrbitEscapeRadius = 40f;

        // ---- The tether
        // A body in orbit is pulled back harder the further it strays, so moving can't fling it
        // away. The distance where the pull starts grows with the number of bodies in the orbit,
        // so a big orbit has room to spread into a galaxy.

        /// <summary>The tether starts pulling at this many parent radii, with a single body in orbit.</summary>
        public float TetherStart = 3f;

        /// <summary>How much further out the tether starts per square root of the bodies in the orbit, in parent radii.</summary>
        public float TetherStartPerBody = 0.6f;

        /// <summary>
        /// How hard the tether pulls, as a share of the parent's gravity at the start distance. It
        /// grows with the square of how far past the start the body is.
        /// </summary>
        public float TetherStrength = 4f;

        /// <summary>How fast, per second, the tether damps a stray body's in-and-out speed, so it comes back gently.</summary>
        public float TetherDamping = 2.5f;

        // ---- Galaxy shape
        // A crowded orbit is nudged along the parent's turning into spiral arms, so a big enough
        // orbit grows a dense centre and arms, like the Milky Way. The nudge fades in with the crowd.
        // DESIGN-TBD: arm count, winding and strength.

        /// <summary>Below this many bodies around one parent, no arms form.</summary>
        public int ArmMinBodies = 12;

        /// <summary>At this many bodies, the arms' nudge is at full strength.</summary>
        public int ArmFullBodies = 80;

        /// <summary>The number of spiral arms.</summary>
        public int ArmCount = 2;

        /// <summary>How tightly the arms wind: their pitch angle, in degrees. The Milky Way's arms are about 12.</summary>
        public float ArmPitchDegrees = 14f;

        /// <summary>How hard bodies are nudged toward the nearest arm, as a share of the parent's gravity where they are.</summary>
        public float ArmStrength = 0.12f;

        /// <summary>How fast the arm pattern turns, in radians per second. Slower than the bodies, as real arms are.</summary>
        public float ArmPatternSpeed = 0.25f;

        // ---- Moons
        /// <summary>How many moons a body in the player's orbit can hold.</summary>
        public int MoonSlots = 2;

        /// <summary>How deep systems can nest: 1 is a moon, 2 a moon's moon, and so on.</summary>
        public int MaxMoonDepth = 3;

        /// <summary>
        /// A moon steps up to its host's parent once it is this many times outside its host's Hill
        /// sphere and no longer bound to it. Above 1, so a moon on the edge doesn't flip back and forth.
        /// </summary>
        public float PromoteMargin = 1.3f;

        /// <summary>The smallest moon, as a fraction of its host's radius. Smaller bodies are absorbed instead.</summary>
        public float MoonMinRatio = 0.15f;

        /// <summary>The biggest moon, as a fraction of its host's radius.</summary>
        public float MoonMaxRatio = 0.5f;

        // ---- The endgame galaxy
        // DESIGN-TBD: how fast slots grow, and where the size steps of the galaxy count fall.

        /// <summary>Orbit slots gained for every doubling of mass, from the first stage that grows slots.</summary>
        public float SlotsPerMassDoubling = 4f;

        /// <summary>
        /// The galaxy count weighs every body in the player's system by size: small below this share
        /// of the absorb limit, large above <see cref="GalaxyLargeShare"/>, medium between.
        /// </summary>
        public float GalaxyMediumShare = 0.35f;

        /// <summary>Above this share of the absorb limit, a body counts as large in the galaxy.</summary>
        public float GalaxyLargeShare = 0.7f;

        /// <summary>What a small body counts in the galaxy.</summary>
        public int GalaxySmallWorth = 1;

        /// <summary>What a medium body counts in the galaxy.</summary>
        public int GalaxyMediumWorth = 3;

        /// <summary>What a large body counts in the galaxy.</summary>
        public int GalaxyLargeWorth = 5;

        /// <summary>The moons a spawned system starts with sit between these distances from their host, in its radii.</summary>
        public float SystemMoonNear = 1.6f;

        public float SystemMoonFar = 2.4f;

        // ---- Performance
        /// <summary>
        /// The cell size of the grid used to find nearby bodies, in player radii. About the size of
        /// a query: smaller means more cells per query, bigger means more bodies per cell.
        /// </summary>
        public float GridCellSize = 1f;

        /// <summary>A body this close to a host's centre, in the host's radii, can become its moon.</summary>
        public float MoonCaptureReach = 2.6f;

        /// <summary>The share of a body's normal orbit income it earns as a moon. Keeps the game's length near its target.</summary>
        public float MoonValueShare = 0.3f;

        // ---- Economy
        /// <summary>Stardust per second from a standard orbiting body at the start of a run.</summary>
        public float BaseOrbitValue = 2f;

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
        public float HazardInfluence = 3f;

        public float HazardSpeedMin = 0.25f;

        public float HazardSpeedMax = 1.0f;

        // ---- Foraging: rivals and bigger bodies roam for matter and moons, but never for the player
        // DESIGN-TBD: how far they see, how fast they turn, how much they grow, and how stealing works.

        /// <summary>How far a rival or bigger body looks for food, in its own radii.</summary>
        public float ForagerSight = 6f;

        /// <summary>How fast it turns toward food, in radians per second. Its speed stays the same.</summary>
        public float ForagerTurnRate = 0.8f;

        /// <summary>Food it hunts and eats is at most this fraction of its own radius.</summary>
        public float ForagerPreyRatio = 0.5f;

        /// <summary>Food is eaten once this deep inside it, as a fraction of its radius.</summary>
        public float ForagerSwallowDepth = 0.85f;

        /// <summary>The share of the eaten food's area it grows by.</summary>
        public float ForagerGrowthShare = 0.5f;

        /// <summary>It stops growing at this radius, in player radii, so the field stays readable.</summary>
        public float ForagerMaxRadius = 9f;

        /// <summary>Food this close to the player is left alone, so foragers never come at the player.</summary>
        public float ForagerPlayerBuffer = 6f;

        /// <summary>
        /// The player's pull on another body's moon, against its host's, is scaled by its Gravity Pull
        /// stat over this. A moon the player pulls harder than its host does is torn free.
        /// </summary>
        public float StealPullReference = 12f;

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

        // ---- View
        /// <summary>Half the height of the view, in player radii, when the player is at its smallest on screen.</summary>
        public float ViewHalfHeight = 9f;

        /// <summary>
        /// The share of growth inside a stage that shows as the player swelling on screen. The
        /// rest becomes zooming out, and each evolution releases the swell in one pull back.
        /// </summary>
        public float ViewSwellShare = 0.25f;

        // ---- Spawning
        /// <summary>Bodies appear no closer than this, which is just outside the view.</summary>
        public float SpawnInnerRadius = 19.5f;

        public float SpawnOuterRadius = 28f;

        public float DespawnRadius = 34f;

        /// <summary>Nothing dangerous starts a run closer than this.</summary>
        public float SafeRadius = 8f;

        public int DustCount = 190;

        public int RockCount = 46;

        public float DustMinRadius = 0.06f;

        public float DustMaxRadius = 0.15f;

        public float RockMinRadius = 0.2f;

        public float RockMaxRadius = 0.4f;

        public float RivalMinRadius = 0.75f;

        public float RivalMaxRadius = 1.15f;

        public float HazardMinRadius = 3f;

        public float HazardMaxRadius = 7.5f;

        public float DriftSpeedMax = 0.9f;

        public float SpawnInterval = 0.2f;

        public int MaxBodies = 4096;

        public float CometInterval = 13f;

        public float CometSpeed = 8.5f;

        public float CometRadius = 0.32f;
    }
}
