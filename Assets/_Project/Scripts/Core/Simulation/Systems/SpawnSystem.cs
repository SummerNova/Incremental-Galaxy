using System;
using System.Collections.Generic;
using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Stats;

namespace IncrementalGalaxy.Core.Simulation.Systems
{
    /// <summary>
    /// Keeps space around the player stocked. It counts what is out there by size class, and
    /// adds what is missing just outside the view. Because the world shrinks as the player grows,
    /// the far field keeps emptying, so new matter keeps arriving.
    /// </summary>
    internal sealed class SpawnSystem
    {
        private const int CategoryCount = 4;
        private const int MaxSpawnsPerPass = 48;
        private const float InnerMatterRadius = 2.4f;
        private const float RivalMinSpeed = 0.2f;

        /// <summary>Big bodies are sent toward a random point this far from the player, never at it.</summary>
        private const float AimScatterFactor = 0.6f;
        private const float CometAimScatter = 5f;

        private readonly int[] _counts = new int[CategoryCount];
        private float _timer;
        private float _cometTimer;

        /// <summary>Fills the whole area at the start of a run.</summary>
        public void Populate(SimContext ctx)
        {
            SimTuning tuning = ctx.Tuning;
            StageDef stage = ctx.CurrentStage;
            SpawnMany(ctx, SpawnCategory.Dust, DustTarget(ctx), InnerMatterRadius, tuning.SpawnOuterRadius);
            SpawnMany(ctx, SpawnCategory.Rock, RockTarget(ctx), InnerMatterRadius, tuning.SpawnOuterRadius);

            // Nothing dangerous starts a run in view. A rival begins beyond the safe radius by
            // its own size, and a bigger body beyond the corner of the screen: the first
            // seconds of a run are for moving and absorbing (ADR 0013).
            SpawnMany(ctx, SpawnCategory.Rival, (int)stage.RivalCount, tuning.SafeRadius + tuning.RivalMaxRadius, tuning.SpawnOuterRadius);
            SpawnMany(ctx, SpawnCategory.Hazard, (int)stage.HazardCount, MathF.Min(tuning.HazardStartDistance, tuning.SpawnOuterRadius), tuning.SpawnOuterRadius);
            _cometTimer = tuning.CometInterval;
        }

        public void Update(SimContext ctx, float dt)
        {
            SimTuning tuning = ctx.Tuning;

            // The field of matter is as wide as the view, which widens when the player's system
            // needs the room. Matter stays as dense, so a wider field holds more of everything.
            float field = FieldScale(ctx);
            float inner = tuning.SpawnInnerRadius * field;
            float outer = tuning.SpawnOuterRadius * field;
            if (ctx.Features.Has(FeatureId.Comets))
            {
                _cometTimer -= dt;
                if (_cometTimer <= 0f)
                {
                    _cometTimer = tuning.CometInterval;
                    Spawn(ctx, SpawnCategory.Comet, inner, inner);
                }
            }

            _timer += dt;
            if (_timer < tuning.SpawnInterval)
            {
                return;
            }

            _timer = 0f;
            CleanUpAndCount(ctx, tuning.DespawnRadius * field);
            StageDef stage = ctx.CurrentStage;
            float area = field * field;
            int budget = MaxSpawnsPerPass;

            // Dust and rocks stay as dense when the field widens. Rivals and bigger bodies grow
            // in number with its width only, so the gaps between them widen with the player's
            // system and there is always a way through (ADR 0013).
            budget -= SpawnMany(ctx, SpawnCategory.Hazard, Math.Min(budget, (int)(stage.HazardCount * field) - _counts[(int)SpawnCategory.Hazard]), inner, outer);
            budget -= SpawnMany(ctx, SpawnCategory.Rival, Math.Min(budget, (int)(stage.RivalCount * field) - _counts[(int)SpawnCategory.Rival]), inner, outer);
            budget -= SpawnMany(ctx, SpawnCategory.Rock, Math.Min(budget, (int)(RockTarget(ctx) * area) - _counts[(int)SpawnCategory.Rock]), inner, outer);
            SpawnMany(ctx, SpawnCategory.Dust, Math.Min(budget, (int)(DustTarget(ctx) * area) - _counts[(int)SpawnCategory.Dust]), inner, outer);
        }

        /// <summary>How many times wider than at the start of a run the field of matter is now.</summary>
        private static float FieldScale(SimContext ctx)
        {
            return ViewFraming.FieldScale(ctx.Tuning, ctx.State.OrbitReach);
        }

        private static int DustTarget(SimContext ctx)
        {
            return (int)(ctx.Tuning.DustCount * ctx.Stats.MatterDensity);
        }

        private static int RockTarget(SimContext ctx)
        {
            return (int)(ctx.Tuning.RockCount * ctx.Stats.MatterDensity);
        }

        /// <summary>
        /// Removes bodies that drifted too far or shrank out of sight, and counts the rest by size class.
        /// </summary>
        private void CleanUpAndCount(SimContext ctx, float despawnRadius)
        {
            BodyStore bodies = ctx.Bodies;
            SimTuning tuning = ctx.Tuning;
            Vec2 center = ctx.Player.Position;
            float despawnSquared = despawnRadius * despawnRadius;
            Array.Clear(_counts, 0, CategoryCount);

            for (int i = 0; i < bodies.Count; i++)
            {
                float radius = bodies.Rad[i];
                switch (bodies.Phase[i])
                {
                    case BodyPhase.Orbiting:
                        if (radius < tuning.MinBodyRadius)
                        {
                            // The player has outgrown this one. It falls in and frees its place on the ring.
                            OrbitRings.Release(ctx, i);
                            ContactSystem.Absorb(ctx, i);
                            OrbitRings.HandOverMoons(ctx, i, BodyStore.NoHost);
                        }

                        break;

                    case BodyPhase.Moon:
                        if (radius < tuning.MinBodyRadius)
                        {
                            // Only the player's own moons fall into it. Another body's tiny moon just goes.
                            bool isPlayers = OrbitRings.IsPlayersMoon(bodies, i);
                            int host = bodies.Host[i];
                            OrbitRings.ReleaseMoon(ctx, i);
                            OrbitRings.HandOverMoons(ctx, i, host);
                            if (isPlayers)
                            {
                                ContactSystem.Absorb(ctx, i);
                            }
                            else
                            {
                                bodies.Phase[i] = BodyPhase.Removed;
                            }
                        }

                        break;

                    case BodyPhase.Free:
                        bool tooFar = (bodies.Pos[i] - center).LengthSquared > despawnSquared;
                        if (tooFar || radius < tuning.MinBodyRadius)
                        {
                            bodies.Phase[i] = BodyPhase.Removed;
                            break;
                        }

                        _counts[(int)Classify(ctx, radius)]++;
                        break;
                }
            }
        }

        private static SpawnCategory Classify(SimContext ctx, float radius)
        {
            if (radius >= ctx.Tuning.HazardMinRatio)
            {
                return SpawnCategory.Hazard;
            }

            if (radius > ctx.Stats.AbsorbRatio)
            {
                return SpawnCategory.Rival;
            }

            return radius >= ctx.Tuning.CaptureMinRatio ? SpawnCategory.Rock : SpawnCategory.Dust;
        }

        private int SpawnMany(SimContext ctx, SpawnCategory category, int count, float innerRadius, float outerRadius)
        {
            int spawned = 0;
            for (int i = 0; i < count; i++)
            {
                if (!Spawn(ctx, category, innerRadius, outerRadius))
                {
                    break;
                }

                spawned++;
            }

            return spawned;
        }

        private static bool Spawn(SimContext ctx, SpawnCategory category, float innerRadius, float outerRadius)
        {
            BodyStore bodies = ctx.Bodies;
            SimTuning tuning = ctx.Tuning;
            if (bodies.Count >= tuning.MaxBodies)
            {
                return false;
            }

            bool wantRich = (category == SpawnCategory.Dust || category == SpawnCategory.Rock)
                && ctx.Random.NextFloat() < ctx.Stats.RichMatterChance;
            int type = ChooseType(ctx, category, wantRich);
            if (type < 0)
            {
                return false;
            }

            IRandom random = ctx.Random;
            Vec2 center = ctx.Player.Position;

            // Square root of a uniform value spreads positions evenly over the ring's area.
            float distance = MathF.Sqrt(random.Range(innerRadius * innerRadius, outerRadius * outerRadius));
            Vec2 position = center + (Vec2.FromAngle(random.Range(0f, MathUtil.Tau)) * distance);
            float radius;
            Vec2 velocity;
            switch (category)
            {
                case SpawnCategory.Dust:
                    radius = random.Range(tuning.DustMinRadius, tuning.DustMaxRadius);
                    velocity = RandomDrift(random, 0f, tuning.DriftSpeedMax);
                    break;

                case SpawnCategory.Rock:
                    radius = random.Range(tuning.RockMinRadius, MathF.Min(tuning.RockMaxRadius, ctx.Stats.AbsorbRatio));
                    velocity = RandomDrift(random, 0f, tuning.DriftSpeedMax);
                    break;

                case SpawnCategory.Rival:
                    radius = random.Range(MathF.Max(tuning.RivalMinRadius, ctx.Stats.AbsorbRatio + 0.05f), tuning.RivalMaxRadius);
                    velocity = TowardPlayArea(ctx, position, random.Range(RivalMinSpeed, tuning.DriftSpeedMax), tuning.SpawnInnerRadius * FieldScale(ctx) * AimScatterFactor);
                    break;

                case SpawnCategory.Hazard:
                    radius = random.Range(tuning.HazardMinRadius, tuning.HazardMaxRadius);
                    velocity = TowardPlayArea(ctx, position, random.Range(tuning.HazardSpeedMin, tuning.HazardSpeedMax), tuning.SpawnInnerRadius * FieldScale(ctx) * AimScatterFactor);
                    break;

                default:
                    radius = tuning.CometRadius;
                    velocity = TowardPlayArea(ctx, position, tuning.CometSpeed, CometAimScatter);
                    break;
            }

            int added = bodies.Add(position, velocity, radius, type, random.NextFloat());
            if (category == SpawnCategory.Rock)
            {
                AddSystemMoons(ctx, added);
            }

            return true;
        }

        /// <summary>
        /// In the later stages, rocks come as whole systems: a few moons already orbit them, so
        /// capturing one brings its moons with it.
        /// </summary>
        private static void AddSystemMoons(SimContext ctx, int host)
        {
            BodyStore bodies = ctx.Bodies;
            SimTuning tuning = ctx.Tuning;
            int most = Math.Min(ctx.CurrentStage.SystemMoons, tuning.MoonSlots);
            if (most <= 0)
            {
                return;
            }

            // A whole number of moons from 0 to "most", each as likely.
            int count = Math.Min(most, (int)ctx.Random.Range(0f, most + 1f));
            int moonType = ChooseType(ctx, SpawnCategory.Dust, false);
            if (moonType < 0)
            {
                return;
            }

            float hostRadius = bodies.Rad[host];
            for (int k = 0; k < count && bodies.Count < tuning.MaxBodies; k++)
            {
                float radius = hostRadius * ctx.Random.Range(tuning.MoonMinRatio, tuning.MoonMaxRatio);
                float distance = hostRadius * ctx.Random.Range(tuning.SystemMoonNear, tuning.SystemMoonFar);
                Vec2 position = bodies.Pos[host] + (Vec2.FromAngle(ctx.Random.Range(0f, MathUtil.Tau)) * distance);
                int moon = bodies.Add(position, bodies.Vel[host], radius, moonType, ctx.Random.NextFloat());
                OrbitRings.PlaceMoon(ctx, moon, host, 0d);
            }
        }

        private static Vec2 RandomDrift(IRandom random, float minSpeed, float maxSpeed)
        {
            return Vec2.FromAngle(random.Range(0f, MathUtil.Tau)) * random.Range(minSpeed, maxSpeed);
        }

        /// <summary>
        /// A straight course across the play area. It is fixed when the body appears and never bends
        /// toward the player afterwards, so danger stays readable and avoidable.
        /// </summary>
        private static Vec2 TowardPlayArea(SimContext ctx, Vec2 from, float speed, float scatter)
        {
            IRandom random = ctx.Random;
            Vec2 target = ctx.Player.Position + (Vec2.FromAngle(random.Range(0f, MathUtil.Tau)) * random.Range(scatter * 0.35f, scatter));
            return (target - from).Normalized * speed;
        }

        private static int ChooseType(SimContext ctx, SpawnCategory category, bool wantRich)
        {
            int chosen = PickWeighted(ctx, category, wantRich);
            return chosen >= 0 || !wantRich ? chosen : PickWeighted(ctx, category, false);
        }

        private static int PickWeighted(SimContext ctx, SpawnCategory category, bool rich)
        {
            IReadOnlyList<SpawnEntryDef> spawns = ctx.CurrentStage.Spawns;
            IReadOnlyList<BodyTypeDef> types = ctx.Definition.BodyTypes;
            float total = 0f;
            for (int i = 0; i < spawns.Count; i++)
            {
                if (spawns[i].Category == category && types[spawns[i].TypeIndex].IsRich == rich)
                {
                    total += spawns[i].Weight;
                }
            }

            if (total <= 0f)
            {
                return -1;
            }

            float roll = ctx.Random.Range(0f, total);
            int last = -1;
            for (int i = 0; i < spawns.Count; i++)
            {
                if (spawns[i].Category != category || types[spawns[i].TypeIndex].IsRich != rich)
                {
                    continue;
                }

                last = spawns[i].TypeIndex;
                roll -= spawns[i].Weight;
                if (roll <= 0f)
                {
                    return last;
                }
            }

            return last;
        }
    }
}
