using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace IncrementalGalaxy.Runtime.UI
{
    /// <summary>
    /// Numbers that rise from where something happened and fade. Labels are reused, capped in
    /// number, and can be switched off in the settings (see Evidence A9).
    /// </summary>
    public sealed class FloatingTextLayer : VisualElement
    {
        private const int MaxLabels = 24;
        private const long LifetimeMs = 900;
        private const string RisingClass = "floating__text--rising";

        /// <summary>One style class per <see cref="FloatingStyle"/> value, in the same order.</summary>
        private static readonly string[] StyleClasses =
        {
            "floating__text--stardust", "floating__text--time", "floating__text--damage",
        };

        private readonly Queue<Label> _free = new Queue<Label>();
        private int _alive;

        public FloatingTextLayer()
        {
            AddToClassList("floating");
            pickingMode = PickingMode.Ignore;
        }

        public bool IsEnabled { get; set; } = true;

        /// <summary>Shows text at a world position, as seen by the given camera.</summary>
        public void Spawn(Camera viewCamera, Vector2 worldPosition, string text, FloatingStyle style)
        {
            if (!IsEnabled || panel == null || _alive >= MaxLabels)
            {
                return;
            }

            Vector2 panelPosition = RuntimePanelUtils.CameraTransformWorldToPanel(panel, worldPosition, viewCamera);
            Label label = _free.Count > 0 ? _free.Dequeue() : CreateLabel();
            label.text = text;
            for (int i = 0; i < StyleClasses.Length; i++)
            {
                label.EnableInClassList(StyleClasses[i], i == (int)style);
            }

            label.style.left = panelPosition.x;
            label.style.top = panelPosition.y;
            label.style.display = DisplayStyle.Flex;
            _alive++;

            // The rising class is added a frame later so the transition has a starting point.
            label.schedule.Execute(() => label.AddToClassList(RisingClass));
            label.schedule.Execute(() => Recycle(label)).ExecuteLater(LifetimeMs);
        }

        private Label CreateLabel()
        {
            Label label = new Label();
            label.AddToClassList("floating__text");
            label.pickingMode = PickingMode.Ignore;
            Add(label);
            return label;
        }

        private void Recycle(Label label)
        {
            label.style.display = DisplayStyle.None;
            label.RemoveFromClassList(RisingClass);
            _free.Enqueue(label);
            _alive--;
        }
    }
}
