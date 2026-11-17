using System;
using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Simulation.Orbits;

namespace IncrementalGalaxy.Core.Simulation
{
    /// <summary>
    /// Every space body in a run, stored as parallel arrays so thousands update cheaply.
    /// Views read the spans. Only the simulation's systems write.
    /// </summary>
    public sealed class BodyStore
    {
        private const int InitialCapacity = 1024;

        /// <summary>The host value of a body that has none.</summary>
        internal const int NoHost = -1;

        /// <summary>The lane value of a body that has not been given a lane yet.</summary>
        internal const int NoLane = -1;

        internal Vec2[] Pos = new Vec2[InitialCapacity];
        internal Vec2[] PrevPos = new Vec2[InitialCapacity];
        internal Vec2[] Vel = new Vec2[InitialCapacity];
        internal float[] Rad = new float[InitialCapacity];
        internal int[] Type = new int[InitialCapacity];
        internal BodyPhase[] Phase = new BodyPhase[InitialCapacity];
        internal float[] Seed = new float[InitialCapacity];
        internal float[] Timer = new float[InitialCapacity];
        internal double[] OrbitValue = new double[InitialCapacity];

        /// <summary>For a moon, the index of the body it circles. Kept right through every sweep.</summary>
        internal int[] Host = new int[InitialCapacity];

        /// <summary>How many moons circle each body.</summary>
        internal int[] MoonCount = new int[InitialCapacity];

        /// <summary>
        /// For a body in a system (in the player's orbit, or a moon), its orbit around its parent.
        /// The orbit is what moves the body: its position and velocity are read from it each step.
        /// </summary>
        internal KeplerOrbit[] Orbit = new KeplerOrbit[InitialCapacity];

        /// <summary>
        /// The lane a body in a system shares around its parent, counted from the innermost.
        /// <see cref="NoLane"/> until the lanes are next worked out.
        /// </summary>
        internal int[] Lane = new int[InitialCapacity];

        /// <summary>
        /// Seconds left before a body that has just joined a lane can collide with the player's
        /// other bodies. Kept apart from <see cref="Timer"/>, which stops a free body being taken.
        /// </summary>
        internal float[] Transit = new float[InitialCapacity];

        /// <summary>
        /// Seconds for which a body taken or knocked out of the player's system stays marked as the
        /// player's own. It only runs down while the body flies free. 0 for every other body.
        /// </summary>
        internal float[] Lost = new float[InitialCapacity];

        private int[] _remap = new int[InitialCapacity];

        public int Count { get; private set; }

        /// <summary>
        /// How many sweeps have dropped a body so far. An index kept from before one may point at
        /// a different body after it, so anything that keeps indices compares this first.
        /// </summary>
        internal int Sweeps { get; private set; }

        public ReadOnlySpan<Vec2> Positions => new ReadOnlySpan<Vec2>(Pos, 0, Count);

        /// <summary>Positions one tick ago, for views to interpolate from.</summary>
        public ReadOnlySpan<Vec2> PreviousPositions => new ReadOnlySpan<Vec2>(PrevPos, 0, Count);

        public ReadOnlySpan<Vec2> Velocities => new ReadOnlySpan<Vec2>(Vel, 0, Count);

        /// <summary>Radii, in player radii.</summary>
        public ReadOnlySpan<float> Radii => new ReadOnlySpan<float>(Rad, 0, Count);

        /// <summary>Indices into the game definition's body types.</summary>
        public ReadOnlySpan<int> Types => new ReadOnlySpan<int>(Type, 0, Count);

        public ReadOnlySpan<BodyPhase> Phases => new ReadOnlySpan<BodyPhase>(Phase, 0, Count);

        /// <summary>A fixed random value per body, from 0 to 1, for visual variety.</summary>
        public ReadOnlySpan<float> Seeds => new ReadOnlySpan<float>(Seed, 0, Count);

        /// <summary>For a moon of another body, that body's index. -1 for everything else, bodies in the player's orbit included.</summary>
        public ReadOnlySpan<int> Hosts => new ReadOnlySpan<int>(Host, 0, Count);

        /// <summary>Above 0 for a body that was taken or knocked out of the player's system and can still be won back.</summary>
        public ReadOnlySpan<float> LostMarks => new ReadOnlySpan<float>(Lost, 0, Count);

        internal int Add(Vec2 position, Vec2 velocity, float radius, int type, float seed)
        {
            if (Count == Pos.Length)
            {
                Grow();
            }

            int index = Count++;
            Pos[index] = position;
            PrevPos[index] = position;
            Vel[index] = velocity;
            Rad[index] = radius;
            Type[index] = type;
            Phase[index] = BodyPhase.Free;
            Seed[index] = seed;
            Timer[index] = 0f;
            OrbitValue[index] = 0d;
            Host[index] = NoHost;
            MoonCount[index] = 0;
            Orbit[index] = default;
            Lane[index] = NoLane;
            Transit[index] = 0f;
            Lost[index] = 0f;
            return index;
        }

        internal void Clear()
        {
            Count = 0;
        }

        /// <summary>
        /// Drops every body marked as removed. The rest keep their order, and moons are pointed at
        /// their host's new index. A moon whose host is gone flies free. Index lists must be rebuilt after it.
        /// </summary>
        internal void Sweep()
        {
            int write = 0;
            for (int read = 0; read < Count; read++)
            {
                if (Phase[read] == BodyPhase.Removed)
                {
                    _remap[read] = NoHost;
                    continue;
                }

                _remap[read] = write;
                if (read != write)
                {
                    Move(read, write);
                }

                write++;
            }

            if (write == Count)
            {
                return;
            }

            Count = write;
            Sweeps++;
            for (int i = 0; i < Count; i++)
            {
                if (Host[i] == NoHost)
                {
                    continue;
                }

                Host[i] = _remap[Host[i]];
                if (Host[i] == NoHost && Phase[i] == BodyPhase.Moon)
                {
                    Phase[i] = BodyPhase.Free;
                }
            }
        }

        internal void SnapshotPositions()
        {
            Array.Copy(Pos, PrevPos, Count);
        }

        private void Move(int from, int to)
        {
            Pos[to] = Pos[from];
            PrevPos[to] = PrevPos[from];
            Vel[to] = Vel[from];
            Rad[to] = Rad[from];
            Type[to] = Type[from];
            Phase[to] = Phase[from];
            Seed[to] = Seed[from];
            Timer[to] = Timer[from];
            OrbitValue[to] = OrbitValue[from];
            Host[to] = Host[from];
            MoonCount[to] = MoonCount[from];
            Orbit[to] = Orbit[from];
            Lane[to] = Lane[from];
            Transit[to] = Transit[from];
            Lost[to] = Lost[from];
        }

        private void Grow()
        {
            int capacity = Pos.Length * 2;
            Array.Resize(ref Pos, capacity);
            Array.Resize(ref PrevPos, capacity);
            Array.Resize(ref Vel, capacity);
            Array.Resize(ref Rad, capacity);
            Array.Resize(ref Type, capacity);
            Array.Resize(ref Phase, capacity);
            Array.Resize(ref Seed, capacity);
            Array.Resize(ref Timer, capacity);
            Array.Resize(ref OrbitValue, capacity);
            Array.Resize(ref Host, capacity);
            Array.Resize(ref MoonCount, capacity);
            Array.Resize(ref Orbit, capacity);
            Array.Resize(ref Lane, capacity);
            Array.Resize(ref Transit, capacity);
            Array.Resize(ref Lost, capacity);
            Array.Resize(ref _remap, capacity);
        }
    }
}
