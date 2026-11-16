using System;
using System.Collections.Generic;
using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Simulation;
using IncrementalGalaxy.Runtime.Common;
using IncrementalGalaxy.Runtime.Config;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Serialization;

namespace IncrementalGalaxy.Runtime.Rendering
{
    /// <summary>
    /// Draws the whole simulation in one instanced draw call: every body, the player, and the
    /// rings and glows that explain what is safe, what is dangerous, and what pays.
    /// There is no GameObject per body, so thousands of them stay cheap.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class BodyRenderer : MonoBehaviour
    {
        private const int Capacity = 6144;
        private const int VerticesPerQuad = 6;
        private const float WorldBoundsSize = 100000f;
        private const float PlayerSeed = 0.37f;

        /// <summary>Tether width, in player radii.</summary>
        private const float TetherWidth = 0.025f;
        private const float MinLineLength = 0.01f;

        private static readonly int BodiesId = Shader.PropertyToID("_Bodies");
        private static readonly int GameTimeId = Shader.PropertyToID("_GameTime");

        [SerializeField] private Material _material;

        [Header("Markers (placeholder colours)")]
        [Tooltip("Outline on bodies that cost time when they hit the player.")]
        [SerializeField] private Color _hazardColor = new Color(1f, 0.25f, 0.2f, 0.85f);

        [Tooltip("Outline on bodies the player's size, which bounce and break.")]
        [SerializeField] private Color _rivalColor = new Color(1f, 0.72f, 0.3f, 0.4f);

        [Tooltip("The band around a bigger body where the player earns stardust.")]
        [SerializeField] private Color _slingshotColor = new Color(1f, 0.85f, 0.35f, 0.3f);
        [Tooltip("The line from each body in orbit to what it orbits.")]
        [FormerlySerializedAs("_orbitRingColor")]
        [SerializeField] private Color _tetherColor = new Color(0.7f, 0.85f, 1f, 0.16f);
        [SerializeField] private Color _shieldColor = new Color(0.45f, 0.9f, 1f, 0.9f);

        private readonly BodyInstance[] _instances = new BodyInstance[Capacity];
        private GraphicsBuffer _buffer;
        private MaterialPropertyBlock _properties;
        private TypeLook[] _typeLooks = Array.Empty<TypeLook>();
        private IReadOnlyList<StageConfig> _stages;
        private int _count;
        private float _time;

        private void OnEnable()
        {
            _buffer = new GraphicsBuffer(GraphicsBuffer.Target.Structured, Capacity, BodyInstance.Stride);
            _properties = new MaterialPropertyBlock();
            RenderPipelineManager.beginCameraRendering += OnBeginCameraRendering;
        }

        private void OnDisable()
        {
            RenderPipelineManager.beginCameraRendering -= OnBeginCameraRendering;
            _buffer?.Release();
            _buffer = null;
            _count = 0;
        }

        public void Construct(GameConfig config)
        {
            _stages = config.Stages;
            _typeLooks = new TypeLook[config.BodyTypes.Count];
            for (int i = 0; i < _typeLooks.Length; i++)
            {
                BodyTypeConfig type = config.BodyTypes[i];
                _typeLooks[i] = new TypeLook(type.Look, type.ColorA, type.ColorB, type.Glow);
            }
        }

        /// <summary>Stops drawing until the next <see cref="Render"/>.</summary>
        public void Clear()
        {
            _count = 0;
        }

        /// <summary>Rebuilds what is drawn from the simulation's current state.</summary>
        public void Render(RunSimulation simulation, float alpha, PulseEffects pulses, float deltaTime)
        {
            _time += deltaTime;
            _count = 0;

            PlayerState player = simulation.Player;
            Vector2 playerPosition = Vec2.Lerp(player.PreviousPosition, player.Position, alpha).ToVector2();
            StageConfig stage = _stages[Mathf.Min(player.Stage, _stages.Count - 1)];

            AddFieldMarkers(simulation, playerPosition, stage, alpha);
            AddBodies(simulation, alpha, playerPosition);
            AddPlayer(simulation, playerPosition, stage);
            AddPulses(pulses);

            _buffer.SetData(_instances, 0, 0, _count);
        }

        private void AddFieldMarkers(RunSimulation simulation, Vector2 playerPosition, StageConfig stage, float alpha)
        {
            Color accent = stage.AccentColor;

            // A faint glow shows how far the player's pull reaches.
            Add(playerPosition, simulation.Stats.GravityReach, 0f, WithAlpha(accent, 0.09f), default, BodyLook.Glow, 1.6f, 1f);

            AddTethers(simulation, playerPosition, alpha);

            PlayerState player = simulation.Player;

            if (player.IsSurging)
            {
                SimTuning tuning = simulation.Definition.Tuning;
                float reach = simulation.Stats.GravityReach * tuning.SurgeReachMultiplier;
                float direction = Mathf.Atan2(player.SurgeDirection.Y, player.SurgeDirection.X);
                Vector4 shape = new Vector4(tuning.SurgeHalfAngleDegrees * Mathf.Deg2Rad, 0f, 0f, 0f);
                Add(playerPosition, reach, 0f, WithAlpha(accent, 0.5f), shape, BodyLook.Cone, direction, 1f);
            }
        }

        /// <summary>
        /// A line from every body in the player's orbit to the player, and from every moon to its
        /// host. Orbits are free to cross, so the lines are what show who belongs to whom.
        /// </summary>
        private void AddTethers(RunSimulation simulation, Vector2 playerPosition, float alpha)
        {
            BodyStore bodies = simulation.Bodies;
            ReadOnlySpan<Vec2> positions = bodies.Positions;
            ReadOnlySpan<Vec2> previous = bodies.PreviousPositions;
            ReadOnlySpan<BodyPhase> phases = bodies.Phases;
            ReadOnlySpan<int> hosts = bodies.Hosts;

            // Tethers are drawn first, so they sit under the bodies, but never take the room the
            // bodies themselves need: each body can take one instance, plus its marker rings.
            int tetherBudget = Capacity - (positions.Length * 2) - 64;
            for (int i = 0; i < positions.Length && _count < tetherBudget; i++)
            {
                Vector2 parent;
                if (phases[i] == BodyPhase.Orbiting)
                {
                    parent = playerPosition;
                }
                else if (phases[i] == BodyPhase.Moon && hosts[i] >= 0)
                {
                    parent = Vec2.Lerp(previous[hosts[i]], positions[hosts[i]], alpha).ToVector2();
                }
                else
                {
                    continue;
                }

                Vector2 child = Vec2.Lerp(previous[i], positions[i], alpha).ToVector2();
                AddLine(parent, child, _tetherColor, TetherWidth);
            }
        }

        /// <summary>A line from "from" to "to", as one quad centred between them.</summary>
        private void AddLine(Vector2 from, Vector2 to, Color color, float width)
        {
            Vector2 span = to - from;
            float halfLength = span.magnitude * 0.5f;
            if (halfLength < MinLineLength)
            {
                return;
            }

            Vector4 direction = new Vector4(span.x / (2f * halfLength), span.y / (2f * halfLength), 0f, 0f);
            Add((from + to) * 0.5f, halfLength, 0f, color, direction, BodyLook.Tether, width / halfLength, 1f);
        }

        private void AddBodies(RunSimulation simulation, float alpha, Vector2 playerPosition)
        {
            BodyStore bodies = simulation.Bodies;
            ReadOnlySpan<Vec2> positions = bodies.Positions;
            ReadOnlySpan<Vec2> previous = bodies.PreviousPositions;
            ReadOnlySpan<Vec2> velocities = bodies.Velocities;
            ReadOnlySpan<float> radii = bodies.Radii;
            ReadOnlySpan<int> types = bodies.Types;
            ReadOnlySpan<float> seeds = bodies.Seeds;
            ReadOnlySpan<BodyPhase> phases = bodies.Phases;
            SimTuning tuning = simulation.Definition.Tuning;
            float absorbRatio = simulation.Stats.AbsorbRatio;

            for (int i = 0; i < positions.Length && _count < Capacity - 64; i++)
            {
                float radius = radii[i];
                Vector2 position = Vec2.Lerp(previous[i], positions[i], alpha).ToVector2();
                TypeLook look = _typeLooks[types[i]];
                bool isFree = phases[i] == BodyPhase.Free;

                if (isFree && radius >= tuning.HazardMinRatio)
                {
                    AddHazardMarkers(position, radius, playerPosition, tuning);
                }

                float param = look.Look == BodyLook.Comet
                    ? Mathf.Atan2(-velocities[i].Y, -velocities[i].X)
                    : look.Glow;
                Add(position, radius, seeds[i], look.ColorA, look.ColorB, look.Look, param, 1f);

                if (isFree && radius > absorbRatio && radius < tuning.HazardMinRatio)
                {
                    Add(position, radius * 1.06f, 0f, _rivalColor, default, BodyLook.Ring, 0.03f, 1f);
                }
            }
        }

        /// <summary>
        /// Marks a bigger body: a red outline for "this costs time", and a gold band where
        /// holding an orbit pays. The band lights up while the player is inside it.
        /// </summary>
        private void AddHazardMarkers(Vector2 position, float radius, Vector2 playerPosition, SimTuning tuning)
        {
            float outer = radius + 1f + tuning.SlingshotGapMax;
            float inner = (radius + 1f + tuning.SlingshotGapMin) / outer;
            float gap = Vector2.Distance(position, playerPosition) - radius - 1f;
            bool earning = gap >= tuning.SlingshotGapMin && gap <= tuning.SlingshotGapMax;
            Color band = _slingshotColor;
            band.a *= earning ? 1.6f : 0.55f;
            Add(position, outer, 0f, band, default, BodyLook.Band, inner, 1f);
            Add(position, radius * 1.04f, 0f, _hazardColor, default, BodyLook.Ring, 0.035f, 1f);
        }

        private void AddPlayer(RunSimulation simulation, Vector2 position, StageConfig stage)
        {
            PlayerState player = simulation.Player;
            if (!player.IsAlive)
            {
                return;
            }

            // A soft halo keeps the player easy to find when the screen is busy.
            Add(position, 1.9f, 0f, WithAlpha(stage.AccentColor, 0.22f), default, BodyLook.Glow, 2.2f, 1f);
            Add(position, 1f, PlayerSeed, stage.PlayerColorA, stage.PlayerColorB, stage.PlayerLook, stage.PlayerGlow, 1f);

            if (player.ShieldCharges > 0)
            {
                Add(position, 1.32f, 0f, _shieldColor, default, BodyLook.Ring, 0.03f, 1f);
            }

            if (player.InvulnerableTime > 0f)
            {
                // A slow pulse, well under the three flashes per second that can trigger seizures.
                float pulse = 0.55f + (0.45f * Mathf.Sin(_time * 9f));
                Add(position, 1.2f, 0f, WithAlpha(Color.white, 0.5f * pulse), default, BodyLook.Ring, 0.05f, 1f);
            }
        }

        private void AddPulses(PulseEffects pulses)
        {
            if (pulses == null)
            {
                return;
            }

            IReadOnlyList<Pulse> active = pulses.Active;
            for (int i = 0; i < active.Count && _count < Capacity; i++)
            {
                Pulse pulse = active[i];
                float t = pulse.Progress;
                float eased = 1f - ((1f - t) * (1f - t));
                float radius = Mathf.Lerp(pulse.StartRadius, pulse.EndRadius, eased);
                Add(pulse.Position, radius, 0f, pulse.Color, default, BodyLook.Ring, pulse.Thickness, 1f - t);
            }
        }

        private void Add(Vector2 position, float radius, float seed, Vector4 colorA, Vector4 colorB, BodyLook look, float param, float alpha)
        {
            if (_count >= Capacity)
            {
                return;
            }

            _instances[_count++] = new BodyInstance
            {
                Position = position,
                Radius = radius,
                Seed = seed,
                ColorA = colorA,
                ColorB = colorB,
                Look = (float)look,
                Extent = ExtentOf(look),
                Param = param,
                Alpha = alpha,
            };
        }

        /// <summary>How many radii the quad must cover, so glows and tails aren't cut off.</summary>
        private static float ExtentOf(BodyLook look)
        {
            switch (look)
            {
                case BodyLook.RockyPlanet:
                    return 1.3f;
                case BodyLook.RingedGiant:
                    return 2.3f;
                case BodyLook.Star:
                    return 2.6f;
                case BodyLook.NeutronStar:
                    return 3.4f;
                case BodyLook.BlackHole:
                    return 1.7f;
                case BodyLook.Comet:
                    return 6f;
                case BodyLook.Asteroid:
                case BodyLook.Ore:
                    return 1.15f;
                default:
                    return 1.06f;
            }
        }

        private static Color WithAlpha(Color color, float alpha)
        {
            color.a = alpha;
            return color;
        }

        private void OnBeginCameraRendering(ScriptableRenderContext context, Camera targetCamera)
        {
            if (_count == 0 || _buffer == null || targetCamera.cameraType == CameraType.Preview)
            {
                return;
            }

            _properties.SetBuffer(BodiesId, _buffer);
            _properties.SetFloat(GameTimeId, _time);
            RenderParams renderParams = new RenderParams(_material)
            {
                camera = targetCamera,
                worldBounds = new Bounds(Vector3.zero, Vector3.one * WorldBoundsSize),
                matProps = _properties,
                layer = gameObject.layer,
                shadowCastingMode = ShadowCastingMode.Off,
                receiveShadows = false,
            };
            Graphics.RenderPrimitives(renderParams, MeshTopology.Triangles, VerticesPerQuad, _count);
        }

#if UNITY_EDITOR
        internal void Configure(Material material)
        {
            _material = material;
        }
#endif

        private readonly struct TypeLook
        {
            public readonly BodyLook Look;
            public readonly Vector4 ColorA;
            public readonly Vector4 ColorB;
            public readonly float Glow;

            public TypeLook(BodyLook look, Color colorA, Color colorB, float glow)
            {
                Look = look;
                ColorA = colorA;
                ColorB = colorB;
                Glow = glow;
            }
        }
    }
}
