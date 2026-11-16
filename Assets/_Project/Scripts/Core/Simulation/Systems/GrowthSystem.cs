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
        private int[] _depth = new int[256];

        public void Update(SimContext ctx)
        {
            ApplyGrowth(ctx);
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

        private void ApplyGrowth(SimContext ctx)
        {
            if (ctx.PendingMassGain == 0d)
            {
                return;
            }

            PlayerState player = ctx.Player;
            double oldMass = player.Mass;
            // Mass can be lost too, but never below the stage's starting mass, so no stage is ever lost.
            player.Mass = Math.Max(player.StageStartMass, oldMass * (1d + ctx.PendingMassGain));
            ctx.PendingMassGain = 0d;
            if (player.Mass == oldMass)
            {
                return;
            }

            // Mass is area, so the radius grows with the square root.
            float shrink = (float)Math.Sqrt(oldMass / player.Mass);
            player.LogScale -= Math.Log(shrink);

            BodyStore bodies = ctx.Bodies;
            Vec2 center = player.Position;

            // Moons are held relative to their host while everything is rescaled. Hosts can be
            // moons too, so the deepest go first, while each host is still where it really is.
            // Depth is worked out once per body, and every depth that occurs is covered.
            if (_depth.Length < bodies.Count)
            {
                _depth = new int[bodies.Count * 2];
            }

            int deepest = 0;
            for (int i = 0; i < bodies.Count; i++)
            {
                bool isHeldMoon = bodies.Phase[i] == BodyPhase.Moon && bodies.Host[i] != BodyStore.NoHost;
                _depth[i] = isHeldMoon ? OrbitRings.DepthOf(bodies, i) : 0;
                deepest = Math.Max(deepest, _depth[i]);
            }

            for (int depth = deepest; depth >= 1; depth--)
            {
                for (int i = 0; i < bodies.Count; i++)
                {
                    if (_depth[i] == depth)
                    {
                        int host = bodies.Host[i];
                        bodies.Pos[i] -= bodies.Pos[host];
                        bodies.PrevPos[i] -= bodies.PrevPos[host];
                        bodies.Vel[i] -= bodies.Vel[host];
                    }
                }
            }

            for (int i = 0; i < bodies.Count; i++)
            {
                bodies.Rad[i] *= shrink;
                if (bodies.Phase[i] == BodyPhase.Orbiting || _depth[i] > 0)
                {
                    // The player's gravity is the same in player radii whatever its size, so
                    // bodies in its orbit keep their distance and speed.
                    continue;
                }

                bodies.Pos[i] = center + ((bodies.Pos[i] - center) * shrink);
                bodies.PrevPos[i] = center + ((bodies.PrevPos[i] - center) * shrink);
                bodies.Vel[i] *= shrink;
            }

            // A host's gravity scales with its area, so a moon's circular speed scales with the
            // square root of the shrink while its distance scales with the shrink itself.
            // The shallowest go back first, so each host is in its new place before its moons are.
            float speedScale = MathF.Sqrt(shrink);
            for (int depth = 1; depth <= deepest; depth++)
            {
                for (int i = 0; i < bodies.Count; i++)
                {
                    if (_depth[i] == depth)
                    {
                        int host = bodies.Host[i];
                        bodies.Pos[i] = bodies.Pos[host] + (bodies.Pos[i] * shrink);
                        bodies.PrevPos[i] = bodies.PrevPos[host] + (bodies.PrevPos[i] * shrink);
                        bodies.Vel[i] = bodies.Vel[host] + (bodies.Vel[i] * speedScale);
                    }
                }
            }
        }

        private static void Evolve(SimContext ctx)
        {
            PlayerState player = ctx.Player;
            while (!ctx.IsLastStage && LogGrowth(ctx) >= LogGrowthNeeded(ctx, ctx.CurrentStage))
            {
                player.Stage++;
                player.StageStartMass = player.Mass;
                ctx.Ladder.RecordStageStart(player.Stage, player.LogScale);
                StageDef stage = ctx.CurrentStage;
                ctx.ResolveStats();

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
                float timeBonus = ctx.AddTime(ctx.Stats.EvolveTimeBonus);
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
