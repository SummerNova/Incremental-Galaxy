namespace IncrementalGalaxy.Core.Simulation
{
    /// <summary>The parts of one simulation step, in the order they run.</summary>
    public enum StepPart
    {
        Prepare = 0,
        Player = 1,
        FreeBodies = 2,
        Orbits = 3,
        Foraging = 4,
        LargeBodies = 5,
        Contacts = 6,
        Grid = 7,
        OrbiterFeeding = 8,
        Hierarchy = 9,
        OrbitCollisions = 10,
        Shockwave = 11,
        Sweep = 12,
        Income = 13,
        Growth = 14,
        Spawning = 15,
    }
}
