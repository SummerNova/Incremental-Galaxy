using System;
using System.Collections.Generic;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Economy;
using IncrementalGalaxy.Core.Formatting;
using IncrementalGalaxy.Core.Progression;
using IncrementalGalaxy.Core.Settings;
using UnityEngine;
using UnityEngine.UIElements;

namespace IncrementalGalaxy.Runtime.UI
{
    /// <summary>
    /// The skill tree: the screen between runs where stardust and elements are spent.
    /// The whole shape is visible from the start, nodes one step ahead show their details, and
    /// a controller moves focus to the nearest node in any direction, not only four.
    /// </summary>
    public sealed class SkillTreeView : ScreenView
    {
        private const float Unit = 165f;
        private const float NodeSize = 120f;
        private const float CanvasHalf = 1500f;
        private const float MinZoom = 0.35f;
        private const float MaxZoom = 1.4f;
        private const float StartZoom = 0.8f;
        private const float ZoomStep = 0.1f;
        private const float NavigationCone = 0.35f;
        private const long GlideFrameMs = 16;
        private const float GlideShare = 0.28f;
        /// <summary>Nodes whose distances from the root differ by less than this, in tree units, share a ring.</summary>
        private const float SameRing = 0.02f;
        private const string HelpTitle = "Skill Tree";
        private const string HelpText = "Pick a node to see what it does. Select it again to buy a level.";

        private readonly SkillTreeDef _tree;
        private readonly VisualElement _viewport;
        private readonly VisualElement _canvas;
        private readonly SkillEdgeLayer _edges;
        private readonly Dictionary<string, SkillNodeElement> _nodes = new Dictionary<string, SkillNodeElement>();
        private readonly Dictionary<SkillBranch, SkillNodeDef> _branchStarts = new Dictionary<SkillBranch, SkillNodeDef>();
        private readonly List<float> _distances = new List<float>();
        private readonly Label _stardust;
        private readonly Label _elements;
        private readonly Label _bestStage;
        private readonly SkillDetailCard _detail = new SkillDetailCard();
        private readonly Button _launch;
        private readonly Button _back;
        private IVisualElementScheduledItem _glide;
        private Vector2 _pan;
        private Vector2 _panGoal;
        private float _zoom = StartZoom;
        private bool _placed;
        private bool _dragging;
        private bool _pointerDown;
        private SkillNodeElement _rootNode;
        private SkillNodeElement _lastFocused;
        private Vector2 _dragStart;
        private Vector2 _panStart;
        private Func<SkillNodeDef, SkillNodeDetail> _describe;

        public SkillTreeView(SkillTreeDef tree)
            : base("tree")
        {
            _tree = tree ?? throw new ArgumentNullException(nameof(tree));

            _stardust = Ui.Text("0", "tree__amount", "tree__amount--stardust");
            _elements = Ui.Text("0", "tree__amount", "tree__amount--elements");
            _bestStage = Ui.Text(string.Empty, "tree__best");
            _launch = Ui.Action("Launch Run", () => LaunchClicked?.Invoke(), "button--primary", "tree__launch");
            _back = Ui.Action("Back", () => BackClicked?.Invoke(), "button--quiet");
            _launch.RegisterCallback<NavigationMoveEvent>(OnHeaderNavigate);
            _back.RegisterCallback<NavigationMoveEvent>(OnHeaderNavigate);

            _edges = new SkillEdgeLayer();
            _canvas = Ui.Box("tree__canvas");
            _canvas.style.width = CanvasHalf * 2f;
            _canvas.style.height = CanvasHalf * 2f;

            // Pan and zoom are worked out from the canvas's top-left corner.
            _canvas.style.transformOrigin = new TransformOrigin(0f, 0f);
            _canvas.Add(_edges);
            _viewport = Ui.Box("tree__viewport");
            _viewport.Add(_canvas);

            _detail.ShowHelp(HelpTitle, HelpText);

            Add(_viewport);
            Add(Ui.Box("tree__header").With(
                Ui.Box("tree__wallet").With(Ui.Text("STARDUST", "hud__label"), _stardust),
                Ui.Box("tree__wallet").With(Ui.Text("ELEMENTS", "hud__label"), _elements),
                _bestStage,
                Ui.Box("tree__spacer"),
                _back,
                _launch));
            Add(_detail);

            BuildNodes();
            _viewport.RegisterCallback<WheelEvent>(OnWheel);
            _viewport.RegisterCallback<PointerDownEvent>(_ => _pointerDown = true, TrickleDown.TrickleDown);
            _viewport.RegisterCallback<PointerUpEvent>(_ => _pointerDown = false, TrickleDown.TrickleDown);
            _viewport.RegisterCallback<PointerDownEvent>(OnPointerDown);
            _viewport.RegisterCallback<PointerMoveEvent>(OnPointerMove);
            _viewport.RegisterCallback<PointerUpEvent>(OnPointerUp);
            _viewport.RegisterCallback<GeometryChangedEvent>(_ => ApplyTransform());
        }

        /// <summary>Raised when the player clicks a node or presses confirm on it.</summary>
        public event Action<SkillNodeDef> NodeActivated;

        public event Action LaunchClicked;

        public event Action BackClicked;

        protected override Focusable DefaultFocus => _launch;

        /// <summary>Updates every node, the lines between them, and the wallet.</summary>
        public void Refresh(SkillTreeState state, Wallet wallet, string bestStageName, int bestStage, NumberNotation notation, Func<SkillNodeDef, SkillNodeDetail> describe)
        {
            _describe = describe;
            _stardust.text = NumberFormatter.Format(Math.Floor(wallet.Stardust), notation);
            _elements.text = NumberFormatter.FormatCount(wallet.Elements, notation);
            _bestStage.text = "Furthest: " + bestStageName;

            _edges.ClearEdges();
            foreach (SkillNodeDef node in _tree.Nodes)
            {
                SkillNodeElement element = _nodes[node.Id];
                SkillNodeStatus status = state.GetStatus(node, bestStage);
                double cost = state.GetNextCost(node);
                bool open = status == SkillNodeStatus.Available || status == SkillNodeStatus.Owned;
                element.Refresh(status, state.GetLevel(node.Id), NumberFormatter.Format(cost, notation), open && wallet.CanAfford(node.Currency, cost));

                foreach (string parentId in node.Requires)
                {
                    if (!_nodes.TryGetValue(parentId, out SkillNodeElement parent))
                    {
                        continue;
                    }

                    SkillEdgeKind kind = state.GetLevel(node.Id) > 0 ? SkillEdgeKind.Owned : (status == SkillNodeStatus.Hidden ? SkillEdgeKind.Hidden : SkillEdgeKind.Open);
                    _edges.AddEdge(CanvasPosition(parent.Definition), CanvasPosition(node), kind);
                }

                // A resonance is tied to the branch whose levels it counts by a dotted line
                // to that branch's first node, once the resonance itself can be seen.
                if (node.ScalesWith.HasValue && status != SkillNodeStatus.Hidden && _branchStarts.TryGetValue(node.ScalesWith.Value, out SkillNodeDef counted))
                {
                    SkillEdgeKind kind = state.GetLevel(node.Id) > 0 ? SkillEdgeKind.Owned : SkillEdgeKind.Open;
                    _edges.AddLink(CanvasPosition(node), CanvasPosition(counted), kind);
                }
            }

            _edges.Redraw();
        }

        /// <summary>Plays the purchase feedback on a node.</summary>
        public void Celebrate(SkillNodeDef node)
        {
            if (_nodes.TryGetValue(node.Id, out SkillNodeElement element))
            {
                element.Pop();
                ShowDetail(element);
            }
        }

        /// <summary>A small shake on a node the player can't buy yet.</summary>
        public void Refuse(SkillNodeDef node)
        {
            if (_nodes.TryGetValue(node.Id, out SkillNodeElement element))
            {
                element.Refuse();
                ShowDetail(element);
            }
        }

        protected override void OnShown()
        {
            // The card may still hold a node of the save that was open before.
            _detail.ShowHelp(HelpTitle, HelpText);
            schedule.Execute(ApplyTransform);
        }

        private static Vector2 CanvasPosition(SkillNodeDef node)
        {
            // Tree units have y pointing up. Screen space has it pointing down.
            return new Vector2(CanvasHalf + (node.X * Unit), CanvasHalf - (node.Y * Unit));
        }

        private static Vector2 DirectionOf(NavigationMoveEvent evt)
        {
            switch (evt.direction)
            {
                case NavigationMoveEvent.Direction.Left:
                    return Vector2.left;
                case NavigationMoveEvent.Direction.Right:
                    return Vector2.right;
                case NavigationMoveEvent.Direction.Up:
                    return Vector2.up;
                case NavigationMoveEvent.Direction.Down:
                    return Vector2.down;
                default:
                    return Vector2.zero;
            }
        }

        private void BuildNodes()
        {
            foreach (SkillNodeDef node in _tree.Nodes)
            {
                SkillNodeElement element = new SkillNodeElement(node);
                Vector2 position = CanvasPosition(node);
                element.style.left = position.x - (NodeSize * 0.5f);
                element.style.top = position.y - (NodeSize * 0.5f);
                element.RegisterCallback<ClickEvent>(_ => Activate(element));
                element.RegisterCallback<NavigationSubmitEvent>(_ => Activate(element));
                element.RegisterCallback<PointerEnterEvent>(_ => ShowDetail(element));
                element.RegisterCallback<FocusInEvent>(_ => OnNodeFocused(element));
                element.RegisterCallback<NavigationMoveEvent>(evt => OnNavigate(element, evt));
                _nodes.Add(node.Id, element);
                if (node.Requires.Count == 0 && _rootNode == null)
                {
                    _rootNode = element;
                }

                _canvas.Add(element);
                NoteOnChart(node);
            }

            _edges.SetRings(new Vector2(CanvasHalf, CanvasHalf), RingRadii());
        }

        /// <summary>Remembers the node of each branch that sits nearest the root, where links to that branch end.</summary>
        private void NoteOnChart(SkillNodeDef node)
        {
            float distance = new Vector2(node.X, node.Y).magnitude;
            _distances.Add(distance);
            if (node.Branch == SkillBranch.Core)
            {
                return;
            }

            if (!_branchStarts.TryGetValue(node.Branch, out SkillNodeDef nearest) || distance < new Vector2(nearest.X, nearest.Y).magnitude)
            {
                _branchStarts[node.Branch] = node;
            }
        }

        /// <summary>
        /// The orbits to draw around the root: every distance from it that at least two nodes
        /// share. A node that sits alone at its distance, as a bridge does, gets no orbit.
        /// </summary>
        private List<float> RingRadii()
        {
            _distances.Sort();
            List<float> radii = new List<float>();
            for (int i = 0; i < _distances.Count; i++)
            {
                bool hasCompany = (i > 0 && _distances[i] - _distances[i - 1] < SameRing)
                    || (i + 1 < _distances.Count && _distances[i + 1] - _distances[i] < SameRing);
                bool isNew = radii.Count == 0 || (_distances[i] * Unit) - radii[radii.Count - 1] > SameRing * Unit;
                if (hasCompany && isNew && _distances[i] > SameRing)
                {
                    radii.Add(_distances[i] * Unit);
                }
            }

            return radii;
        }

        private void Activate(SkillNodeElement element)
        {
            if (element.Status != SkillNodeStatus.Hidden)
            {
                NodeActivated?.Invoke(element.Definition);
            }
        }

        private void ShowDetail(SkillNodeElement element)
        {
            if (_describe != null)
            {
                _detail.Show(_describe(element.Definition));
            }
        }

        /// <summary>
        /// Down from the buttons at the top goes into the tree: to the node the player was last
        /// on, or to the root. The buttons and the nodes are laid out too differently for
        /// automatic navigation to connect them.
        /// </summary>
        private void OnHeaderNavigate(NavigationMoveEvent evt)
        {
            if (evt.direction != NavigationMoveEvent.Direction.Down || _rootNode == null)
            {
                return;
            }

            SkillNodeElement target = _lastFocused != null && _lastFocused.Status != SkillNodeStatus.Hidden ? _lastFocused : _rootNode;
            target.Focus();
            evt.StopPropagation();
            focusController?.IgnoreEvent(evt);
        }

        private void OnNodeFocused(SkillNodeElement element)
        {
            _lastFocused = element;
            ShowDetail(element);

            // A controller or keyboard brings the node to the middle, so it never needs to pan
            // by hand. A mouse click must not: the node would slide out from under the pointer.
            if (!_pointerDown)
            {
                GlideTo(CanvasPosition(element.Definition));
            }
        }

        /// <summary>
        /// Moves focus to the nearest node in the direction pressed, at any angle. Plain
        /// four-way navigation makes diagonal neighbours awkward to reach on a graph.
        /// </summary>
        private void OnNavigate(SkillNodeElement from, NavigationMoveEvent evt)
        {
            _pointerDown = false;
            Vector2 direction = DirectionOf(evt);
            if (direction == Vector2.zero)
            {
                return;
            }

            Vector2 origin = new Vector2(from.Definition.X, from.Definition.Y);
            SkillNodeElement best = null;
            float bestScore = float.MaxValue;
            foreach (SkillNodeElement candidate in _nodes.Values)
            {
                if (candidate == from || candidate.Status == SkillNodeStatus.Hidden)
                {
                    continue;
                }

                Vector2 offset = new Vector2(candidate.Definition.X, candidate.Definition.Y) - origin;
                float distance = offset.magnitude;
                float alignment = Vector2.Dot(offset / Mathf.Max(distance, 0.0001f), direction);
                if (alignment < NavigationCone)
                {
                    continue;
                }

                // Close and well-aligned beats far and exactly on the line.
                float score = distance / (alignment * alignment);
                if (score < bestScore)
                {
                    bestScore = score;
                    best = candidate;
                }
            }

            // With no node further up, focus goes back to the Launch button. In any other
            // direction it stays where it is, at the edge of the tree.
            Focusable target = best;
            if (target == null && evt.direction == NavigationMoveEvent.Direction.Up)
            {
                target = _launch;
            }

            target?.Focus();
            evt.StopPropagation();
            focusController?.IgnoreEvent(evt);
        }

        private void OnWheel(WheelEvent evt)
        {
            float oldZoom = _zoom;
            _zoom = Mathf.Clamp(_zoom - (Mathf.Sign(evt.delta.y) * ZoomStep), MinZoom, MaxZoom);

            // Zoom around the pointer, so the spot under it stays put.
            Vector2 pointer = evt.localMousePosition;
            _pan = pointer - ((pointer - _pan) * (_zoom / oldZoom));
            StopGlide();
            ApplyTransform();
            evt.StopPropagation();
        }

        private void OnPointerDown(PointerDownEvent evt)
        {
            if (evt.target is SkillNodeElement && evt.button == 0)
            {
                return;
            }

            _dragging = true;
            _dragStart = evt.position;
            _panStart = _pan;
            StopGlide();
            _viewport.CapturePointer(evt.pointerId);
        }

        private void OnPointerMove(PointerMoveEvent evt)
        {
            if (!_dragging)
            {
                return;
            }

            _pan = _panStart + ((Vector2)evt.position - _dragStart);
            ApplyTransform();
        }

        private void OnPointerUp(PointerUpEvent evt)
        {
            if (!_dragging)
            {
                return;
            }

            _dragging = false;
            _viewport.ReleasePointer(evt.pointerId);
        }

        private Vector2 ViewSize()
        {
            return new Vector2(_viewport.resolvedStyle.width, _viewport.resolvedStyle.height);
        }

        private void GlideTo(Vector2 canvasPosition)
        {
            _panGoal = (ViewSize() * 0.5f) - (canvasPosition * _zoom);
            _glide ??= schedule.Execute(Glide).Every(GlideFrameMs);
            _glide.Resume();
        }

        private void Glide()
        {
            _pan = Vector2.Lerp(_pan, _panGoal, GlideShare);
            if ((_pan - _panGoal).sqrMagnitude < 1f)
            {
                _pan = _panGoal;
                StopGlide();
            }

            ApplyTransform();
        }

        private void StopGlide()
        {
            _glide?.Pause();
        }

        private void ApplyTransform()
        {
            Vector2 view = ViewSize();
            if (float.IsNaN(view.x) || view.x <= 0f)
            {
                return;
            }

            if (!_placed)
            {
                // First layout: put the root of the tree in the middle of the view.
                _pan = (view * 0.5f) - (new Vector2(CanvasHalf, CanvasHalf) * _zoom);
                _placed = true;
            }

            _canvas.style.translate = new Translate(_pan.x, _pan.y);
            _canvas.style.scale = new Scale(new Vector3(_zoom, _zoom, 1f));
        }
    }
}
