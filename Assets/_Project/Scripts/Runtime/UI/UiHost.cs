using UnityEngine;
using UnityEngine.UIElements;

namespace IncrementalGalaxy.Runtime.UI
{
    /// <summary>
    /// Holds the UI document and its style sheet, and hands out the root element that every
    /// screen is added to.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class UiHost : MonoBehaviour
    {
        [SerializeField] private UIDocument _document;
        [SerializeField] private StyleSheet _styleSheet;

        private bool _styled;

        public VisualElement Root
        {
            get
            {
                VisualElement root = _document.rootVisualElement;
                if (!_styled && root != null)
                {
                    root.styleSheets.Add(_styleSheet);
                    root.AddToClassList("root");
                    root.pickingMode = PickingMode.Ignore;
                    _styled = true;
                }

                return root;
            }
        }

        /// <summary>The panel, for turning world positions into UI positions.</summary>
        public IPanel Panel => _document.rootVisualElement != null ? _document.rootVisualElement.panel : null;

#if UNITY_EDITOR
        internal void Configure(UIDocument document, StyleSheet styleSheet)
        {
            _document = document;
            _styleSheet = styleSheet;
        }
#endif
    }
}
