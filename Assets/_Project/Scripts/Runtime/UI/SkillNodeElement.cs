using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Economy;
using IncrementalGalaxy.Core.Progression;
using UnityEngine.UIElements;

namespace IncrementalGalaxy.Runtime.UI
{
    /// <summary>
    /// One node on the skill tree screen. It can take focus, so the tree works with a
    /// controller or keyboard as well as the mouse.
    /// </summary>
    public sealed class SkillNodeElement : VisualElement
    {
        private const long PopMs = 160;
        private const long RefuseMs = 90;

        private static readonly string[] StatusClasses =
        {
            "node--hidden", "node--revealed", "node--locked", "node--available", "node--owned", "node--maxed",
        };

        private readonly Label _name;
        private readonly Label _level;
        private readonly Label _cost;

        public SkillNodeElement(SkillNodeDef definition)
        {
            Definition = definition;
            AddToClassList("node");
            AddToClassList("node--" + definition.Branch.ToString().ToLowerInvariant());
            if (definition.Currency == CurrencyType.Elements)
            {
                AddToClassList("node--milestone");
            }

            _name = Ui.Text(definition.Name, "node__name");
            _level = Ui.Text(string.Empty, "node__level");
            _cost = Ui.Text(string.Empty, "node__cost");

            // Clicks land on the node itself, never on the text inside it.
            _name.pickingMode = PickingMode.Ignore;
            _level.pickingMode = PickingMode.Ignore;
            _cost.pickingMode = PickingMode.Ignore;
            Add(_name);
            Add(_level);
            Add(_cost);
        }

        public SkillNodeDef Definition { get; }

        public SkillNodeStatus Status { get; private set; }

        public void Refresh(SkillNodeStatus status, int level, string costText, bool affordable)
        {
            Status = status;
            for (int i = 0; i < StatusClasses.Length; i++)
            {
                EnableInClassList(StatusClasses[i], i == (int)status);
            }

            bool hidden = status == SkillNodeStatus.Hidden;
            focusable = !hidden;
            _name.text = hidden ? "?" : Definition.Name;
            _level.text = hidden ? string.Empty : (Definition.MaxLevel > 1 ? $"{level}/{Definition.MaxLevel}" : (level > 0 ? "OWNED" : string.Empty));
            _cost.text = hidden || status == SkillNodeStatus.Maxed ? string.Empty : costText;
            EnableInClassList("node--affordable", affordable);
        }

        /// <summary>A quick swell when a level is bought.</summary>
        public void Pop()
        {
            AddToClassList("node--pop");
            schedule.Execute(() => RemoveFromClassList("node--pop")).ExecuteLater(PopMs);
        }

        /// <summary>A quick sideways nudge when the node can't be bought.</summary>
        public void Refuse()
        {
            AddToClassList("node--refuse");
            schedule.Execute(() => RemoveFromClassList("node--refuse")).ExecuteLater(RefuseMs);
        }
    }
}
