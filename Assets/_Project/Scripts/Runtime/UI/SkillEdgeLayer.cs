using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace IncrementalGalaxy.Runtime.UI
{
    /// <summary>
    /// Draws the lines between skill nodes with UI Toolkit's vector painter. The line colours
    /// come from the style sheet, so they can be restyled without touching code.
    /// </summary>
    public sealed class SkillEdgeLayer : VisualElement
    {
        private const float LineWidth = 5f;

        private static readonly CustomStyleProperty<Color> OwnedColorProperty = new CustomStyleProperty<Color>("--edge-owned-color");
        private static readonly CustomStyleProperty<Color> OpenColorProperty = new CustomStyleProperty<Color>("--edge-open-color");
        private static readonly CustomStyleProperty<Color> HiddenColorProperty = new CustomStyleProperty<Color>("--edge-hidden-color");

        private readonly List<Edge> _edges = new List<Edge>();
        private Color _ownedColor = Color.white;
        private Color _openColor = Color.gray;
        private Color _hiddenColor = Color.clear;

        public SkillEdgeLayer()
        {
            AddToClassList("tree__edges");
            pickingMode = PickingMode.Ignore;
            generateVisualContent += OnGenerateVisualContent;
            RegisterCallback<CustomStyleResolvedEvent>(OnCustomStyleResolved);
        }

        public void ClearEdges()
        {
            _edges.Clear();
        }

        public void AddEdge(Vector2 from, Vector2 to, SkillEdgeKind kind)
        {
            _edges.Add(new Edge(from, to, kind));
        }

        /// <summary>Call after the edges change, so the layer is drawn again.</summary>
        public void Redraw()
        {
            MarkDirtyRepaint();
        }

        private void OnCustomStyleResolved(CustomStyleResolvedEvent evt)
        {
            if (evt.customStyle.TryGetValue(OwnedColorProperty, out Color owned))
            {
                _ownedColor = owned;
            }

            if (evt.customStyle.TryGetValue(OpenColorProperty, out Color open))
            {
                _openColor = open;
            }

            if (evt.customStyle.TryGetValue(HiddenColorProperty, out Color hidden))
            {
                _hiddenColor = hidden;
            }

            MarkDirtyRepaint();
        }

        private Color ColorOf(SkillEdgeKind kind)
        {
            switch (kind)
            {
                case SkillEdgeKind.Owned:
                    return _ownedColor;
                case SkillEdgeKind.Open:
                    return _openColor;
                default:
                    return _hiddenColor;
            }
        }

        private void OnGenerateVisualContent(MeshGenerationContext context)
        {
            Painter2D painter = context.painter2D;
            painter.lineWidth = LineWidth;
            painter.lineCap = LineCap.Round;
            foreach (Edge edge in _edges)
            {
                painter.strokeColor = ColorOf(edge.Kind);
                painter.BeginPath();
                painter.MoveTo(edge.From);
                painter.LineTo(edge.To);
                painter.Stroke();
            }
        }

        private readonly struct Edge
        {
            public readonly Vector2 From;
            public readonly Vector2 To;
            public readonly SkillEdgeKind Kind;

            public Edge(Vector2 from, Vector2 to, SkillEdgeKind kind)
            {
                From = from;
                To = to;
                Kind = kind;
            }
        }
    }
}
