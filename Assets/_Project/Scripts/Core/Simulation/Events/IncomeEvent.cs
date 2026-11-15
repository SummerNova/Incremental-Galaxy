using IncrementalGalaxy.Core.Common;

namespace IncrementalGalaxy.Core.Simulation.Events
{
    /// <summary>
    /// Stardust was paid out. Steady income arrives as one event per payout interval, not per tick.
    /// </summary>
    public readonly struct IncomeEvent
    {
        public readonly Vec2 Position;
        public readonly double Amount;
        public readonly IncomeSource Source;

        public IncomeEvent(Vec2 position, double amount, IncomeSource source)
        {
            Position = position;
            Amount = amount;
            Source = source;
        }
    }
}
