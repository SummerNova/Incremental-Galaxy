using System;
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
    }
}
