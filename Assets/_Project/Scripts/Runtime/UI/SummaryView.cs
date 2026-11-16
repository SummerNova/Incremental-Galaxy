using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace IncrementalGalaxy.Runtime.UI
{
    /// <summary>
    /// The screen between runs. It is deliberately quick: the numbers count up in well under a
    /// second, any press skips that, and one more press starts the next run.
    /// </summary>
    public sealed class SummaryView : ScreenView
    {
        private const float CountSeconds = 0.7f;
        private const long FrameMs = 16;

        private readonly Label _title;
        private readonly Label _subtitle;
        private readonly VisualElement _lines;
        private readonly VisualElement _discoveries;
        private readonly Button _continue;
        private readonly Button _again;
        private readonly List<Label> _valueLabels = new List<Label>();
        private readonly List<SummaryLine> _current = new List<SummaryLine>();
        private IVisualElementScheduledItem _counter;
        private float _elapsed;

        public SummaryView()
            : base("summary")
        {
            _title = Ui.Text(string.Empty, "panel__title");
            _subtitle = Ui.Text(string.Empty, "summary__subtitle");
            _lines = Ui.Box("summary__lines");
            _discoveries = Ui.Box("summary__discoveries");
            _continue = Ui.Action("Continue", () => ContinueClicked?.Invoke(), "button--primary");
            _again = Ui.Action("Run Again", () => AgainClicked?.Invoke());
            Add(Ui.Box("summary__panel").With(
                _title,
                _subtitle,
                _lines,
                _discoveries,
                Ui.Box("dialog__buttons").With(_again, _continue)));

            RegisterCallback<PointerDownEvent>(SkipCounting, TrickleDown.TrickleDown);
            RegisterCallback<NavigationSubmitEvent>(SkipCounting, TrickleDown.TrickleDown);
        }

        public event Action ContinueClicked;

        public event Action AgainClicked;

        protected override Focusable DefaultFocus => _continue;

        public void Present(string title, string subtitle, IReadOnlyList<SummaryLine> lines, IReadOnlyList<string> discoveries)
        {
            _title.text = title;
            _subtitle.text = subtitle;
            _lines.Clear();
            _valueLabels.Clear();
            _current.Clear();
            foreach (SummaryLine line in lines)
            {
                Label value = Ui.Text(line.Format(0d), "summary__value");
                _valueLabels.Add(value);
                _current.Add(line);
                _lines.Add(Ui.Box("summary__line").With(Ui.Text(line.Label, "summary__label"), value));
            }

            _discoveries.Clear();
            foreach (string discovery in discoveries)
            {
                _discoveries.Add(Ui.Text(discovery, "summary__discovery"));
            }

            _elapsed = 0f;
            _counter?.Pause();
            _counter = schedule.Execute(StepCount).Every(FrameMs);
        }

        private void StepCount()
        {
            _elapsed += FrameMs / 1000f;
            float t = Mathf.Clamp01(_elapsed / CountSeconds);

            // Ease out: fast at first, settling on the final number.
            float eased = 1f - ((1f - t) * (1f - t));
            for (int i = 0; i < _current.Count; i++)
            {
                _valueLabels[i].text = _current[i].Format(_current[i].Value * eased);
            }

            if (t >= 1f)
            {
                _counter?.Pause();
            }
        }

        /// <summary>
        /// The first press while the numbers are still counting only finishes the count. It
        /// takes a second press to leave, so a mash can't skip past the results unseen.
        /// </summary>
        private void SkipCounting(EventBase evt)
        {
            if (_elapsed >= CountSeconds)
            {
                return;
            }

            _elapsed = CountSeconds;
            StepCount();
            evt.StopImmediatePropagation();
            focusController?.IgnoreEvent(evt);
        }
    }
}
