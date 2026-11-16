using System;
using System.Collections.Generic;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Stats;
using IncrementalGalaxy.Runtime.UI;

namespace IncrementalGalaxy.Runtime.App
{
    /// <summary>
    /// Shows a tutorial card for each new thing the player unlocks, one at a time, in the order
    /// they happened. Whoever shows a card decides whether the game waits for it.
    /// </summary>
    public sealed class TutorialPresenter : IDisposable
    {
        private readonly TutorialView _view;
        private readonly Dictionary<FeatureId, Func<string>> _keys;
        private readonly Queue<TutorialCard> _queue = new Queue<TutorialCard>();

        public TutorialPresenter(TutorialView view, ControlHints hints)
        {
            _view = view ?? throw new ArgumentNullException(nameof(view));
            if (hints == null)
            {
                throw new ArgumentNullException(nameof(hints));
            }

            // Abilities name their key on the card. Features with no button, such as comets, don't.
            _keys = new Dictionary<FeatureId, Func<string>>
            {
                { FeatureId.Dash, () => hints.Dash },
                { FeatureId.Surge, () => hints.Surge },
                { FeatureId.Shockwave, () => hints.Shockwave },
            };
            _view.DismissClicked += Dismiss;
        }

        public bool IsShowing => _view.IsShown;

        /// <summary>Raised when the last card in line is dismissed.</summary>
        public event Action Finished;

        public void ShowStage(StageDef stage, double elementsAwarded)
        {
            Enqueue(TutorialCards.ForStage(stage, elementsAwarded));
        }

        public void ShowUnlock(SkillNodeDef node)
        {
            string key = _keys.TryGetValue(node.Unlocks, out Func<string> read) ? read() : string.Empty;
            Enqueue(TutorialCards.ForUnlock(node, key));
        }

        /// <summary>Closes the card on screen and shows the next one, if any.</summary>
        public void Dismiss()
        {
            if (!_view.IsShown)
            {
                return;
            }

            if (_queue.Count > 0)
            {
                _view.Present(_queue.Dequeue());
                return;
            }

            _view.Hide();
            Finished?.Invoke();
        }

        public void Dispose()
        {
            _view.DismissClicked -= Dismiss;
        }

        private void Enqueue(in TutorialCard card)
        {
            if (_view.IsShown)
            {
                _queue.Enqueue(card);
                return;
            }

            _view.Present(card);
            _view.Show();
        }
    }
}
