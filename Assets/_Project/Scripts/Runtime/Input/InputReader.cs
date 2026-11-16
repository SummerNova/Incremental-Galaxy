using System;
using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Simulation;
using IncrementalGalaxy.Runtime.Common;
using UnityEngine;
using UnityEngine.InputSystem;

namespace IncrementalGalaxy.Runtime.Input
{
    /// <summary>
    /// Turns the Input System's actions into the simulation's input. Works with keyboard and
    /// mouse or a controller without a setting: whichever was used last decides how to aim.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class InputReader : MonoBehaviour
    {
        private const float StickAimDeadzone = 0.25f;

        [Header("Assets")]
        [SerializeField] private InputActionAsset _actions;

        [Header("Gameplay actions")]
        [SerializeField] private InputActionReference _move;
        [SerializeField] private InputActionReference _aim;
        [SerializeField] private InputActionReference _point;
        [SerializeField] private InputActionReference _dash;
        [SerializeField] private InputActionReference _surge;
        [SerializeField] private InputActionReference _shockwave;
        [SerializeField] private InputActionReference _pause;
        [SerializeField] private InputActionReference _back;

        [Header("Scene")]
        [SerializeField] private Camera _camera;

        private bool _dashPressed;
        private bool _surgePressed;
        private bool _shockwavePressed;
        private bool _usingGamepad;

        public InputActionAsset Actions => _actions;

        public InputAction MoveAction => _move.action;

        public InputAction DashAction => _dash.action;

        public InputAction SurgeAction => _surge.action;

        public InputAction ShockwaveAction => _shockwave.action;

        public InputAction PauseAction => _pause.action;

        /// <summary>True when the player's last input came from a controller.</summary>
        public bool IsUsingGamepad => _usingGamepad;

        /// <summary>Raised when the pause button is pressed.</summary>
        public event Action PausePressed;

        /// <summary>Raised when the back button is pressed: Escape, or B on a controller.</summary>
        public event Action BackPressed;

        /// <summary>Raised when the player switches between controller and keyboard with mouse.</summary>
        public event Action<bool> DeviceChanged;

        private void OnEnable()
        {
            _dash.action.performed += OnDash;
            _surge.action.performed += OnSurge;
            _shockwave.action.performed += OnShockwave;
            _pause.action.performed += OnPause;
            _back.action.performed += OnBack;
            InputSystem.onActionChange += OnActionChange;
            _actions.Enable();
        }

        private void OnDisable()
        {
            _dash.action.performed -= OnDash;
            _surge.action.performed -= OnSurge;
            _shockwave.action.performed -= OnShockwave;
            _pause.action.performed -= OnPause;
            _back.action.performed -= OnBack;
            InputSystem.onActionChange -= OnActionChange;
            _actions.Disable();
        }

        /// <summary>
        /// Reads this frame's input. Presses stay latched until <see cref="ClearPresses"/>, so a
        /// press is never lost on a frame where the simulation didn't step.
        /// </summary>
        public PlayerIntent Read(Vec2 playerPosition)
        {
            Vector2 move = _move.action.ReadValue<Vector2>();
            Vec2 aim = Vec2.Zero;
            if (_usingGamepad)
            {
                Vector2 stick = _aim.action.ReadValue<Vector2>();
                if (stick.sqrMagnitude > StickAimDeadzone * StickAimDeadzone)
                {
                    aim = stick.ToVec2();
                }
            }
            else
            {
                Vector2 screen = _point.action.ReadValue<Vector2>();
                Vector3 world = _camera.ScreenToWorldPoint(new Vector3(screen.x, screen.y, -_camera.transform.position.z));
                aim = world.ToVec2() - playerPosition;
            }

            return new PlayerIntent(move.ToVec2(), aim, _dashPressed, _surgePressed, _shockwavePressed);
        }

        public void ClearPresses()
        {
            _dashPressed = false;
            _surgePressed = false;
            _shockwavePressed = false;
        }

        private void OnDash(InputAction.CallbackContext context)
        {
            _dashPressed = true;
        }

        private void OnSurge(InputAction.CallbackContext context)
        {
            _surgePressed = true;
        }

        private void OnShockwave(InputAction.CallbackContext context)
        {
            _shockwavePressed = true;
        }

        private void OnPause(InputAction.CallbackContext context)
        {
            PausePressed?.Invoke();
        }

        private void OnBack(InputAction.CallbackContext context)
        {
            BackPressed?.Invoke();
        }

        private void OnActionChange(object source, InputActionChange change)
        {
            if (change != InputActionChange.ActionPerformed || !(source is InputAction action) || action.activeControl == null)
            {
                return;
            }

            bool gamepad = action.activeControl.device is Gamepad;
            if (gamepad != _usingGamepad)
            {
                _usingGamepad = gamepad;
                DeviceChanged?.Invoke(gamepad);
            }
        }

#if UNITY_EDITOR
        internal void Configure(InputActionAsset actions, InputActionReference move, InputActionReference aim, InputActionReference point, InputActionReference dash, InputActionReference surge, InputActionReference shockwave, InputActionReference pause, InputActionReference back, Camera camera)
        {
            _actions = actions;
            _move = move;
            _aim = aim;
            _point = point;
            _dash = dash;
            _surge = surge;
            _shockwave = shockwave;
            _pause = pause;
            _back = back;
            _camera = camera;
        }
#endif
    }
}
