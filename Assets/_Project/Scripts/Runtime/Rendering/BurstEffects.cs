using UnityEngine;

namespace IncrementalGalaxy.Runtime.Rendering
{
    /// <summary>
    /// Sprays short-lived particles for absorbs, captures and shatters. One particle system
    /// serves every burst, so there is nothing to pool.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class BurstEffects : MonoBehaviour
    {
        private const float MinSpeedFactor = 0.35f;

        [SerializeField] private ParticleSystem _particles;

        [Tooltip("Bursts are skipped once this many particles are alive, to keep busy scenes readable.")]
        [SerializeField] private int _maxAlive = 900;

        /// <summary>From 0 to 1. Scales how many particles every burst sprays.</summary>
        public float Density { get; set; } = 1f;

        /// <summary>Sprays particles outward from a point.</summary>
        public void Emit(Vector2 position, Color color, int count, float speed, float size, float lifetime = 0.45f)
        {
            int scaled = Mathf.RoundToInt(count * Density);
            if (scaled <= 0 || _particles.particleCount > _maxAlive)
            {
                return;
            }

            ParticleSystem.EmitParams emit = default;
            emit.startColor = AsBodiesShowIt(color);
            emit.startSize = size;
            emit.startLifetime = lifetime;
            for (int i = 0; i < scaled; i++)
            {
                float angle = Random.value * Mathf.PI * 2f;
                Vector2 direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                float distance = Random.Range(MinSpeedFactor, 1f);
                emit.position = position + (direction * (size * 0.5f));
                emit.velocity = direction * (speed * distance);
                _particles.Emit(emit, 1);
            }
        }

        /// <summary>Sprays particles mostly along one direction, for debris knocked off a body.</summary>
        public void EmitCone(Vector2 position, Vector2 direction, float spreadDegrees, Color color, int count, float speed, float size, float lifetime = 0.5f)
        {
            int scaled = Mathf.RoundToInt(count * Density);
            if (scaled <= 0 || _particles.particleCount > _maxAlive)
            {
                return;
            }

            float baseAngle = Mathf.Atan2(direction.y, direction.x);
            float spread = spreadDegrees * Mathf.Deg2Rad;
            ParticleSystem.EmitParams emit = default;
            emit.startColor = AsBodiesShowIt(color);
            emit.startSize = size;
            emit.startLifetime = lifetime;
            emit.position = position;
            for (int i = 0; i < scaled; i++)
            {
                float angle = baseAngle + Random.Range(-spread, spread);
                emit.velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (speed * Random.Range(MinSpeedFactor, 1f));
                _particles.Emit(emit, 1);
            }
        }

        public void Clear()
        {
            _particles.Clear();
        }

        /// <summary>
        /// The colour to give a particle so that it shows as a body of that colour does. The
        /// body shader uses a colour as it is. The particle system takes it for a display
        /// colour and darkens it on the way to the screen, which left the dust off a pale rock
        /// looking like soot. Giving it the brightened colour undoes that.
        /// </summary>
        private static Color32 AsBodiesShowIt(Color color)
        {
            return QualitySettings.activeColorSpace == ColorSpace.Linear ? color.gamma : color;
        }

#if UNITY_EDITOR
        internal void Configure(ParticleSystem particles)
        {
            _particles = particles;
        }
#endif
    }
}
