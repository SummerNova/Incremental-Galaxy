using System;
using System.Collections.Generic;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Stats;

namespace IncrementalGalaxy.Core.Simulation
{
    /// <summary>
    /// The stat values the simulation reads every tick, already combined from the base values,
    /// the skill tree, and the current stage's traits.
    /// </summary>
    public sealed class ResolvedStats
    {
        private const float MinCooldown = 0.25f;
        private const float MinEvolveEffort = 0.2f;
        private const float MinRecallReach = 0.1f;

        public float MoveSpeed { get; private set; }

        public float GravityReach { get; private set; }

        public float GravityPull { get; private set; }

        public float MassGain { get; private set; }

        public float AbsorbRatio { get; private set; }

        public int OrbitSlots { get; private set; }

        public float OrbitIncome { get; private set; }

        /// <summary>Multiplier on the distance at which the player wins a moon back from another body.</summary>
        public float RecallReach { get; private set; }

        public float RunDuration { get; private set; }

        public float EvolveTimeBonus { get; private set; }

        public float EvolveEffort { get; private set; }

        public float MatterDensity { get; private set; }

        public float RichMatterChance { get; private set; }

        public float ImpactTimeLoss { get; private set; }

        public float StardustGain { get; private set; }

        public float DashCooldown { get; private set; }

        public float SurgeCooldown { get; private set; }

        public float SurgeDuration { get; private set; }

        public float ShockwaveCooldown { get; private set; }

        public float ShockwaveRadius { get; private set; }

        public int ShieldCharges { get; private set; }

        public float CometTimeBonus { get; private set; }

        public float HazardPull { get; private set; }

        public int MoonDepth { get; private set; }

        /// <summary>Seconds of a standard orbiter's income paid for each player area the player's own impact breaks off a rival.</summary>
        public float SalvageSeconds { get; private set; }

        /// <summary>Seconds restored at each evolution for every body in the player's orbit.</summary>
        public float EvolveTimePerOrbiter { get; private set; }

        /// <summary>
        /// Recomputes every value. "playerStats" holds the base values and the skill tree. The traits
        /// of the current stage and of every stage before it are applied on top, without changing it,
        /// so each evolution adds to what the player already had.
        /// </summary>
        public void Resolve(StatBlock playerStats, IReadOnlyList<StageDef> stages, int currentStage, SimTuning tuning)
        {
            StatBlock block = playerStats.Clone();
            for (int s = 0; s <= currentStage && s < stages.Count; s++)
            {
                IReadOnlyList<StatModifier> traits = stages[s].Traits;
                for (int i = 0; i < traits.Count; i++)
                {
                    StatModifier trait = traits[i];
                    block.Apply(in trait);
                }
            }

            MoveSpeed = MathF.Max(0.5f, block.Get(StatId.MoveSpeed));
            GravityReach = MathF.Max(1.2f, block.Get(StatId.GravityReach));
            GravityPull = MathF.Max(0f, block.Get(StatId.GravityPull));
            MassGain = MathF.Max(0.01f, block.Get(StatId.MassGain));

            // A body the player can absorb must stay smaller than one that is lethal.
            AbsorbRatio = Math.Clamp(block.Get(StatId.AbsorbRatio), 0.2f, tuning.HazardMinRatio - 0.05f);
            OrbitSlots = Math.Max(0, (int)MathF.Floor(block.Get(StatId.OrbitSlots) + 0.001f));
            OrbitIncome = MathF.Max(0f, block.Get(StatId.OrbitIncome));
            RecallReach = MathF.Max(MinRecallReach, block.Get(StatId.RecallReach));
            RunDuration = MathF.Max(5f, block.Get(StatId.RunDuration));
            EvolveTimeBonus = MathF.Max(0f, block.Get(StatId.EvolveTimeBonus));
            EvolveEffort = MathF.Max(MinEvolveEffort, block.Get(StatId.EvolveEffort));
            MatterDensity = MathF.Max(0.1f, block.Get(StatId.MatterDensity));
            RichMatterChance = Math.Clamp(block.Get(StatId.RichMatterChance), 0f, 1f);
            ImpactTimeLoss = MathF.Max(0f, block.Get(StatId.ImpactTimeLoss));
            StardustGain = MathF.Max(0f, block.Get(StatId.StardustGain));
            DashCooldown = MathF.Max(MinCooldown, block.Get(StatId.DashCooldown));
            SurgeCooldown = MathF.Max(MinCooldown, block.Get(StatId.SurgeCooldown));
            SurgeDuration = MathF.Max(0.1f, block.Get(StatId.SurgeDuration));
            ShockwaveCooldown = MathF.Max(MinCooldown, block.Get(StatId.ShockwaveCooldown));
            ShockwaveRadius = MathF.Max(1.5f, block.Get(StatId.ShockwaveRadius));
            ShieldCharges = Math.Max(0, (int)MathF.Floor(block.Get(StatId.ShieldCharges) + 0.001f));
            CometTimeBonus = MathF.Max(0f, block.Get(StatId.CometTimeBonus));
            HazardPull = MathF.Max(0f, block.Get(StatId.HazardPull));
            MoonDepth = Math.Max(0, (int)MathF.Floor(block.Get(StatId.MoonDepth) + 0.001f));
            SalvageSeconds = MathF.Max(0f, block.Get(StatId.SalvageSeconds));
            EvolveTimePerOrbiter = MathF.Max(0f, block.Get(StatId.EvolveTimePerOrbiter));
        }
    }
}
