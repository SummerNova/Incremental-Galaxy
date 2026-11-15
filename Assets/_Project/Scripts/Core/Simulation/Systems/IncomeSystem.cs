using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Simulation.Events;

namespace IncrementalGalaxy.Core.Simulation.Systems
{
    /// <summary>
    /// Orbit is currency. Bodies circling the player pay stardust every second, and so does
    /// the player while it holds an orbit around a bigger body.
    /// </summary>
    internal sealed class IncomeSystem
    {
        /// <summary>Seconds between the payout events views show as floating numbers.</summary>
        private const float PayoutInterval = 0.5f;

        private float _timer;
        private double _orbitPending;
        private double _slingshotPending;

        public void Update(SimContext ctx, float dt)
        {
            RunState state = ctx.State;
            if (!ctx.Player.IsAlive)
            {
                state.IncomePerSecond = 0d;
                state.IsSlingshotting = false;
                return;
            }

            double orbit = OrbitIncome(ctx);
            double slingshot = SlingshotIncome(ctx, out bool isSlingshotting);
            state.IncomePerSecond = orbit + slingshot;
            state.IsSlingshotting = isSlingshotting;
            state.StardustEarned += (orbit + slingshot) * dt;

            _orbitPending += orbit * dt;
            _slingshotPending += slingshot * dt;
            _timer += dt;
            if (_timer < PayoutInterval)
            {
                return;
            }

            _timer = 0f;
            if (_orbitPending > 0d)
            {
                ctx.Events.Add(new IncomeEvent(ctx.Player.Position, _orbitPending, IncomeSource.Orbit));
                _orbitPending = 0d;
            }

            if (_slingshotPending > 0d)
            {
                ctx.Events.Add(new IncomeEvent(ctx.Player.Position, _slingshotPending, IncomeSource.Slingshot));
                _slingshotPending = 0d;
            }
        }

        private static double OrbitIncome(SimContext ctx)
        {
            BodyStore bodies = ctx.Bodies;
            double total = 0d;
            for (int i = 0; i < bodies.Count; i++)
            {
                if (bodies.Phase[i] == BodyPhase.Orbiting)
                {
                    total += bodies.OrbitValue[i];
                }
            }

            return total * ctx.Stats.OrbitIncome * ctx.Stats.StardustGain;
        }

        /// <summary>
        /// Pays the player for holding a position in the band around a bigger body. The band starts
        /// clear of the lethal contact distance, and pays more the closer the player dares to go.
        /// </summary>
        private static double SlingshotIncome(SimContext ctx, out bool isSlingshotting)
        {
            BodyStore bodies = ctx.Bodies;
            SimTuning tuning = ctx.Tuning;
            Vec2 position = ctx.Player.Position;
            double total = 0d;
            isSlingshotting = false;
            for (int h = 0; h < ctx.Hazards.Count; h++)
            {
                int index = ctx.Hazards[h];
                float radius = bodies.Rad[index];
                float gap = Vec2.Distance(bodies.Pos[index], position) - radius - 1f;
                if (gap < tuning.SlingshotGapMin || gap > tuning.SlingshotGapMax)
                {
                    continue;
                }

                float closeness = 1f - ((gap - tuning.SlingshotGapMin) / (tuning.SlingshotGapMax - tuning.SlingshotGapMin));
                total += tuning.SlingshotValue * radius * (1f + (closeness * tuning.SlingshotClosenessBonus));
                isSlingshotting = true;
            }

            return total * tuning.BaseOrbitValue * ctx.EconomyScale * ctx.Stats.SlingshotIncome * ctx.Stats.StardustGain;
        }
    }
}
