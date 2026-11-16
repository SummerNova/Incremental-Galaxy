---
paths:
  - "**/*.cs"
  - "**/*.asmdef"
  - "**/*.asmref"
---

# C# style and Unity API rules

## Style
Follow Microsoft's C# conventions. `.editorconfig` enforces most of them.

**Naming**
- PascalCase: types, methods, properties, events, constants, and public or `static readonly` fields.
- camelCase: locals and parameters.
- `_camelCase`: private and protected fields, including `[SerializeField] private` fields.
- Interfaces get an `I` prefix, and async methods get an `Async` suffix.
- Events are named as things that happened (`ResourceChanged`). Bools read as questions (`IsOrbiting`, `HasCapacity`).

**Files and layout**
- One top-level type per file, and the file name equals the type name.
- Namespaces follow `IncrementalGalaxy.<Layer>.<Feature>` and are block-scoped (C# 9).
- Member order:
  1. Constants
  2. Static fields
  3. Serialized fields
  4. Private fields
  5. Properties
  6. Events
  7. Unity messages: `Awake`, `OnEnable`, `Start`, `Update`, `OnDisable`, `OnDestroy`
  8. Public methods
  9. Private methods

**Code**
- Always write explicit access modifiers and braces on every block.
- Use `var` only when the type is obvious.
- No `#region`, no commented-out code, and no magic numbers (use constants or config).
- Public Core APIs get XML doc comments. Comments explain *why*, not *what*.

## Unity API rules
- **No `GetComponent` and no `Find`. Ever.** This holds in runtime code and in editor code.
  - Forbidden calls:
    - `GetComponent`, `GetComponents`, `TryGetComponent`, `GetComponentInChildren`, `GetComponentInParent`
    - `GameObject.Find`, `FindWithTag`, `FindGameObjectsWithTag`, `transform.Find`
    - `FindObjectOfType`, `FindFirstObjectByType`, `FindAnyObjectByType`, `FindObjectsByType`
    - `Camera.main` (it searches by tag)
    - `Resources.Load` and `Resources.FindObjectsOfTypeAll`
  - Do this instead:
    - Make the reference a `[SerializeField] private` field and wire it on the prefab or scene object.
    - Or pass it in through `Construct(...)` from the composition root.
    - Editor build scripts keep the references that `AddComponent` and `Instantiate` return, and assign them through `SerializedObject`.
    - To get from a callback (physics, pooling, UI) back to a game object, use a registry that the object joined when it was created.
    - Build UI Toolkit views in C# with typed fields. Don't query the tree by name with `Q()` or `Query()`.
  - `ProjectConventionTests` scans `Assets/_Project/Scripts` and fails on any forbidden call. It matches names, so never name your own methods `Q`, `Query`, `Find...`, or `GetComponent...` either.
- **No string-based wiring.** No `SendMessage`, and no tag or layer strings in code. Use serialized references, the composition root, and constants.
- **Null checks.** `UnityEngine.Object` overloads `==`, so use `== null` or `!= null`. Never use `?.`, `??`, or `is null` on Unity objects.
- **Validation.**
  - Check serialized config in `OnValidate` and at load time.
  - Fail fast with clear messages: `Debug.LogError` with a context object in Runtime, and exceptions in Core.
  - Core never uses `UnityEngine.Debug`. It logs through an injected logger interface.
- **Async.**
  - Prefer `Awaitable` (Unity 6) and pass `destroyCancellationToken`.
  - Never use `async void` except for Unity event handlers.
  - Never block on tasks.
- **Inspector attributes.** Use `[DisallowMultipleComponent]` where it applies. Add `[Tooltip]` on serialized fields the designer will touch.

## Performance in hot paths
Hot paths are `Update`, ticks, and per-body code.
- **Zero GC allocations per frame.** No LINQ, closures, boxing, string concatenation or formatting, or new collections in hot paths.
- **Reuse instead of allocating.** Reuse buffers, and use `UnityEngine.Pool` for spawned objects.
- **Don't poll.** Update UI when an event fires, not every frame.
- **Measure.** Wrap potentially heavy systems in `Unity.Profiling.ProfilerMarker`, and profile before micro-optimizing.

## C# 9 limits
- Not available: file-scoped namespaces, global usings, `record struct`, raw string literals, `required` members, primary constructors on classes, and collection expressions.
- `init` setters and `record` classes need an `IsExternalInit` shim. Add it once in Core if you need them.
