using System;
using System.Globalization;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Economy;
using IncrementalGalaxy.Core.Formatting;
using IncrementalGalaxy.Core.Progression;
using IncrementalGalaxy.Core.Session;
using IncrementalGalaxy.Core.Settings;
using IncrementalGalaxy.Runtime.UI;

namespace IncrementalGalaxy.Runtime.App
{
    /// <summary>
    /// Connects the skill tree screen to the player's profile: shows what can be bought, buys
    /// it, and says in words why a node is locked.
    /// </summary>
    public sealed class TreePresenter : IDisposable
    {
        private readonly SkillTreeView _view;
        private readonly GameDefinition _definition;
        private readonly SettingsService _settings;
        private GameSession _session;

        public TreePresenter(SkillTreeView view, GameDefinition definition, SettingsService settings)
        {
            _view = view ?? throw new ArgumentNullException(nameof(view));
            _definition = definition ?? throw new ArgumentNullException(nameof(definition));
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
            _view.NodeActivated += OnNodeActivated;
            _settings.Changed += OnSettingsChanged;
        }

        /// <summary>Raised after a node level has been bought.</summary>
        public event Action<SkillNodeDef> NodeBought;

        /// <summary>Shows the tree for a profile.</summary>
        public void Open(GameSession session)
        {
            _session = session ?? throw new ArgumentNullException(nameof(session));
            Refresh();
        }

        public void Close()
        {
            _session = null;
        }

        public void Dispose()
        {
            _view.NodeActivated -= OnNodeActivated;
            _settings.Changed -= OnSettingsChanged;
        }

        private static string CurrencyName(CurrencyType currency, double amount)
        {
            if (currency == CurrencyType.Stardust)
            {
                return "stardust";
            }

            return amount == 1d ? "element" : "elements";
        }

        private void Refresh()
        {
            if (_session == null)
            {
                return;
            }

            Profile profile = _session.Profile;
            _view.Refresh(profile.Tree, profile.Wallet, StageName(profile.BestStage), profile.BestStage, _settings.Notation, Describe);
        }

        private string StageName(int index)
        {
            int clamped = Math.Clamp(index, 0, _definition.Stages.Count - 1);
            return _definition.Stages[clamped].Name;
        }

        private void OnSettingsChanged(SettingsData data)
        {
            Refresh();
        }

        private void OnNodeActivated(SkillNodeDef node)
        {
            if (_session == null)
            {
                return;
            }

            if (_session.TryBuy(node))
            {
                Refresh();
                _view.Celebrate(node);
                NodeBought?.Invoke(node);
            }
            else
            {
                _view.Refuse(node);
            }
        }

        /// <summary>One line on where the node stands: its level and price, or what unlocks it.</summary>
        private string Describe(SkillNodeDef node)
        {
            if (_session == null)
            {
                return string.Empty;
            }

            Profile profile = _session.Profile;
            SkillTreeState tree = profile.Tree;
            int level = tree.GetLevel(node.Id);
            switch (tree.GetStatus(node, profile.BestStage))
            {
                case SkillNodeStatus.Maxed:
                    return node.MaxLevel > 1 ? $"Level {level}/{node.MaxLevel}. Fully upgraded." : "Owned.";

                case SkillNodeStatus.StageLocked:
                    return $"Reach {StageName(node.RequiredStage)} in a run to unlock this.";

                case SkillNodeStatus.Revealed:
                    return "Buy a node that leads here first.";

                case SkillNodeStatus.Hidden:
                    return string.Empty;

                default:
                    double cost = tree.GetNextCost(node);
                    string price = $"{NumberFormatter.Format(cost, _settings.Notation)} {CurrencyName(node.Currency, cost)}";
                    string progress = node.MaxLevel > 1 ? $"Level {level.ToString(CultureInfo.InvariantCulture)}/{node.MaxLevel}.  " : string.Empty;
                    double missing = cost - profile.Wallet.Get(node.Currency);
                    return missing > 0d
                        ? $"{progress}Costs {price}. You need {NumberFormatter.Format(Math.Ceiling(missing), _settings.Notation)} more."
                        : $"{progress}Costs {price}. Select it to buy.";
            }
        }
    }
}
