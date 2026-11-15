using System;
using IncrementalGalaxy.Core.Persistence;
using UnityEngine;

namespace IncrementalGalaxy.Runtime.Persistence
{
    /// <summary>
    /// Writes save and settings data as JSON with Unity's built-in serializer.
    /// </summary>
    public sealed class JsonSaveSerializer : ISaveSerializer
    {
        public string Serialize<T>(T data)
            where T : class
        {
            return JsonUtility.ToJson(data, true);
        }

        public bool TryDeserialize<T>(string text, out T data)
            where T : class
        {
            data = null;
            if (string.IsNullOrWhiteSpace(text))
            {
                return false;
            }

            try
            {
                data = JsonUtility.FromJson<T>(text);
                return data != null;
            }
            catch (ArgumentException)
            {
                // Unity throws this for malformed JSON. A damaged file is expected, not exceptional.
                return false;
            }
        }
    }
}
