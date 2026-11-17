namespace IncrementalGalaxy.Runtime.UI
{
    /// <summary>
    /// One line of the guide: a rule the game explains, and whether this player has met it yet.
    /// </summary>
    public readonly struct GuideEntry
    {
        public readonly string Title;

        /// <summary>The rule in words, with the player's own keys already put in.</summary>
        public readonly string Text;

        /// <summary>False for a rule the player has not come across yet.</summary>
        public readonly bool IsLearned;

        public GuideEntry(string title, string text, bool isLearned)
        {
            Title = title;
            Text = text;
            IsLearned = isLearned;
        }
    }
}
