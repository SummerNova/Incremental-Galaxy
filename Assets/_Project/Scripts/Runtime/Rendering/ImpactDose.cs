using UnityEngine;

namespace IncrementalGalaxy.Runtime.Rendering
{
    /// <summary>
    /// How much of a break reaches the player as shake and as a freeze. The design asks for a
    /// medium dose, in proportion to the event: a bigger break shakes harder, one further from
    /// the player shakes less, one out of view not at all, and the game only freezes for an
    /// impact the player itself is part of.
    /// </summary>
    public static class ImpactDose
    {
        /// <summary>The shake of the smallest break, and what each radius of broken mass adds to it.</summary>
        private const float BaseShake = 0.05f;
        private const float ShakePerRadius = 0.24f;
        private const float MaxShake = 0.32f;

        /// <summary>Within this many player radii a break shakes in full.</summary>
        private const float FullShakeDistance = 2f;

        /// <summary>A break this far away, as a share of the view's half height, no longer shakes.</summary>
        private const float ShakeReach = 1.1f;

        /// <summary>An impact this close to the player's middle is one the player is part of: its surface is at 1.</summary>
        private const float PlayerTouchDistance = 1.25f;

        /// <summary>The least area the player's own impact must break off to freeze the game.</summary>
        private const float FreezeBroken = 0.2f;

        /// <summary>
        /// How hard a break shakes the camera.
        /// </summary>
        /// <param name="broken">The area that broke off.</param>
        /// <param name="distance">How far from the player it happened, in player radii.</param>
        /// <param name="viewHalfHeight">Half the height of what the camera shows.</param>
        public static float Shake(float broken, float distance, float viewHalfHeight)
        {
            if (broken <= 0f)
            {
                return 0f;
            }

            float strength = Mathf.Min(BaseShake + (ShakePerRadius * Mathf.Sqrt(broken)), MaxShake);
            float reach = Mathf.Max(viewHalfHeight * ShakeReach, FullShakeDistance);
            if (distance >= reach)
            {
                return 0f;
            }

            float nearness = 1f - Mathf.InverseLerp(FullShakeDistance, reach, distance);
            return strength * nearness * nearness;
        }

        /// <summary>True for a break at the player's own surface, which is one the player is part of.</summary>
        /// <param name="distance">How far from the player's middle it happened, in player radii.</param>
        public static bool IsThePlayers(float distance)
        {
            return distance <= PlayerTouchDistance;
        }

        /// <summary>True for a break that holds the game still for a moment: a real one, at the player's own surface.</summary>
        public static bool Freezes(float broken, bool destroyed, float distance)
        {
            return IsThePlayers(distance) && (destroyed || broken >= FreezeBroken);
        }
    }
}
