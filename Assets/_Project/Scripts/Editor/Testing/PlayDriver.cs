using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using IncrementalGalaxy.Core.Simulation;
using IncrementalGalaxy.Runtime.Bootstrap;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UIElements;
using MouseButton = UnityEngine.InputSystem.LowLevel.MouseButton;

namespace IncrementalGalaxy.Editor.Testing
{
    /// <summary>
    /// Plays the running game hands-free, for checks from editor scripts. It feeds real input
    /// events to the Input System, so a click or key press travels the same path a player's
    /// would. While the editor is behind other windows the Input System drops those, so a
    /// click is sent to its element as a submit, the way a controller confirms, and the log
    /// says so. A script is a list of steps separated by semicolons, for example
    /// "click:Play; wait:2; key:Escape; dump". "click:Continue#1" clicks the first of several
    /// elements that read the same. "stage:4,60; until:4,20; shot:impact" waits for the player
    /// to reach stage 4, then for something to break, and takes a shot of it. What happened is
    /// written to <see cref="LogPath"/>.
    /// </summary>
    public sealed class PlayDriver
    {
        public const string LogPath = "Logs/play-driver.txt";

        private const string StartupWaitSeconds = "1.5";
        private const int FramesBetweenEvents = 2;
        private const float VisibleOpacity = 0.5f;

        /// <summary>How long "until" and "stage" wait when the script gives no time.</summary>
        private const float DefaultUntilSeconds = 30f;

        private readonly GameBootstrap _game;
        private readonly IReadOnlyDictionary<string, Action<RunSimulation, string>> _extraSteps;
        private Gamepad _virtualPad;

        private PlayDriver(GameBootstrap game, IReadOnlyDictionary<string, Action<RunSimulation, string>> extraSteps)
        {
            _game = game;
            _extraSteps = extraSteps;
        }

        /// <summary>Starts a script on the running game. Returns at once; the steps run over the next frames.</summary>
        /// <param name="extraSteps">
        /// Steps of the caller's own, by the word a script uses for them. Each gets the run in
        /// progress and the text after the colon. A caller that may reach into the simulation,
        /// as the tests may, uses these to set up a situation: a rival flying at the player, say.
        /// </param>
        public static void Run(GameBootstrap game, string script, IReadOnlyDictionary<string, Action<RunSimulation, string>> extraSteps = null)
        {
            if (!EditorApplication.isPlaying || game == null)
            {
                Debug.LogError("The play driver needs the game running in play mode.");
                return;
            }

            // Input only reaches the game while its view has focus.
            EditorApplication.ExecuteMenuItem("Window/General/Game");
            File.WriteAllText(LogPath, string.Empty);
            game.StartCoroutine(new PlayDriver(game, extraSteps).Execute(script));
        }

        /// <summary>
        /// Enters play mode, then runs a script. "locate" returns the game once the scene is
        /// loaded. End the script with "exit" to leave play mode again.
        /// </summary>
        public static void EnterAndRun(Func<GameBootstrap> locate, string script, IReadOnlyDictionary<string, Action<RunSimulation, string>> extraSteps = null)
        {
            void OnStateChanged(PlayModeStateChange change)
            {
                if (change != PlayModeStateChange.EnteredPlayMode)
                {
                    return;
                }

                EditorApplication.playModeStateChanged -= OnStateChanged;

                // The first wait gives the game a moment to build its screens.
                Run(locate(), "wait:" + StartupWaitSeconds + ";" + script, extraSteps);
            }

            EditorApplication.playModeStateChanged += OnStateChanged;
            EditorApplication.EnterPlaymode();
        }

        private IEnumerator Execute(string script)
        {
            bool exitWhenDone = false;
            foreach (string raw in script.Split(';'))
            {
                string step = raw.Trim();
                if (step.Length == 0)
                {
                    continue;
                }

                int colon = step.IndexOf(':');
                string verb = colon < 0 ? step : step.Substring(0, colon);
                string argument = colon < 0 ? string.Empty : step.Substring(colon + 1).Trim();
                switch (verb)
                {
                    case "click":
                        yield return Click(_game.UiRoot, argument);
                        break;
                    case "key":
                        yield return PressKey(argument);
                        break;
                    case "pad":
                        yield return PressPad(argument);
                        break;
                    case "stick":
                        yield return HoldStick(argument);
                        break;
                    case "wait":
                        yield return new WaitForSecondsRealtime(ParseFloat(argument));
                        break;
                    case "shot":
                        ScreenCapture.CaptureScreenshot("Temp/" + argument + ".png");
                        yield return null;
                        break;
                    case "scale":
                        Time.timeScale = ParseFloat(argument);
                        break;
                    case "auto":
                        // "on" flies with care, "careless" steers round nothing, "ram" charges
                        // rivals, and anything else hands the controls back.
                        _game.UseAutoPilot = argument == "on" || argument == "careless" || argument == "ram";
                        _game.RunPilot = PilotFor(argument);
                        break;
                    case "dump":
                        Dump(_game.UiRoot);
                        break;
                    case "run":
                        DumpRun(_game.CurrentRun);
                        break;
                    case "until":
                        yield return UntilBreak(argument);
                        break;
                    case "stage":
                        yield return UntilStage(argument);
                        break;
                    case "exit":
                        exitWhenDone = true;
                        break;
                    default:
                        RunExtraStep(verb, argument, step);
                        break;
                }
            }

            Time.timeScale = 1f;
            if (_virtualPad != null)
            {
                InputSystem.RemoveDevice(_virtualPad);
                _virtualPad = null;
            }

            Log("DONE");
            if (exitWhenDone)
            {
                EditorApplication.ExitPlaymode();
            }
        }

        /// <summary>Runs one of the caller's own steps on the run in progress.</summary>
        private void RunExtraStep(string verb, string argument, string step)
        {
            RunSimulation run = _game.CurrentRun;
            if (_extraSteps == null || !_extraSteps.TryGetValue(verb, out Action<RunSimulation, string> extra))
            {
                Log("unknown step: " + step);
            }
            else if (run == null)
            {
                Log(verb + ": no run in progress");
            }
            else
            {
                extra(run, argument);
                Log(step);
            }
        }

        /// <summary>The autopilot a script asks for by name, or null for the game's own careful one.</summary>
        private static AutoPilot PilotFor(string style)
        {
            switch (style)
            {
                case "careless":
                    return new AutoPilot(avoidsDanger: false);
                case "ram":
                    return new AutoPilot(ramsRivals: true);
                default:
                    return null;
            }
        }

        private static float ParseFloat(string text)
        {
            return float.Parse(text, CultureInfo.InvariantCulture);
        }

        private static void Log(string line)
        {
            File.AppendAllText(LogPath, line + Environment.NewLine);
        }

        private static IEnumerator Frames()
        {
            for (int i = 0; i < FramesBetweenEvents; i++)
            {
                yield return null;
            }
        }

        private static IEnumerator Click(VisualElement root, string text)
        {
            // "Continue#2" is the second element that reads "Continue", counting down the screen.
            int mark = text.LastIndexOf('#');
            int nth = 0;
            if (mark > 0 && int.TryParse(text.Substring(mark + 1), NumberStyles.Integer, CultureInfo.InvariantCulture, out nth))
            {
                text = text.Substring(0, mark);
            }

            TextElement target = nth > 0 ? LocateNth(root, text, ref nth) : Locate(root, text);
            if (target == null)
            {
                Log("click: nothing visible reads '" + text + "'");
                yield break;
            }

            if (!InternalEditorUtility.isApplicationActive)
            {
                // The Input System drops mouse events while the editor is not the window in
                // front. A submit sent to the element is the path a controller's confirm takes,
                // so the check can still run behind other windows.
                using (NavigationSubmitEvent submit = NavigationSubmitEvent.GetPooled())
                {
                    submit.target = target;
                    target.SendEvent(submit);
                }

                yield return Frames();
                Log("click, sent as a submit because the editor is in the background: " + text);
                yield break;
            }

            Rect panel = root.panel.visualTree.worldBound;
            Vector2 center = target.worldBound.center;
            Vector2 position = new Vector2(center.x * Screen.width / panel.width, Screen.height - (center.y * Screen.height / panel.height));
            Mouse mouse = Mouse.current;
            InputSystem.QueueStateEvent(mouse, new MouseState { position = position });
            yield return Frames();
            InputSystem.QueueStateEvent(mouse, new MouseState { position = position }.WithButton(MouseButton.Left));
            yield return Frames();
            InputSystem.QueueStateEvent(mouse, new MouseState { position = position });
            yield return Frames();
            Log("click: " + text);
        }

        private static IEnumerator PressKey(string keyName)
        {
            Key key = (Key)Enum.Parse(typeof(Key), keyName);
            Keyboard keyboard = Keyboard.current;
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(key));
            yield return Frames();
            InputSystem.QueueStateEvent(keyboard, new KeyboardState());
            yield return Frames();
            Log(InternalEditorUtility.isApplicationActive
                ? "key: " + keyName
                : "key: " + keyName + " (the editor is in the background, so the press may not have arrived)");
        }

        private Gamepad Pad()
        {
            if (_virtualPad == null)
            {
                _virtualPad = InputSystem.AddDevice<Gamepad>();
            }

            return _virtualPad;
        }

        private IEnumerator PressPad(string buttonName)
        {
            GamepadButton button = (GamepadButton)Enum.Parse(typeof(GamepadButton), buttonName);
            Gamepad pad = Pad();
            InputSystem.QueueStateEvent(pad, new GamepadState().WithButton(button));
            yield return Frames();
            InputSystem.QueueStateEvent(pad, new GamepadState());
            yield return Frames();
            Log("pad: " + buttonName);
        }

        /// <summary>Holds the left stick: "x,y,seconds".</summary>
        private IEnumerator HoldStick(string argument)
        {
            string[] parts = argument.Split(',');
            Vector2 direction = new Vector2(ParseFloat(parts[0]), ParseFloat(parts[1]));
            Gamepad pad = Pad();
            InputSystem.QueueStateEvent(pad, new GamepadState { leftStick = direction });
            yield return new WaitForSecondsRealtime(ParseFloat(parts[2]));
            InputSystem.QueueStateEvent(pad, new GamepadState());
            yield return Frames();
            Log("stick: " + argument);
        }

        /// <summary>
        /// Waits until something breaks while the player is at a stage or past it, so that a
        /// shot can be taken of it: "stage,seconds". The game clears its events before a script
        /// could read them, so this watches the run's count of breaks, which does not say where
        /// the break was. It gives up after the seconds, and the log says which of the two happened.
        /// </summary>
        private IEnumerator UntilBreak(string argument)
        {
            string[] parts = argument.Split(',');
            int stage = parts[0].Trim().Length > 0 ? int.Parse(parts[0], CultureInfo.InvariantCulture) : 0;
            float timeout = parts.Length > 1 ? ParseFloat(parts[1]) : DefaultUntilSeconds;
            float start = Time.realtimeSinceStartup;
            int seen = -1;
            while (Time.realtimeSinceStartup - start < timeout)
            {
                RunSimulation run = _game.CurrentRun;
                if (run != null && run.Player.Stage >= stage)
                {
                    int broken = run.State.Shattered;
                    if (seen >= 0 && broken > seen)
                    {
                        Log(FormattableString.Invariant($"until: a break at stage {run.Player.Stage}, {run.State.Elapsed:0.0} s into the run"));
                        yield break;
                    }

                    seen = broken;
                }

                yield return null;
            }

            Log(FormattableString.Invariant($"until: nothing broke at stage {stage} or past it in {timeout:0.#} s"));
        }

        /// <summary>Waits until the player is at a stage or past it: "stage,seconds".</summary>
        private IEnumerator UntilStage(string argument)
        {
            string[] parts = argument.Split(',');
            int stage = int.Parse(parts[0], CultureInfo.InvariantCulture);
            float timeout = parts.Length > 1 ? ParseFloat(parts[1]) : DefaultUntilSeconds;
            float start = Time.realtimeSinceStartup;
            while (Time.realtimeSinceStartup - start < timeout)
            {
                RunSimulation run = _game.CurrentRun;
                if (run != null && run.Player.Stage >= stage)
                {
                    Log(FormattableString.Invariant($"stage: {run.Player.Stage} reached, {run.State.Elapsed:0.0} s into the run"));
                    yield break;
                }

                yield return null;
            }

            Log(FormattableString.Invariant($"stage: {stage} not reached in {timeout:0.#} s"));
        }

        private static bool IsVisible(VisualElement element)
        {
            for (VisualElement current = element; current != null; current = current.parent)
            {
                if (current.resolvedStyle.display == DisplayStyle.None || current.resolvedStyle.opacity < VisibleOpacity)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>The topmost visible text element that reads exactly "text".</summary>
        private static TextElement Locate(VisualElement element, string text)
        {
            // Later children draw on top, so they are searched first.
            for (int i = element.childCount - 1; i >= 0; i--)
            {
                TextElement found = Locate(element[i], text);
                if (found != null)
                {
                    return found;
                }
            }

            return Reads(element, text) ? (TextElement)element : null;
        }

        /// <summary>The visible text element that reads exactly "text" and is the nth of them, counting from 1 in the order they are laid out.</summary>
        private static TextElement LocateNth(VisualElement element, string text, ref int nth)
        {
            if (Reads(element, text) && --nth == 0)
            {
                return (TextElement)element;
            }

            for (int i = 0; i < element.childCount; i++)
            {
                TextElement found = LocateNth(element[i], text, ref nth);
                if (found != null)
                {
                    return found;
                }
            }

            return null;
        }

        private static bool Reads(VisualElement element, string text)
        {
            return element is TextElement candidate && candidate.text == text && candidate.worldBound.width > 0f && IsVisible(candidate);
        }

        /// <summary>Writes every visible screen and its text, and what has focus.</summary>
        private static void Dump(VisualElement root)
        {
            foreach (VisualElement screen in root.Children())
            {
                if (!IsVisible(screen))
                {
                    continue;
                }

                StringBuilder texts = new StringBuilder();
                CollectText(screen, texts);
                Log($"screen {screen.GetType().Name}: {texts}");
            }

            Focusable focused = root.panel.focusController.focusedElement;
            StringBuilder focusText = new StringBuilder();
            if (focused is VisualElement focusedElement)
            {
                CollectText(focusedElement, focusText);
            }

            Log($"focus: {(focused == null ? "none" : focused.GetType().Name)} {focusText}");
        }

        private static void CollectText(VisualElement element, StringBuilder into)
        {
            if (element is TextElement text && !string.IsNullOrEmpty(text.text) && IsVisible(text))
            {
                into.Append('[').Append(text.text.Replace('\n', ' ')).Append("] ");
            }

            foreach (VisualElement child in element.Children())
            {
                CollectText(child, into);
            }
        }

        private static void DumpRun(RunSimulation run)
        {
            if (run == null)
            {
                Log("run: none");
                return;
            }

            RunState state = run.State;
            ReadOnlySpan<float> lostMarks = run.Bodies.LostMarks;
            int marked = 0;
            for (int i = 0; i < lostMarks.Length; i++)
            {
                marked += lostMarks[i] > 0f ? 1 : 0;
            }

            Log(FormattableString.Invariant(
                $"run: stage={run.Player.Stage} mass={run.Player.Mass:0.###} time={state.TimeLeft:0.0} elapsed={state.Elapsed:0.0} stardust={state.StardustEarned:0.#} elements={state.ElementsEarned:0} orbit={state.OrbitCount} bodies={run.Bodies.Count} taken={state.MoonsLost} back={state.MoonsReturned} marked={marked} broken={state.Shattered} ended={state.EndReason} pos={run.Player.Position}"));
        }
    }
}
