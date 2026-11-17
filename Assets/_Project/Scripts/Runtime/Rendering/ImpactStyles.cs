using IncrementalGalaxy.Runtime.Config;
using UnityEngine;

namespace IncrementalGalaxy.Runtime.Rendering
{
    /// <summary>
    /// The look of an impact for every kind of body, after what real impacts do (ADR 0014):
    /// - Rock and ice flash white-hot and throw a curtain of debris at 45 degrees to the
    ///   surface, with a few fast streaks that draw rays. Ice also leaves vapour.
    /// - A gas giant has no surface to throw: a soft plume rises from it, as from Jupiter
    ///   when the pieces of comet Shoemaker-Levy 9 struck.
    /// - A star is a ball of gas too: the same plume, brighter and in its own light.
    /// - A neutron star flashes blue-white, and a ring spreads from it that turns red, as the
    ///   cloud around two merged neutron stars does.
    /// - A black hole gives off no light at all, only ripples.
    /// Every number here is a placeholder for the artist.
    /// </summary>
    internal static class ImpactStyles
    {
        private static readonly ImpactStyle Rock = new ImpactStyle
        {
            Flash = 1f,
            FlashColor = new Color(1f, 0.96f, 0.86f),
            FlashBodyShare = 0.15f,
            Debris = 48,
            DebrisAngle = 45f,
            DebrisSpread = 15f,
            DebrisSpeed = 0.8f,
            DebrisSizeMin = 0.14f,
            DebrisSizeMax = 0.34f,
            DebrisSeconds = 0.8f,
            Whiten = 0.3f,
            Rays = 4,
        };

        private static readonly ImpactStyle Ice = new ImpactStyle
        {
            Flash = 1.1f,
            FlashColor = new Color(0.86f, 0.95f, 1f),
            FlashBodyShare = 0.1f,
            Debris = 48,
            DebrisAngle = 45f,
            DebrisSpread = 15f,
            DebrisSpeed = 0.8f,
            DebrisSizeMin = 0.14f,
            DebrisSizeMax = 0.32f,
            DebrisSeconds = 0.8f,
            Whiten = 0.55f,
            Rays = 4,
            Vapour = 6,
        };

        private static readonly ImpactStyle Gas = new ImpactStyle
        {
            Flash = 0.7f,
            FlashColor = new Color(1f, 0.85f, 0.65f),
            FlashBodyShare = 0.6f,
            Debris = 16,
            DebrisAngle = 0f,
            DebrisSpread = 28f,
            DebrisSpeed = 0.4f,
            DebrisSizeMin = 0.2f,
            DebrisSizeMax = 0.42f,
            DebrisSeconds = 1.1f,
            Whiten = 0.2f,
            Plume = 3,
            PlumeBrightness = 0.8f,
        };

        private static readonly ImpactStyle Star = new ImpactStyle
        {
            Flash = 1.6f,
            FlashColor = Color.white,
            FlashBodyShare = 0.5f,
            Plume = 4,
            PlumeBrightness = 1.1f,
        };

        private static readonly ImpactStyle NeutronStar = new ImpactStyle
        {
            Flash = 2.2f,
            FlashColor = new Color(0.72f, 0.86f, 1f),
            Ripples = 1,
            RippleColor = new Color(0.7f, 0.85f, 1f, 0.95f),
            RippleEndColor = new Color(1f, 0.22f, 0.12f, 0.95f),
            RippleThickness = 0.07f,
            RippleSeconds = 0.9f,
        };

        private static readonly ImpactStyle BlackHole = new ImpactStyle
        {
            Ripples = 2,
            RippleColor = new Color(0.8f, 0.82f, 1f, 0.55f),
            RippleEndColor = new Color(0.8f, 0.82f, 1f, 0.55f),
            RippleThickness = 0.025f,
            RippleSeconds = 0.8f,
        };

        private static readonly ImpactStyle[] ByLook = BuildTable();

        /// <summary>The look of an impact on a body that is drawn this way.</summary>
        public static ImpactStyle For(BodyLook look)
        {
            int index = (int)look;
            return index >= 0 && index < ByLook.Length ? ByLook[index] : Rock;
        }

        private static ImpactStyle[] BuildTable()
        {
            // Whatever has no entry of its own breaks as rock does.
            ImpactStyle[] table = new ImpactStyle[(int)BodyLook.RingedGiant + 1];
            for (int i = 0; i < table.Length; i++)
            {
                table[i] = Rock;
            }

            table[(int)BodyLook.IceWorld] = Ice;
            table[(int)BodyLook.Comet] = Ice;
            table[(int)BodyLook.GasGiant] = Gas;
            table[(int)BodyLook.RingedGiant] = Gas;
            table[(int)BodyLook.Star] = Star;
            table[(int)BodyLook.NeutronStar] = NeutronStar;
            table[(int)BodyLook.BlackHole] = BlackHole;
            return table;
        }
    }
}
