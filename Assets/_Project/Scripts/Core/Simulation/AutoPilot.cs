using System;
using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Stats;

namespace IncrementalGalaxy.Core.Simulation
{
    /// <summary>
    /// A simple stand-in for a player: it chases the best matter in reach, steers away from
    /// bigger bodies, and goes after what a rival or bigger body took from it. One kind of it
    /// charges rivals instead of keeping clear of them. The balance tests use it to play whole
    /// runs, and the main menu uses it to show the game playing behind the buttons.
    /// </summary>
    public sealed class AutoPilot
    {
        /// <summary>It starts steering away from a bigger body once the gap is this small.</summary>
        private const float AvoidGap = 4f;
        private const float AvoidStrength = 3f;
        private const float DashWhenAvoidAbove = 1.6f;
        private const float RivalCrowdDistance = 2.5f;
        private const int RivalsForShockwave = 2;
        private const float DistanceBias = 0.5f;
        private const float RivalAvoidGap = 1.5f;
        private const float RivalAvoidStrength = 1.5f;

        /// <summary>How many times more of the pilot's attention one of its own lost bodies gets than loose matter of that size.</summary>
        private const float LostPriority = 6f;

        /// <summary>A pilot that rams goes for a rival once the gap to it is this small, and dashes at it from this close.</summary>
        private const float RamSightGap = 6f;
        private const float RamDashGap = 3f;

        private readonly bool _avoidsDanger;
        private readonly bool _ramsRivals;

        /// <param name="avoidsDanger">
        /// False makes a careless pilot that only chases matter. Comparing it with the careful one
        /// shows how much of the game's danger a player can avoid by steering.
        /// </param>
        /// <param name="ramsRivals">
        /// True makes a pilot that charges the nearest rival in sight, with a dash when it has
        /// one, as a player who hunts them does. It shows what ramming is worth.
        /// </param>
        public AutoPilot(bool avoidsDanger = true, bool ramsRivals = false)
        {
            _avoidsDanger = avoidsDanger;
            _ramsRivals = ramsRivals;
        }

        public PlayerIntent Decide(RunSimulation simulation)
        {
            if (simulation == null)
            {
                throw new ArgumentNullException(nameof(simulation));
            }

            PlayerState player = simulation.Player;
            BodyStore bodies = simulation.Bodies;
            ReadOnlySpan<Vec2> positions = bodies.Positions;
            ReadOnlySpan<float> radii = bodies.Radii;
            ReadOnlySpan<BodyPhase> phases = bodies.Phases;
            ReadOnlySpan<int> hosts = bodies.Hosts;
            ReadOnlySpan<float> lostMarks = bodies.LostMarks;
            float absorbRatio = simulation.Stats.AbsorbRatio;
            float hazardRatio = simulation.Definition.Tuning.HazardMinRatio;
            float shockwaveReach = simulation.Stats.ShockwaveRadius;

            // Three kinds of keeping clear, added up apart, because fetching a taken body
            // changes which of them hold: bigger bodies kept clear of the whole system, bigger
            // bodies kept clear of the pilot's own body only, and rivals.
            Vec2 avoidBigger = Vec2.Zero;
            Vec2 avoidBiggerClosely = Vec2.Zero;
            Vec2 avoidRivals = Vec2.Zero;
            Vec2 target = Vec2.Zero;
            float bestScore = 0f;
            bool isFetching = false;
            bool isFetchingFromBigger = false;
            int rivalsNear = 0;
            Vec2 toRival = Vec2.Zero;
            float rivalGap = RamSightGap;
            bool canShakeLoose = false;
            float orbitReach = OrbitReach(simulation);
            bool hasShockwave = simulation.HasFeature(FeatureId.Shockwave) && player.ShockwaveCooldownLeft <= 0f;

            for (int i = 0; i < positions.Length; i++)
            {
                bool isStolen = phases[i] == BodyPhase.Moon && lostMarks[i] > 0f;
                if (phases[i] != BodyPhase.Free && !isStolen)
                {
                    continue;
                }

                Vec2 offset = positions[i] - player.Position;
                float distance = MathF.Max(offset.Length, 0.001f);
                float radius = radii[i];
                if (isStolen)
                {
                    // One of its own, carried off. From a rival it is fetched by flying up to
                    // it. From a bigger body only a shockwave gets it back without a hit, so a
                    // pilot that steers round danger leaves it until the shockwave is ready.
                    int thief = hosts[i];
                    bool isHeldByBigger = thief >= 0 && radii[thief] >= hazardRatio;
                    if (isHeldByBigger && _avoidsDanger && !hasShockwave)
                    {
                        continue;
                    }

                    float wanted = radius * radius * LostPriority / (distance + DistanceBias);
                    if (wanted > bestScore)
                    {
                        bestScore = wanted;
                        target = offset / distance;
                        isFetching = true;
                        isFetchingFromBigger = isHeldByBigger;
                    }

                    canShakeLoose |= isHeldByBigger && (positions[thief] - player.Position).Length - radii[thief] <= shockwaveReach;
                    continue;
                }

                if (radius >= hazardRatio)
                {
                    if (_avoidsDanger)
                    {
                        // Keep the whole orbit clear, not just the player's body: bigger bodies take moons.
                        avoidBigger -= KeepClear(offset, distance, distance - radius - orbitReach, AvoidGap, AvoidStrength);
                        avoidBiggerClosely -= KeepClear(offset, distance, distance - radius - 1f, AvoidGap, AvoidStrength);
                    }

                    continue;
                }

                if (radius > absorbRatio)
                {
                    if (distance - radius < RivalCrowdDistance)
                    {
                        rivalsNear++;
                    }

                    if (_ramsRivals)
                    {
                        // The nearest rival in sight is the one to charge.
                        if (distance - radius - 1f < rivalGap)
                        {
                            rivalGap = distance - radius - 1f;
                            toRival = offset / distance;
                        }
                    }
                    else if (_avoidsDanger)
                    {
                        // Rivals take moons too, so the orbit gives them a smaller berth.
                        avoidRivals -= KeepClear(offset, distance, distance - radius - orbitReach, RivalAvoidGap, RivalAvoidStrength);
                    }

                    continue;
                }

                // Bigger and closer matter is worth more of the pilot's attention, and a body
                // shaken out of a thief's orbit more than any.
                bool isStray = lostMarks[i] > 0f;
                float score = radius * radius * (isStray ? LostPriority : 1f) / (distance + DistanceBias);
                if (score > bestScore)
                {
                    bestScore = score;
                    target = offset / distance;
                    isFetching = isStray;
                    isFetchingFromBigger = false;
                }
            }

            // Fetching means going where the pilot otherwise would not: up to a rival, or with
            // its system inside a shockwave's reach of a bigger body.
            Vec2 avoid = isFetchingFromBigger ? avoidBiggerClosely : avoidBigger;
            if (!isFetching)
            {
                avoid += avoidRivals;
            }

            // A rival in sight comes before loose matter, but not before one of the pilot's own bodies.
            bool isRamming = rivalGap < RamSightGap && !isFetching;
            if (isRamming)
            {
                target = toRival;
            }

            Vec2 move = (target + avoid).ClampLength(1f);
            bool isFleeing = avoid.Length > DashWhenAvoidAbove;
            bool isCharging = isRamming && rivalGap < RamDashGap;
            bool dash = (isFleeing || isCharging) && simulation.HasFeature(FeatureId.Dash) && player.DashCooldownLeft <= 0f;
            bool surge = bestScore > 0f && simulation.HasFeature(FeatureId.Surge) && player.SurgeCooldownLeft <= 0f;
            bool shockwave = (rivalsNear >= RivalsForShockwave || canShakeLoose) && hasShockwave;
            return new PlayerIntent(move, target, dash, surge, shockwave);
        }

        /// <summary>
        /// The push away from a body that is closer than the pilot likes: nothing at "berth" or
        /// more of open space between them, rising to "strength" as the gap closes.
        /// </summary>
        private static Vec2 KeepClear(Vec2 offset, float distance, float gap, float berth, float strength)
        {
            if (gap >= berth)
            {
                return Vec2.Zero;
            }

            float urgency = (berth - MathF.Max(gap, 0f)) / berth;
            return offset * (urgency * urgency * strength / distance);
        }

        /// <summary>How far the player's orbit reaches from its centre: its body, or its outermost moon.</summary>
        private static float OrbitReach(RunSimulation simulation)
        {
            BodyStore bodies = simulation.Bodies;
            ReadOnlySpan<Vec2> positions = bodies.Positions;
            ReadOnlySpan<float> radii = bodies.Radii;
            ReadOnlySpan<BodyPhase> phases = bodies.Phases;
            Vec2 center = simulation.Player.Position;
            float reach = 1f;
            for (int i = 0; i < positions.Length; i++)
            {
                if (phases[i] == BodyPhase.Orbiting)
                {
                    reach = MathF.Max(reach, (positions[i] - center).Length + radii[i]);
                }
            }

            return reach;
        }
    }
}
