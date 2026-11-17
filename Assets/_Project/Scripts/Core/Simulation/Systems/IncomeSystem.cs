using IncrementalGalaxy.Core.Simulation.Events;

namespace IncrementalGalaxy.Core.Simulation.Systems
{
    /// <summary>
    /// Orbit is currency. Every body in the player's system pays stardust each second: those
    /// in its orbit, and their moons. A body a rival or bigger body has taken pays nothing
    /// until it is back (ADR 0013).
    /// </summary>
    internal sealed class IncomeSystem
    {
        /// <summary>Seconds between the payout events views show as floating numbers.</summary>
        private const float PayoutInterval = 0.5f;

        private float _timer;
        private double _pending;

        public void Update(SimContext ctx, float dt)
        {
            RunState state = ctx.State;
            if (!ctx.Player.IsAlive)
            {
                state.IncomePerSecond = 0d;
                return;
            }

            double income = OrbitIncome(ctx);
            state.IncomePerSecond = income;
            state.StardustEarned += income * dt;

            _pending += income * dt;
            _timer += dt;
            if (_timer < PayoutInterval)
            {
                return;
            }

            _timer = 0f;
            if (_pending > 0d)
            {
                ctx.Events.Add(new IncomeEvent(ctx.Player.Position, _pending, IncomeSource.Orbit));
                _pending = 0d;
            }
        }

        private static double OrbitIncome(SimContext ctx)
        {
            BodyStore bodies = ctx.Bodies;
            double total = 0d;
            for (int i = 0; i < bodies.Count; i++)
            {
                // Moons of the bodies in the player's orbit earn too.
                if (bodies.Phase[i] == BodyPhase.Orbiting || OrbitRings.IsPlayersMoon(bodies, i))
                {
                    total += bodies.OrbitValue[i];
                }
            }

            // Every body pays at the run's current income scale, however long ago it was captured.
            return total * ctx.EconomyScale * ctx.Stats.OrbitIncome * ctx.Stats.StardustGain;
        }
    }
}
