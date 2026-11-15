using System;

namespace IncrementalGalaxy.Core.Stats
{
    /// <summary>
    /// Works out final stat values: (base + everything added) x every multiplier.
    /// </summary>
    public sealed class StatBlock
    {
        private static readonly int StatCount = Enum.GetValues(typeof(StatId)).Length;

        private readonly float[] _base;
        private readonly float[] _added;
        private readonly float[] _multiplier;

        public StatBlock()
        {
            _base = new float[StatCount];
            _added = new float[StatCount];
            _multiplier = new float[StatCount];
            ClearModifiers();
        }

        /// <summary>A copy that can be changed without touching the original.</summary>
        public StatBlock Clone()
        {
            StatBlock copy = new StatBlock();
            Array.Copy(_base, copy._base, StatCount);
            Array.Copy(_added, copy._added, StatCount);
            Array.Copy(_multiplier, copy._multiplier, StatCount);
            return copy;
        }

        public void SetBase(StatId stat, float value)
        {
            _base[(int)stat] = value;
        }

        public float GetBase(StatId stat)
        {
            return _base[(int)stat];
        }

        /// <summary>Applies a modifier a number of times, as a skill node does once per level.</summary>
        public void Apply(in StatModifier modifier, int times = 1)
        {
            if (times <= 0)
            {
                return;
            }

            int index = (int)modifier.Stat;
            if (modifier.Op == StatOp.Add)
            {
                _added[index] += modifier.Value * times;
            }
            else
            {
                // Levels of one node add up (+25% per level), and different sources multiply.
                _multiplier[index] *= MathF.Max(0f, 1f + (modifier.Value * times));
            }
        }

        public float Get(StatId stat)
        {
            int index = (int)stat;
            return (_base[index] + _added[index]) * _multiplier[index];
        }

        public void ClearModifiers()
        {
            for (int i = 0; i < StatCount; i++)
            {
                _added[i] = 0f;
                _multiplier[i] = 1f;
            }
        }
    }
}
