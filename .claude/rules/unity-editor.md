# Unity editor, assets, and art policy

## Driving the editor
Use the Unity MCP tools when they're connected:
- **`Unity_GetConsoleLogs`:** run it after every script change. Wait for the compile to finish, then check for errors and warnings.
- **`Unity_RunCommand`:** runs editor C#. Use it for scene, prefab, and asset work (`AssetDatabase`, `PrefabUtility`, `EditorSceneManager`) and to run tests through `TestRunnerApi`.
- **`Unity_Camera_Capture` and `Unity_SceneView_Capture*`:** check visual results.
- **`Unity_AssetGeneration_*`:** forbidden (art rule). These tools are denied in settings.

If MCP isn't connected, say so and ask the user to open the editor. Never fall back to hand-editing YAML.

Batch mode works only while the editor is closed, because Unity locks an open project. Run it from the project root:
```
"C:/Program Files/Unity/Hub/Editor/6000.6.0f1/Editor/Unity.exe" -batchmode -nographics -projectPath . -runTests -testPlatform EditMode -testResults Logs/editmode-results.xml -logFile Logs/editmode.log
```

## Assets and serialization
- Create, move, rename, and delete assets only through Unity: `AssetDatabase` via MCP, or the editor. Never move or rename asset files on disk directly. Never delete or regenerate a `.meta` on its own, because references point at the GUIDs inside them.
- Never hand-edit `.unity`, `.prefab`, `.asset`, `.meta`, `.mat`, `.controller`, or `.anim` YAML. Settings make those edits ask the user. Only request one when there's no editor route, such as resolving a merge conflict.
- When you rename a serialized field, add `[FormerlySerializedAs("oldName")]`. When you move a serialized class to another namespace or assembly, add `[MovedFrom(...)]`. A MonoBehaviour or ScriptableObject file name must match its class name.
- Prefer prefabs and nested prefabs over large scene edits, and keep scenes small to limit merge conflicts.
- Don't modify template or third-party content (`Assets/TutorialInfo/`, `Assets/Plugins/`, packages). Wrap it instead, or ask.
- `ProjectSettings/`, the URP assets, and the input actions change only with the user's approval.

## Art policy
**Allowed**
- Art assets that already exist in the project: wire them up and reference them.
- Unity built-ins as placeholders: primitive meshes, default materials, sprites, fonts, and UI, plus `LineRenderer`, `TrailRenderer`, and `ParticleSystem` with Unity's default textures.
- Plain color-tint materials and simple technical shaders, such as orbit lines, outlines, and selection highlights. These may not use textures or attempt a stylized look.

**Forbidden**
- Creating or generating image, texture, sprite, model, animation, audio, font, or video files in any way: by hand, from code that writes such files, by procedural baking, by AI generation, or by download.
- Art direction. Final colors, palettes, VFX looks, and UI visual style are the designer's or artist's call.

**Conventions**
- Placeholders live in `Assets/_Project/Placeholders/` and are named `PH_<Name>`.
- Code and prefabs reference placeholders through config fields or prefab slots, so real art can replace them without code changes.
- List missing art in the PR under "Art needed".

## Input and UI
- Use the Input System only (action maps in `.inputactions` assets). Never use `UnityEngine.Input`.
- Choose between uGUI and UI Toolkit in an ADR before the first UI feature.
