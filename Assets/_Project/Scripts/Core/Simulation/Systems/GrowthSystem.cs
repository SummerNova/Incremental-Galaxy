using System;
using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Simulation.Events;

namespace IncrementalGalaxy.Core.Simulation.Systems
{
    /// <summary>
    /// Turns absorbed mass into growth. The player's radius stays 1, so growing means shrinking
    /// everything else around it. Also handles evolving into the next stage and the win check.
    /// </summary>
    internal sealed class GrowthSystem
    {
        public void Update(SimContext ctx, float dt)
        {
            ApplyGrowth(ctx, dt);
            Evolve(ctx);

            // Counted once a step: the progress bar and the win both read it.
            ctx.State.GalaxyScore = GalaxyCount.Score(ctx);
            CheckVictory(ctx);
        }

        /// <summary>How far through its current stage the player is, from 0 to 1.</summary>
        public static float StageProgress(SimContext ctx)
        {
            StageDef stage = ctx.CurrentStage;
            if (ctx.IsLastStage && stage.GalaxyTarget > 0)
            {
                return MathUtil.Clamp01(ctx.State.GalaxyScore / (float)stage.GalaxyTarget);
            }

            return (float)MathUtil.Clamp01(LogGrowth(ctx) / LogGrowthNeeded(ctx, stage));
        }

        /// <summary>
        /// How much of the current stage's growth the player has done: 0 on entering it, 1 at the
        /// point of evolving. In the last stage, where there is nothing to evolve into, it keeps
        /// rising past 1.
        /// </summary>
        public static double GrowthShare(SimContext ctx)
        {
            return Math.Max(0d, LogGrowth(ctx) / LogGrowthNeeded(ctx, ctx.CurrentStage));
        }

        /// <summary>How far the player has grown in mass since entering its stage, as a natural log.</summary>
        public static double LogGrowth(SimContext ctx)
        {
            return Math.Log(ctx.Player.Mass / ctx.Player.StageStartMass);
        }

        /// <summary>
        /// Evolve Threshold: the stage's mass factor, with the player's "evolve effort" stat applied
        /// to the number of doublings rather than to the mass itself, so every point of it saves the
        /// same share of time.
        /// </summary>
        public static double LogGrowthNeeded(SimContext ctx, StageDef stage)
        {
            return Math.Log(Math.Max(1.01d, stage.MassFactor)) * ctx.Stats.EvolveEffort;
        }

        /// <summary>
        /// How far along the current stage the matter still waiting to feed in would take the
        /// player, on the same scale as <see cref="StageProgress"/>.
        /// </summary>
        public static float BankedProgress(SimContext ctx)
        {
            return (float)Math.Max(0d, ctx.State.BankedGrowth / LogGrowthNeeded(ctx, ctx.CurrentStage));
        }

        /// <summary>
        /// What the player absorbed joins the matter waiting around it, which feeds in no faster
        /// than the feeding rate. Mass broken off in a hit is lost at once.
        /// </summary>
        private static void ApplyGrowth(SimContext ctx, float dt)
        {
            RunState state = ctx.State;
            if (ctx.PendingMassGain > 0d)
            {
                state.BankedGrowth += Math.Log(1d + ctx.PendingMassGain);
            }

            ctx.PendingMassGain = 0d;
            float feedingRate = ctx.Tuning.FeedingRate;
            double fed = feedingRate > 0f ? Math.Min(state.BankedGrowth, feedingRate * dt) : state.BankedGrowth;
            state.BankedGrowth -= fed;
            double change = Math.Exp(fed) * Math.Max(0d, 1d - ctx.PendingMassLoss);
            ctx.PendingMassLoss = 0d;

            PlayerState player = ctx.Player;
            double oldMass = player.Mass;
            // Mass can be lost too, but never below the stage's starting mass, so no stage is ever lost.
            player.Mass = Math.Max(player.StageStartMass, oldMass * change);
            if (player.Mass == oldMass)
            {
                return;
            }

            // Mass is area, so the radius grows with the square root.
            float shrink = (float)Math.Sqrt(oldMass / player.Mass);
            player.LogScale -= Math.Log(shrink);

            BodyStore bodies = ctx.Bodies;
            Vec2 center = player.Position;
            for (int i = 0; i < bodies.Count; i++)
            {
                if (OrbitRings.IsPlayers(bodies, i))
                {
                    // The player's own system grows with it. Its bodies keep their size against
                    // the player, and may have grown into the next kind of body (ADR 0011).
                    SystemShaping.Reconsider(ctx, i);
                    continue;
                }

                // A body taken from the player keeps its size while it can still be won back,
                // with the moons it carries, as the player's own system does (ADR 0013). Only
                // its place shrinks with the world, and its orbit with the thief that holds it.
                if (!MoonTheft.CarriesAMark(bodies, i))
                {
                    bodies.Rad[i] *= shrink;
                }

                int host = bodies.Host[i];
                if (bodies.Phase[i] == BodyPhase.Moon && host != BodyStore.NoHost && !MoonTheft.CarriesAMark(bodies, host))
                {
                    // A moon of a free body is carried by its orbit, which shrinks with its host.
                    bodies.Orbit[i] = bodies.Orbit[i].Scaled(shrink);
                }

                bodies.Pos[i] = center + ((bodies.Pos[i] - center) * shrink);
                bodies.PrevPos[i] = center + ((bodies.PrevPos[i] - center) * shrink);
                bodies.Vel[i] *= shrink;
            }
        }

        private static void Evolve(SimContext ctx)
        {
            PlayerState player = ctx.Player;
            while (!ctx.IsLastStage && LogGrowth(ctx) >= LogGrowthNeeded(ctx, ctx.CurrentStage))
            {
                float costBefore = ctx.CurrentStage.GrowthCost;
                player.Stage++;
                player.StageStartMass = player.Mass;
                ctx.Ladder.RecordStageStart(player.Stage, player.LogScale);
                StageDef stage = ctx.CurrentStage;
                ctx.ResolveStats();

                // Matter is worth less growth to a bigger body, so what is still waiting to feed
                // in counts for the new stage at the new stage's cost.
                if (stage.GrowthCost > costBefore && costBefore > 0f)
                {
                    ctx.State.BankedGrowth *= costBefore / stage.GrowthCost;
                }

                // From the first stage that grows orbit slots, they grow with every doubling of mass.
                if (stage.GrowsOrbitSlots && player.SlotGrowthStartMass <= 0d)
                {
                    player.SlotGrowthStartMass = player.Mass;
                }

                // Elements are "new materials": each stage awards them once, the first time it is ever
                // reached. Every evolution, first or repeated, pays stardust and time.
                bool isDiscovery = player.Stage > ctx.BestStageBefore;
                double elements = isDiscovery ? stage.ElementsAward : 0d;
                double stardust = ctx.Tuning.BaseOrbitValue * ctx.EconomyScale * ctx.Tuning.EvolveStardustSeconds * ctx.Stats.StardustGain;
                // The tree can add time for every body in orbit (ADR 0015), so a full orbit
                // carried through an evolution is worth more than an empty one.
                float timeBonus = ctx.AddTime(ctx.Stats.EvolveTimeBonus + (ctx.Stats.EvolveTimePerOrbiter * ctx.State.OrbitCount));
                ctx.State.ElementsEarned += elements;
                ctx.State.StardustEarned += stardust;
                ctx.State.StageCaptures = 0;

                // A moment of safety, so the player can enjoy the change instead of being hit during it.
                player.InvulnerableTime = MathF.Max(player.InvulnerableTime, ctx.Tuning.EvolveInvulnerability);
                ctx.Events.Add(new EvolveEvent(player.Stage, timeBonus, stardust, elements, isDiscovery));
            }
        }

        private static void CheckVictory(SimContext ctx)
        {
            StageDef stage = ctx.CurrentStage;
            if (ctx.IsLastStage && stage.GalaxyTarget > 0 && ctx.State.GalaxyScore >= stage.GalaxyTarget)
            {
                ctx.EndRun(RunEndReason.Victory);
            }
        }
    }
}
