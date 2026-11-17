namespace IncrementalGalaxy.Core.Simulation
{
    /// <summary>
    /// Told when each part of a simulation step finishes, so a balance or profiling tool can
    /// time the parts and find the slow one. The tool owns the clock: the simulation only
    /// marks the moments. A run without a profiler marks nothing.
    /// </summary>
    public interface IStepProfiler
    {
        /// <summary>A step is about to start.</summary>
        void BeginStep();

        /// <summary>The named part of the step has just finished.</summary>
        void EndPart(StepPart part);
    }
}
