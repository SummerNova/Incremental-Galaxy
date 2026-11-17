using System.Collections.Generic;

namespace IncrementalGalaxy.Core.Session
{
    /// <summary>
    /// Everything the game explains, in the order the guide lists it. Placeholder wording
    /// (delegated design, see Docs/Prototype/DesignDecisions.md). A prompt names the mark on
    /// screen it is about and stays within <see cref="Lesson.MaxPromptWords"/>; the text for
    /// the guide says what the rule does and what to do about it.
    /// </summary>
    public static class Lessons
    {
        public const string Move = "move";
        public const string Reach = "reach";
        public const string Grow = "grow";
        public const string Capture = "capture";
        public const string OrbitFull = "full";
        public const string NoRoom = "room";
        public const string Moons = "moons";
        public const string Rival = "rival";
        public const string Danger = "danger";
        public const string Taken = "taken";
        public const string Clock = "clock";
        public const string Elements = "elements";
        public const string Tree = "tree";

        private static readonly Lesson[] Ordered =
        {
            new Lesson(
                Move, "Flying", "{move} to move. Absorb smaller rocks.",
                "{move} to fly. Anything smaller than you is food: touch it to absorb it and grow."),
            new Lesson(
                Reach, "Your pull", "The faint circle is your pull.",
                "The faint circle around you is your pull. Dust inside it drifts in by itself. Bigger food has to be touched, and a big bite chips a little off you."),
            new Lesson(
                Grow, "Growing", "Fill the bar to evolve.",
                "What you absorb fills the bar at the top. A full bar evolves you into the next kind of body and adds time to the clock."),
            new Lesson(
                Capture, "Your orbit", "Orbiting bodies earn stardust.",
                "A body big enough to keep is caught into orbit when it comes close, instead of being absorbed. Everything in orbit pays stardust for as long as it stays."),
            new Lesson(
                OrbitFull, "Orbit slots", "Orbit full. Better bodies replace the weakest.",
                "The orbit count shows bodies held out of slots. With every slot taken, only a clearly better body is caught, and it takes the place of the weakest."),
            new Lesson(
                NoRoom, "No room", "No room: this stage's rings are full.",
                "Bodies orbit on rings, and each stage has only so many. When the rings are full a body is turned away, even with a slot free. Later stages have more rings and reach further."),
            new Lesson(
                Moons, "Moons of moons", "Your orbiters catch moons. Those pay too.",
                "Bodies in your orbit catch moons of their own, and each moon pays stardust too. A body that is taken from you goes with its moons."),
            new Lesson(
                Rival, "Rivals", "Orange ring: your size. Ram it fast.",
                "An orange ring marks a body about your size, too big to absorb. Hit it fast, or with a dash, and pieces break off for you to absorb or catch. It takes the bodies in your orbit that it touches."),
            new Lesson(
                Danger, "Bigger bodies", "Red rings are bigger. Hits cost time.",
                "A red ring marks a body bigger than you. Touching it costs time and mass, and it carries off the bodies in your orbit that it touches. Steer your whole system clear of it."),
            new Lesson(
                Taken, "Taken bodies", "Taken! Fly close to pull it back.",
                "A body taken from you circles its taker, ringed in your colour. Fly close and your pull wins it back. Nothing can eat it while it carries the ring."),
            new Lesson(
                Clock, "The clock", "Clock at zero ends the run. Earnings stay.",
                "The run ends when the clock runs out. Evolving adds time, and a hit from a bigger body takes some. Everything you earned stays yours."),
            new Lesson(
                Elements, "Elements", "Elements unlock milestones in the skill tree.",
                "Reaching a stage for the first time ever gives elements. They buy the milestones in the skill tree: new abilities and one-time upgrades."),
            new Lesson(
                Tree, "The skill tree", "Spend stardust in the skill tree.",
                "Between runs, spend stardust in the skill tree. Levels are kept for good, so every run starts stronger than the last."),
        };

        /// <summary>Every lesson, in the order the guide lists them.</summary>
        public static IReadOnlyList<Lesson> All => Ordered;

        /// <summary>The lesson with an id, or null when there is none.</summary>
        public static Lesson WithId(string id)
        {
            for (int i = 0; i < Ordered.Length; i++)
            {
                if (Ordered[i].Id == id)
                {
                    return Ordered[i];
                }
            }

            return null;
        }
    }
}
