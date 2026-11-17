using System;
using System.Collections.Generic;
using System.Text;
using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Economy;
using IncrementalGalaxy.Core.Progression;
using IncrementalGalaxy.Core.Session;
using IncrementalGalaxy.Core.Simulation;
using IncrementalGalaxy.Core.Simulation.Events;

namespace IncrementalGalaxy.Editor.Balance
{
    /// <summary>
    /// Plays the whole game without drawing it: the autopilot flies every run, and between
    /// runs a simple shopper spends everything it can. It answers the pacing questions a
    /// designer can't answer by hand, such as how many runs and minutes the game takes to
    /// win, and where progress stalls. It uses only Core, so it can run off the main thread.
    /// </summary>
    public sealed class PlaythroughSimulator
    {
        private const float Step = 1f / 60f;

        /// <summary>A run can never last longer than this many steps. A guard against a rule that stops the clock.</summary>
        private const int MaxStepsPerRun = 60 * 60 * 20;

        /// <summary>
        /// A playthrough stops after this many runs in a row that bought nothing and reached no
        /// new stage. Stardust still adds up over such runs, so the game might yet be won from
        /// there. But a player left that long with nothing to buy and nowhere new to get to is
        /// no longer being paced, and that is what the report has to show.
        /// </summary>
        private const int StalledRunLimit = 8;

        private readonly GameDefinition _definition;
        private readonly AutoPilot _pilot = new AutoPilot();

        public PlaythroughSimulator(GameDefinition definition)
        {
            _definition = definition ?? throw new ArgumentNullException(nameof(definition));
        }

        /// <summary>
        /// Plays from a new profile until the game is won, "maxRuns" runs have been played, or
        /// the playthrough has stalled. The same seed always gives the same playthrough.
        /// </summary>
        /// <param name="onRun">Called after every run, so a long playthrough can show how far it is.</param>
        public PlaythroughReport Play(uint seed, int maxRuns, Action<PlaythroughRun> onRun = null)
        {
            GameSession session = NewSession();
            List<PlaythroughRun> runs = new List<PlaythroughRun>(maxRuns);
            XorShiftRandom seeds = new XorShiftRandom(seed);
            bool won = false;
            int bestStage = 0;
            int stalledRuns = 0;

            for (int index = 0; index < maxRuns && !won && stalledRuns < StalledRunLimit; index++)
            {
                PlaythroughRun run = PlayRun(session, index + 1, (uint)seeds.Range(1, int.MaxValue), true);
                won = run.Reason == RunEndReason.Victory;
                runs.Add(run);

                // A run that buys nothing and reaches nothing new leaves the next run just as hard.
                bool movedOn = run.LevelsBought > 0 || run.StageReached > bestStage;
                stalledRuns = movedOn ? 0 : stalledRuns + 1;
                bestStage = Math.Max(bestStage, run.StageReached);
                onRun?.Invoke(run);
            }

            return new PlaythroughReport(seed, runs, won, TotalLevels(), stalledRuns >= StalledRunLimit);
        }

        /// <summary>
        /// Plays one run with every skill node at its top level. It shows the most the tree can
        /// do, which is the ceiling every stage's difficulty has to fit under.
        /// </summary>
        public PlaythroughRun PlayWithFullTree(uint seed)
        {
            return PlayRun(FullTreeSession(), 1, seed, false);
        }

        /// <summary>
        /// Plays "runs" runs from a new profile, shopping after each, and returns the session as
        /// it then stands. It gives other tools a realistic profile for any point in the game.
        /// </summary>
        public GameSession PlaySession(uint seed, int runs)
        {
            GameSession session = NewSession();
            XorShiftRandom seeds = new XorShiftRandom(seed);
            for (int index = 0; index < runs; index++)
            {
                PlayRun(session, index + 1, (uint)seeds.Range(1, int.MaxValue), true);
            }

            return session;
        }

        /// <summary>A session whose profile owns every skill node at its top level and has reached the last stage.</summary>
        public GameSession FullTreeSession()
        {
            GameSession session = NewSession();
            foreach (SkillNodeDef node in _definition.Tree.Nodes)
            {
                session.Profile.Tree.RestoreLevel(node.Id, node.MaxLevel);
            }

            session.Profile.BestStage = _definition.Stages.Count - 1;
            return session;
        }

        private GameSession NewSession()
        {
            FixedClock clock = new FixedClock();
            return new GameSession(_definition, new Profile(_definition.Tree, clock.UtcNow), clock);
        }

        private PlaythroughRun PlayRun(GameSession session, int number, uint seed, bool shopAfterwards)
        {
            RunSimulation run = session.StartRun(new XorShiftRandom(seed));
            StringBuilder evolvedAt = new StringBuilder();
            double fromSlingshot = 0d;
            int steps = 0;
            while (!run.State.HasEnded && steps < MaxStepsPerRun)
            {
                PlayerIntent intent = _pilot.Decide(run);
                run.Tick(Step, in intent);

                SimEvents events = run.Events;
                for (int i = 0; i < events.Incomes.Count; i++)
                {
                    if (events.Incomes[i].Source == IncomeSource.Slingshot)
                    {
                        fromSlingshot += events.Incomes[i].Amount;
                    }
                }

                for (int i = 0; i < events.Evolves.Count; i++)
                {
                    evolvedAt.Append((int)run.State.Elapsed).Append(' ');
                }

                events.Clear();
                steps++;
            }

            if (!run.State.HasEnded)
            {
                run.Abandon();
            }

            RunOutcome outcome = session.CompleteRun(run.BuildResult());
            double banked = session.Profile.Wallet.Stardust;
            int bought = shopAfterwards ? Shop(session) : 0;
            double share = outcome.Result.Stardust > 0d ? fromSlingshot / outcome.Result.Stardust : 0d;
            return new PlaythroughRun(
                number,
                outcome.Result.Duration,
                outcome.Result.StageReached,
                outcome.Result.Stardust,
                outcome.Result.Elements,
                banked,
                bought,
                OwnedLevels(session.Profile.Tree),
                outcome.Result.Reason,
                (float)share,
                run.State.StageCaptures,
                evolvedAt.ToString().TrimEnd(),
                run.State.OrbitCount,
                run.GalaxyScore);
        }

        /// <summary>Buys the cheapest thing it can afford, again and again, the way an eager player does.</summary>
        private int Shop(GameSession session)
        {
            int bought = 0;
            while (true)
            {
                SkillNodeDef best = null;
                double bestRank = double.MaxValue;
                foreach (SkillNodeDef node in _definition.Tree.Nodes)
                {
                    if (!session.CanBuy(node))
                    {
                        continue;
                    }

                    // An element can't be earned again, so milestone nodes always come first.
                    double cost = session.Profile.Tree.GetNextCost(node);
                    double rank = node.Currency == CurrencyType.Elements ? -1d / (1d + cost) : cost;
                    if (rank < bestRank)
                    {
                        bestRank = rank;
                        best = node;
                    }
                }

                if (best == null || !session.TryBuy(best))
                {
                    return bought;
                }

                bought++;
            }
        }

        private int OwnedLevels(SkillTreeState tree)
        {
            int total = 0;
            foreach (SkillNodeDef node in _definition.Tree.Nodes)
            {
                total += tree.GetLevel(node.Id);
            }

            return total;
        }

        private int TotalLevels()
        {
            int total = 0;
            foreach (SkillNodeDef node in _definition.Tree.Nodes)
            {
                total += node.MaxLevel;
            }

            return total;
        }

        /// <summary>The simulated profile's timestamps don't matter, so the clock never moves.</summary>
        private sealed class FixedClock : ITimeProvider
        {
            public DateTime UtcNow => new DateTime(2000, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        }
    }
}
