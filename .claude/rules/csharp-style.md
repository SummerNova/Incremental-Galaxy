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
- **No string-based wiring.** Don't use `GameObject.Find*`, `FindObjectOfType`, `FindAnyObjectByType`, `Resources.Load` for gameplay wiring, `SendMessage`, or tag and layer strings in code. Use serialized references, the composition root, and constants.
- **Cache lookups.** Call `GetComponent` only in `Awake`, `OnValidate`, or construction, and cache the result. Cache `Camera.main` too.
- **Null checks.** `UnityEngine.Object` overloads `==`, so use `== null` or `!= null`. Never use `?.`, `??`, or `is null` on Unity objects.
- **Validation.**
  - Check serialized config in `OnValidate` and at load time.
  - Fail fast with clear messages: `Debug.LogError` with a context object in Runtime, and exceptions in Core.
  - Core never uses `UnityEngine.Debug`. It logs through an injected logger interface.
- **Async.**
  - Prefer `Awaitable` (Unity 6) and pass `destroyCancellationToken`.
  - Never use `async void` except for Unity event handlers.
  - Never block on tasks.
- **Inspector attributes.** Use `[RequireComponent]` and `[DisallowMultipleComponent]` where they apply. Add `[Tooltip]` on serialized fields the designer will touch.

## Performance in hot paths
Hot paths are `Update`, ticks, and per-body code.
- **Zero GC allocations per frame.** No LINQ, closures, boxing, string concatenation or formatting, or new collections in hot paths.
- **Reuse instead of allocating.** Reuse buffers, and use `UnityEngine.Pool` for spawned objects.
- **Don't poll.** Update UI when an event fires, not every frame.
- **Measure.** Wrap potentially heavy systems in `Unity.Profiling.ProfilerMarker`, and profile before micro-optimizing.

## C# 9 limits
- Not available: file-scoped namespaces, global usings, `record struct`, raw string literals, `required` members, primary constructors on classes, and collection expressions.
- `init` setters and `record` classes need an `IsExternalInit` shim. Add it once in Core if you need them.
