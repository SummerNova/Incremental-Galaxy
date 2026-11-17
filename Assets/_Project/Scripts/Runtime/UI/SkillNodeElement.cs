using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Economy;
using IncrementalGalaxy.Core.Progression;
using UnityEngine;
using UnityEngine.UIElements;

namespace IncrementalGalaxy.Runtime.UI
{
    /// <summary>
    /// One node on the skill tree screen. It can take focus, so the tree works with a
    /// controller or keyboard as well as the mouse. Around it, it draws a ring that fills
    /// with the levels owned, and a soft halo once it is owned or can be bought.
    /// </summary>
    public sealed class SkillNodeElement : VisualElement
    {
        private const long PopMs = 160;
        private const long RefuseMs = 90;

        /// <summary>The level ring: how far outside the node it runs, and how thick it is.</summary>
        private const float RingGap = 7f;
        private const float RingWidth = 4f;
        private const float RingTrackAlpha = 0.18f;

        /// <summary>
        /// The halo: this many soft circles, each this much wider than the last. It is strong on a
        /// node that can be bought now and faint on one that is only owned, so a tree that is
        /// mostly owned stays calm and what is on offer stands out.
        /// </summary>
        private const int HaloSteps = 3;
        private const float HaloStep = 9f;
        private const float ReadyHaloAlpha = 0.13f;
        private const float OwnedHaloAlpha = 0.045f;

        /// <summary>The ring starts at the top of the node.</summary>
        private const float RingStartDegrees = -90f;

        private static readonly CustomStyleProperty<Color> AccentProperty = new CustomStyleProperty<Color>("--node-accent");
        private static readonly CustomStyleProperty<Color> ReadyProperty = new CustomStyleProperty<Color>("--node-ready");

        private static readonly string[] StatusClasses =
        {
            "node--hidden", "node--revealed", "node--locked", "node--available", "node--owned", "node--maxed",
        };

        private readonly Label _name;
        private readonly Label _level;
        private readonly Label _cost;
        private Color _accent = Color.white;
        private Color _ready = Color.yellow;
        private int _levelOwned;
        private bool _isAffordable;

        public SkillNodeElement(SkillNodeDef definition)
        {
            Definition = definition;
            AddToClassList("node");
            AddToClassList("node--" + definition.Branch.ToString().ToLowerInvariant());
            if (definition.Currency == CurrencyType.Elements)
            {
                AddToClassList("node--milestone");
            }

            if (definition.NeedsEveryParent)
            {
                AddToClassList("node--bridge");
            }

            if (definition.ScalesWith.HasValue)
            {
                AddToClassList("node--resonance");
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
            generateVisualContent += OnGenerateVisualContent;
            RegisterCallback<CustomStyleResolvedEvent>(OnCustomStyleResolved);
        }

        public SkillNodeDef Definition { get; }

        public SkillNodeStatus Status { get; private set; }

        public void Refresh(SkillNodeStatus status, int level, string costText, bool affordable)
        {
            Status = status;
            _levelOwned = level;
            _isAffordable = affordable;
            for (int i = 0; i < StatusClasses.Length; i++)
            {
                EnableInClassList(StatusClasses[i], i == (int)status);
            }

            // A node too far off to know is only a dim point on the chart.
            bool hidden = status == SkillNodeStatus.Hidden;
            focusable = !hidden;
            _name.text = hidden ? string.Empty : Definition.Name;
            _level.text = hidden ? string.Empty : (Definition.MaxLevel > 1 ? $"{level}/{Definition.MaxLevel}" : (level > 0 ? "OWNED" : string.Empty));
            _cost.text = hidden || status == SkillNodeStatus.Maxed ? string.Empty : costText;
            EnableInClassList("node--affordable", affordable);
            MarkDirtyRepaint();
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

        private void OnCustomStyleResolved(CustomStyleResolvedEvent evt)
        {
            if (evt.customStyle.TryGetValue(AccentProperty, out Color accent))
            {
                _accent = accent;
            }

            if (evt.customStyle.TryGetValue(ReadyProperty, out Color ready))
            {
                _ready = ready;
            }

            MarkDirtyRepaint();
        }

        private void OnGenerateVisualContent(MeshGenerationContext context)
        {
            if (Status == SkillNodeStatus.Hidden)
            {
                return;
            }

            Rect bounds = contentRect;
            Vector2 center = bounds.center;
            float radius = Mathf.Min(bounds.width, bounds.height) * 0.5f;
            Painter2D painter = context.painter2D;

            // A halo in the branch's colour once owned, or in gold when it can be bought now.
            bool isOwned = _levelOwned > 0;
            if (isOwned || _isAffordable)
            {
                Color halo = _isAffordable ? _ready : _accent;
                for (int i = HaloSteps; i >= 1; i--)
                {
                    halo.a = (_isAffordable ? ReadyHaloAlpha : OwnedHaloAlpha) * (HaloSteps - i + 1) / HaloSteps;
                    painter.fillColor = halo;
                    painter.BeginPath();
                    painter.Arc(center, radius + (HaloStep * i), 0f, 360f);
                    painter.Fill();
                }
            }

            // The ring: a faint track all the way round, and the levels owned drawn over it.
            float ringRadius = radius + RingGap;
            Color track = _accent;
            track.a = RingTrackAlpha;
            painter.lineWidth = RingWidth;
            painter.lineCap = LineCap.Butt;
            painter.strokeColor = track;
            painter.BeginPath();
            painter.Arc(center, ringRadius, 0f, 360f);
            painter.Stroke();

            if (isOwned)
            {
                float share = Mathf.Clamp01(_levelOwned / (float)Mathf.Max(1, Definition.MaxLevel));
                painter.strokeColor = _accent;
                painter.BeginPath();
                painter.Arc(center, ringRadius, RingStartDegrees, RingStartDegrees + (360f * share));
                painter.Stroke();
            }
        }
    }
}
