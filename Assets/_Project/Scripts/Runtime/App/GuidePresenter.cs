using System;
using System.Collections.Generic;
using IncrementalGalaxy.Core.Session;
using IncrementalGalaxy.Runtime.UI;

namespace IncrementalGalaxy.Runtime.App
{
    /// <summary>
    /// Fills the guide for a profile: every lesson in order, in the player's own keys, and
    /// whether they have been taught it.
    /// </summary>
    public sealed class GuidePresenter
    {
        private readonly GuideView _view;
        private readonly ControlHints _hints;
        private readonly List<GuideEntry> _entries = new List<GuideEntry>();

        public GuidePresenter(GuideView view, ControlHints hints)
        {
            _view = view ?? throw new ArgumentNullException(nameof(view));
            _hints = hints ?? throw new ArgumentNullException(nameof(hints));
        }

        /// <summary>Shows what a profile has learned so far.</summary>
        public void Open(Profile profile)
        {
            if (profile == null)
            {
                throw new ArgumentNullException(nameof(profile));
            }

            _entries.Clear();
            IReadOnlyList<Lesson> lessons = Lessons.All;
            for (int i = 0; i < lessons.Count; i++)
            {
                Lesson lesson = lessons[i];
                _entries.Add(new GuideEntry(lesson.Title, lesson.Text.Replace("{move}", _hints.Move), profile.HasLearned(lesson.Id)));
            }

            _view.Refresh(_entries);
        }
    }
}
