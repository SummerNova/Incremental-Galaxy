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
- **Work with prefabs.** Every GameObject in a scene is an instance of a prefab under `Assets/_Project/Prefabs/`. Keep scenes small: a scene holds prefab instances and the composition root that references them.
- Don't modify template or third-party content (`Assets/TutorialInfo/`, `Assets/Plugins/`, packages). Wrap it instead, or ask.
- `ProjectSettings/`, the URP assets, and the input actions change only with the user's approval.
- Config assets don't pick up new or changed defaults in code. After you add or change a `SimTuning` (or other config) default, run Incremental Galaxy / Content / Rebuild Placeholder Content, check the asset's diff, and commit it with the code.

## Art policy
**Allowed**
- Art assets that already exist in the project: wire them up and reference them.
- Unity built-ins: primitive meshes, default materials, sprites, fonts, and UI, plus `LineRenderer`, `TrailRenderer`, and `ParticleSystem` with Unity's default textures.
- Shaders that draw an effect in code: glows, rings, distortion, planet and star surfaces, backgrounds. They must not sample texture files.
- Cinemachine for camera work, zoom, and shake.
- URP post-processing: bloom, vignette, and the like.
- Materials that only set shader values and colors.

**Forbidden**
- Creating or generating image, texture, sprite, model, animation, audio, font, or video files in any way: by hand, from code that writes such files, by procedural baking, by AI generation, or by download. Generating audio samples in code counts too.
- Treating your visuals as final. Colors, palettes, VFX looks, and UI style are the designer's or artist's call, so everything visual you build is a placeholder.

**Conventions**
- Placeholder materials and effect prefabs live in `Assets/_Project/Placeholders/` and are named `PH_<Name>`.
- Code and prefabs reference placeholders through config fields or prefab slots, so real art can replace them without code changes.
- List missing art and audio in the PR under "Art needed".

## Input, UI, and cameras
- Use the Input System only (action maps in `.inputactions` assets). Never use `UnityEngine.Input`.
- Build all UI with UI Toolkit, never uGUI. Views are C# classes styled with USS.
- Use Cinemachine for every gameplay camera.
