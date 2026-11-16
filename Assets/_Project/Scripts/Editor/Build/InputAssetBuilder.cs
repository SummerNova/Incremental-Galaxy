using System.IO;
using IncrementalGalaxy.Editor.Content;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace IncrementalGalaxy.Editor.Build
{
    /// <summary>
    /// Writes the game's input actions asset with its default keyboard, mouse and controller
    /// bindings. Players can rebind every one of them in the settings.
    /// </summary>
    internal static class InputAssetBuilder
    {
        public const string AssetPath = ProjectPaths.Input + "/GameControls.inputactions";
        public const string GameplayMap = "Gameplay";
        public const string KeyboardScheme = "Keyboard&Mouse";
        public const string GamepadScheme = "Gamepad";

        public const string Move = "Move";
        public const string Aim = "Aim";
        public const string Point = "Point";
        public const string Dash = "Dash";
        public const string Surge = "Surge";
        public const string Shockwave = "Shockwave";
        public const string Pause = "Pause";

        /// <summary>Creates or overwrites the asset and returns the imported version.</summary>
        public static InputActionAsset Build()
        {
            ProjectPaths.EnsureFolder(ProjectPaths.Input);

            InputActionAsset draft = ScriptableObject.CreateInstance<InputActionAsset>();
            draft.name = "GameControls";
            draft.AddControlScheme(KeyboardScheme).WithRequiredDevice("<Keyboard>").WithRequiredDevice("<Mouse>");
            draft.AddControlScheme(GamepadScheme).WithRequiredDevice("<Gamepad>");

            InputActionMap gameplay = draft.AddActionMap(GameplayMap);

            InputAction move = gameplay.AddAction(Move, InputActionType.Value);
            move.expectedControlType = "Vector2";
            move.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w", KeyboardScheme)
                .With("Down", "<Keyboard>/s", KeyboardScheme)
                .With("Left", "<Keyboard>/a", KeyboardScheme)
                .With("Right", "<Keyboard>/d", KeyboardScheme);
            move.AddBinding("<Gamepad>/leftStick", groups: GamepadScheme);

            InputAction aim = gameplay.AddAction(Aim, InputActionType.Value);
            aim.expectedControlType = "Vector2";
            aim.AddBinding("<Gamepad>/rightStick", groups: GamepadScheme);

            InputAction point = gameplay.AddAction(Point, InputActionType.PassThrough);
            point.expectedControlType = "Vector2";
            point.AddBinding("<Mouse>/position", groups: KeyboardScheme);

            AddButton(gameplay, Dash, "<Keyboard>/space", "<Gamepad>/buttonSouth");
            AddButton(gameplay, Surge, "<Mouse>/leftButton", "<Gamepad>/rightTrigger");
            AddButton(gameplay, Shockwave, "<Mouse>/rightButton", "<Gamepad>/leftTrigger");
            AddButton(gameplay, Pause, "<Keyboard>/escape", "<Gamepad>/start");

            File.WriteAllText(AssetPath, draft.ToJson());
            Object.DestroyImmediate(draft);
            AssetDatabase.ImportAsset(AssetPath, ImportAssetOptions.ForceUpdate);
            return AssetDatabase.LoadAssetAtPath<InputActionAsset>(AssetPath);
        }

        /// <summary>The reference sub-asset the importer made for one action.</summary>
        public static InputActionReference Reference(string actionName)
        {
            foreach (Object asset in AssetDatabase.LoadAllAssetsAtPath(AssetPath))
            {
                if (asset is InputActionReference reference && reference.action != null && reference.action.name == actionName)
                {
                    return reference;
                }
            }

            Debug.LogError($"The input asset has no action called '{actionName}'.");
            return null;
        }

        private static void AddButton(InputActionMap map, string name, string keyboardPath, string gamepadPath)
        {
            InputAction action = map.AddAction(name, InputActionType.Button);
            action.AddBinding(keyboardPath, groups: KeyboardScheme);
            action.AddBinding(gamepadPath, groups: GamepadScheme);
        }
    }
}
