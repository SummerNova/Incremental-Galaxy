using System;
using System.Collections.Generic;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Economy;
using IncrementalGalaxy.Core.Stats;
using UnityEngine;

namespace IncrementalGalaxy.Runtime.Config
{
    /// <summary>
    /// One skill node, as stored in the skill tree asset.
    /// </summary>
    [Serializable]
    public sealed class SkillNodeEntry
    {
        [Tooltip("Stable id, used by saves. Never rename one that has shipped.")]
        [SerializeField] private string _id;
        [SerializeField] private string _displayName;

        [Tooltip("What one level does, in plain words.")]
        [SerializeField] private string _description;

        [Tooltip("How the player uses it or sees it at work in a run, in one short line. {move}, {dash}, {surge} and {shockwave} stand for the player's own controls.")]
        [SerializeField] private string _howTo;
        [SerializeField] private SkillBranch _branch;

        [Tooltip("Position on the tree screen, in tree units.")]
        [SerializeField] private Vector2 _position;

        [Tooltip("Ids of the nodes this one connects to. Owning any one of them opens it. Empty for the root.")]
        [SerializeField] private List<string> _requires = new List<string>();

        [Tooltip("A bridge between two branches: every node it connects to must be owned, not just one.")]
        [SerializeField] private bool _needsEveryParent;

        [Tooltip("A resonance: each level applies once for every level owned in the branch below.")]
        [SerializeField] private bool _scales;
        [SerializeField] private SkillBranch _scalesWith;
        [SerializeField] private int _maxLevel = 1;
        [SerializeField] private CurrencyType _currency;

        [Tooltip("Price of the first level.")]
        [SerializeField] private double _baseCost = 10d;

        [Tooltip("Each level costs this many times the one before.")]
        [SerializeField] private double _costGrowth = 1.6d;
        [SerializeField] private List<StatModifierEntry> _modifiers = new List<StatModifierEntry>();

        [Tooltip("A feature the first level switches on.")]
        [SerializeField] private FeatureId _unlocks;

        [Tooltip("Index of the growth stage the player must have reached before buying this.")]
        [SerializeField] private int _requiredStage;

        public SkillNodeDef ToDefinition()
        {
            StatModifier[] modifiers = new StatModifier[_modifiers.Count];
            for (int i = 0; i < modifiers.Length; i++)
            {
                modifiers[i] = _modifiers[i].ToModifier();
            }

            return new SkillNodeDef
            {
                Id = _id,
                Name = _displayName,
                Description = _description,
                HowTo = _howTo,
                Branch = _branch,
                X = _position.x,
                Y = _position.y,
                Requires = _requires.ToArray(),
                NeedsEveryParent = _needsEveryParent,
                ScalesWith = _scales ? _scalesWith : (SkillBranch?)null,
                MaxLevel = _maxLevel,
                Currency = _currency,
                BaseCost = _baseCost,
                CostGrowth = _costGrowth,
                Modifiers = modifiers,
                Unlocks = _unlocks,
                RequiredStage = _requiredStage,
            };
        }

#if UNITY_EDITOR
        internal static SkillNodeEntry From(SkillNodeDef definition)
        {
            SkillNodeEntry entry = new SkillNodeEntry
            {
                _id = definition.Id,
                _displayName = definition.Name,
                _description = definition.Description,
                _howTo = definition.HowTo,
                _branch = definition.Branch,
                _position = new Vector2(definition.X, definition.Y),
                _requires = new List<string>(definition.Requires),
                _needsEveryParent = definition.NeedsEveryParent,
                _scales = definition.ScalesWith.HasValue,
                _scalesWith = definition.ScalesWith ?? SkillBranch.Core,
                _maxLevel = definition.MaxLevel,
                _currency = definition.Currency,
                _baseCost = definition.BaseCost,
                _costGrowth = definition.CostGrowth,
                _unlocks = definition.Unlocks,
                _requiredStage = definition.RequiredStage,
            };

            foreach (StatModifier modifier in definition.Modifiers)
            {
                entry._modifiers.Add(new StatModifierEntry(modifier.Stat, modifier.Op, modifier.Value));
            }

            return entry;
        }
#endif
    }
}
