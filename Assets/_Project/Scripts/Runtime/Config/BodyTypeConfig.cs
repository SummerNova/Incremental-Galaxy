using IncrementalGalaxy.Core.Definitions;
using UnityEngine;

namespace IncrementalGalaxy.Runtime.Config
{
    /// <summary>
    /// One kind of space body: its gameplay values and its placeholder look.
    /// </summary>
    [CreateAssetMenu(menuName = "Incremental Galaxy/Body Type", fileName = "Body_New")]
    public sealed class BodyTypeConfig : ScriptableObject
    {
        [Header("Identity")]
        [Tooltip("Stable id. Never change it once the game has shipped.")]
        [SerializeField] private string _id;
        [SerializeField] private string _displayName;

        [Header("Gameplay")]
        [Tooltip("Mass per radius squared. The player's own density is 1.")]
        [SerializeField] private float _density = 1f;

        [Tooltip("Multiplier on the stardust this body earns while it orbits the player.")]
        [SerializeField] private float _orbitValue = 1f;

        [Tooltip("Stardust paid at once when absorbed, in seconds of a standard orbiter's income.")]
        [SerializeField] private float _absorbStardustSeconds;

        [Tooltip("Adds time to the clock when absorbed, like a comet.")]
        [SerializeField] private bool _addsTime;

        [Tooltip("A rare, more valuable variant. Its spawn chance comes from the Rich Matter stat.")]
        [SerializeField] private bool _isRich;

        [Header("Look (placeholder)")]
        [SerializeField] private BodyLook _look;
        [ColorUsage(false, true)]
        [SerializeField] private Color _colorA = Color.gray;
        [ColorUsage(false, true)]
        [SerializeField] private Color _colorB = Color.black;

        [Tooltip("How strongly the body glows. 0 is unlit rock, and above 1 blooms.")]
        [SerializeField] private float _glow;

        public string Id => _id;

        public string DisplayName => _displayName;

        public BodyLook Look => _look;

        public Color ColorA => _colorA;

        public Color ColorB => _colorB;

        public float Glow => _glow;

        public BodyTypeDef ToDefinition()
        {
            return new BodyTypeDef
            {
                Id = _id,
                Name = _displayName,
                Density = _density,
                OrbitValue = _orbitValue,
                AbsorbStardustSeconds = _absorbStardustSeconds,
                AddsTime = _addsTime,
                IsRich = _isRich,
            };
        }

#if UNITY_EDITOR
        internal void Configure(BodyTypeDef definition, BodyLook look, Color colorA, Color colorB, float glow)
        {
            _id = definition.Id;
            _displayName = definition.Name;
            _density = definition.Density;
            _orbitValue = definition.OrbitValue;
            _absorbStardustSeconds = definition.AbsorbStardustSeconds;
            _addsTime = definition.AddsTime;
            _isRich = definition.IsRich;
            _look = look;
            _colorA = colorA;
            _colorB = colorB;
            _glow = glow;
        }
#endif
    }
}
