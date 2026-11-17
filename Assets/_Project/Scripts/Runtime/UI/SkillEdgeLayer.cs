using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace IncrementalGalaxy.Runtime.UI
{
    /// <summary>
    /// Draws the chart the skill nodes sit on, with UI Toolkit's vector painter: the rings of
    /// the tree as faint orbits around the root, the lines between nodes, and the dotted
    /// links from a resonance to the branch it counts. Two nodes on one ring are joined along
    /// the ring. The colours come from the style sheet, so they can be restyled without
    /// touching code.
    /// </summary>
    public sealed class SkillEdgeLayer : VisualElement
    {
        private const float LineWidth = 4f;
        private const float RingWidth = 1.5f;

        /// <summary>An owned line is drawn again underneath, this many times as wide, as its glow.</summary>
        private const float GlowWidth = 3.2f;
        private const float GlowAlpha = 0.22f;

        /// <summary>Two nodes whose distances from the root differ by less than this are on one ring.</summary>
        private const float SameRing = 2f;

        /// <summary>A dotted link is drawn as this many dashes, each this share of its step.</summary>
        private const int LinkDashes = 26;
        private const float DashShare = 0.45f;
        private const float LinkWidth = 2.5f;

        /// <summary>How far a dotted link bows toward the root, as a share of the way there.</summary>
        private const float LinkBow = 0.55f;

        private static readonly CustomStyleProperty<Color> OwnedColorProperty = new CustomStyleProperty<Color>("--edge-owned-color");
        private static readonly CustomStyleProperty<Color> OpenColorProperty = new CustomStyleProperty<Color>("--edge-open-color");
        private static readonly CustomStyleProperty<Color> HiddenColorProperty = new CustomStyleProperty<Color>("--edge-hidden-color");
        private static readonly CustomStyleProperty<Color> RingColorProperty = new CustomStyleProperty<Color>("--ring-color");

        private readonly List<Edge> _edges = new List<Edge>();
        private readonly List<Edge> _links = new List<Edge>();
        private readonly List<float> _rings = new List<float>();
        private Vector2 _center;
        private Color _ownedColor = Color.white;
        private Color _openColor = Color.gray;
        private Color _hiddenColor = Color.clear;
        private Color _ringColor = Color.clear;

        public SkillEdgeLayer()
        {
            AddToClassList("tree__edges");
            pickingMode = PickingMode.Ignore;
            generateVisualContent += OnGenerateVisualContent;
            RegisterCallback<CustomStyleResolvedEvent>(OnCustomStyleResolved);
        }

        /// <summary>Sets the orbits drawn around the root: one circle for each radius.</summary>
        public void SetRings(Vector2 center, IReadOnlyList<float> radii)
        {
            _center = center;
            _rings.Clear();
            _rings.AddRange(radii);
            MarkDirtyRepaint();
        }

        public void ClearEdges()
        {
            _edges.Clear();
            _links.Clear();
        }

        public void AddEdge(Vector2 from, Vector2 to, SkillEdgeKind kind)
        {
            _edges.Add(new Edge(from, to, kind));
        }

        /// <summary>Adds a dotted link, from a resonance to the branch whose levels it counts.</summary>
        public void AddLink(Vector2 from, Vector2 to, SkillEdgeKind kind)
        {
            _links.Add(new Edge(from, to, kind));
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

            if (evt.customStyle.TryGetValue(RingColorProperty, out Color ring))
            {
                _ringColor = ring;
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
            painter.lineCap = LineCap.Round;

            painter.lineWidth = RingWidth;
            painter.strokeColor = _ringColor;
            foreach (float radius in _rings)
            {
                painter.BeginPath();
                painter.Arc(_center, radius, 0f, 360f);
                painter.Stroke();
            }

            // The glow of every owned line goes under all the lines, so no glow covers a line.
            foreach (Edge edge in _edges)
            {
                if (edge.Kind == SkillEdgeKind.Owned)
                {
                    Color glow = _ownedColor;
                    glow.a *= GlowAlpha;
                    Trace(painter, edge, glow, LineWidth * GlowWidth);
                }
            }

            foreach (Edge edge in _edges)
            {
                Trace(painter, edge, ColorOf(edge.Kind), LineWidth);
            }

            foreach (Edge link in _links)
            {
                TraceDotted(painter, link, ColorOf(link.Kind));
            }
        }

        /// <summary>One line between two nodes: along their ring when they share one, straight otherwise.</summary>
        private void Trace(Painter2D painter, Edge edge, Color color, float width)
        {
            painter.lineWidth = width;
            painter.strokeColor = color;
            painter.BeginPath();

            float fromRadius = (edge.From - _center).magnitude;
            float toRadius = (edge.To - _center).magnitude;
            if (Mathf.Abs(fromRadius - toRadius) < SameRing && fromRadius > SameRing)
            {
                float start = AngleOf(edge.From);
                float sweep = Mathf.DeltaAngle(start, AngleOf(edge.To));
                painter.Arc(_center, fromRadius, start, start + sweep, sweep < 0f ? ArcDirection.CounterClockwise : ArcDirection.Clockwise);
            }
            else
            {
                painter.MoveTo(edge.From);
                painter.LineTo(edge.To);
            }

            painter.Stroke();
        }

        /// <summary>A dotted curve from one node to another, bowed toward the root so it crosses the wheel.</summary>
        private void TraceDotted(Painter2D painter, Edge link, Color color)
        {
            Vector2 middle = (link.From + link.To) * 0.5f;
            Vector2 control = Vector2.Lerp(middle, _center, LinkBow);
            painter.lineWidth = LinkWidth;
            painter.strokeColor = color;
            for (int i = 0; i < LinkDashes; i++)
            {
                float start = i / (float)LinkDashes;
                float end = start + (DashShare / LinkDashes);
                painter.BeginPath();
                painter.MoveTo(OnCurve(link.From, control, link.To, start));
                painter.LineTo(OnCurve(link.From, control, link.To, end));
                painter.Stroke();
            }
        }

        private static Vector2 OnCurve(Vector2 from, Vector2 control, Vector2 to, float t)
        {
            float rest = 1f - t;
            return (from * (rest * rest)) + (control * (2f * rest * t)) + (to * (t * t));
        }

        /// <summary>The angle of a point around the root, in the painter's degrees.</summary>
        private float AngleOf(Vector2 point)
        {
            Vector2 offset = point - _center;
            return Mathf.Atan2(offset.y, offset.x) * Mathf.Rad2Deg;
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
