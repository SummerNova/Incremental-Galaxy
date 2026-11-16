using System;
using IncrementalGalaxy.Core.Simulation;
using UnityEngine;

namespace IncrementalGalaxy.Runtime.Run
{
    /// <summary>
    /// Steps the current run at a fixed rate, whatever the frame rate, and tells listeners when
    /// it starts and ends. Views draw between steps using <see cref="Alpha"/>.
    /// </summary>
    public sealed class RunController
    {
        public const float Step = 1f / 60f;

        /// <summary>A slow frame may catch up this many steps, then the rest of the time is dropped.</summary>
        private const int MaxStepsPerFrame = 5;

        private float _accumulator;
        private float _freezeLeft;
        private bool _endReported;

        public RunSimulation Simulation { get; private set; }

        public bool HasRun => Simulation != null;

        public bool IsPaused { get; set; }

        /// <summary>How far between the last two steps this frame falls, from 0 to 1.</summary>
        public float Alpha { get; private set; } = 1f;

        public event Action<RunSimulation> RunStarted;

        /// <summary>Raised once, on the frame the run's clock runs out or the run otherwise ends.</summary>
        public event Action<RunSimulation> RunEnded;

        public void Begin(RunSimulation simulation)
        {
            Simulation = simulation ?? throw new ArgumentNullException(nameof(simulation));
            _accumulator = 0f;
            _freezeLeft = 0f;
            _endReported = false;
            IsPaused = false;
            Alpha = 1f;
            RunStarted?.Invoke(simulation);
        }

        /// <summary>Drops the current run without reporting an ending.</summary>
        public void Clear()
        {
            Simulation = null;
        }

        /// <summary>
        /// Holds the simulation still for a moment. A few frames of stillness on a big hit makes
        /// it land harder.
        /// </summary>
        public void Freeze(float seconds)
        {
            _freezeLeft = Mathf.Max(_freezeLeft, seconds);
        }

        /// <summary>
        /// Advances the run. Button presses in "input" reach exactly one step. Returns how many
        /// steps ran, so the caller knows whether the presses were used.
        /// </summary>
        public int Tick(float deltaTime, in PlayerIntent input)
        {
            if (Simulation == null || IsPaused)
            {
                return 0;
            }

            if (_freezeLeft > 0f)
            {
                _freezeLeft -= deltaTime;
                return 0;
            }

            _accumulator += deltaTime;
            int steps = 0;
            PlayerIntent stepInput = input;
            while (_accumulator >= Step && steps < MaxStepsPerFrame)
            {
                Simulation.Tick(Step, in stepInput);
                _accumulator -= Step;
                steps++;

                // Only the first step sees the presses. Held movement carries on.
                stepInput = new PlayerIntent(input.Move, input.Aim, false, false, false);
            }

            if (steps == MaxStepsPerFrame)
            {
                _accumulator = 0f;
            }

            Alpha = Mathf.Clamp01(_accumulator / Step);
            if (Simulation.State.HasEnded && !_endReported)
            {
                _endReported = true;
                RunEnded?.Invoke(Simulation);
            }

            return steps;
        }
    }
}
