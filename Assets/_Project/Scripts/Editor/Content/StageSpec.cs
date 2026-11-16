using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Runtime.Config;
using UnityEngine;

namespace IncrementalGalaxy.Editor.Content
{
    /// <summary>
    /// A placeholder growth stage: its rules, what spawns in it, and the player's look.
    /// Spawns are named by body id here, and become asset references when the config is built.
    /// </summary>
    internal sealed class StageSpec
    {
        public StageDef Definition { get; init; }

        public string Dust { get; init; }

        public string Rock { get; init; }

        public string RichRock { get; init; }

        public string Rival { get; init; }

        public string Hazard { get; init; }

        public BodyLook PlayerLook { get; init; }

        public Color PlayerColorA { get; init; }

        public Color PlayerColorB { get; init; }

        public float PlayerGlow { get; init; }

        public Color Accent { get; init; }
    }
}
