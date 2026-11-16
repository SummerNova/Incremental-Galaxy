using IncrementalGalaxy.Core.Common;
using UnityEngine;

namespace IncrementalGalaxy.Runtime.Common
{
    /// <summary>
    /// Sends Core's log messages to the Unity console.
    /// </summary>
    public sealed class UnityLog : ILog
    {
        public void Info(string message)
        {
            Debug.Log(message);
        }

        public void Warn(string message)
        {
            Debug.LogWarning(message);
        }

        public void Error(string message)
        {
            Debug.LogError(message);
        }
    }
}
