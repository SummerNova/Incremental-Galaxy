using System.Collections.Generic;

namespace IncrementalGalaxy.Core.Simulation.Events
{
    /// <summary>
    /// What happened in the simulation since the views last looked. Views read the lists once per
    /// frame for effects and sound, then clear them.
    /// </summary>
    public sealed class SimEvents
    {
        private const int InitialCapacity = 64;

        private readonly List<AbsorbEvent> _absorbs = new List<AbsorbEvent>(InitialCapacity);
        private readonly List<CaptureEvent> _captures = new List<CaptureEvent>(InitialCapacity);
        private readonly List<ShatterEvent> _shatters = new List<ShatterEvent>(InitialCapacity);
        private readonly List<BounceEvent> _bounces = new List<BounceEvent>(InitialCapacity);
        private readonly List<EvolveEvent> _evolves = new List<EvolveEvent>(4);
        private readonly List<IncomeEvent> _incomes = new List<IncomeEvent>(InitialCapacity);
        private readonly List<TimeBonusEvent> _timeBonuses = new List<TimeBonusEvent>(8);
        private readonly List<AbilityEvent> _abilities = new List<AbilityEvent>(8);
        private readonly List<PlayerHitEvent> _playerHits = new List<PlayerHitEvent>(4);
        private readonly List<MoonLostEvent> _moonsLost = new List<MoonLostEvent>(16);
        private readonly List<MoonReturnedEvent> _moonsReturned = new List<MoonReturnedEvent>(16);

        public IReadOnlyList<AbsorbEvent> Absorbs => _absorbs;

        public IReadOnlyList<CaptureEvent> Captures => _captures;

        public IReadOnlyList<ShatterEvent> Shatters => _shatters;

        public IReadOnlyList<BounceEvent> Bounces => _bounces;

        public IReadOnlyList<EvolveEvent> Evolves => _evolves;

        public IReadOnlyList<IncomeEvent> Incomes => _incomes;

        public IReadOnlyList<TimeBonusEvent> TimeBonuses => _timeBonuses;

        public IReadOnlyList<AbilityEvent> Abilities => _abilities;

        public IReadOnlyList<PlayerHitEvent> PlayerHits => _playerHits;

        public IReadOnlyList<MoonLostEvent> MoonsLost => _moonsLost;

        public IReadOnlyList<MoonReturnedEvent> MoonsReturned => _moonsReturned;

        public void Clear()
        {
            _absorbs.Clear();
            _captures.Clear();
            _shatters.Clear();
            _bounces.Clear();
            _evolves.Clear();
            _incomes.Clear();
            _timeBonuses.Clear();
            _abilities.Clear();
            _playerHits.Clear();
            _moonsLost.Clear();
            _moonsReturned.Clear();
        }

        internal void Add(in AbsorbEvent e) => _absorbs.Add(e);

        internal void Add(in CaptureEvent e) => _captures.Add(e);

        internal void Add(in ShatterEvent e) => _shatters.Add(e);

        internal void Add(in BounceEvent e) => _bounces.Add(e);

        internal void Add(in EvolveEvent e) => _evolves.Add(e);

        internal void Add(in IncomeEvent e) => _incomes.Add(e);

        internal void Add(in TimeBonusEvent e) => _timeBonuses.Add(e);

        internal void Add(in AbilityEvent e) => _abilities.Add(e);

        internal void Add(in PlayerHitEvent e) => _playerHits.Add(e);

        internal void Add(in MoonLostEvent e) => _moonsLost.Add(e);

        internal void Add(in MoonReturnedEvent e) => _moonsReturned.Add(e);
    }
}
