using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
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
    /// it, and says in words what a node does, what its next level changes, how it is used
    /// in a run, and why it is locked.
    /// </summary>
    public sealed class TreePresenter : IDisposable
    {
        private const string NextLevelTitle = "NEXT LEVEL, AT THE START OF A RUN";
        private const string TopLevelTitle = "AT THE START OF A RUN";
        private const string UnknownNode = "something not yet revealed";

        private static readonly SkillNodeDetail HiddenDetail = new SkillNodeDetail
        {
            Name = "Unknown",
            Effect = "Buy the nodes leading here to reveal it.",
        };

        private readonly SkillTreeView _view;
        private readonly GameDefinition _definition;
        private readonly SettingsService _settings;
        private readonly ControlHints _hints;
        private readonly List<SkillNodeDef> _missing = new List<SkillNodeDef>();
        private GameSession _session;

        public TreePresenter(SkillTreeView view, GameDefinition definition, SettingsService settings, ControlHints hints)
        {
            _view = view ?? throw new ArgumentNullException(nameof(view));
            _definition = definition ?? throw new ArgumentNullException(nameof(definition));
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
            _hints = hints ?? throw new ArgumentNullException(nameof(hints));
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

        /// <summary>The branch a node belongs to, and whether it is a milestone, a bridge or a resonance.</summary>
        private static string KindOf(SkillNodeDef node)
        {
            if (node.NeedsEveryParent)
            {
                return "Bridge";
            }

            if (node.ScalesWith.HasValue)
            {
                return "Resonance with " + node.ScalesWith.Value;
            }

            string branch = node.Branch == SkillBranch.Core ? "Root" : node.Branch.ToString();
            return node.Currency == CurrencyType.Elements ? branch + " milestone" : branch;
        }

        private static bool Requires(SkillNodeDef node, string parentId)
        {
            for (int i = 0; i < node.Requires.Count; i++)
            {
                if (node.Requires[i] == parentId)
                {
                    return true;
                }
            }

            return false;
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

        /// <summary>Everything the detail card says about a node, for the player as they stand now.</summary>
        private SkillNodeDetail Describe(SkillNodeDef node)
        {
            if (_session == null)
            {
                return HiddenDetail;
            }

            Profile profile = _session.Profile;
            SkillTreeState tree = profile.Tree;
            SkillNodeStatus status = tree.GetStatus(node, profile.BestStage);
            if (status == SkillNodeStatus.Hidden)
            {
                return HiddenDetail;
            }

            int level = tree.GetLevel(node.Id);
            bool hasNext = level < node.MaxLevel;
            return new SkillNodeDetail
            {
                Name = node.Name,
                Kind = KindOf(node),
                Level = level,
                MaxLevel = node.MaxLevel,
                Effect = EffectOf(node, tree),
                ChangesTitle = hasNext ? NextLevelTitle : TopLevelTitle,
                Changes = ChangesOf(node, tree, hasNext),
                HowTo = WithControls(node.HowTo),
                Status = StatusOf(node, profile, status, level),
                IsReady = _session.CanBuy(node),
                LeadsTo = LeadsTo(node, profile),
            };
        }

        /// <summary>What the node does. A resonance also says how many levels it counts right now.</summary>
        private static string EffectOf(SkillNodeDef node, SkillTreeState tree)
        {
            if (!node.ScalesWith.HasValue)
            {
                return node.Description;
            }

            int owned = tree.LevelsIn(node.ScalesWith.Value);
            return $"{node.Description} You own {owned.ToString(CultureInfo.InvariantCulture)}.";
        }

        /// <summary>Which nodes the player still has to buy before this one opens.</summary>
        private string OpensWith(SkillNodeDef node, SkillTreeState tree)
        {
            tree.MissingParents(node, _missing);
            if (_missing.Count == 0)
            {
                return "Buy a node that leads here first.";
            }

            StringBuilder names = new StringBuilder();
            string joiner = node.NeedsEveryParent ? " and " : " or ";
            for (int i = 0; i < _missing.Count; i++)
            {
                names.Append(i > 0 ? joiner : string.Empty).Append(_missing[i].Name);
            }

            return node.NeedsEveryParent ? $"A bridge between two branches. Buy {names} to open it." : $"Buy {names} to open it.";
        }

        /// <summary>Each stat the node touches: what a run starts with now, and with the next level.</summary>
        private IReadOnlyList<SkillDetailLine> ChangesOf(SkillNodeDef node, SkillTreeState tree, bool hasNext)
        {
            IReadOnlyList<StatChange> changes = SkillPreview.NextLevel(_definition, tree, node);
            SkillDetailLine[] lines = new SkillDetailLine[changes.Count];
            for (int i = 0; i < lines.Length; i++)
            {
                StatChange change = changes[i];
                string now = StatFormatter.Format(change.Stat, change.Now, change.Start);
                string next = hasNext ? StatFormatter.Format(change.Stat, change.Next, change.Start) : string.Empty;
                lines[i] = new SkillDetailLine(StatFormatter.Name(change.Stat), now, next);
            }

            return lines;
        }

        /// <summary>Puts the player's own controls into a line of help.</summary>
        private string WithControls(string line)
        {
            if (string.IsNullOrEmpty(line) || line.IndexOf('{') < 0)
            {
                return line ?? string.Empty;
            }

            return line
                .Replace("{move}", _hints.Move)
                .Replace("{dash}", _hints.Dash)
                .Replace("{surge}", _hints.Surge)
                .Replace("{shockwave}", _hints.Shockwave);
        }

        /// <summary>The names of the nodes this one opens the way to.</summary>
        private string LeadsTo(SkillNodeDef node, Profile profile)
        {
            StringBuilder names = new StringBuilder();
            bool hasUnknown = false;
            foreach (SkillNodeDef other in _definition.Tree.Nodes)
            {
                if (!Requires(other, node.Id))
                {
                    continue;
                }

                if (profile.Tree.GetStatus(other, profile.BestStage) == SkillNodeStatus.Hidden)
                {
                    hasUnknown = true;
                    continue;
                }

                names.Append(names.Length > 0 ? ", " : string.Empty).Append(other.Name);
            }

            if (hasUnknown)
            {
                names.Append(names.Length > 0 ? ", and " : string.Empty).Append(UnknownNode);
            }

            return names.Length > 0 ? "Leads to " + names + "." : string.Empty;
        }

        /// <summary>One line on where the node stands: its price, or what unlocks it.</summary>
        private string StatusOf(SkillNodeDef node, Profile profile, SkillNodeStatus status, int level)
        {
            switch (status)
            {
                case SkillNodeStatus.Maxed:
                    return node.MaxLevel > 1 ? "Fully upgraded." : "Owned.";

                case SkillNodeStatus.StageLocked:
                    return $"Reach {StageName(node.RequiredStage)} in a run to unlock this.";

                case SkillNodeStatus.Revealed:
                    return OpensWith(node, profile.Tree);

                default:
                    double cost = profile.Tree.GetNextCost(node);
                    string price = $"{NumberFormatter.Format(cost, _settings.Notation)} {CurrencyName(node.Currency, cost)}";
                    string what = level > 0 ? "Level " + (level + 1).ToString(CultureInfo.InvariantCulture) : "This";
                    double missing = cost - profile.Wallet.Get(node.Currency);
                    return missing > 0d
                        ? $"{what} costs {price}. You need {NumberFormatter.Format(Math.Ceiling(missing), _settings.Notation)} more."
                        : $"{what} costs {price}. Select it to buy.";
            }
        }
    }
}
