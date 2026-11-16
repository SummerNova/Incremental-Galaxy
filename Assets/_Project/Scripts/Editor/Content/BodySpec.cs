using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Runtime.Config;
using UnityEngine;

namespace IncrementalGalaxy.Editor.Content
{
    /// <summary>
    /// A placeholder body type: its rules and its look.
    /// </summary>
    internal sealed class BodySpec
    {
        public BodySpec(BodyTypeDef definition, BodyLook look, Color colorA, Color colorB, float glow)
        {
            Definition = definition;
            Look = look;
            ColorA = colorA;
            ColorB = colorB;
            Glow = glow;
        }

        public BodyTypeDef Definition { get; }

        public BodyLook Look { get; }

        public Color ColorA { get; }

        public Color ColorB { get; }

        public float Glow { get; }
    }
}
