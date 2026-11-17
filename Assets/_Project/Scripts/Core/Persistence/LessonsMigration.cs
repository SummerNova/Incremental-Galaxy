using System.Collections.Generic;
using IncrementalGalaxy.Core.Session;

namespace IncrementalGalaxy.Core.Persistence
{
    /// <summary>
    /// Version 1 to 2: saves start to remember which lessons the player has been taught.
    /// - Two lessons are marked as taught for a save that has met them: one that has finished
    ///   a run has seen the results screen and the skill tree, and one that has reached a new
    ///   stage has seen the card that says what its elements are for.
    /// - Every lesson taught during a run starts untaught, so each is explained once more, the
    ///   first time it matters. That is on purpose: several of the rules they explain are
    ///   newer than the save.
    /// </summary>
    public sealed class LessonsMigration : ISaveMigration
    {
        public int FromVersion => 1;

        public string Upgrade(string text, ISaveSerializer serializer)
        {
            if (!serializer.TryDeserialize(text, out SaveData data) || data == null)
            {
                return text;
            }

            data.Version = FromVersion + 1;
            data.Lessons = new List<string>();
            if (data.RunsPlayed > 0)
            {
                data.Lessons.Add(Lessons.Tree);
            }

            if (data.BestStage > 0)
            {
                data.Lessons.Add(Lessons.Elements);
            }

            return serializer.Serialize(data);
        }
    }
}
