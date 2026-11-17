using System;
using System.Collections.Generic;
using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Simulation;
using IncrementalGalaxy.Core.Simulation.Orbits;
using IncrementalGalaxy.Runtime.Common;
using IncrementalGalaxy.Runtime.Config;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Serialization;

namespace IncrementalGalaxy.Runtime.Rendering
{
    /// <summary>
    /// Draws the whole simulation in one instanced draw call: every body, the player, and the
    /// rings, lines and glows that explain what is the player's, what is dangerous and where
    /// it is heading, and what was taken.
    /// There is no GameObject per body, so thousands of them stay cheap.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class BodyRenderer : MonoBehaviour
    {
        private const int Capacity = 6144;
        private const int VerticesPerQuad = 6;
        private const float WorldBoundsSize = 100000f;
        private const float PlayerSeed = 0.37f;

        /// <summary>How many radii the quad of a plain shape covers: a little more than the shape, for its soft edge.</summary>
        private const float DefaultExtent = 1.06f;

        /// <summary>How thick a lane is drawn, in player radii.</summary>
        private const float LaneWidth = 0.022f;

        /// <summary>A lane that isn't a circle is drawn as dots: this many for each radius of its size, within limits.</summary>
        private const float LaneDotsPerRadius = 14f;
        private const int MinLaneDots = 24;
        private const int MaxLaneDots = 96;
        private const float LaneDotRadius = 0.07f;
        private const float LaneDotFalloff = 2.2f;

        /// <summary>How much stronger than a lane's line its dots are drawn, as they cover far less of it.</summary>
        private const float LaneDotStrength = 2.4f;

        /// <summary>The glow under each of the player's bodies, in the body's radii, and how strong it is.</summary>
        private const float OwnedGlowSize = 1.9f;
        private const float OwnedGlowAlpha = 0.3f;
        private const float OwnedGlowFalloff = 2.2f;

        /// <summary>The longest chain of hosts followed to find who a moon belongs to.</summary>
        private const int MaxHostChain = 8;

        /// <summary>How thick a bigger body's heading line is drawn, in player radii, and the least speed that shows one.</summary>
        private const float HeadingWidth = 0.05f;
        private const float MinHeadingSpeed = 0.05f;

        /// <summary>Markers at the edge of the view sit this far inside it, and are this big, as shares of its half height.</summary>
        private const float EdgeInset = 0.06f;
        private const float EdgeGlowSize = 0.16f;
        private const float EdgeGlowFalloff = 1.4f;

        /// <summary>The ring round a body that was taken from the player, in the body's radii, and how fast it pulses.</summary>
        private const float LostRingSize = 1.7f;
        private const float LostRingWidth = 0.06f;
        private const float LostPulseSpeed = 5f;

        /// <summary>The dark ring under it: how many times as wide it is, and how dark.</summary>
        private const float LostRingShadowWidth = 2.2f;
        private const float LostRingShadowAlpha = 0.8f;

        private static readonly int BodiesId = Shader.PropertyToID("_Bodies");
        private static readonly int GameTimeId = Shader.PropertyToID("_GameTime");

        [SerializeField] private Material _material;

        [Header("Markers (placeholder colours)")]
        [Tooltip("Outline on bodies that cost time when they hit the player.")]
        [SerializeField] private Color _hazardColor = new Color(1f, 0.25f, 0.2f, 0.85f);

        [Tooltip("Outline on bodies the player's size, which bounce and break.")]
        [SerializeField] private Color _rivalColor = new Color(1f, 0.72f, 0.3f, 0.4f);

        [Tooltip("The line that shows where a bigger body is heading.")]
        [SerializeField] private Color _headingColor = new Color(1f, 0.35f, 0.28f, 0.5f);

        [Tooltip("How many seconds ahead a bigger body's heading line reaches.")]
        [SerializeField] private float _headingSeconds = 3f;

        [Tooltip("A bigger body that will enter the view within this many seconds glows at the edge it comes in by.")]
        [SerializeField] private float _warningSeconds = 5f;

        [Tooltip("The lanes the player's bodies share, and the lanes of their moons.")]
        [FormerlySerializedAs("_orbitRingColor")]
        [FormerlySerializedAs("_tetherColor")]
        [SerializeField] private Color _laneColor = new Color(0.7f, 0.85f, 1f, 0.16f);
        [SerializeField] private Color _shieldColor = new Color(0.45f, 0.9f, 1f, 0.9f);

        private readonly BodyInstance[] _instances = new BodyInstance[Capacity];
        private GraphicsBuffer _buffer;
        private MaterialPropertyBlock _properties;
        private TypeLook[] _typeLooks = Array.Empty<TypeLook>();
        private IReadOnlyList<StageConfig> _stages;
        private bool[] _hasLane = new bool[256];
        private Vector2 _viewCenter;
        private Vector2 _viewVelocity;
        private Vector2 _viewHalfSize;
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
        /// <param name="viewHalfSize">Half the width and height of what the camera shows, for the markers at the edge of the view.</param>
        public void Render(RunSimulation simulation, float alpha, PulseEffects pulses, float deltaTime, Vector2 viewHalfSize)
        {
            _time += deltaTime;
            _count = 0;

            PlayerState player = simulation.Player;
            Vector2 playerPosition = Vec2.Lerp(player.PreviousPosition, player.Position, alpha).ToVector2();
            StageConfig stage = _stages[Mathf.Min(player.Stage, _stages.Count - 1)];
            _viewCenter = playerPosition;
            _viewVelocity = player.Velocity.ToVector2();
            _viewHalfSize = viewHalfSize;

            AddFieldMarkers(simulation, playerPosition, stage, alpha);
            AddBodies(simulation, alpha, stage);
            AddPlayer(simulation, playerPosition, stage);
            AddPulses(pulses);

            _buffer.SetData(_instances, 0, 0, _count);
        }

        private void AddFieldMarkers(RunSimulation simulation, Vector2 playerPosition, StageConfig stage, float alpha)
        {
            Color accent = stage.AccentColor;

            // A faint glow shows how far the player's pull reaches.
            Add(playerPosition, simulation.Stats.GravityReach, 0f, WithAlpha(accent, 0.09f), default, BodyLook.Glow, 1.6f, 1f);

            AddLanes(simulation, playerPosition, alpha);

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
        /// The lanes, as thin lines: those around the player, and one around every body that
        /// holds moons. A body resting on its lane is on the line, and one swinging off it after a
        /// rough move shows against it, so the lanes are what make the system read as an orrery.
        /// </summary>
        private void AddLanes(RunSimulation simulation, Vector2 playerPosition, float alpha)
        {
            // A stage that draws no lanes, such as the galaxy, holds too many bodies for lines to help.
            if (!simulation.CurrentStage.Orbits.DrawsLanes)
            {
                return;
            }

            AddPlayerLanes(simulation, playerPosition);
            BodyStore bodies = simulation.Bodies;
            ReadOnlySpan<Vec2> positions = bodies.Positions;
            ReadOnlySpan<Vec2> previous = bodies.PreviousPositions;
            ReadOnlySpan<float> radii = bodies.Radii;
            ReadOnlySpan<BodyPhase> phases = bodies.Phases;
            ReadOnlySpan<int> hosts = bodies.Hosts;
            if (_hasLane.Length < positions.Length)
            {
                _hasLane = new bool[positions.Length * 2];
            }

            Array.Clear(_hasLane, 0, positions.Length);
            float moonLane = simulation.Definition.Tuning.MoonLaneRadius;

            // Lanes are drawn first, so they sit under the bodies, but never take the room the
            // bodies themselves need: each body can take two instances, plus its marker rings.
            int budget = Capacity - (positions.Length * 3) - 64;
            for (int i = 0; i < positions.Length && _count < budget; i++)
            {
                int host = hosts[i];
                if (phases[i] != BodyPhase.Moon || host < 0 || _hasLane[host])
                {
                    continue;
                }

                _hasLane[host] = true;
                float radius = radii[host] * moonLane;
                Vector2 center = Vec2.Lerp(previous[host], positions[host], alpha).ToVector2();
                Add(center, radius, 0f, _laneColor, default, BodyLook.Ring, LaneWidth / radius, 1f);
            }
        }

        /// <summary>
        /// The player's own lanes, in the shape the stage rests them in: circles, or ellipses
        /// that share one long axis. An ellipse is drawn as a line of dots.
        /// </summary>
        private void AddPlayerLanes(RunSimulation simulation, Vector2 playerPosition)
        {
            IReadOnlyList<float> lanes = simulation.OrbitLaneRadii;
            OrbitShape shape = simulation.OrbitShape;
            bool isRound = shape.Eccentricity <= 0f && shape.Oval <= 0f;
            for (int i = 0; i < lanes.Count; i++)
            {
                if (isRound)
                {
                    Add(playerPosition, lanes[i], 0f, _laneColor, default, BodyLook.Ring, LaneWidth / lanes[i], 1f);
                    continue;
                }

                shape.LaneEllipse(lanes[i], out Vec2 center, out float semiMajor, out float semiMinor, out float angle);
                AddDottedEllipse(playerPosition + center.ToVector2(), semiMajor, semiMinor, angle);
            }
        }

        private void AddDottedEllipse(Vector2 center, float semiMajor, float semiMinor, float angle)
        {
            float cos = Mathf.Cos(angle);
            float sin = Mathf.Sin(angle);
            int dots = Mathf.Clamp(Mathf.RoundToInt(semiMajor * LaneDotsPerRadius), MinLaneDots, MaxLaneDots);
            Color color = _laneColor;
            color.a = Mathf.Clamp01(color.a * LaneDotStrength);
            for (int d = 0; d < dots; d++)
            {
                float along = d * 2f * Mathf.PI / dots;
                float x = semiMajor * Mathf.Cos(along);
                float y = semiMinor * Mathf.Sin(along);
                Vector2 at = center + new Vector2((x * cos) - (y * sin), (x * sin) + (y * cos));
                Add(at, LaneDotRadius, 0f, color, default, BodyLook.Glow, LaneDotFalloff, 1f);
            }
        }

        /// <summary>True for a body in the player's orbit, or a moon of one at any depth.</summary>
        private static bool IsPlayers(ReadOnlySpan<BodyPhase> phases, ReadOnlySpan<int> hosts, int index)
        {
            int current = index;
            for (int step = 0; step < MaxHostChain && phases[current] == BodyPhase.Moon; step++)
            {
                current = hosts[current];
                if (current < 0)
                {
                    return false;
                }
            }

            return phases[current] == BodyPhase.Orbiting;
        }

        private void AddBodies(RunSimulation simulation, float alpha, StageConfig stage)
        {
            BodyStore bodies = simulation.Bodies;
            ReadOnlySpan<Vec2> positions = bodies.Positions;
            ReadOnlySpan<Vec2> previous = bodies.PreviousPositions;
            ReadOnlySpan<Vec2> velocities = bodies.Velocities;
            ReadOnlySpan<float> radii = bodies.Radii;
            ReadOnlySpan<int> types = bodies.Types;
            ReadOnlySpan<float> seeds = bodies.Seeds;
            ReadOnlySpan<BodyPhase> phases = bodies.Phases;
            ReadOnlySpan<int> hosts = bodies.Hosts;
            ReadOnlySpan<float> lostMarks = bodies.LostMarks;
            SimTuning tuning = simulation.Definition.Tuning;
            float absorbRatio = simulation.Stats.AbsorbRatio;
            Color ownedGlow = WithAlpha(stage.AccentColor, OwnedGlowAlpha);

            for (int i = 0; i < positions.Length && _count < Capacity - 64; i++)
            {
                float radius = radii[i];
                Vector2 position = Vec2.Lerp(previous[i], positions[i], alpha).ToVector2();
                TypeLook look = _typeLooks[types[i]];
                bool isFree = phases[i] == BodyPhase.Free;

                if (isFree && radius >= tuning.HazardMinRatio)
                {
                    AddHazardMarkers(position, velocities[i].ToVector2(), radius);
                }
                else if (!isFree && IsPlayers(phases, hosts, i))
                {
                    // Everything the player holds glows in its own colour, so its system reads
                    // apart from the free bodies around it.
                    Add(position, radius * OwnedGlowSize, 0f, ownedGlow, default, BodyLook.Glow, OwnedGlowFalloff, 1f);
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

            // The rings on taken bodies are drawn after every body, so the glow of the star
            // that holds one can't cover its ring.
            for (int i = 0; i < positions.Length && _count < Capacity - 64; i++)
            {
                if (lostMarks[i] > 0f)
                {
                    AddLostMarker(Vec2.Lerp(previous[i], positions[i], alpha).ToVector2(), radii[i], stage.AccentColor);
                }
            }
        }

        /// <summary>
        /// Marks a bigger body so it can be steered round in time: a red outline for "this
        /// costs time", a line from its leading edge to where that edge will be in a few
        /// seconds, and, while it is still out of view but the two are closing on each other,
        /// a red glow at the edge it will cross.
        /// </summary>
        private void AddHazardMarkers(Vector2 position, Vector2 velocity, float radius)
        {
            Add(position, radius * 1.04f, 0f, _hazardColor, default, BodyLook.Ring, 0.035f, 1f);

            float speed = velocity.magnitude;
            if (speed < MinHeadingSpeed)
            {
                return;
            }

            Vector2 direction = velocity / speed;
            float half = speed * _headingSeconds * 0.5f;
            Vector2 middle = position + (direction * (radius + half));
            Add(middle, half, 0f, _headingColor, new Vector4(direction.x, direction.y, 0f, 0f), BodyLook.Tether, HeadingWidth / half, 1f);

            // The view flies with the player, so what counts is how the two close on each other.
            Vec2 offset = (position - _viewCenter).ToVec2();
            Vec2 closing = (velocity - _viewVelocity).ToVec2();
            if (ViewFraming.TryTimeToEnterView(offset, closing, radius, _viewHalfSize.ToVec2(), out float seconds) && seconds <= _warningSeconds)
            {
                AddEdgeGlow(position, _hazardColor);
            }
        }

        /// <summary>
        /// Marks a body that was taken from the player and can still be won back: a pulsing
        /// ring in the stage's colour, and a glow at the edge of the view when it is out of sight.
        /// </summary>
        private void AddLostMarker(Vector2 position, float radius, Color accent)
        {
            // A dark ring under the coloured one, a little wider, so that it reads against a
            // bright body as well as against space.
            Add(position, radius * LostRingSize, 0f, new Color(0f, 0f, 0f, LostRingShadowAlpha), default, BodyLook.Ring, LostRingWidth * LostRingShadowWidth, 1f);

            // A slow pulse, well under the three flashes per second that can trigger seizures.
            float pulse = 0.65f + (0.35f * Mathf.Sin(_time * LostPulseSpeed));
            Add(position, radius * LostRingSize, 0f, WithAlpha(accent, 0.95f), default, BodyLook.Ring, LostRingWidth, pulse);

            Vector2 offset = position - _viewCenter;
            if (Mathf.Abs(offset.x) > _viewHalfSize.x || Mathf.Abs(offset.y) > _viewHalfSize.y)
            {
                AddEdgeGlow(position, WithAlpha(accent, 0.9f));
            }
        }

        /// <summary>A glow just inside the edge of the view, in the direction of something outside it.</summary>
        private void AddEdgeGlow(Vector2 target, Color color)
        {
            float inset = _viewHalfSize.y * EdgeInset;
            Vector2 offset = target - _viewCenter;
            Vector2 at = _viewCenter + new Vector2(
                Mathf.Clamp(offset.x, -_viewHalfSize.x + inset, _viewHalfSize.x - inset),
                Mathf.Clamp(offset.y, -_viewHalfSize.y + inset, _viewHalfSize.y - inset));
            Add(at, _viewHalfSize.y * EdgeGlowSize, 0f, color, default, BodyLook.Glow, EdgeGlowFalloff, 1f);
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
                if (pulse.Age < 0f)
                {
                    // Still waiting to begin.
                    continue;
                }

                float t = pulse.Progress;
                float eased = 1f - ((1f - t) * (1f - t));
                float radius = Mathf.Lerp(pulse.StartRadius, pulse.EndRadius, eased);
                Add(pulse.Position, radius, 0f, Color.Lerp(pulse.Color, pulse.EndColor, t), default, pulse.Look, pulse.Shape, 1f - t);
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
                Extent = ExtentOf(look, param),
                Param = param,
                Alpha = alpha,
            };
        }

        /// <summary>
        /// How many radii the quad must cover, so glows and tails aren't cut off. The shader
        /// fades what reaches past a body to nothing by this distance.
        /// </summary>
        private static float ExtentOf(BodyLook look, float param)
        {
            switch (look)
            {
                case BodyLook.Ring:
                    // A ring reaches past its radius by its own thickness, which is its "param".
                    return DefaultExtent + Mathf.Max(param, 0f);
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
                    return DefaultExtent;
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
