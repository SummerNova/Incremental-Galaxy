namespace IncrementalGalaxy.Runtime.Config
{
    /// <summary>
    /// How the body shader draws something. The numbers are what the shader switches on,
    /// so they must match Bodies.shader.
    /// </summary>
    public enum BodyLook
    {
        /// <summary>A lumpy rock.</summary>
        Asteroid = 0,

        /// <summary>A round, cratered world.</summary>
        Planetoid = 1,

        /// <summary>A round world with land, sea and an atmosphere.</summary>
        RockyPlanet = 2,

        /// <summary>A banded gas world.</summary>
        GasGiant = 3,

        /// <summary>A glowing star.</summary>
        Star = 4,

        /// <summary>A small, bright star with rotating beams.</summary>
        NeutronStar = 5,

        /// <summary>A dark disc with a bright ring of infalling matter.</summary>
        BlackHole = 6,

        /// <summary>A bright head with a tail.</summary>
        Comet = 7,

        /// <summary>A soft speck.</summary>
        Dust = 8,

        /// <summary>A round, icy world.</summary>
        IceWorld = 9,

        /// <summary>A lumpy rock with glowing veins.</summary>
        Ore = 10,

        /// <summary>A banded gas world with a ring around it.</summary>
        RingedGiant = 11,

        /// <summary>A thin circle line. Used for orbit rings and range markers.</summary>
        Ring = 20,

        /// <summary>A soft glow.</summary>
        Glow = 21,

        /// <summary>A wedge. Used for the gravity surge.</summary>
        Cone = 22,

        /// <summary>A wide band between two radii. Used for the earning zone around bigger bodies.</summary>
        Band = 23,

        /// <summary>A straight line. Used for the tether from a body to what it orbits. Its direction goes in colour B.</summary>
        Tether = 24,
    }
}
