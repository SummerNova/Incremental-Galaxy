namespace IncrementalGalaxy.Core.Session
{
    /// <summary>
    /// One thing the game explains. It has two wordings: a prompt short enough to read while
    /// flying, shown the first time the rule matters, and a fuller text for the guide, where
    /// the player reads at rest.
    /// </summary>
    public sealed class Lesson
    {
        /// <summary>The most words a prompt may have: about what a player reads at a glance in play.</summary>
        public const int MaxPromptWords = 8;

        public Lesson(string id, string title, string prompt, string text)
        {
            Id = id;
            Title = title;
            Prompt = prompt;
            Text = text;
        }

        /// <summary>Stable id, used by saves. Never rename one that has shipped.</summary>
        public string Id { get; }

        /// <summary>What it is about, for the guide.</summary>
        public string Title { get; }

        /// <summary>The rule in one line, for the moment it first matters. "{move}" stands for the player's own movement keys.</summary>
        public string Prompt { get; }

        /// <summary>The rule in full, for the guide. "{move}" stands for the player's own movement keys.</summary>
        public string Text { get; }
    }
}
