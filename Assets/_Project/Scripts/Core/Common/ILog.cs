namespace IncrementalGalaxy.Core.Common
{
    /// <summary>
    /// Logging for Core, which cannot use UnityEngine.Debug.
    /// </summary>
    public interface ILog
    {
        void Info(string message);

        void Warn(string message);

        void Error(string message);
    }
}
