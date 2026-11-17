using System;
using System.Collections.Generic;
using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Definitions;

namespace IncrementalGalaxy.Core.Simulation.Systems
{
    /// <summary>
    /// Rivals and bigger bodies live their own lives: they turn toward food, eat it and grow, and
    /// catch moons of their own. They never go for the player: food near the player is left alone.
    /// The player can steal their moons by pulling harder than their host does.
    /// </summary>
    internal sealed class ForagerSystem
    {
        private const float MinSpeed = 0.0001f;

        private int _step;

        public void Update(SimContext ctx, float dt)
        {
            // Each forager looks around once in so many steps, and they take turns, so a step
            // only pays for a share of them.
            BodyStore bodies = ctx.Bodies;
            int every = Math.Max(1, ctx.Tuning.ForagerLookEverySteps);
            _step = (_step + 1) % every;
            List<int> foragers = ctx.LargeBodies;
            for (int f = 0; f < foragers.Count; f++)
            {
                // Its turn comes from its own fixed seed. Its place in the store would not do:
                // that changes whenever a body stored before it is removed.
                int forager = foragers[f];
                int turn = (int)(bodies.Seed[forager] * every) % every;
                if (turn == _step && bodies.Phase[forager] == BodyPhase.Free)
                {
                    // It turns for all the steps since its last look.
                    Forage(ctx, forager, dt * every);
                }
            }

            StealMoons(ctx);
        }

        private static void Forage(SimContext ctx, int forager, float dt)
        {
            BodyStore bodies = ctx.Bodies;
            SimTuning tuning = ctx.Tuning;
            Vec2 player = ctx.Player.Position;
            float bufferSquared = tuning.ForagerPlayerBuffer * tuning.ForagerPlayerBuffer;
            float radius = bodies.Rad[forager];
            Vec2 position = bodies.Pos[forager];
            float sight = radius * tuning.ForagerSight;
            float nearestSquared = sight * sight;
            int nearest = -1;

            for (int i = 0; i < bodies.Count; i++)
            {
                // A body taken from the player stays the player's to win back: nothing eats it
                // or makes it a moon while it is marked.
                if (i == forager || bodies.Phase[i] != BodyPhase.Free || bodies.Timer[i] > 0f || bodies.Lost[i] > 0f)
                {
                    continue;
                }

                float preyRadius = bodies.Rad[i];
                if (preyRadius > radius * tuning.ForagerPreyRatio || preyRadius > ctx.Stats.AbsorbRatio)
                {
                    continue;
                }

                float distanceSquared = (bodies.Pos[i] - position).LengthSquared;
                if (distanceSquared > nearestSquared)
                {
                    continue;
                }

                float swallow = radius * tuning.ForagerSwallowDepth;
                if (distanceSquared < swallow * swallow)
                {
                    Eat(ctx, forager, i);
                    radius = bodies.Rad[forager];
                    continue;
                }

                if ((bodies.Pos[i] - player).LengthSquared < bufferSquared)
                {
                    continue;
                }

                if (TryCatchMoon(ctx, forager, i, distanceSquared))
                {
                    continue;
                }

                nearestSquared = distanceSquared;
                nearest = i;
            }

            if (nearest >= 0)
            {
                Steer(bodies, forager, bodies.Pos[nearest] - position, tuning.ForagerTurnRate * dt);
            }
        }

        private static void Eat(SimContext ctx, int forager, int prey)
        {
            BodyStore bodies = ctx.Bodies;
            float radius = bodies.Rad[forager];
            float preyRadius = bodies.Rad[prey];
            float grown = MathF.Sqrt((radius * radius) + (preyRadius * preyRadius * ctx.Tuning.ForagerGrowthShare));
            bodies.Rad[forager] = MathF.Max(radius, MathF.Min(grown, ctx.Tuning.ForagerMaxRadius));
            bodies.Phase[prey] = BodyPhase.Removed;
        }

        private static bool TryCatchMoon(SimContext ctx, int host, int body, float distanceSquared)
        {
            BodyStore bodies = ctx.Bodies;
            SimTuning tuning = ctx.Tuning;
            float hostRadius = bodies.Rad[host];
            float radius = bodies.Rad[body];
            float reach = hostRadius * tuning.MoonCaptureReach;
            if (bodies.MoonCount[host] >= tuning.MoonSlots
                || radius < hostRadius * tuning.MoonMinRatio
                || radius > hostRadius * tuning.MoonMaxRatio
                || distanceSquared > reach * reach)
            {
                return false;
            }

            // Another body's moon earns nothing for the player, until the player steals it.
            OrbitRings.PlaceMoon(ctx, body, host, 0d);
            return true;
        }

        /// <summary>Turns a velocity toward a direction by at most "maxTurn" radians, keeping its speed.</summary>
        private static void Steer(BodyStore bodies, int index, Vec2 toward, float maxTurn)
        {
            Vec2 velocity = bodies.Vel[index];
            float speed = velocity.Length;
            if (speed < MinSpeed || toward.LengthSquared < MinSpeed)
            {
                return;
            }

            float current = MathF.Atan2(velocity.Y, velocity.X);
            float wanted = MathF.Atan2(toward.Y, toward.X);
            float difference = MathUtil.WrapAngle(wanted - current);
            if (difference > MathF.PI)
            {
                difference -= MathUtil.Tau;
            }

            float turn = Math.Clamp(difference, -maxTurn, maxTurn);
            bodies.Vel[index] = Vec2.FromAngle(current + turn) * speed;
        }

        /// <summary>
        /// Tears another body's moon free when the player pulls on it harder than its host does.
        /// Being close enough, or having a strong enough pull, both do it, and a gravity surge
        /// aimed at the moon pulls harder still. The player's own pull and capture then take it
        /// in. A body a thief took from the player is won back the same way, against the hold
        /// the thief took it with (ADR 0013).
        /// </summary>
        private static void StealMoons(SimContext ctx)
        {
            PlayerState player = ctx.Player;
            if (!player.IsAlive)
            {
                return;
            }

            BodyStore bodies = ctx.Bodies;
            SimTuning tuning = ctx.Tuning;
            Vec2 center = player.Position;
            float strength = ctx.Stats.GravityPull / MathF.Max(MinSpeed, tuning.StealPullReference);
            for (int i = 0; i < bodies.Count; i++)
            {
                int host = bodies.Host[i];
                if (bodies.Phase[i] != BodyPhase.Moon || host == BodyStore.NoHost || bodies.Phase[host] != BodyPhase.Free)
                {
                    continue;
                }

                if (bodies.Lost[i] > 0f)
                {
                    if (MoonTheft.PlayerOutpulls(ctx, i, host))
                    {
                        MoonTheft.SetFree(ctx, i);
                    }

                    continue;
                }

                // The moons of a body taken from the player come back with it. The player's
                // pull does not strip them off it on the way.
                if (MoonTheft.CarriesAMark(bodies, host))
                {
                    continue;
                }

                Vec2 toMoon = bodies.Pos[i] - center;
                float toPlayer = MathF.Max(MinSpeed, toMoon.LengthSquared);
                float toHost = MathF.Max(MinSpeed, (bodies.Pos[i] - bodies.Pos[host]).LengthSquared);
                float hostRadius = bodies.Rad[host];
                float pull = MoonTheft.IsInSurge(player, tuning, toMoon, toPlayer) ? strength * tuning.SurgePullMultiplier : strength;

                // Pull is mass over distance squared, and mass is area. The player's area is 1.
                if (pull / toPlayer > hostRadius * hostRadius / toHost)
                {
                    MoonTheft.SetFree(ctx, i);
                }
            }
        }
    }
}
