using System;
using IncrementalGalaxy.Core.Common;

namespace IncrementalGalaxy.Core.Simulation
{
    /// <summary>
    /// Every space body in a run, stored as parallel arrays so thousands update cheaply.
    /// Views read the spans. Only the simulation's systems write.
    /// </summary>
    public sealed class BodyStore
    {
        private const int InitialCapacity = 1024;

        internal Vec2[] Pos = new Vec2[InitialCapacity];
        internal Vec2[] PrevPos = new Vec2[InitialCapacity];
        internal Vec2[] Vel = new Vec2[InitialCapacity];
        internal float[] Rad = new float[InitialCapacity];
        internal int[] Type = new int[InitialCapacity];
        internal BodyPhase[] Phase = new BodyPhase[InitialCapacity];
        internal float[] Seed = new float[InitialCapacity];
        internal float[] Timer = new float[InitialCapacity];
        internal float[] OrbitAngle = new float[InitialCapacity];
        internal float[] OrbitRadius = new float[InitialCapacity];
        internal int[] OrbitRing = new int[InitialCapacity];
        internal double[] OrbitValue = new double[InitialCapacity];

        public int Count { get; private set; }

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
            OrbitAngle[index] = 0f;
            OrbitRadius[index] = 0f;
            OrbitRing[index] = 0;
            OrbitValue[index] = 0d;
            return index;
        }

        /// <summary>Removes a body by moving the last one into its place.</summary>
        internal void RemoveAt(int index)
        {
            int last = --Count;
            if (index == last)
            {
                return;
            }

            Pos[index] = Pos[last];
            PrevPos[index] = PrevPos[last];
            Vel[index] = Vel[last];
            Rad[index] = Rad[last];
            Type[index] = Type[last];
            Phase[index] = Phase[last];
            Seed[index] = Seed[last];
            Timer[index] = Timer[last];
            OrbitAngle[index] = OrbitAngle[last];
            OrbitRadius[index] = OrbitRadius[last];
            OrbitRing[index] = OrbitRing[last];
            OrbitValue[index] = OrbitValue[last];
        }

        internal void Clear()
        {
            Count = 0;
        }

        /// <summary>
        /// Drops every body marked as removed. Indices change, so index lists must be rebuilt after it.
        /// </summary>
        internal void Sweep()
        {
            for (int i = Count - 1; i >= 0; i--)
            {
                if (Phase[i] == BodyPhase.Removed)
                {
                    RemoveAt(i);
                }
            }
        }

        internal void SnapshotPositions()
        {
            Array.Copy(Pos, PrevPos, Count);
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
            Array.Resize(ref OrbitAngle, capacity);
            Array.Resize(ref OrbitRadius, capacity);
            Array.Resize(ref OrbitRing, capacity);
            Array.Resize(ref OrbitValue, capacity);
        }
    }
}
