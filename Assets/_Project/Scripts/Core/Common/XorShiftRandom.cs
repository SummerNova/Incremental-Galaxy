namespace IncrementalGalaxy.Core.Common
{
    /// <summary>
    /// A small, fast, deterministic random generator (xorshift32).
    /// </summary>
    public sealed class XorShiftRandom : IRandom
    {
        private const uint DefaultSeed = 0x9E3779B9u;
        private const float UintToUnitFloat = 1f / 16777216f;

        private uint _state;

        public XorShiftRandom(uint seed)
        {
            _state = seed == 0u ? DefaultSeed : seed;
        }

        public float NextFloat()
        {
            // The top 24 bits give every float in [0, 1) an equal chance.
            return (NextUint() >> 8) * UintToUnitFloat;
        }

        public float Range(float min, float max)
        {
            return min + ((max - min) * NextFloat());
        }

        public int Range(int minInclusive, int maxExclusive)
        {
            if (maxExclusive <= minInclusive)
            {
                return minInclusive;
            }

            uint span = (uint)(maxExclusive - minInclusive);
            return minInclusive + (int)(NextUint() % span);
        }

        private uint NextUint()
        {
            uint x = _state;
            x ^= x << 13;
            x ^= x >> 17;
            x ^= x << 5;
            _state = x;
            return x;
        }
    }
}
