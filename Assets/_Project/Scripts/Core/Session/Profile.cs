using System;
using System.Collections.Generic;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Economy;
using IncrementalGalaxy.Core.Progression;

namespace IncrementalGalaxy.Core.Session
{
    /// <summary>
    /// Everything one save file remembers about a player.
    /// </summary>
    public sealed class Profile
    {
        private readonly HashSet<string> _learned = new HashSet<string>(StringComparer.Ordinal);

        public Profile(SkillTreeDef tree, DateTime createdUtc)
        {
            Wallet = new Wallet();
            Tree = new SkillTreeState(tree);
            CreatedUtc = createdUtc;
            LastPlayedUtc = createdUtc;
        }

        public Profile(Wallet wallet, SkillTreeState tree, DateTime createdUtc)
        {
            Wallet = wallet ?? throw new ArgumentNullException(nameof(wallet));
            Tree = tree ?? throw new ArgumentNullException(nameof(tree));
            CreatedUtc = createdUtc;
            LastPlayedUtc = createdUtc;
        }

        public Wallet Wallet { get; }

        public SkillTreeState Tree { get; }

        /// <summary>Index of the highest growth stage reached in any run.</summary>
        public int BestStage { get; set; }

        public int RunsPlayed { get; set; }

        public double TotalPlaySeconds { get; set; }

        public double TotalStardustEarned { get; set; }

        public bool HasWon { get; set; }

        public DateTime CreatedUtc { get; }

        public DateTime LastPlayedUtc { get; set; }

        /// <summary>The ids of the lessons this player has been taught. Each is taught once.</summary>
        public IReadOnlyCollection<string> Learned => _learned;

        public bool HasLearned(string lessonId)
        {
            return _learned.Contains(lessonId ?? string.Empty);
        }

        /// <summary>Marks a lesson as taught. Returns true when it was new to the player.</summary>
        public bool Learn(string lessonId)
        {
            return !string.IsNullOrEmpty(lessonId) && _learned.Add(lessonId);
        }
    }
}
