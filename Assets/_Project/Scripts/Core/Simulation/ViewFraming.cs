using System;
using IncrementalGalaxy.Core.Definitions;

namespace IncrementalGalaxy.Core.Simulation
{
    /// <summary>
    /// How much of space the player should see. It is a rule of the game, not of the camera:
    /// what fits in the view decides what the player can react to, so the camera and the tools
    /// that measure the game both read it from here.
    /// Within a stage the player visibly swells on screen. Each evolution releases that in one
    /// pull back, which shows the larger world the player now belongs to.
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

        /// <summary>Half the height of the view, in player radii, for a camera that has widened by "coverage".</summary>
        public static float HalfHeight(RunSimulation run, double coverage)
        {
            if (run == null)
            {
                throw new ArgumentNullException(nameof(run));
            }

            // How much bigger than its smallest the player looks right now.
            float swell = (float)Math.Exp(run.Player.LogScale - coverage);
            SimTuning tuning = run.Definition.Tuning;
            return tuning.ViewHalfHeight / MathF.Max(swell, MinSwell);
        }

        /// <summary>Half the height of the view, in player radii, once the camera has caught up.</summary>
        public static float HalfHeight(RunSimulation run)
        {
            return HalfHeight(run, SettledCoverage(run));
        }
    }
}
