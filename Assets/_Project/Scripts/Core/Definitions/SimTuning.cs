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
        /// Seconds a body that has just joined a lane, by capture or by moving from another lane,
        /// can't collide with the player's other bodies, while it travels there and finds its place.
        /// </summary>
        public float OrbitTransitSeconds = 4f;

        /// <summary>Seconds before mass broken off the player can be pulled back in, so the loss is felt.</summary>
        public float EjectGraceSeconds = 1f;

        // ---- Orbits
        // Every body in a system runs on a true Kepler ellipse around its parent. Moving shakes
        // the ellipses, and slow, real mechanisms steer them back into evenly filled lanes
        // (ADR 0010). DESIGN-TBD: every orbit value here.

        /// <summary>A body whose surface comes this close to the player's surface can be captured.</summary>
        public float CaptureReach = 1.2f;

        /// <summary>
        /// The player's gravity in orbit units (G times mass). A circular orbit at radius r turns at
        /// sqrt(this / r^3) radians a second. A body's own gravity scales with its area.
        /// </summary>
        public float OrbitGravity = 46f;

        /// <summary>
        /// The share of the player's changes in velocity that its orbits follow. 1 moves them
        /// rigidly with it. The rest hits every orbit as a kick, which stretches it into an ellipse.
        /// It is set so that setting off and stopping sway the orbits inside their lanes
        /// (<see cref="OrbitLaneSway"/>), and only a dash or a full reversal makes lanes cross.
        /// </summary>
        public float OrbitGrip = 0.975f;

        /// <summary>
        /// The fastest change in the player's velocity the orbits register, per second squared.
        /// Anything sharper, such as a dash or a bounce, is spread out, so its start and its end
        /// cancel and it leaves a wobble rather than throwing the orbits wide.
        /// </summary>
        public float OrbitFollowAcceleration = 60f;

        /// <summary>The share of the player's kick that moons of moons feel around their own host.</summary>
        public float OrbitMoonSway = 0.35f;

        /// <summary>Seconds for an orbit's eccentricity to fade to about a third, as tides round real orbits off.</summary>
        public float OrbitRoundingSeconds = 1.4f;

        /// <summary>Seconds for an orbit's size to close about two thirds of the gap to its lane.</summary>
        public float OrbitMigrationSeconds = 1.2f;

        /// <summary>The gap above the parent's surface an orbit's lowest point tries to keep, in the parent's radii.</summary>
        public float OrbitSafeGap = 0.25f;

        /// <summary>An orbit whose lowest point is below the safe gap rounds off this many times faster, so it tries not to crash.</summary>
        public float OrbitRescueRate = 6f;

        /// <summary>No kick stretches an orbit past this eccentricity. A stronger kick is scaled down.</summary>
        public float OrbitMaxEccentricity = 0.6f;

        /// <summary>No kick carries an orbit's far point beyond this many times the outermost lane.</summary>
        public float OrbitReachFactor = 1.5f;

        // ---- Lanes
        // How many lanes there are, how far they reach and what shape they rest in is set by
        // each stage's orbit regime (OrbitRegime, ADR 0012).

        /// <summary>The innermost lane's radius, in parent radii, before it is widened to clear what sits in it.</summary>
        public float OrbitFirstLane = 1.9f;

        /// <summary>Clear space kept between the bodies of neighbouring lanes, and above the parent's surface.</summary>
        public float OrbitLaneGap = 0.15f;

        /// <summary>
        /// How far a body may swing in or out without reaching the next lane, as a share of its
        /// lane's radius. Lanes are spaced to leave this much room, so gentle steering never
        /// makes two lanes meet.
        /// </summary>
        public float OrbitLaneSway = 0.08f;

        /// <summary>The share of a lane's circumference its bodies may fill before the next lane opens.</summary>
        public float OrbitLaneFill = 0.8f;

        /// <summary>How fast a body sharing a lane closes the distance to its place along it, per second.</summary>
        public float OrbitSpacingRate = 1.2f;

        /// <summary>
        /// The most a body still travelling to its lane may ride above or below it, as a share of
        /// the lane's radius. It crosses other lanes on the way, which is why it can't collide
        /// with the player's other bodies until it arrives.
        /// </summary>
        public float OrbitTransitLift = 0.25f;

        /// <summary>
        /// Seconds a body travelling to its place round its own lane stays unable to collide with
        /// the player's others after it last needed to. Long enough to come back onto its lane,
        /// and much shorter than <see cref="OrbitTransitSeconds"/>, the grace of a body moving to
        /// another lane.
        /// </summary>
        public float OrbitTravelGraceSeconds = 0.5f;

        /// <summary>
        /// The most a body's orbit rises or drops to fall back or catch up along its lane, as a
        /// share of the lane's radius. It keeps lanes thin.
        /// </summary>
        public float OrbitPhaseLift = 0.06f;

        /// <summary>The lane moons share around their host, in the host's radii.</summary>
        public float MoonLaneRadius = 1.9f;

        /// <summary>A host's pull on its moons, against a body of the same area. Lower turns moons more slowly.</summary>
        public float MoonGravityScale = 0.4f;

        // ---- Moons
        /// <summary>How many moons a body in the player's orbit can hold.</summary>
        public int MoonSlots = 2;

        /// <summary>The smallest moon, as a fraction of its host's radius. Smaller bodies are absorbed instead.</summary>
        public float MoonMinRatio = 0.15f;

        /// <summary>The biggest moon, as a fraction of its host's radius.</summary>
        public float MoonMaxRatio = 0.5f;

        // ---- The endgame galaxy
        // DESIGN-TBD: how fast slots grow, and where the size steps of the galaxy count fall.

        /// <summary>Orbit slots gained for every doubling of mass, from the first stage that grows slots.</summary>
        public float SlotsPerMassDoubling = 1f;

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

        // ---- Danger: what rivals and bigger bodies do to the player's system (ADR 0013)
        // DESIGN-TBD: every value here. The vault says bigger bodies are weather to steer round,
        // and that moons can be stolen and stolen back, but gives no numbers.

        /// <summary>
        /// How many moons a rival or bigger body can hold, its own included. One that holds
        /// this many takes no more: the player's bodies pass it by.
        /// </summary>
        public int TakenMoonSlots = 4;

        /// <summary>
        /// A rival or bigger body only holds a body smaller than this share of its own size.
        /// It lets one go that it has shrunk too small to hold, as the player outgrows it.
        /// </summary>
        public float TakenHoldRatio = 0.8f;

        /// <summary>
        /// Seconds a body shaken loose, or pulled back out of a thief's orbit, stays marked as
        /// the player's own while it flies free. While it is marked nothing else may eat it,
        /// and it keeps its size as the player grows.
        /// </summary>
        public float StraySeconds = 12f;

        /// <summary>How fast a body shaken loose is thrown clear of what held it, in radii per second.</summary>
        public float StrayKickSpeed = 2.5f;

        /// <summary>Seconds a body that has just come back to the player's system can't be taken again, or hit.</summary>
        public float ReturnGraceSeconds = 2f;

        /// <summary>
        /// One of the player's bodies that meets a rival at this speed or more rams it: the
        /// rival loses pieces and the body keeps its orbit. Slower, the rival carries it off.
        /// A bigger body is too heavy to ram at any speed.
        /// </summary>
        public float RamSpeed = 6f;

        /// <summary>Seconds a body that has just rammed a rival, or been shaken loose, can't be hit again.</summary>
        public float RamGraceSeconds = 0.6f;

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

        /// <summary>
        /// A rival or bigger body looks around once in this many steps, and they take turns, so a
        /// step only pays for a share of them. They are slow, heavy bodies: eight looks a second
        /// is as good as sixty, and a look is a pass over every body there is.
        /// </summary>
        public int ForagerLookEverySteps = 8;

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

        // ---- Rivals and impacts (ADR 0014)
        /// <summary>Impact speed needed to break pieces off a rival. Slower, the two only bounce.</summary>
        public float ShatterSpeed = 2.4f;

        /// <summary>Impact speed at which two big bodies knock pieces off each other.</summary>
        public float LargeBodyShatterSpeed = 0.9f;

        /// <summary>
        /// How tough bodies are: the speed at which two equal bodies leave half of their mass
        /// in pieces. What any impact breaks off follows from it: about twice the striker's
        /// mass at this speed for a small striker, and a quarter of that at half the speed.
        /// DESIGN-TBD: 8.5 makes a ram at the ram speed break off the striker's own mass.
        /// </summary>
        public float ImpactShatterSpeed = 8.5f;

        /// <summary>
        /// Each piece broken off a body has this share of the area of the piece before it, so
        /// there is one big piece and a spray of small ones.
        /// </summary>
        public float FragmentSizeFalloff = 0.55f;

        /// <summary>The least speed the player bounces away with after hitting something it survives.</summary>
        public float MinBounceSpeed = 5f;

        /// <summary>A new body must earn this many times the weakest orbiting one to replace it.</summary>
        public float OrbitReplaceMargin = 1.2f;

        /// <summary>Fraction of its mass a shockwave takes off a bigger body, before its own share.</summary>
        public float ChipFraction = 0.4f;

        /// <summary>The fewest pieces a break makes, when they are big enough to exist.</summary>
        public int ChipFragments = 4;

        /// <summary>How bouncy collisions are. 0 is a dead stop and 1 is a perfect bounce.</summary>
        public float Restitution = 0.55f;

        /// <summary>How fast a middling piece leaves a break. The biggest piece leaves at half of it, the smallest at 1.6 times.</summary>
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

        /// <summary>
        /// The fastest the player can grow, as the natural log of its mass per second. What it
        /// absorbs beyond that waits around it and feeds in at this rate, so a stage always takes
        /// a few seconds and evolutions never stack. At 0.45 the mass doubles every 1.5 seconds
        /// at most. 0 or less means no limit.
        /// </summary>
        // DESIGN-TBD: how fast the player may grow.
        public float FeedingRate = 0.45f;

        // ---- View
        /// <summary>Half the height of the view, in player radii, when the player is at its smallest on screen.</summary>
        public float ViewHalfHeight = 9f;

        /// <summary>
        /// The share of growth inside a stage that shows as the player swelling on screen. The
        /// rest becomes zooming out, and each evolution releases the swell in one pull back.
        /// </summary>
        public float ViewSwellShare = 0.25f;

        /// <summary>
        /// At the start of a stage the view's half height is at least this many times the reach
        /// of the player's system, so the system takes under half of it and the rest is open space.
        /// </summary>
        public float ViewSystemRoom = 2.2f;

        /// <summary>
        /// However much the player swells, the view's half height stays at least this many times
        /// the reach of its system, so the system never fills the screen.
        /// </summary>
        public float ViewSystemFloor = 1.7f;

        // ---- Spawning
        /// <summary>Bodies appear no closer than this, which is just outside the view.</summary>
        public float SpawnInnerRadius = 19.5f;

        public float SpawnOuterRadius = 28f;

        public float DespawnRadius = 34f;

        /// <summary>Nothing dangerous starts a run closer than this.</summary>
        public float SafeRadius = 8f;

        /// <summary>
        /// A bigger body starts a run at least this far from the player, so none is on screen:
        /// beyond the corner of a 16:9 view at its starting size (18.4), by the biggest of them.
        /// </summary>
        public float HazardStartDistance = 26f;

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

        public int MaxBodies = 2400;

        public float CometInterval = 13f;

        public float CometSpeed = 8.5f;

        public float CometRadius = 0.32f;
    }
}
