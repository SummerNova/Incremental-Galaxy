using System;
using System.Collections.Generic;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Economy;
using IncrementalGalaxy.Core.Progression;
using IncrementalGalaxy.Core.Session;

namespace IncrementalGalaxy.Core.Persistence
{
    /// <summary>
    /// Converts between the live profile and the data object written to disk.
    /// </summary>
    public static class SaveMapper
    {
        public static SaveData ToData(Profile profile)
        {
            if (profile == null)
            {
                throw new ArgumentNullException(nameof(profile));
            }

            SaveData data = new SaveData
            {
                Stardust = profile.Wallet.Stardust,
                Elements = profile.Wallet.Elements,
                BestStage = profile.BestStage,
                RunsPlayed = profile.RunsPlayed,
                TotalPlaySeconds = profile.TotalPlaySeconds,
                TotalStardustEarned = profile.TotalStardustEarned,
                HasWon = profile.HasWon,
                CreatedUtcTicks = profile.CreatedUtc.Ticks,
                LastPlayedUtcTicks = profile.LastPlayedUtc.Ticks,
            };

            data.Lessons.AddRange(profile.Learned);
            foreach (KeyValuePair<string, int> pair in profile.Tree.OwnedLevels())
            {
                data.Nodes.Add(new SaveNodeLevel { Id = pair.Key, Level = pair.Value });
            }

            return data;
        }

        /// <summary>
        /// Rebuilds a profile. Values are clamped to what the current game definition allows, so a
        /// save from a build with different content still loads.
        /// </summary>
        public static Profile ToProfile(SaveData data, GameDefinition definition)
        {
            if (data == null)
            {
                throw new ArgumentNullException(nameof(data));
            }

            Wallet wallet = new Wallet(Sanitize(data.Stardust), Sanitize(data.Elements));
            SkillTreeState tree = new SkillTreeState(definition.Tree);
            if (data.Nodes != null)
            {
                foreach (SaveNodeLevel node in data.Nodes)
                {
                    if (node != null)
                    {
                        tree.RestoreLevel(node.Id, node.Level);
                    }
                }
            }

            int lastStage = Math.Max(0, definition.Stages.Count - 1);
            Profile profile = new Profile(wallet, tree, ToUtc(data.CreatedUtcTicks))
            {
                BestStage = Math.Clamp(data.BestStage, 0, lastStage),
                RunsPlayed = Math.Max(0, data.RunsPlayed),
                TotalPlaySeconds = Sanitize(data.TotalPlaySeconds),
                TotalStardustEarned = Sanitize(data.TotalStardustEarned),
                HasWon = data.HasWon,
                LastPlayedUtc = ToUtc(data.LastPlayedUtcTicks),
            };

            // A lesson this build does not have is dropped, as an unknown node is.
            if (data.Lessons != null)
            {
                foreach (string lessonId in data.Lessons)
                {
                    if (Lessons.WithId(lessonId) != null)
                    {
                        profile.Learn(lessonId);
                    }
                }
            }

            return profile;
        }

        private static double Sanitize(double value)
        {
            return double.IsNaN(value) || double.IsInfinity(value) || value < 0d ? 0d : value;
        }

        private static DateTime ToUtc(long ticks)
        {
            long clamped = Math.Clamp(ticks, DateTime.MinValue.Ticks, DateTime.MaxValue.Ticks);
            return new DateTime(clamped, DateTimeKind.Utc);
        }
    }
}
