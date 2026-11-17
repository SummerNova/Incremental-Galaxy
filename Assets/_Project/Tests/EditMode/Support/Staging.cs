using System;
using System.Collections.Generic;
using System.Globalization;
using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Simulation;
using IncrementalGalaxy.Core.Simulation.Systems;

namespace IncrementalGalaxy.Tests.EditMode.Support
{
    /// <summary>
    /// Sets up a situation in a game that is running in the editor, to look at what the game
    /// then does with it. It lives with the tests because they are the one place that may
    /// reach into the simulation. Hand <see cref="Steps"/> to the play driver, and its scripts
    /// can stage things.
    /// </summary>
    public static class Staging
    {
        private const float Seed = 0.5f;

        /// <summary>
        /// The steps a play driver script can stage things with. "hit:0.9,8,3.5" sends a rival
        /// of radius 0.9 at the player at a speed of 8, from 3.5 radii away.
        /// </summary>
        public static IReadOnlyDictionary<string, Action<RunSimulation, string>> Steps()
        {
            return new Dictionary<string, Action<RunSimulation, string>>
            {
                ["hit"] = (run, argument) =>
                {
                    string[] parts = argument.Split(',');
                    RivalAtPlayer(run, Number(parts[0]), Number(parts[1]), Number(parts[2]));
                },
            };
        }

        /// <summary>
        /// Puts a rival of the stage's own kind to the right of the player, flying at it. What
        /// happens next is the game's own doing, so a shot of it shows a real impact in view.
        /// </summary>
        /// <param name="radius">The rival's radius, in player radii.</param>
        /// <param name="speed">How fast the two close on each other.</param>
        /// <param name="distance">How far apart their middles start, in player radii.</param>
        public static void RivalAtPlayer(RunSimulation run, float radius, float speed, float distance)
        {
            Vec2 position = run.Player.Position + (Vec2.Right * distance);
            Vec2 velocity = run.Player.Velocity - (Vec2.Right * speed);
            run.Bodies.Add(position, velocity, radius, Fragments.PlayerFragmentType(run.Context), Seed);
        }

        private static float Number(string text)
        {
            return float.Parse(text, CultureInfo.InvariantCulture);
        }
    }
}
