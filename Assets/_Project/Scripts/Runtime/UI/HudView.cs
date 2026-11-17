using UnityEngine;
using UnityEngine.UIElements;

namespace IncrementalGalaxy.Runtime.UI
{
    /// <summary>
    /// What the player sees during a run. Everything lasting sits at the screen edges, so the
    /// middle stays clear for play. Only short-lived messages appear near the centre, where the
    /// player is already looking.
    /// </summary>
    public sealed class HudView : ScreenView
    {
        public const int AbilityCount = 3;

        private const long BannerMs = 3200;
        private const long PromptMs = 6000;
        private const float BankedAlpha = 0.38f;

        private readonly Label _clock;
        private readonly Label _stageName;
        private readonly Label _stageDetail;
        private readonly VisualElement _progressFill;
        private readonly VisualElement _progressBanked;
        private readonly Label _stardust;
        private readonly Label _income;
        private readonly Label _orbit;
        private readonly Label _elements;
        private readonly VisualElement _banner;
        private readonly Label _bannerTitle;
        private readonly Label _bannerSubtitle;
        private readonly Label _prompt;
        private readonly AbilityChip[] _abilities = new AbilityChip[AbilityCount];
        private IVisualElementScheduledItem _bannerTimer;
        private IVisualElementScheduledItem _promptTimer;

        public HudView()
            : base("hud")
        {
            pickingMode = PickingMode.Ignore;

            _clock = Ui.Text("1:00", "hud__clock");
            _stageName = Ui.Text(string.Empty, "hud__stage");
            _stageDetail = Ui.Text(string.Empty, "hud__detail");
            _progressFill = Ui.Box("progress__fill");
            _progressBanked = Ui.Box("progress__banked");
            _stardust = Ui.Text("0", "hud__value");
            _income = Ui.Text(string.Empty, "hud__detail");
            _orbit = Ui.Text(string.Empty, "hud__value");
            _elements = Ui.Text(string.Empty, "hud__detail");
            _bannerTitle = Ui.Text(string.Empty, "banner__title");
            _bannerSubtitle = Ui.Text(string.Empty, "banner__subtitle");
            _banner = Ui.Box("banner").With(_bannerTitle, _bannerSubtitle);
            _prompt = Ui.Text(string.Empty, "hud__prompt");

            VisualElement abilityBar = Ui.Box("hud__abilities");
            for (int i = 0; i < AbilityCount; i++)
            {
                _abilities[i] = new AbilityChip();
                abilityBar.Add(_abilities[i]);
            }

            Add(Ui.Box("hud__top").With(
                Ui.Box("hud__corner", "hud__corner--left").With(Ui.Text("STARDUST", "hud__label"), _stardust, _income),
                Ui.Box("hud__center").With(
                    _clock,
                    _stageName,
                    Ui.Box("progress").With(_progressBanked, _progressFill),
                    _stageDetail),
                Ui.Box("hud__corner", "hud__corner--right").With(Ui.Text("ORBIT", "hud__label"), _orbit, _elements)));
            Add(_banner);
            Add(Ui.Box("hud__bottom").With(_prompt, abilityBar));
        }

        public void SetClock(string text, bool isLow)
        {
            _clock.text = text;
            _clock.EnableInClassList("hud__clock--low", isLow);
        }

        /// <param name="banked">How much further the matter still feeding in will take the bar, on the same scale as "progress".</param>
        public void SetStage(string stageName, float progress, float banked, string detail, Color accent)
        {
            _stageName.text = stageName;
            _stageDetail.text = detail;
            _progressFill.style.width = Length.Percent(Mathf.Clamp01(progress) * 100f);
            _progressFill.style.backgroundColor = accent;

            // What the player has swallowed but not yet grown by shows ahead of the fill, fainter.
            Color waiting = accent;
            waiting.a = BankedAlpha;
            _progressBanked.style.width = Length.Percent(Mathf.Clamp01(progress + banked) * 100f);
            _progressBanked.style.backgroundColor = waiting;
        }

        public void SetStardust(string total, string perSecond)
        {
            _stardust.text = total;
            _income.text = perSecond;
        }

        public void SetOrbit(string count, string elements)
        {
            _orbit.text = count;
            _elements.text = elements;
        }

        /// <summary>Shows one ability, or hides its chip while the ability is locked.</summary>
        public void SetAbility(int index, bool unlocked, string abilityName, string key, float cooldownFraction)
        {
            AbilityChip chip = _abilities[index];
            chip.SetShown(unlocked);
            if (unlocked)
            {
                chip.Set(abilityName, key, cooldownFraction);
            }
        }

        /// <summary>A big, short message under the clock, for an evolution.</summary>
        public void ShowBanner(string title, string subtitle, Color accent)
        {
            _bannerTitle.text = title;
            _bannerTitle.style.color = accent;
            _bannerSubtitle.text = subtitle;
            _banner.AddToClassList("banner--shown");
            _bannerTimer?.Pause();
            _bannerTimer = schedule.Execute(() => _banner.RemoveFromClassList("banner--shown"));
            _bannerTimer.ExecuteLater(BannerMs);
        }

        /// <summary>One short teaching line above the abilities. Kept to a few words.</summary>
        public void ShowPrompt(string text)
        {
            _prompt.text = text;
            _prompt.AddToClassList("hud__prompt--shown");
            _promptTimer?.Pause();
            _promptTimer = schedule.Execute(() => _prompt.RemoveFromClassList("hud__prompt--shown"));
            _promptTimer.ExecuteLater(PromptMs);
        }

        protected override void OnHidden()
        {
            _banner.RemoveFromClassList("banner--shown");
            _prompt.RemoveFromClassList("hud__prompt--shown");
        }
    }
}
