using System.Collections.Generic;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Stats;
using UnityEngine;

namespace IncrementalGalaxy.Runtime.Config
{
    /// <summary>
    /// One growth stage: its rules, what fills space during it, and how the player looks.
    /// </summary>
    [CreateAssetMenu(menuName = "Incremental Galaxy/Stage", fileName = "Stage_New")]
    public sealed class StageConfig : ScriptableObject
    {
        [Header("Identity")]
        [SerializeField] private string _id;
        [SerializeField] private string _displayName;

        [Tooltip("One line on what changes at this stage, shown when the player evolves.")]
        [SerializeField] private string _traitText;

        [Tooltip("The new material the player discovers the first time they reach this stage.")]
        [SerializeField] private string _materialName;

        [Header("Growth")]
        [Tooltip("Real-world mass at the start of the stage, in kilograms. Display only.")]
        [SerializeField] private double _realMassStartKg = 1d;
        [SerializeField] private double _realMassEndKg = 10d;

        [Tooltip("How many times its starting mass the player must reach to evolve.")]
        [SerializeField] private float _massFactor = 100f;

        [Tooltip("How much matter growth takes here, compared with the first stage. At 4, each absorbed body adds a quarter of the mass it would add to an asteroid.")]
        [SerializeField] private float _growthCost = 1f;

        [Tooltip("Elements awarded the first time the player ever evolves into this stage.")]
        [SerializeField] private int _elementsAward;

        [Tooltip("The galaxy to gather in this stage to win: every body in the player's system counts 1, 3 or 5 by size. Only the last stage uses it.")]
        [SerializeField] private int _galaxyTarget;

        [Tooltip("From the first stage with this on, orbit slots grow with every doubling of the player's mass, and keep growing after.")]
        [SerializeField] private bool _growsOrbitSlots;

        [Tooltip("The most moons each rock of this stage spawns with, so space holds whole systems to capture.")]
        [SerializeField] private int _systemMoons;

        [Header("Orbits")]
        [Tooltip("How the player's system is laid out and moves at this stage: its lanes, how far it reaches, and the shape of its orbits.")]
        [SerializeField] private OrbitRegime _orbits = new OrbitRegime();

        [Header("Space")]
        [Tooltip("How many bigger, dangerous bodies to keep around the player.")]
        [SerializeField] private float _hazardCount = 3f;

        [Tooltip("How many bodies of the player's own size to keep around.")]
        [SerializeField] private float _rivalCount = 6f;
        [SerializeField] private List<SpawnEntry> _spawns = new List<SpawnEntry>();

        [Header("Traits")]
        [Tooltip("Stat changes the player gains on reaching this stage. They stack with earlier stages.")]
        [SerializeField] private List<StatModifierEntry> _traits = new List<StatModifierEntry>();

        [Header("Player look (placeholder)")]
        [SerializeField] private BodyLook _playerLook;
        [ColorUsage(false, true)]
        [SerializeField] private Color _playerColorA = Color.white;
        [ColorUsage(false, true)]
        [SerializeField] private Color _playerColorB = Color.gray;
        [SerializeField] private float _playerGlow;

        [Tooltip("Tint for this stage's UI accents and effects.")]
        [SerializeField] private Color _accentColor = Color.white;

        public string Id => _id;

        public string DisplayName => _displayName;

        public string TraitText => _traitText;

        public string MaterialName => _materialName;

        public BodyLook PlayerLook => _playerLook;

        public Color PlayerColorA => _playerColorA;

        public Color PlayerColorB => _playerColorB;

        public float PlayerGlow => _playerGlow;

        public Color AccentColor => _accentColor;

        /// <summary>Builds the Core definition. "allTypes" fixes the index each body type gets.</summary>
        public StageDef ToDefinition(IReadOnlyList<BodyTypeConfig> allTypes)
        {
            List<SpawnEntryDef> spawns = new List<SpawnEntryDef>(_spawns.Count);
            foreach (SpawnEntry entry in _spawns)
            {
                int index = IndexOf(allTypes, entry.Type);
                if (index < 0)
                {
                    Debug.LogError($"Stage '{_id}' spawns a body type that isn't in the game config's list.", this);
                    continue;
                }

                spawns.Add(new SpawnEntryDef { TypeIndex = index, Category = entry.Category, Weight = entry.Weight });
            }

            StatModifier[] traits = new StatModifier[_traits.Count];
            for (int i = 0; i < traits.Length; i++)
            {
                traits[i] = _traits[i].ToModifier();
            }

            return new StageDef
            {
                Id = _id,
                Name = _displayName,
                TraitText = _traitText,
                MaterialName = _materialName,
                RealMassStartKg = _realMassStartKg,
                RealMassEndKg = _realMassEndKg,
                MassFactor = _massFactor,
                GrowthCost = _growthCost,
                ElementsAward = _elementsAward,
                GalaxyTarget = _galaxyTarget,
                GrowsOrbitSlots = _growsOrbitSlots,
                SystemMoons = _systemMoons,
                Orbits = _orbits,
                HazardCount = _hazardCount,
                RivalCount = _rivalCount,
                Traits = traits,
                Spawns = spawns,
            };
        }

        private static int IndexOf(IReadOnlyList<BodyTypeConfig> types, BodyTypeConfig type)
        {
            for (int i = 0; i < types.Count; i++)
            {
                if (types[i] == type)
                {
                    return i;
                }
            }

            return -1;
        }

#if UNITY_EDITOR
        internal void Configure(StageDef definition, List<SpawnEntry> spawns, List<StatModifierEntry> traits, BodyLook playerLook, Color playerColorA, Color playerColorB, float playerGlow, Color accentColor)
        {
            _id = definition.Id;
            _displayName = definition.Name;
            _traitText = definition.TraitText;
            _materialName = definition.MaterialName;
            _realMassStartKg = definition.RealMassStartKg;
            _realMassEndKg = definition.RealMassEndKg;
            _massFactor = definition.MassFactor;
            _growthCost = definition.GrowthCost;
            _elementsAward = definition.ElementsAward;
            _galaxyTarget = definition.GalaxyTarget;
            _growsOrbitSlots = definition.GrowsOrbitSlots;
            _systemMoons = definition.SystemMoons;
            _orbits = definition.Orbits;
            _hazardCount = definition.HazardCount;
            _rivalCount = definition.RivalCount;
            _spawns = spawns;
            _traits = traits;
            _playerLook = playerLook;
            _playerColorA = playerColorA;
            _playerColorB = playerColorB;
            _playerGlow = playerGlow;
            _accentColor = accentColor;
        }
#endif
    }
}
