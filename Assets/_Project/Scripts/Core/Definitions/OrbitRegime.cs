using System;

namespace IncrementalGalaxy.Core.Definitions
{
    /// <summary>
    /// How the player's system is laid out and moves at one growth stage (ADR 0012). Each stage
    /// has its own, so a planet's moons, a black hole's stars and a galaxy's disc each follow
    /// the physics of their scale. Distances are in player radii and angles in radians.
    /// A plain data object with public fields, so a config asset can hold it and the inspector
    /// can edit it. All of it is placeholder balance.
    /// </summary>
    // DESIGN-TBD: every value of every stage's orbit regime.
    [Serializable]
    public sealed class OrbitRegime
    {
        /// <summary>The most eccentric a resting orbit may be. Beyond it the inner lane would graze the player.</summary>
        public const float MaxEccentricity = 0.6f;

        /// <summary>The most an oval may be stretched.</summary>
        public const float MaxOval = 0.3f;

        // ---- Room
        /// <summary>The most lanes the player's system can have.</summary>
        public int MaxLanes = 4;

        /// <summary>
        /// How far the system may reach from the player's centre. It bounds how wide the view
        /// has to be. A system that has filled this room takes no more bodies.
        /// </summary>
        public float MaxReach = 8.5f;

        /// <summary>
        /// Each lane is at least this many times wider than the one inside it. At 1.587 the inner
        /// lane turns exactly twice for each turn of the next, the 2:1 rhythm of Jupiter's moons
        /// Io, Europa and Ganymede. At 1.31 it turns three times for every two.
        /// </summary>
        public float LaneRatio = 1.587f;

        /// <summary>
        /// True spaces the lanes so their bodies clear each other. False spaces them by the lane
        /// ratio alone, which packs them into a disc where neighbouring lanes overlap.
        /// </summary>
        public bool KeepsLanesClear = true;

        /// <summary>
        /// False fills the lanes from the smallest bodies inward to the biggest outward, where
        /// bodies with moons have room. True turns that round: the heaviest sink to the middle,
        /// as they do in a galaxy, and the small ones make up the rim.
        /// </summary>
        public bool HeaviestInside;

        /// <summary>How many bodies each orbit slot holds. Above 1 for stages that gather crowds of small bodies.</summary>
        public int BodiesPerSlot = 1;

        /// <summary>
        /// False captures only what comes close to the player itself. True captures anything
        /// that comes inside the system, so a wider system sweeps up more.
        /// </summary>
        public bool CapturesAtItsEdge;

        /// <summary>True lets bodies too small to capture at other stages join the system as well.</summary>
        public bool GathersDust;

        /// <summary>
        /// True lets a body worth clearly more than the weakest one take its place in a full
        /// system. False keeps every body: a full system then only takes more when it gains room.
        /// </summary>
        public bool SwapsInBetterBodies = true;

        // ---- Motion
        /// <summary>The player's pull on its system, against its normal pull. Above 1 turns every orbit faster.</summary>
        public float Pull = 1f;

        /// <summary>
        /// The eccentricity every orbit around the player rests at. 0 is a circle. Above 0 the
        /// bodies swing close and fast past the player, then far and slow. All the orbits share
        /// one long axis, so their lanes never cross.
        /// </summary>
        public float Eccentricity;

        /// <summary>How fast that shared long axis turns, per second: the forward drift of orbits close to a black hole.</summary>
        public float Precession;

        /// <summary>
        /// Beyond this distance the pull falls off more slowly, as if unseen mass filled the
        /// system, so the outer bodies move as fast as the inner ones: a galaxy's flat rotation
        /// curve. 0 means none.
        /// </summary>
        public float HaloRadius;

        // ---- Spiral arms
        /// <summary>
        /// How far each lane is stretched into an oval centred on the player, as a share of its
        /// radius. With <see cref="Twist"/> it draws spiral arms. 0 means none.
        /// </summary>
        public float Oval;

        /// <summary>
        /// How much further each oval is turned than the one inside it, per natural log of the
        /// radius. The ovals then crowd along two spiral arms whose pitch angle is atan(1 / twist).
        /// </summary>
        public float Twist;

        /// <summary>How fast the whole spiral pattern turns, per second. The bodies pass through the arms.</summary>
        public float PatternSpeed;

        // ---- Rules between the player's own bodies
        /// <summary>
        /// True lets the player's bodies combine when they collide, and take each other as moons.
        /// False lets them pass through each other, as stars in a galaxy do.
        /// </summary>
        public bool BodiesCombine = true;

        // ---- View
        /// <summary>True draws a thin line along each lane.</summary>
        public bool DrawsLanes = true;
    }
}
