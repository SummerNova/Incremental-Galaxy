using System;
using IncrementalGalaxy.Core.Simulation.Events;
using IncrementalGalaxy.Runtime.Common;
using IncrementalGalaxy.Runtime.Config;
using UnityEngine;

namespace IncrementalGalaxy.Runtime.Rendering
{
    /// <summary>
    /// Draws what breaks. An impact is drawn from how hard it was, how much it broke off and
    /// what was hit (ADR 0014): a flash where the bodies met, debris leaving the surface, and
    /// whatever else that kind of body gives off. A blast sprays along the throw, and a body
    /// of the player's that splits in two parts softly.
    /// </summary>
    internal sealed class ImpactEffects
    {
        /// <summary>The radius of everything that broke off, as one piece: the range the effects scale over.</summary>
        private const float SmallestBreak = 0.17f;
        private const float BiggestBreak = 1.2f;

        /// <summary>How hard the two met, against the speed that halves equal bodies: the range the effects scale over.</summary>
        private const float WeakestForce = 0.5f;
        private const float StrongestForce = 1.8f;
        private const float MinSpeed = 0.01f;

        /// <summary>The flash: its radius for a break of one radius, where it starts from, how long it lasts and how bright it is.</summary>
        private const float FlashRadius = 0.8f;
        private const float FlashStartShare = 0.45f;
        private const float FlashSeconds = 0.14f;
        private const float FlashBrightness = 1.8f;
        private const float FlashFalloff = 2f;

        private const int FewestDebris = 16;
        private const float SlowestDebris = 2.5f;
        private const float FastestDebris = 12f;

        /// <summary>The streaks that draw rays: how widely they leave, how much faster than the debris, and how long they last.</summary>
        private const float RaySpread = 70f;
        private const float RaySpeedFactor = 2.2f;
        private const float RaySize = 0.09f;
        private const float RaySeconds = 1f;
        private const float RayWhiten = 0.6f;

        private const float VapourSpeed = 1.2f;
        private const float VapourSize = 0.34f;
        private const float VapourSeconds = 0.9f;
        private const float VapourAlpha = 0.45f;

        /// <summary>
        /// A plume's puffs of glow: how big the first is for a break of one radius, how far
        /// apart they sit, how much smaller each is than the first, how long one lasts, how
        /// much later the next begins and how soft its edge is.
        /// </summary>
        private const float PlumeRadius = 0.75f;
        private const float PlumeStep = 0.55f;
        private const float PlumeTaper = 0.18f;
        private const float PlumeSeconds = 0.5f;
        private const float PlumeGapSeconds = 0.07f;
        private const float PlumeFalloff = 1.6f;

        /// <summary>A ripple starts inside the body and spreads to this many of its radii. The next starts this much later.</summary>
        private const float RippleStart = 0.6f;
        private const float RippleReach = 3.2f;
        private const float RippleGapSeconds = 0.18f;

        /// <summary>What the size of a flash or of vapour starts from, before the size of the break is added.</summary>
        private const float BaseSize = 0.35f;

        /// <summary>A blast: how many particles and how widely, for a chip and for a body blown apart.</summary>
        private const int BlastParticles = 10;
        private const int BlownApartParticles = 18;
        private const float BlastSpread = 55f;
        private const float BlownApartSpread = 180f;
        private const float BlastSpeed = 5f;

        /// <summary>A particle of a blast or a split, as a share of the body's radius, within limits.</summary>
        private const float ParticlePerRadius = 0.22f;
        private const float SmallestParticle = 0.08f;
        private const float BiggestParticle = 0.3f;

        private const float SplitSpeed = 2.5f;
        private const float SplitSpread = 25f;
        private const int SplitParticles = 5;

        /// <summary>The ring a split leaves: how far it grows in the body's radii, how long it lasts, how strong and how thick it is.</summary>
        private const float SplitRingReach = 1.8f;
        private const float SplitRingSeconds = 0.35f;
        private const float SplitRingAlpha = 0.6f;
        private const float SplitRingThickness = 0.05f;

        private readonly GameConfig _config;
        private readonly BurstEffects _bursts;
        private readonly PulseEffects _pulses;

        public ImpactEffects(GameConfig config, BurstEffects bursts, PulseEffects pulses)
        {
            _config = config ?? throw new ArgumentNullException(nameof(config));
            _bursts = bursts;
            _pulses = pulses ?? throw new ArgumentNullException(nameof(pulses));
        }

        /// <summary>Draws one break.</summary>
        /// <param name="shatterSpeed">The speed at which two equal bodies leave half of their mass in pieces.</param>
        /// <param name="withFlash">False leaves the flashes of light out, for players who asked for less motion.</param>
        public void Play(in ShatterEvent shatter, float shatterSpeed, bool withFlash)
        {
            BodyTypeConfig type = _config.BodyTypes[shatter.Type];
            Color body = type.ColorA;
            body.a = 1f;
            switch (shatter.Kind)
            {
                case ShatterKind.Blast:
                    PlayBlast(shatter, body);
                    break;

                case ShatterKind.Split:
                    PlaySplit(shatter, body);
                    break;

                default:
                    PlayImpact(shatter, ImpactStyles.For(type.Look), body, shatterSpeed, withFlash);
                    break;
            }
        }

        private void PlayImpact(in ShatterEvent shatter, ImpactStyle style, Color body, float shatterSpeed, bool withFlash)
        {
            Vector2 at = shatter.Position.ToVector2();
            Vector2 outward = shatter.Direction.ToVector2();
            float size = Mathf.Clamp(Mathf.Sqrt(shatter.Broken), SmallestBreak, BiggestBreak);
            float amount = Mathf.InverseLerp(SmallestBreak, BiggestBreak, size);
            float force = Mathf.Clamp(shatter.Speed / Mathf.Max(shatterSpeed, MinSpeed), WeakestForce, StrongestForce);

            if (withFlash && style.Flash > 0f)
            {
                float radius = FlashRadius * style.Flash * (BaseSize + size) * Mathf.Sqrt(force);
                Color flash = Color.Lerp(style.FlashColor, body, style.FlashBodyShare) * FlashBrightness;
                flash.a = 1f;
                _pulses.AddFlash(at, radius * FlashStartShare, radius, FlashSeconds, flash, FlashFalloff);
            }

            float speed = Mathf.Clamp(shatter.Speed * style.DebrisSpeed, SlowestDebris, FastestDebris);
            if (style.Debris > 0)
            {
                // Half to each side of the way out: the two edges of the curtain, seen from above.
                int perSide = Mathf.Max(FewestDebris, Mathf.RoundToInt(style.Debris * amount)) / 2;
                Color debris = Color.Lerp(body, Color.white, style.Whiten);
                float particle = Mathf.Lerp(style.DebrisSizeMin, style.DebrisSizeMax, amount);
                _bursts.EmitCone(at, Turned(outward, style.DebrisAngle), style.DebrisSpread, debris, perSide, speed, particle, style.DebrisSeconds);
                _bursts.EmitCone(at, Turned(outward, -style.DebrisAngle), style.DebrisSpread, debris, perSide, speed, particle, style.DebrisSeconds);
            }

            if (style.Rays > 0)
            {
                _bursts.EmitCone(at, outward, RaySpread, Color.Lerp(body, Color.white, RayWhiten), style.Rays, speed * RaySpeedFactor, RaySize, RaySeconds);
            }

            if (style.Vapour > 0)
            {
                _bursts.Emit(at, new Color(1f, 1f, 1f, VapourAlpha), style.Vapour, VapourSpeed, VapourSize * (BaseSize + size), VapourSeconds);
            }

            for (int i = 0; i < style.Plume; i++)
            {
                // Puffs of glowing gas, each further out, smaller and later than the one
                // before: a plume rising from where the body was struck.
                float scale = BaseSize + size;
                float radius = PlumeRadius * scale * (1f - (i * PlumeTaper));
                Color glow = body * style.PlumeBrightness;
                glow.a = 1f;
                Vector2 middle = at + (outward * ((i + 1) * PlumeStep * scale));
                _pulses.AddFlash(middle, radius * FlashStartShare, radius, PlumeSeconds, glow, PlumeFalloff, i * PlumeGapSeconds);
            }

            for (int i = 0; i < style.Ripples; i++)
            {
                float reach = shatter.Radius * (RippleReach + size);
                _pulses.AddRing(at, shatter.Radius * RippleStart, reach, style.RippleSeconds, style.RippleColor, style.RippleEndColor, style.RippleThickness, i * RippleGapSeconds);
            }
        }

        /// <summary>Pieces thrown by a blast: a spray along the throw, or all around for a body blown apart.</summary>
        private void PlayBlast(in ShatterEvent shatter, Color body)
        {
            int count = shatter.Destroyed ? BlownApartParticles : BlastParticles;
            float spread = shatter.Destroyed ? BlownApartSpread : BlastSpread;
            _bursts.EmitCone(shatter.Position.ToVector2(), shatter.Direction.ToVector2(), spread, body, count, BlastSpeed, ParticleFor(shatter.Radius));
        }

        /// <summary>A body of the player's parting in two: a little dust each way along the line, and a ring.</summary>
        private void PlaySplit(in ShatterEvent shatter, Color body)
        {
            Vector2 at = shatter.Position.ToVector2();
            Vector2 along = shatter.Direction.ToVector2();
            float particle = ParticleFor(shatter.Radius);
            _bursts.EmitCone(at, along, SplitSpread, body, SplitParticles, SplitSpeed, particle);
            _bursts.EmitCone(at, -along, SplitSpread, body, SplitParticles, SplitSpeed, particle);
            body.a = SplitRingAlpha;
            _pulses.Add(at, shatter.Radius, shatter.Radius * SplitRingReach, SplitRingSeconds, body, SplitRingThickness);
        }

        private static float ParticleFor(float bodyRadius)
        {
            return Mathf.Clamp(bodyRadius * ParticlePerRadius, SmallestParticle, BiggestParticle);
        }

        /// <summary>A direction turned by an angle in degrees.</summary>
        private static Vector2 Turned(Vector2 direction, float degrees)
        {
            float radians = degrees * Mathf.Deg2Rad;
            float cos = Mathf.Cos(radians);
            float sin = Mathf.Sin(radians);
            return new Vector2((direction.x * cos) - (direction.y * sin), (direction.x * sin) + (direction.y * cos));
        }
    }
}
