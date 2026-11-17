using System;
using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Simulation.Events;
using IncrementalGalaxy.Core.Simulation.Impacts;

namespace IncrementalGalaxy.Core.Simulation.Systems
{
    /// <summary>
    /// What happens when a rival or a bigger body meets one of the player's bodies (ADR 0013).
    /// - A body moving fast enough rams a rival: the rival loses pieces, and the body keeps
    ///   its orbit. A bigger body is too heavy to ram.
    /// - Otherwise the other body carries it off as a moon of its own, if it can keep it: it
    ///   has a place free, the body is well under its own size, and the player does not hold
    ///   the body harder than it could. What it can't keep passes it by.
    /// Nothing is destroyed. A taken body carries a mark for as long as a thief holds it, and
    /// for a while once it flies free. While it is marked it keeps its size, as the player's
    /// own bodies do, nothing else may eat it, and the mark comes off when it is back in the
    /// player's system, by whatever way it got there.
    /// </summary>
    internal static class MoonTheft
    {
        private const float MinDistance = 0.0001f;

        /// <summary>The longest chain of hosts followed to find a mark.</summary>
        private const int MaxChain = 8;

        /// <summary>
        /// One of the player's bodies has touched a body too big for the player to absorb.
        /// Returns true when the player still has the body afterwards.
        /// </summary>
        public static bool Meet(SimContext ctx, int body, int big)
        {
            BodyStore bodies = ctx.Bodies;
            SimTuning tuning = ctx.Tuning;

            // How hard they meet decides it, as it does for real bodies: a slow meeting ends
            // in capture, a fast one breaks pieces off the target.
            bool isRival = bodies.Rad[big] < tuning.HazardMinRatio;
            float speed = (bodies.Vel[body] - bodies.Vel[big]).Length;
            if (isRival && speed >= tuning.RamSpeed && TryRam(ctx, body, big, speed))
            {
                return true;
            }

            if (!CanHold(ctx, big, body) || PlayerOutpulls(ctx, body, big))
            {
                return true;
            }

            Take(ctx, body, big);
            return false;
        }

        /// <summary>True when a rival or bigger body has a place free for a body, and is big enough to keep it.</summary>
        public static bool CanHold(SimContext ctx, int thief, int body)
        {
            BodyStore bodies = ctx.Bodies;
            SimTuning tuning = ctx.Tuning;
            return bodies.MoonCount[thief] < tuning.TakenMoonSlots && bodies.Rad[body] < bodies.Rad[thief] * tuning.TakenHoldRatio;
        }

        /// <summary>
        /// True when the player's pull on one of its bodies beats the hold of the rival or bigger
        /// body that has it, or is about to take it. Being close does it, a longer Recall Reach
        /// does it from further away, and so does a gravity surge aimed at the body.
        /// </summary>
        public static bool PlayerOutpulls(SimContext ctx, int body, int thief)
        {
            BodyStore bodies = ctx.Bodies;
            SimTuning tuning = ctx.Tuning;
            PlayerState player = ctx.Player;
            Vec2 toBody = bodies.Pos[body] - player.Position;
            float toPlayer = MathF.Max(MinDistance, toBody.LengthSquared);

            // The stat scales the distance the pull wins at, so the pull goes with its square.
            float reach = ctx.Stats.RecallReach;
            float pull = ctx.Stats.GravityPull * reach * reach / MathF.Max(MinDistance, tuning.StealPullReference);
            if (IsInSurge(player, tuning, toBody, toPlayer))
            {
                pull *= tuning.SurgePullMultiplier;
            }

            // A thief holds a body as hard as it pulls on it where it first seats it, wherever
            // the body has got to since. Taking it and winning it back are then one contest:
            // what a thief can take, it keeps until the player comes closer.
            float thiefRadius = bodies.Rad[thief];
            float seat = thiefRadius + bodies.Rad[body] + (tuning.OrbitLaneGap * thiefRadius);
            return pull / toPlayer > thiefRadius * thiefRadius / (seat * seat);
        }

        /// <summary>True when an offset from the player, of this squared length, lies inside its gravity surge.</summary>
        public static bool IsInSurge(PlayerState player, SimTuning tuning, Vec2 offset, float distanceSquared)
        {
            if (!player.IsSurging)
            {
                return false;
            }

            float surgeCos = MathF.Cos(tuning.SurgeHalfAngleDegrees * (MathF.PI / 180f));
            return Vec2.Dot(offset, player.SurgeDirection) >= surgeCos * MathF.Sqrt(distanceSquared);
        }

        /// <summary>
        /// True for a body that was taken from the player and can still be won back, and for
        /// the moons it carries. Such a body keeps its size against the player.
        /// </summary>
        public static bool CarriesAMark(BodyStore bodies, int index)
        {
            int current = index;
            for (int step = 0; step <= MaxChain; step++)
            {
                if (bodies.Lost[current] > 0f)
                {
                    return true;
                }

                if (bodies.Phase[current] != BodyPhase.Moon || bodies.Host[current] == BodyStore.NoHost)
                {
                    return false;
                }

                current = bodies.Host[current];
            }

            return false;
        }

        /// <summary>
        /// Takes the mark off every body that is back in the player's system, however it got
        /// there: captured, caught as a moon, or brought in with the body that carried it.
        /// Call once a step, after everything that can bring a body back.
        /// </summary>
        public static void WelcomeReturned(SimContext ctx)
        {
            BodyStore bodies = ctx.Bodies;
            for (int i = 0; i < bodies.Count; i++)
            {
                if (bodies.Lost[i] <= 0f || !OrbitRings.IsPlayers(bodies, i))
                {
                    continue;
                }

                bodies.Lost[i] = 0f;

                // It can't be taken again at once: the player gets a moment to move it clear.
                bodies.Timer[i] = MathF.Max(bodies.Timer[i], ctx.Tuning.ReturnGraceSeconds);
                ctx.State.MoonsReturned++;
                ctx.Events.Add(new MoonReturnedEvent(bodies.Pos[i], bodies.Rad[i], bodies.Type[i]));
            }
        }

        /// <summary>
        /// Lets a moon go from the body that holds it. One that was taken from the player
        /// starts its time as a stray afresh, so there is time to fetch it.
        /// </summary>
        public static void SetFree(SimContext ctx, int moon)
        {
            BodyStore bodies = ctx.Bodies;
            OrbitRings.ReleaseMoon(ctx, moon);
            bodies.Phase[moon] = BodyPhase.Free;
            if (bodies.Lost[moon] > 0f)
            {
                bodies.Lost[moon] = ctx.Tuning.StraySeconds;
            }
        }

        /// <summary>
        /// Lets go of a taken body that its thief has shrunk too small to hold, which happens
        /// as the player outgrows the thief. Returns true when it was let go.
        /// </summary>
        public static bool LetGoIfOutgrown(SimContext ctx, int moon, int thief)
        {
            BodyStore bodies = ctx.Bodies;
            if (bodies.Lost[moon] <= 0f || bodies.Phase[thief] != BodyPhase.Free || bodies.Rad[moon] < bodies.Rad[thief] * ctx.Tuning.TakenHoldRatio)
            {
                return false;
            }

            SetFree(ctx, moon);
            return true;
        }

        /// <summary>Throws clear every body a thief took from the player, as a shockwave does to a bigger body.</summary>
        public static void ShakeLoose(SimContext ctx, int thief)
        {
            BodyStore bodies = ctx.Bodies;
            if (bodies.MoonCount[thief] <= 0)
            {
                return;
            }

            for (int i = 0; i < bodies.Count; i++)
            {
                if (bodies.Phase[i] != BodyPhase.Moon || bodies.Host[i] != thief || bodies.Lost[i] <= 0f)
                {
                    continue;
                }

                Vec2 offset = bodies.Pos[i] - bodies.Pos[thief];
                float distance = offset.Length;
                Vec2 away = distance > MinDistance ? offset / distance : Vec2.Right;
                SetFree(ctx, i);

                // It leaves the way it was thrown, and can't be hit again at once.
                bodies.Vel[i] = bodies.Vel[thief] + (away * ctx.Tuning.StrayKickSpeed);
                bodies.Timer[i] = ctx.Tuning.RamGraceSeconds;
            }
        }

        /// <summary>
        /// The rival loses pieces where the body struck it, and the body flies on. What breaks
        /// off goes with the energy of the impact (ADR 0014): a small moon knocks a small piece
        /// loose, and a faster one a bigger piece. Returns false for a body too small to break
        /// a piece off.
        /// </summary>
        private static bool TryRam(SimContext ctx, int body, int rival, float speed)
        {
            BodyStore bodies = ctx.Bodies;
            SimTuning tuning = ctx.Tuning;
            float bodyArea = bodies.Rad[body] * bodies.Rad[body];
            float rivalArea = MathF.Max(bodies.Rad[rival] * bodies.Rad[rival], MinDistance);
            float broken = ImpactModel.BrokenMass(bodyArea, rivalArea, speed, tuning.ImpactShatterSpeed);
            if (!Fragments.CanBreakOff(ctx, broken))
            {
                return false;
            }

            Vec2 offset = bodies.Pos[body] - bodies.Pos[rival];
            float distance = offset.Length;
            Vec2 away = distance > MinDistance ? offset / distance : Vec2.Right;
            Vec2 impact = bodies.Pos[rival] + (away * bodies.Rad[rival]);
            Fragments.ChipAtImpact(ctx, rival, broken / rivalArea, impact, away, speed);

            // It can't strike again at once: the two still overlap for a few steps.
            bodies.Timer[body] = tuning.RamGraceSeconds;
            return true;
        }

        /// <summary>The thief carries the body off. It circles the thief from where it was caught, with any moons of its own.</summary>
        private static void Take(SimContext ctx, int body, int thief)
        {
            BodyStore bodies = ctx.Bodies;
            OrbitRings.Leave(ctx, body);
            bodies.Lost[body] = ctx.Tuning.StraySeconds;
            OrbitRings.Attach(ctx, body, thief);
            OrbitRings.SeatCircular(ctx, body);
            ctx.State.MoonsLost++;
            ctx.Events.Add(new MoonLostEvent(bodies.Pos[body], bodies.Rad[body], bodies.Type[body]));
        }
    }
}
