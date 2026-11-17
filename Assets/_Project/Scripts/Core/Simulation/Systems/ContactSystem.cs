using System;
using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Simulation.Events;
using IncrementalGalaxy.Core.Simulation.Impacts;

namespace IncrementalGalaxy.Core.Simulation.Systems
{
    /// <summary>
    /// What happens when a body reaches the player. It depends only on the body's size:
    /// small ones are captured or absorbed, similar ones bounce and break, bigger ones are lethal.
    /// </summary>
    internal sealed class ContactSystem
    {
        private const float MinDistance = 0.0001f;
        private const float PushOutMargin = 0.02f;
        private const float MinGrowthCost = 0.0001f;

        private int _lowestOrbitIndex;
        private bool _lowestOrbitKnown;

        public void Update(SimContext ctx)
        {
            PlayerState player = ctx.Player;
            if (!player.IsAlive)
            {
                return;
            }

            BodyStore bodies = ctx.Bodies;
            SimTuning tuning = ctx.Tuning;
            ResolvedStats stats = ctx.Stats;
            float captureRadius = OrbitRings.CaptureRadius(ctx);
            float smallestCapture = OrbitRings.SmallestCapture(ctx);
            _lowestOrbitKnown = false;

            // Fragments made during this pass wait until the next tick.
            int count = bodies.Count;
            for (int i = 0; i < count; i++)
            {
                if (bodies.Phase[i] != BodyPhase.Free)
                {
                    continue;
                }

                float radius = bodies.Rad[i];
                Vec2 offset = bodies.Pos[i] - player.Position;
                float distance = offset.Length;

                if (radius >= tuning.HazardMinRatio)
                {
                    if (distance < 1f + radius)
                    {
                        HitHazard(ctx, i, offset, distance);
                        if (!player.IsAlive)
                        {
                            return;
                        }
                    }

                    continue;
                }

                if (radius > stats.AbsorbRatio)
                {
                    if (distance < 1f + radius)
                    {
                        HitRival(ctx, i, offset, distance);
                    }

                    continue;
                }

                if (bodies.Timer[i] > 0f)
                {
                    // Mass just broken off the player can't be taken back yet.
                    continue;
                }

                // A body coming back from a thief is one of the player's own before it is matter
                // to absorb. It is given a place again whatever its size, and even when it has
                // come right up to the player.
                bool isComingBack = bodies.Lost[i] > 0f && distance <= captureRadius;
                if (isComingBack && TryTakeBack(ctx, i))
                {
                    continue;
                }

                bool inCaptureZone = radius >= smallestCapture && distance <= captureRadius && distance > 1f + radius;
                if (!isComingBack && inCaptureZone && TryCapture(ctx, i))
                {
                    continue;
                }

                // Small food is taken in by the pull without a touch. Bigger food has to be touched,
                // and touching it chips some of the player's own mass off. One of the player's
                // own that found no place to come back to does no such harm.
                bool isTouching = distance <= 1f + (radius * (1f - tuning.AbsorbContactDepth));
                if ((radius <= tuning.SafeAbsorbRatio && distance <= tuning.PassiveAbsorbReach) || (isTouching && isComingBack))
                {
                    Absorb(ctx, i);
                }
                else if (isTouching)
                {
                    AbsorbByTouch(ctx, i, offset, distance);
                }
            }
        }

        /// <summary>
        /// Absorbs a body the player's own surface touched. Bodies bigger than the safe size break
        /// some of the player's mass off, more the closer they are to the absorb limit.
        /// </summary>
        private static void AbsorbByTouch(SimContext ctx, int index, Vec2 offset, float distance)
        {
            float risk = MassDamage.TouchRisk(ctx, ctx.Bodies.Rad[index]);
            double gain = Absorb(ctx, index);
            if (risk <= 0f)
            {
                return;
            }

            // The pieces spray out sideways from where the body touched the player.
            Vec2 normal = distance > MinDistance ? offset / distance : Vec2.Right;
            float speed = (ctx.Bodies.Vel[index] - ctx.Player.Velocity).Length;
            MassDamage.Lose(ctx, gain * ctx.Tuning.TouchDamageShare * risk, ctx.Player.Position + normal, normal, speed);
        }

        /// <summary>Starts absorbing a body: the player gains its mass and it sinks in. Returns the mass gained.</summary>
        internal static double Absorb(SimContext ctx, int index)
        {
            BodyStore bodies = ctx.Bodies;
            BodyTypeDef type = ctx.Definition.BodyTypes[bodies.Type[index]];
            float radius = bodies.Rad[index];
            float gain = type.Density * radius * radius * ctx.Stats.MassGain / MathF.Max(MinGrowthCost, ctx.CurrentStage.GrowthCost);
            Vec2 position = bodies.Pos[index];

            ctx.PendingMassGain += gain;
            ctx.State.Absorbed++;

            if (type.AddsTime && ctx.Stats.CometTimeBonus > 0f)
            {
                float added = ctx.AddTime(ctx.Stats.CometTimeBonus);
                if (added > 0f)
                {
                    ctx.Events.Add(new TimeBonusEvent(position, added));
                }
            }

            if (type.AbsorbStardustSeconds > 0f)
            {
                double amount = ctx.Tuning.BaseOrbitValue * ctx.EconomyScale * type.AbsorbStardustSeconds * ctx.Stats.StardustGain;
                ctx.State.StardustEarned += amount;
                ctx.Events.Add(new IncomeEvent(position, amount, IncomeSource.Absorb));
            }

            bodies.Phase[index] = BodyPhase.Absorbing;
            bodies.Timer[index] = ctx.Tuning.AbsorbAnimationTime;
            ctx.Events.Add(new AbsorbEvent(position, radius, bodies.Type[index], gain));
            return gain;
        }

        /// <summary>
        /// Gives a body that was taken from the player a place in its system again: in the
        /// orbit if it can go there, and otherwise as a moon of the nearest of the player's
        /// bodies that can hold it. One of the player's small moons is too small to orbit the
        /// player itself, and goes back this second way. Returns false when the system has no
        /// place for it, and it is then matter like any other.
        /// </summary>
        private bool TryTakeBack(SimContext ctx, int index)
        {
            if (ctx.Bodies.Rad[index] >= OrbitRings.SmallestCapture(ctx) && TryCapture(ctx, index))
            {
                return true;
            }

            int host = OrbitRings.NearestHostFor(ctx, index);
            if (host == BodyStore.NoHost)
            {
                return false;
            }

            OrbitRings.CatchMoon(ctx, host, index);
            return true;
        }

        /// <summary>
        /// Captures a body into orbit, if a slot is free and it fits into the lanes. Otherwise a
        /// body worth clearly more than the weakest one takes its place, if it fits there, so
        /// the player's income keeps up with its growth. One coming back from a thief only has
        /// to be worth as much as the weakest.
        /// </summary>
        private bool TryCapture(SimContext ctx, int index)
        {
            double value = OrbitRings.ValueOf(ctx, index);
            if (OrbitRings.CanTake(ctx, index))
            {
                Capture(ctx, index, value);
                return true;
            }

            if (ctx.OrbitSlots <= 0 || !ctx.CurrentStage.Orbits.SwapsInBetterBodies)
            {
                return false;
            }

            if (!_lowestOrbitKnown)
            {
                _lowestOrbitIndex = OrbitRings.FindLowestValue(ctx);
                _lowestOrbitKnown = true;
            }

            BodyStore bodies = ctx.Bodies;
            if (_lowestOrbitIndex < 0)
            {
                return false;
            }

            // A body that was taken from the player gets its place back from any body worth
            // no more than it. Anything else has to be clearly better than the weakest.
            double weakest = bodies.OrbitValue[_lowestOrbitIndex];
            bool isWorthThePlace = bodies.Lost[index] > 0f ? value >= weakest : value > weakest * ctx.Tuning.OrbitReplaceMargin;
            if (!isWorthThePlace)
            {
                return false;
            }

            if (!ctx.Lanes.HasRoomToGrow(ctx, _lowestOrbitIndex, OrbitRings.FootprintOf(ctx, index)))
            {
                return false;
            }

            // The weakest orbiting body falls in and is absorbed, and the better one takes its place.
            int replaced = _lowestOrbitIndex;
            OrbitRings.Release(ctx, replaced);
            Absorb(ctx, replaced);
            _lowestOrbitKnown = false;
            Capture(ctx, index, value);

            // The weaker body's moons stay in the system: they join the orbit if there's room.
            OrbitRings.HandOverMoons(ctx, replaced, BodyStore.NoHost);
            return true;
        }

        private static void Capture(SimContext ctx, int index, double value)
        {
            BodyStore bodies = ctx.Bodies;
            OrbitRings.Place(ctx, index, value);
            ctx.State.Captured++;
            ctx.State.StageCaptures++;
            ctx.Events.Add(new CaptureEvent(bodies.Pos[index], bodies.Rad[index], bodies.Type[index], value * ctx.EconomyScale));
        }

        private static void HitRival(SimContext ctx, int index, Vec2 offset, float distance)
        {
            BodyStore bodies = ctx.Bodies;
            PlayerState player = ctx.Player;
            SimTuning tuning = ctx.Tuning;
            float radius = bodies.Rad[index];
            Vec2 normal = distance > MinDistance ? offset / distance : Vec2.Right;
            float bodyMass = ctx.Definition.BodyTypes[bodies.Type[index]].Density * radius * radius;
            float totalMass = 1f + bodyMass;
            float overlap = (1f + radius) - distance;
            player.Position -= normal * (overlap * bodyMass / totalMass);
            bodies.Pos[index] += normal * (overlap / totalMass);

            float closing = -Vec2.Dot(bodies.Vel[index] - player.Velocity, normal);
            if (closing <= 0f)
            {
                return;
            }

            float impulse = (1f + tuning.Restitution) * closing / (1f + (1f / bodyMass));
            player.Velocity -= normal * impulse;
            bodies.Vel[index] += normal * (impulse / bodyMass);
            ctx.Events.Add(new BounceEvent(player.Position + normal, closing));

            // A dash breaks a rival apart completely. Otherwise what breaks off follows the
            // energy of the impact: a nudge knocks crumbs off, and a charge takes most of the
            // rival (ADR 0014). The player's own mass is 1.
            float share = 0f;
            if (player.IsDashing)
            {
                share = 1f;
            }
            else if (closing >= tuning.ShatterSpeed)
            {
                share = ImpactModel.BrokenMass(1f, bodyMass, closing, tuning.ImpactShatterSpeed) / bodyMass;
            }

            if (share > 0f)
            {
                Vec2 impact = player.Position + normal;
                Fragments.ChipAtImpact(ctx, index, share, impact, normal, closing);
                PaySalvage(ctx, impact, MathF.Min(share, 1f) * radius * radius);
            }
        }

        /// <summary>
        /// Pays stardust for what the player's own impact broke off a rival, once the tree has
        /// bought that (ADR 0015). The pieces are still there to absorb: this comes on top.
        /// </summary>
        private static void PaySalvage(SimContext ctx, Vec2 impact, float brokenArea)
        {
            if (ctx.Stats.SalvageSeconds <= 0f || brokenArea <= 0f)
            {
                return;
            }

            double amount = ctx.Tuning.BaseOrbitValue * ctx.EconomyScale * ctx.Stats.SalvageSeconds * brokenArea * ctx.Stats.StardustGain;
            ctx.State.StardustEarned += amount;
            ctx.Events.Add(new IncomeEvent(impact, amount, IncomeSource.Salvage));
        }

        private static void HitHazard(SimContext ctx, int index, Vec2 offset, float distance)
        {
            BodyStore bodies = ctx.Bodies;
            PlayerState player = ctx.Player;
            SimTuning tuning = ctx.Tuning;
            Vec2 normal = distance > MinDistance ? offset / distance : Vec2.Right;

            if (player.InvulnerableTime > 0f)
            {
                BounceOff(ctx, index, normal);
                return;
            }

            float closing = MathF.Max(0f, Vec2.Dot(player.Velocity - bodies.Vel[index], normal));
            player.InvulnerableTime = tuning.HitInvulnerability;
            BounceOff(ctx, index, normal);
            if (player.ShieldCharges > 0)
            {
                player.ShieldCharges--;
                ctx.Events.Add(new PlayerHitEvent(player.Position, bodies.Type[index], 0f, 0d, false));
                return;
            }

            // Time is the player's health: a hit costs seconds, and only an empty clock ends the run.
            float timeLost = MathF.Min(ctx.Stats.ImpactTimeLoss, ctx.State.TimeLeft);
            ctx.State.TimeLeft -= timeLost;
            bool destroyed = ctx.State.TimeLeft <= 0f;
            double massLost = destroyed ? 0d : BreakMass(ctx, index, normal, closing);
            ctx.Events.Add(new PlayerHitEvent(player.Position, bodies.Type[index], timeLost, massLost, destroyed));
            if (destroyed)
            {
                ctx.State.TimeLeft = 0f;
                player.IsAlive = false;
                player.Velocity = Vec2.Zero;
                ctx.EndRun(RunEndReason.Destroyed);
            }
        }

        /// <summary>
        /// A hit breaks the same amount of mass off both bodies, so the bigger one loses the smaller
        /// share of its own. Returns the share of its mass the player lost.
        /// </summary>
        private static double BreakMass(SimContext ctx, int index, Vec2 normal, float closing)
        {
            BodyStore bodies = ctx.Bodies;
            float bodyArea = bodies.Rad[index] * bodies.Rad[index];
            float broken = ctx.Tuning.HitMassLoss * bodyArea / (1f + bodyArea);
            // Both bodies break where they met, the player's surface on the line between them.
            Vec2 impact = ctx.Player.Position + normal;
            double lost = MassDamage.Lose(ctx, broken, impact, normal, closing);
            Fragments.ChipAtImpact(ctx, index, broken / bodyArea, impact, normal, closing);
            return lost;
        }

        /// <summary>Pushes the player out of a bigger body and sends it away, without moving the body.</summary>
        private static void BounceOff(SimContext ctx, int index, Vec2 normal)
        {
            BodyStore bodies = ctx.Bodies;
            PlayerState player = ctx.Player;
            SimTuning tuning = ctx.Tuning;
            player.Position = bodies.Pos[index] - (normal * (1f + bodies.Rad[index] + PushOutMargin));
            float closing = Vec2.Dot(player.Velocity - bodies.Vel[index], normal);
            float pushOff = MathF.Max((1f + tuning.Restitution) * MathF.Max(closing, 0f), tuning.MinBounceSpeed);
            player.Velocity -= normal * pushOff;
            player.DashTimeLeft = 0f;
            ctx.Events.Add(new BounceEvent(player.Position + normal, MathF.Max(closing, 0f)));
        }
    }
}
