using System;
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
    }
}
