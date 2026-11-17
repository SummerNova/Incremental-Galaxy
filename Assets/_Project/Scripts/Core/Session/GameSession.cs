using System;
using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Economy;
using IncrementalGalaxy.Core.Simulation;
using IncrementalGalaxy.Core.Stats;

namespace IncrementalGalaxy.Core.Session
{
    /// <summary>
    /// The loop outside a run: start a run with the skill tree applied, bank what it earned,
    /// and spend it in the tree.
    /// </summary>
    public sealed class GameSession
    {
        private readonly ITimeProvider _time;

        public GameSession(GameDefinition definition, Profile profile, ITimeProvider time)
        {
            Definition = definition ?? throw new ArgumentNullException(nameof(definition));
            Profile = profile ?? throw new ArgumentNullException(nameof(profile));
            _time = time ?? throw new ArgumentNullException(nameof(time));
        }

        public GameDefinition Definition { get; }

        public Profile Profile { get; }

        /// <summary>Raised after anything worth saving changes: a purchase, or a banked run.</summary>
        public event Action Changed;

        /// <summary>The base stats with every owned skill node applied.</summary>
        public StatBlock BuildPlayerStats(out FeatureSet features)
        {
            StatBlock stats = Definition.CreateBaseStats();
            features = new FeatureSet();
            Profile.Tree.ApplyTo(stats, features);
            return stats;
        }

        /// <summary>Starts a new run from a lone asteroid.</summary>
        /// <param name="random">The random source. Seed it for a repeatable run.</param>
        /// <param name="profiler">Told when each part of a step finishes, or null to time nothing.</param>
        public RunSimulation StartRun(IRandom random, IStepProfiler profiler = null)
        {
            StatBlock stats = BuildPlayerStats(out FeatureSet features);
            return new RunSimulation(Definition, stats, features, random, Profile.BestStage, profiler);
        }

        /// <summary>Banks a finished run's earnings and updates the player's records.</summary>
        public RunOutcome CompleteRun(RunResult result)
        {
            if (result == null)
            {
                throw new ArgumentNullException(nameof(result));
            }

            Profile profile = Profile;
            int previousBest = profile.BestStage;
            bool isFirstVictory = result.Reason == RunEndReason.Victory && !profile.HasWon;

            profile.Wallet.Add(CurrencyType.Stardust, result.Stardust);
            profile.Wallet.Add(CurrencyType.Elements, result.Elements);
            profile.TotalStardustEarned += Math.Max(0d, result.Stardust);
            profile.BestStage = Math.Max(profile.BestStage, result.StageReached);
            profile.RunsPlayed++;
            profile.TotalPlaySeconds += Math.Max(0f, result.Duration);
            profile.HasWon |= result.Reason == RunEndReason.Victory;
            profile.LastPlayedUtc = _time.UtcNow;

            Changed?.Invoke();
            return new RunOutcome(result, previousBest, isFirstVictory);
        }

        public bool CanBuy(SkillNodeDef node)
        {
            return Profile.Tree.CanBuy(node, Profile.Wallet, Profile.BestStage);
        }

        /// <summary>Buys one level of a skill node, if the player can.</summary>
        public bool TryBuy(SkillNodeDef node)
        {
            if (!Profile.Tree.TryBuy(node, Profile.Wallet, Profile.BestStage))
            {
                return false;
            }

            Profile.LastPlayedUtc = _time.UtcNow;
            Changed?.Invoke();
            return true;
        }
    }
}
