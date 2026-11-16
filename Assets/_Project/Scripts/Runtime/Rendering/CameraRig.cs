using System;
using IncrementalGalaxy.Core.Simulation;
using Unity.Cinemachine;
using UnityEngine;

namespace IncrementalGalaxy.Runtime.Rendering
{
    /// <summary>
    /// Follows the player and turns growth into camera movement. Within a stage the player
    /// visibly swells on screen. Each evolution releases that in one big pull back, which shows
    /// the larger world the player now belongs to. A camera that only kept the player the same
    /// size would hide the growth (see Evidence B9).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class CameraRig : MonoBehaviour
    {
        [SerializeField] private Camera _camera;
        [SerializeField] private CinemachineCamera _virtualCamera;
        [SerializeField] private CinemachineImpulseSource _impulseSource;
        [SerializeField] private Transform _followTarget;

        [Header("Framing")]
        [Tooltip("Half the height of the view, in player radii, when the player is at its smallest on screen.")]
        [SerializeField] private float _baseOrthoSize = 9f;

        [Tooltip("The share of growth that shows as the player swelling on screen. The rest becomes zooming out.")]
        [Range(0f, 0.6f)]
        [SerializeField] private float _swellShare = 0.25f;

        [Tooltip("How fast the camera settles after growth. Lower is a slower, more dramatic pull back.")]
        [SerializeField] private float _zoomRate = 1.8f;

        private double _coverage;
        private float _orthoSize;
        private float _shakeScale = 1f;
        private bool _reducedMotion;

        public Camera Camera => _camera;

        /// <summary>Natural log of how much the view has widened since the run began.</summary>
        public float CoverageLog => (float)_coverage;

        /// <summary>From 0 (off) to 1. Scales every screen shake.</summary>
        public float ShakeScale
        {
            get => _shakeScale;
            set => _shakeScale = Mathf.Clamp01(value);
        }

        /// <summary>When true, the camera jumps to its new zoom instead of gliding there.</summary>
        public bool ReducedMotion
        {
            get => _reducedMotion;
            set => _reducedMotion = value;
        }

        private void OnEnable()
        {
            _orthoSize = _baseOrthoSize;
            CinemachineCore.CameraUpdatedEvent.AddListener(OnCameraUpdated);
        }

        private void OnDisable()
        {
            CinemachineCore.CameraUpdatedEvent.RemoveListener(OnCameraUpdated);
        }

        /// <summary>Puts the camera on the player with no easing, for the start of a run.</summary>
        public void Snap(RunSimulation simulation, Vector2 playerPosition)
        {
            _coverage = TargetCoverage(simulation.Player);
            _followTarget.position = playerPosition;
            _virtualCamera.ForceCameraPosition(new Vector3(playerPosition.x, playerPosition.y, _virtualCamera.transform.position.z), Quaternion.identity);
            UpdateZoom(simulation.Player);
        }

        public void Sync(RunSimulation simulation, Vector2 playerPosition, float deltaTime)
        {
            _followTarget.position = playerPosition;
            double target = TargetCoverage(simulation.Player);
            if (_reducedMotion)
            {
                _coverage = target;
            }
            else
            {
                _coverage += (target - _coverage) * (1d - Math.Exp(-_zoomRate * deltaTime));
            }

            UpdateZoom(simulation.Player);
        }

        /// <summary>Shakes the camera. Strength is roughly the kick in player radii.</summary>
        public void Shake(float strength)
        {
            if (_shakeScale <= 0f || strength <= 0f)
            {
                return;
            }

            _impulseSource.GenerateImpulseWithForce(strength * _shakeScale);
        }

        /// <summary>
        /// Camera Coverage: the view widens with only part of the player's growth inside a stage,
        /// and catches up fully when a new stage begins.
        /// </summary>
        private double TargetCoverage(PlayerState player)
        {
            double stageStart = 0.5d * Math.Log(player.StageStartMass);
            return stageStart + ((1d - _swellShare) * (player.LogScale - stageStart));
        }

        private void UpdateZoom(PlayerState player)
        {
            // How much bigger than its smallest the player looks right now.
            float swell = (float)Math.Exp(player.LogScale - _coverage);
            _orthoSize = _baseOrthoSize / Mathf.Max(swell, 0.01f);
        }

        /// <summary>
        /// Applies the zoom to the real camera after Cinemachine has positioned it. The virtual
        /// camera's own lens is never changed while playing: Cinemachine's "Save During Play"
        /// option would treat that as an edit, and ask whether to keep it every time play stops.
        /// </summary>
        private void OnCameraUpdated(CinemachineBrain brain)
        {
            _camera.orthographicSize = _orthoSize;
        }

#if UNITY_EDITOR
        internal void Configure(Camera targetCamera, CinemachineCamera virtualCamera, CinemachineImpulseSource impulseSource, Transform followTarget)
        {
            _camera = targetCamera;
            _virtualCamera = virtualCamera;
            _impulseSource = impulseSource;
            _followTarget = followTarget;
        }
#endif
    }
}
