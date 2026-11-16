namespace IncrementalGalaxy.Core.Common
{
    /// <summary>
    /// A log that drops everything. Used in tests and headless simulations.
    /// </summary>
    public sealed class NullLog : ILog
    {
        public void Info(string message)
        {
        }

        public void Warn(string message)
        {
        }

        public void Error(string message)
        {
        }
    }
}
