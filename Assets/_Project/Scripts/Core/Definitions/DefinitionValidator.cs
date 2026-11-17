using System;
using System.Collections.Generic;
using IncrementalGalaxy.Core.Economy;
using IncrementalGalaxy.Core.Stats;

namespace IncrementalGalaxy.Core.Definitions
{
    /// <summary>
    /// Checks a game definition for mistakes that would break play, such as a skill node nobody
    /// can reach or a milestone currency that can't pay for everything it buys.
    /// </summary>
    public static class DefinitionValidator
    {
        private static readonly SpawnCategory[] RequiredCategories =
        {
            SpawnCategory.Dust, SpawnCategory.Rock, SpawnCategory.Rival, SpawnCategory.Hazard,
        };

        private static readonly StatId[] RequiredPositiveStats =
        {
            StatId.MoveSpeed, StatId.GravityReach, StatId.GravityPull, StatId.MassGain, StatId.AbsorbRatio,
            StatId.OrbitSlots, StatId.OrbitIncome, StatId.RunDuration, StatId.EvolveEffort,
            StatId.MatterDensity, StatId.StardustGain, StatId.RecallReach,
        };

        /// <summary>Returns every problem found. An empty list means the definition is sound.</summary>
        public static List<string> Validate(GameDefinition definition)
        {
            List<string> errors = new List<string>();
            if (definition == null)
            {
                errors.Add("The game definition is missing.");
                return errors;
            }

            ValidateStats(definition, errors);
            ValidateImpacts(definition.Tuning, errors);
            ValidateLessons(definition.Lessons, errors);
            ValidateStages(definition, errors);
            ValidateTree(definition, errors);
            return errors;
        }

        /// <summary>A lesson needs time to be read, and the quiet between two can't be shorter than that.</summary>
        private static void ValidateLessons(LessonTuning lessons, List<string> errors)
        {
            if (lessons == null)
            {
                errors.Add("The lesson tuning is missing.");
                return;
            }

            if (lessons.ReadSeconds <= 0f)
            {
                errors.Add("A lesson must stay up for more than zero seconds, or none could be read.");
            }

            if (lessons.QuietSeconds < lessons.ReadSeconds)
            {
                errors.Add("The quiet between two lessons can't be shorter than the time one stays up.");
            }
        }

        /// <summary>The impact rule divides by the toughness, and a break needs pieces that get smaller, not bigger.</summary>
        private static void ValidateImpacts(SimTuning tuning, List<string> errors)
        {
            if (tuning.ImpactShatterSpeed <= 0f)
            {
                errors.Add("The impact shatter speed must be above zero, or every touch shatters.");
            }

            if (tuning.FragmentSizeFalloff <= 0f || tuning.FragmentSizeFalloff > 1f)
            {
                errors.Add("The fragment size falloff must be above 0 and at most 1.");
            }
        }

        private static void ValidateStats(GameDefinition definition, List<string> errors)
        {
            foreach (StatId stat in RequiredPositiveStats)
            {
                if (!definition.BaseStats.TryGetValue(stat, out float value) || value <= 0f)
                {
                    errors.Add($"Base stat {stat} must be above zero.");
                }
            }
        }

        private static void ValidateStages(GameDefinition definition, List<string> errors)
        {
            if (definition.Stages.Count < 2)
            {
                errors.Add("The game needs at least two growth stages.");
                return;
            }

            for (int s = 0; s < definition.Stages.Count; s++)
            {
                StageDef stage = definition.Stages[s];
                bool isLast = s == definition.Stages.Count - 1;
                if (string.IsNullOrWhiteSpace(stage.Id))
                {
                    errors.Add($"Stage {s} has no id.");
                }

                if (!isLast && stage.MassFactor <= 1f)
                {
                    errors.Add($"Stage '{stage.Id}' needs a mass factor above 1.");
                }

                if (stage.GrowthCost <= 0f)
                {
                    errors.Add($"Stage '{stage.Id}' needs a growth cost above 0.");
                }

                if (stage.RealMassStartKg <= 0d || stage.RealMassEndKg <= stage.RealMassStartKg)
                {
                    errors.Add($"Stage '{stage.Id}' needs a real mass range that goes up.");
                }

                if (isLast && stage.GalaxyTarget <= 0)
                {
                    errors.Add($"The last stage '{stage.Id}' needs a galaxy target, or the game can't be won.");
                }

                ValidateOrbits(stage, definition.Tuning, errors);

                foreach (SpawnCategory category in RequiredCategories)
                {
                    if (!HasPlainSpawn(definition, stage, category))
                    {
                        errors.Add($"Stage '{stage.Id}' has no ordinary body type to spawn as {category}.");
                    }
                }

                for (int i = 0; i < stage.Spawns.Count; i++)
                {
                    SpawnEntryDef entry = stage.Spawns[i];
                    if (entry.TypeIndex < 0 || entry.TypeIndex >= definition.BodyTypes.Count)
                    {
                        errors.Add($"Stage '{stage.Id}' spawn {i} points at a body type that doesn't exist.");
                    }
                    else if (entry.Weight <= 0f)
                    {
                        errors.Add($"Stage '{stage.Id}' spawn {i} needs a weight above zero.");
                    }
                }
            }
        }

        /// <summary>A stage's orbit regime must leave room for a system and describe orbits that can't cross.</summary>
        private static void ValidateOrbits(StageDef stage, SimTuning tuning, List<string> errors)
        {
            OrbitRegime orbits = stage.Orbits;
            if (orbits == null)
            {
                errors.Add($"Stage '{stage.Id}' has no orbit regime.");
                return;
            }

            if (orbits.MaxLanes < 1 || orbits.BodiesPerSlot < 1 || orbits.Pull <= 0f || orbits.LaneRatio <= 1f)
            {
                errors.Add($"Stage '{stage.Id}' needs at least one lane, one body per slot, a pull above 0 and a lane ratio above 1.");
            }

            if (tuning != null && orbits.MaxReach <= tuning.OrbitFirstLane)
            {
                errors.Add($"Stage '{stage.Id}' needs a reach beyond the first lane ({tuning.OrbitFirstLane}), or nothing can orbit.");
            }

            if (orbits.Eccentricity < 0f || orbits.Eccentricity > OrbitRegime.MaxEccentricity)
            {
                errors.Add($"Stage '{stage.Id}' needs a resting eccentricity from 0 to {OrbitRegime.MaxEccentricity}.");
            }

            // Ovals each turned more than the one inside cross once the stretch times
            // sqrt(1 + 4 * twist^2) reaches 1 (Kalnajs 1973).
            double crossing = orbits.Oval * Math.Sqrt(1d + (4d * orbits.Twist * orbits.Twist));
            if (orbits.Oval < 0f || orbits.Oval > OrbitRegime.MaxOval || crossing >= 1d)
            {
                errors.Add($"Stage '{stage.Id}' stretches or twists its ovals so far that they cross.");
            }

            if (orbits.Eccentricity > 0f && orbits.Oval > 0f)
            {
                errors.Add($"Stage '{stage.Id}' can rest its orbits as ellipses or as ovals, not both.");
            }
        }

        private static bool HasPlainSpawn(GameDefinition definition, StageDef stage, SpawnCategory category)
        {
            for (int i = 0; i < stage.Spawns.Count; i++)
            {
                SpawnEntryDef entry = stage.Spawns[i];
                bool inRange = entry.TypeIndex >= 0 && entry.TypeIndex < definition.BodyTypes.Count;
                if (entry.Category == category && inRange && !definition.BodyTypes[entry.TypeIndex].IsRich)
                {
                    return true;
                }
            }

            return false;
        }

        private static void ValidateTree(GameDefinition definition, List<string> errors)
        {
            IReadOnlyList<SkillNodeDef> nodes = definition.Tree.Nodes;
            HashSet<string> ids = new HashSet<string>(StringComparer.Ordinal);
            bool hasRoot = false;
            double elementsCost = 0d;

            foreach (SkillNodeDef node in nodes)
            {
                if (string.IsNullOrWhiteSpace(node.Id))
                {
                    errors.Add("A skill node has no id.");
                    continue;
                }

                if (!ids.Add(node.Id))
                {
                    errors.Add($"Skill node id '{node.Id}' is used twice.");
                }

                hasRoot |= node.Requires.Count == 0;
                if (node.MaxLevel < 1)
                {
                    errors.Add($"Skill node '{node.Id}' needs at least one level.");
                }

                if (node.BaseCost <= 0d || node.CostGrowth < 1d)
                {
                    errors.Add($"Skill node '{node.Id}' needs a cost above zero that never shrinks.");
                }

                if (node.RequiredStage < 0 || node.RequiredStage >= definition.Stages.Count)
                {
                    errors.Add($"Skill node '{node.Id}' requires a stage that doesn't exist.");
                }

                if (node.Modifiers.Count == 0 && node.Unlocks == FeatureId.None)
                {
                    errors.Add($"Skill node '{node.Id}' does nothing.");
                }

                foreach (string required in node.Requires)
                {
                    if (!definition.Tree.TryGet(required, out _))
                    {
                        errors.Add($"Skill node '{node.Id}' requires '{required}', which doesn't exist.");
                    }
                }

                if (node.NeedsEveryParent && node.Requires.Count < 2)
                {
                    errors.Add($"Skill node '{node.Id}' is a bridge, so it needs two nodes to hang from.");
                }

                if (node.ScalesWith.HasValue && (node.ScalesWith.Value == node.Branch || !HasNodeIn(nodes, node.ScalesWith.Value)))
                {
                    errors.Add($"Skill node '{node.Id}' counts the levels of a branch that is its own, or that has no nodes.");
                }

                if (node.Currency == CurrencyType.Elements)
                {
                    for (int level = 0; level < node.MaxLevel; level++)
                    {
                        elementsCost += CostFormula.NodeCost(node.BaseCost, node.CostGrowth, level);
                    }
                }
            }

            if (nodes.Count > 0 && !hasRoot)
            {
                errors.Add("The skill tree has no starting node (one that requires nothing).");
            }

            ValidateReachability(definition, errors);

            // Elements are only awarded once per stage, so the supply is fixed. Every node bought
            // with them must stay affordable, or a player could be locked out for good.
            double elementsSupply = 0d;
            foreach (StageDef stage in definition.Stages)
            {
                elementsSupply += Math.Max(0, stage.ElementsAward);
            }

            if (elementsCost > elementsSupply)
            {
                errors.Add($"Element nodes cost {elementsCost} in total, but the stages only award {elementsSupply}.");
            }
        }

        private static bool HasNodeIn(IReadOnlyList<SkillNodeDef> nodes, SkillBranch branch)
        {
            for (int i = 0; i < nodes.Count; i++)
            {
                if (nodes[i].Branch == branch)
                {
                    return true;
                }
            }

            return false;
        }

        private static void ValidateReachability(GameDefinition definition, List<string> errors)
        {
            IReadOnlyList<SkillNodeDef> nodes = definition.Tree.Nodes;
            HashSet<string> reached = new HashSet<string>(StringComparer.Ordinal);
            bool grew = true;
            while (grew)
            {
                grew = false;
                foreach (SkillNodeDef node in nodes)
                {
                    if (reached.Contains(node.Id))
                    {
                        continue;
                    }

                    // A bridge opens with every node it hangs from, any other node with one of them.
                    int parentsReached = 0;
                    for (int i = 0; i < node.Requires.Count; i++)
                    {
                        parentsReached += reached.Contains(node.Requires[i]) ? 1 : 0;
                    }

                    bool open = node.Requires.Count == 0
                        || (node.NeedsEveryParent ? parentsReached == node.Requires.Count : parentsReached > 0);
                    if (open)
                    {
                        reached.Add(node.Id);
                        grew = true;
                    }
                }
            }

            foreach (SkillNodeDef node in nodes)
            {
                if (!string.IsNullOrWhiteSpace(node.Id) && !reached.Contains(node.Id))
                {
                    errors.Add($"Skill node '{node.Id}' can never be reached from a starting node.");
                }
            }
        }
    }
}
