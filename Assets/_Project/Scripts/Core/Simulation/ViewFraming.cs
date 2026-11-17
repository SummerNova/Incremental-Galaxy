using System;
using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Definitions;

namespace IncrementalGalaxy.Core.Simulation
{
    /// <summary>
    /// How much of space the player should see. It is a rule of the game, not of the camera:
    /// what fits in the view decides what the player can react to, so the camera, the spawning
    /// and the tools that measure the game all read it from here (ADR 0011).
    /// - Within a stage the player visibly swells on screen. Each evolution releases that in one
    ///   pull back, which shows the larger world the player now belongs to.
    /// - The view is always wide enough for the player's system and for open space around it, so
    ///   what is coming can be seen in time.
    /// </summary>
    public static class ViewFraming
    {
        private const float MinSwell = 0.01f;

        /// <summary>
        /// Natural log of how much the view has widened since the run began, once the camera has
        /// caught up. It follows only part of the player's growth inside a stage, and all of it
        /// when a new stage begins.
        /// </summary>
        public static double SettledCoverage(RunSimulation run)
        {
            if (run == null)
            {
                throw new ArgumentNullException(nameof(run));
            }

            PlayerState player = run.Player;
            double stageStart = 0.5d * Math.Log(player.StageStartMass);
            return stageStart + ((1d - run.Definition.Tuning.ViewSwellShare) * (player.LogScale - stageStart));
        }

        /// <summary>
        /// Half the height of the view at the start of a stage, in player radii: the base size,
        /// or wider when a system reaching "orbitReach" needs the room.
        /// </summary>
        public static float BaseHalfHeight(SimTuning tuning, float orbitReach)
        {
            if (tuning == null)
            {
                throw new ArgumentNullException(nameof(tuning));
            }

            return MathF.Max(tuning.ViewHalfHeight, orbitReach * tuning.ViewSystemRoom);
        }

        /// <summary>
        /// How many times wider than the base view the field of matter around the player is. It
        /// is 1 until the player's system needs a wider view.
        /// </summary>
        public static float FieldScale(SimTuning tuning, float orbitReach)
        {
            return BaseHalfHeight(tuning, orbitReach) / MathF.Max(tuning.ViewHalfHeight, MinSwell);
        }

        /// <summary>
        /// Half the height of the view, in player radii, for a camera that has widened by
        /// "coverage" and is framing a system that reaches "orbitReach".
        /// </summary>
        public static float HalfHeight(RunSimulation run, double coverage, float orbitReach)
        {
            if (run == null)
            {
                throw new ArgumentNullException(nameof(run));
            }

            // How much bigger than its smallest the player looks right now.
            SimTuning tuning = run.Definition.Tuning;
            float swell = (float)Math.Exp(run.Player.LogScale - coverage);
            float tightened = BaseHalfHeight(tuning, orbitReach) / MathF.Max(swell, MinSwell);

            // The swell never closes in so far that the system fills the view.
            return MathF.Max(tightened, orbitReach * tuning.ViewSystemFloor);
        }

        /// <summary>Half the height of the view, in player radii, once the camera has caught up.</summary>
        public static float HalfHeight(RunSimulation run)
        {
            return HalfHeight(run, SettledCoverage(run), run == null ? 1f : run.OrbitReach);
        }

        /// <summary>
        /// How long until a round body that is out of view reaches the edge of it, moving as
        /// it does now. Returns false for a body already in view, and for one not on its way in.
        /// </summary>
        /// <param name="offset">From the middle of the view to the body's centre.</param>
        /// <param name="velocity">
        /// The body's velocity against the view. The view moves with the player, so a body at
        /// rest that the player flies toward is on its way in.
        /// </param>
        /// <param name="radius">The body's radius.</param>
        /// <param name="halfSize">Half the width and half the height of the view.</param>
        /// <param name="seconds">How long until its near edge reaches the view.</param>
        public static bool TryTimeToEnterView(Vec2 offset, Vec2 velocity, float radius, Vec2 halfSize, out float seconds)
        {
            seconds = 0f;

            // How far its centre is beyond the view on each axis. Past a corner both count.
            float beyondX = MathF.Max(MathF.Abs(offset.X) - halfSize.X, 0f);
            float beyondY = MathF.Max(MathF.Abs(offset.Y) - halfSize.Y, 0f);
            float away = MathF.Sqrt((beyondX * beyondX) + (beyondY * beyondY));
            float gap = away - radius;
            if (gap <= 0f)
            {
                return false;
            }

            // Its speed toward the nearest point of the view.
            Vec2 toView = new Vec2(-MathF.Sign(offset.X) * beyondX, -MathF.Sign(offset.Y) * beyondY) / away;
            float closing = Vec2.Dot(velocity, toView);
            if (closing <= 0f)
            {
                return false;
            }

            seconds = gap / closing;
            return true;
        }
    }
}
