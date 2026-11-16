using System.Collections.Generic;
using UnityEngine;

namespace IncrementalGalaxy.Runtime.Rendering
{
    /// <summary>
    /// The expanding rings currently on screen. The body renderer draws them.
    /// </summary>
    public sealed class PulseEffects
    {
        private const int MaxPulses = 64;

        private readonly List<Pulse> _pulses = new List<Pulse>(MaxPulses);

        public IReadOnlyList<Pulse> Active => _pulses;

        public void Add(Vector2 position, float startRadius, float endRadius, float duration, Color color, float thickness = 0.04f)
        {
            if (_pulses.Count >= MaxPulses)
            {
                _pulses.RemoveAt(0);
            }

            _pulses.Add(new Pulse
            {
                Position = position,
                StartRadius = startRadius,
                EndRadius = endRadius,
                Duration = duration,
                Thickness = thickness,
                Color = color,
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
    }
}
