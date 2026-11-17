using UnityEngine.UIElements;

namespace IncrementalGalaxy.Runtime.UI
{
    /// <summary>
    /// The card on the skill tree that explains the node under the pointer or in focus: what
    /// it does, what the next level changes in numbers, how it is used in a run, what it
    /// costs or what unlocks it, and where it leads.
    /// </summary>
    public sealed class SkillDetailCard : VisualElement
    {
        private const string Arrow = "→";
        private const string HowTitle = "IN A RUN";

        private readonly Label _name;
        private readonly Label _kind;
        private readonly VisualElement _pips;
        private readonly Label _effect;
        private readonly Label _changesTitle;
        private readonly VisualElement _changes;
        private readonly Label _howTitle;
        private readonly Label _howTo;
        private readonly Label _status;
        private readonly Label _leadsTo;

        public SkillDetailCard()
        {
            AddToClassList("detail");

            // The tree behind it stays draggable through the card.
            pickingMode = PickingMode.Ignore;

            _name = Ui.Text(string.Empty, "detail__name");
            _kind = Ui.Text(string.Empty, "detail__kind");
            _pips = Ui.Box("detail__pips");
            _effect = Ui.Text(string.Empty, "detail__body");
            _changesTitle = Ui.Text(string.Empty, "detail__title");
            _changes = Ui.Box("detail__changes");
            _howTitle = Ui.Text(HowTitle, "detail__title");
            _howTo = Ui.Text(string.Empty, "detail__how");
            _status = Ui.Text(string.Empty, "detail__status");
            _leadsTo = Ui.Text(string.Empty, "detail__leads");

            this.With(
                Ui.Box("detail__head").With(_name, _kind),
                _pips,
                _effect,
                _changesTitle,
                _changes,
                _howTitle,
                _howTo,
                _status,
                _leadsTo);
            IgnorePicking(this);
        }

        /// <summary>Shows a plain message, for when no node is picked.</summary>
        public void ShowHelp(string title, string text)
        {
            Show(new SkillNodeDetail { Name = title, Effect = text });
        }

        public void Show(SkillNodeDetail detail)
        {
            _name.text = detail.Name;
            _kind.text = detail.Kind;
            _kind.SetShown(detail.Kind.Length > 0);
            _effect.text = detail.Effect;

            ShowPips(detail.Level, detail.MaxLevel);
            ShowChanges(detail);

            _howTo.text = detail.HowTo;
            _howTitle.SetShown(detail.HowTo.Length > 0);
            _howTo.SetShown(detail.HowTo.Length > 0);

            _status.text = detail.Status;
            _status.SetShown(detail.Status.Length > 0);
            _status.EnableInClassList("detail__status--ready", detail.IsReady);

            _leadsTo.text = detail.LeadsTo;
            _leadsTo.SetShown(detail.LeadsTo.Length > 0);
        }

        private static void IgnorePicking(VisualElement element)
        {
            element.pickingMode = PickingMode.Ignore;
            foreach (VisualElement child in element.Children())
            {
                IgnorePicking(child);
            }
        }

        /// <summary>One small mark for each level the node has, lit for the levels owned.</summary>
        private void ShowPips(int level, int maxLevel)
        {
            _pips.Clear();
            _pips.SetShown(maxLevel > 0);
            for (int i = 0; i < maxLevel; i++)
            {
                VisualElement pip = Ui.Box("pip");
                pip.EnableInClassList("pip--on", i < level);
                pip.pickingMode = PickingMode.Ignore;
                _pips.Add(pip);
            }
        }

        private void ShowChanges(SkillNodeDetail detail)
        {
            _changes.Clear();
            bool hasAny = detail.Changes.Count > 0;
            _changesTitle.text = detail.ChangesTitle;
            _changesTitle.SetShown(hasAny);
            _changes.SetShown(hasAny);
            for (int i = 0; i < detail.Changes.Count; i++)
            {
                SkillDetailLine line = detail.Changes[i];
                VisualElement row = Ui.Box("detail__row").With(
                    Ui.Text(line.Label, "detail__label"),
                    Ui.Text(line.Now, "detail__now"));
                if (line.Next.Length > 0)
                {
                    row.Add(Ui.Text(Arrow, "detail__arrow"));
                    row.Add(Ui.Text(line.Next, "detail__next"));
                }

                IgnorePicking(row);
                _changes.Add(row);
            }
        }
    }
}
