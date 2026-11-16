using System;
using UnityEngine.UIElements;

namespace IncrementalGalaxy.Runtime.UI
{
    /// <summary>
    /// Short ways to build UI Toolkit elements in code. Views are built from typed fields rather
    /// than looked up by name, so a rename can never silently break one.
    /// </summary>
    public static class Ui
    {
        public static VisualElement Box(params string[] classes)
        {
            VisualElement element = new VisualElement();
            AddClasses(element, classes);
            return element;
        }

        public static Label Text(string text, params string[] classes)
        {
            Label label = new Label(text);
            AddClasses(label, classes);
            return label;
        }

        public static Button Action(string text, Action onClick, params string[] classes)
        {
            Button button = new Button(onClick) { text = text };

            // The theme's own button look is dropped, so the game's style sheet is the only one that applies.
            button.RemoveFromClassList(Button.ussClassName);
            button.AddToClassList("button");
            AddClasses(button, classes);
            return button;
        }

        /// <summary>Adds children and returns the parent, so trees can be written as one expression.</summary>
        public static T With<T>(this T parent, params VisualElement[] children)
            where T : VisualElement
        {
            foreach (VisualElement child in children)
            {
                parent.Add(child);
            }

            return parent;
        }

        /// <summary>A count with its noun: "1 run", "3 runs".</summary>
        public static string Count(int count, string noun)
        {
            return count == 1 ? $"1 {noun}" : $"{count} {noun}s";
        }

        public static void SetShown(this VisualElement element, bool shown)
        {
            element.style.display = shown ? DisplayStyle.Flex : DisplayStyle.None;
        }

        private static void AddClasses(VisualElement element, string[] classes)
        {
            foreach (string name in classes)
            {
                element.AddToClassList(name);
            }
        }
    }
}
