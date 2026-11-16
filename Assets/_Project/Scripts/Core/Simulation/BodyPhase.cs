namespace IncrementalGalaxy.Core.Simulation
{
    /// <summary>
    /// What a space body is doing.
    /// </summary>
    public enum BodyPhase : byte
    {
        /// <summary>Drifting freely.</summary>
        Free = 0,

        /// <summary>Captured, and circling the player on a ring.</summary>
        Orbiting = 1,

        /// <summary>Absorbed, and sinking into the player before it disappears.</summary>
        Absorbing = 2,

        /// <summary>Gone. The store drops these at its next sweep, so views never see one.</summary>
        Removed = 3,

        /// <summary>Captured by another body, and circling it as its moon.</summary>
        Moon = 4,
    }
}
