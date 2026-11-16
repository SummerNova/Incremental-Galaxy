using UnityEngine.UIElements;

namespace IncrementalGalaxy.Runtime.UI
{
    /// <summary>
    /// A full-screen layer that fades and slides in and out. The transition is kept short
    /// (under 200 ms) and never blocks input (see Evidence A7).
    /// </summary>
    public abstract class ScreenView : VisualElement
    {
        private const string ShownClass = "screen--shown";
        private const long HideDelayMs = 200;

        private IVisualElementScheduledItem _pendingHide;

        protected ScreenView(string className)
        {
            AddToClassList("screen");
            AddToClassList(className);
            style.display = DisplayStyle.None;
            pickingMode = PickingMode.Ignore;
        }

        public bool IsShown { get; private set; }

        /// <summary>The element that gets keyboard and controller focus when the screen opens.</summary>
        protected virtual Focusable DefaultFocus => null;

        public void Show()
        {
            if (IsShown)
            {
                return;
            }

            IsShown = true;
            _pendingHide?.Pause();
            style.display = DisplayStyle.Flex;
            pickingMode = PickingMode.Position;

            // The class is added a frame later, or the element would appear without its transition.
            schedule.Execute(() =>
            {
                if (IsShown)
                {
                    AddToClassList(ShownClass);
                    DefaultFocus?.Focus();
                }
            });
            OnShown();
        }

        public void Hide()
        {
            if (!IsShown)
            {
                return;
            }

            IsShown = false;
            pickingMode = PickingMode.Ignore;
            RemoveFromClassList(ShownClass);
            ReleaseFocus();
            _pendingHide = schedule.Execute(() =>
            {
                if (!IsShown)
                {
                    style.display = DisplayStyle.None;
                }
            });
            _pendingHide.ExecuteLater(HideDelayMs);
            OnHidden();
        }

        public void SetShownState(bool shown)
        {
            if (shown)
            {
                Show();
            }
            else
            {
                Hide();
            }
        }

        /// <summary>Puts focus on the screen's default element, for when a screen above it closes.</summary>
        public void RestoreFocus()
        {
            if (IsShown)
            {
                DefaultFocus?.Focus();
            }
        }

        protected virtual void OnShown()
        {
        }

        protected virtual void OnHidden()
        {
        }

        /// <summary>
        /// Takes focus off anything inside a screen that is closing. A hidden button that kept
        /// focus would still answer the confirm button, which is also a gameplay button.
        /// </summary>
        private void ReleaseFocus()
        {
            if (panel == null || panel.focusController == null)
            {
                return;
            }

            if (panel.focusController.focusedElement is VisualElement focused && Contains(focused))
            {
                focused.Blur();
            }
        }
    }
}
