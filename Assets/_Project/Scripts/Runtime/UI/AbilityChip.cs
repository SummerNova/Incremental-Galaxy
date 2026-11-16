using UnityEngine.UIElements;

namespace IncrementalGalaxy.Runtime.UI
{
    /// <summary>
    /// One ability on the HUD: its name, the button that triggers it, and a cover that drains
    /// away as the cooldown recovers.
    /// </summary>
    public sealed class AbilityChip : VisualElement
    {
        private readonly Label _name;
        private readonly Label _key;
        private readonly VisualElement _cooldown;

        public AbilityChip()
        {
            AddToClassList("ability");
            _cooldown = Ui.Box("ability__cooldown");
            _name = Ui.Text(string.Empty, "ability__name");
            _key = Ui.Text(string.Empty, "ability__key");
            Add(_cooldown);
            Add(_name);
            Add(_key);
        }

        public void Set(string abilityName, string key, float cooldownFraction)
        {
            _name.text = abilityName;
            _key.text = key;
            _cooldown.style.height = Length.Percent(cooldownFraction * 100f);
            EnableInClassList("ability--ready", cooldownFraction <= 0f);
        }
    }
}
