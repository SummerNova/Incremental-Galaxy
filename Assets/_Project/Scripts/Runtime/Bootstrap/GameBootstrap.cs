using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Session;
using IncrementalGalaxy.Core.Simulation;
using IncrementalGalaxy.Runtime.Common;
using IncrementalGalaxy.Runtime.Config;
using IncrementalGalaxy.Runtime.Input;
using IncrementalGalaxy.Runtime.Rendering;
using IncrementalGalaxy.Runtime.Run;
using UnityEngine;

namespace IncrementalGalaxy.Runtime.Bootstrap
{
    /// <summary>
    /// The scene's composition root. It builds the game's services, hands every view what it
    /// needs, and runs the frame loop. Nothing else in the scene looks anything up.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class GameBootstrap : MonoBehaviour
    {
        [Header("Data")]
        [SerializeField] private GameConfig _config;

        [Header("Scene objects")]
        [SerializeField] private InputReader _input;
        [SerializeField] private BodyRenderer _bodies;
        [SerializeField] private BackdropRenderer _backdrop;
        [SerializeField] private CameraRig _cameraRig;
        [SerializeField] private BurstEffects _bursts;

        [Header("Debug")]
        [Tooltip("Lets the autopilot play, for looking at the game without touching the controls.")]
        [SerializeField] private bool _autoPilot;

        private readonly AutoPilot _pilot = new AutoPilot();
        private GameDefinition _definition;
        private GameSession _session;
        private RunController _runs;
        private WorldPresenter _world;
        private uint _runSeed = 1u;

        /// <summary>When true, the autopilot plays instead of the player.</summary>
        public bool UseAutoPilot
        {
            get => _autoPilot;
            set => _autoPilot = value;
        }

        /// <summary>The run in progress, if any. For tests and debugging.</summary>
        public RunSimulation CurrentRun => _runs != null ? _runs.Simulation : null;

        private void Awake()
        {
            _definition = _config.BuildDefinition();
            foreach (string error in DefinitionValidator.Validate(_definition))
            {
                Debug.LogError("Game config: " + error, _config);
            }

            SystemTimeProvider time = new SystemTimeProvider();
            _session = new GameSession(_definition, new Profile(_definition.Tree, time.UtcNow), time);
            _runs = new RunController();
            _world = new WorldPresenter(_config, _bodies, _backdrop, _cameraRig, _bursts, _runs);
            _runs.RunEnded += OnRunEnded;
        }

        private void Start()
        {
            StartRun();
        }

        private void Update()
        {
            RunSimulation run = _runs.Simulation;
            if (run == null)
            {
                return;
            }

            float deltaTime = Time.deltaTime;
            PlayerIntent intent = _autoPilot ? _pilot.Decide(run) : _input.Read(run.Player.Position);
            if (_runs.Tick(deltaTime, in intent) > 0)
            {
                _input.ClearPresses();
            }

            _world.Present(run, _runs.Alpha, deltaTime);
            run.Events.Clear();
        }

        private void OnDestroy()
        {
            if (_runs != null)
            {
                _runs.RunEnded -= OnRunEnded;
            }
        }

        private void StartRun()
        {
            RunSimulation run = _session.StartRun(new XorShiftRandom(_runSeed++ * 7919u));
            _runs.Begin(run);
            _world.Begin(run);
        }

        private void OnRunEnded(RunSimulation run)
        {
            _session.CompleteRun(run.BuildResult());
            StartRun();
        }

#if UNITY_EDITOR
        internal void Configure(GameConfig config, InputReader input, BodyRenderer bodies, BackdropRenderer backdrop, CameraRig cameraRig, BurstEffects bursts)
        {
            _config = config;
            _input = input;
            _bodies = bodies;
            _backdrop = backdrop;
            _cameraRig = cameraRig;
            _bursts = bursts;
        }
#endif
    }
}
