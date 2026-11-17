using System.Collections.Generic;
using IncrementalGalaxy.Runtime.Config;
using UnityEngine;

namespace IncrementalGalaxy.Runtime.Rendering
{
    /// <summary>
    /// The growing rings and flashes currently on screen. The body renderer draws them.
    /// </summary>
    public sealed class PulseEffects
    {
        private const int MaxPulses = 160;

        private readonly List<Pulse> _pulses = new List<Pulse>(MaxPulses);

        public IReadOnlyList<Pulse> Active => _pulses;

        /// <summary>A ring of one colour that grows and fades.</summary>
        public void Add(Vector2 position, float startRadius, float endRadius, float duration, Color color, float thickness = 0.04f)
        {
            AddRing(position, startRadius, endRadius, duration, color, color, thickness, 0f);
        }

        /// <summary>A ring that turns from one colour to another as it grows, and can wait before it begins.</summary>
        public void AddRing(Vector2 position, float startRadius, float endRadius, float duration, Color color, Color endColor, float thickness, float delay)
        {
            Add(new Pulse
            {
                Position = position,
                StartRadius = startRadius,
                EndRadius = endRadius,
                Duration = duration,
                Age = -Mathf.Max(delay, 0f),
                Look = BodyLook.Ring,
                Shape = thickness,
                Color = color,
                EndColor = endColor,
            });
        }

        /// <summary>
        /// A glow that swells and fades: a flash of light, or a puff of glowing gas. A higher
        /// falloff keeps it closer to its middle. It can wait before it begins.
        /// </summary>
        public void AddFlash(Vector2 position, float startRadius, float endRadius, float duration, Color color, float falloff, float delay = 0f)
        {
            Add(new Pulse
            {
                Position = position,
                StartRadius = startRadius,
                EndRadius = endRadius,
                Duration = duration,
                Age = -Mathf.Max(delay, 0f),
                Look = BodyLook.Glow,
                Shape = falloff,
                Color = color,
                EndColor = color,
            });
        }

        public void Tick(float deltaTime)
        {
            for (int i = _pulses.Count - 1; i >= 0; i--)
            {
                Pulse pulse = _pulses[i];
                pulse.Age += deltaTime;
                if (pulse.Age >= pulse.Duration)
                {
                    _pulses.RemoveAt(i);
                }
                else
                {
                    _pulses[i] = pulse;
                }
            }
        }

        public void Clear()
        {
            _pulses.Clear();
        }

        private void Add(Pulse pulse)
        {
            if (_pulses.Count >= MaxPulses)
            {
                _pulses.RemoveAt(0);
            }

            _pulses.Add(pulse);
        }
    }
}
