namespace IncrementalGalaxy.Runtime.UI
{
    /// <summary>
    /// The words on one tutorial card: a small line saying what kind of unlock it is, a title,
    /// what the thing does, and how to use it.
    /// </summary>
    public readonly struct TutorialCard
    {
        public readonly string Kicker;
        public readonly string Title;
        public readonly string Body;

        /// <summary>How to use it, such as the key that fires an ability. Empty when there's nothing to press.</summary>
        public readonly string Hint;

        public TutorialCard(string kicker, string title, string body, string hint)
        {
            Kicker = kicker;
            Title = title;
            Body = body;
            Hint = hint;
        }
    }
}
