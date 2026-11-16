# Architecture and engineering standards

## SOLID in Unity terms
- **S (single responsibility):** each class has one reason to change. MonoBehaviours are thin adapters for input, views, and lifecycle. Rules, math, and state live in plain C# classes.
- **O (open/closed):** add behaviour by adding types or data, such as a new config asset or a new strategy implementation. Don't grow `switch` or `if` chains over type enums.
- **L (Liskov substitution):** overrides and implementations keep the base contract. No `NotImplementedException`, and no "does nothing in this subclass".
- **I (interface segregation):** keep interfaces small and role-based, such as `IResourceSource`, `ISaveable`, or `ITickable`. Clients depend only on what they use.
- **D (dependency inversion):** high-level policy depends on abstractions. `Core` never references `Runtime`, `UnityEngine`, or concrete services.
  - Plain C# classes receive their dependencies through constructors.
  - MonoBehaviours receive them through a single `Construct(...)` method, called by the composition root.

## OOP rules
- **Encapsulate.** Fields are private, and inspector fields are `[SerializeField] private`. Expose read-only properties and `IReadOnlyList<T>`, never public mutable fields.
- **Prefer composition over inheritance.** Use at most one level of project inheritance under a Unity base class unless an ADR says otherwise. Mark classes `sealed` unless they are designed for extension.
- **Model values as immutable value types** (`readonly struct` for quantities, IDs, and stats).
- **No singletons, service locators, or static mutable state.** `static` is fine for pure functions and constants.
- **No speculative abstraction (YAGNI).** Add an interface only when it has a second implementation, a test double, or an assembly boundary that needs it.
- **Tell, don't ask.** Keep invariants inside the object that owns them. Validate at the boundaries: config loading, save loading, and public APIs.

## Layers and assemblies
Code lives under `Assets/_Project/Scripts/`, with one assembly definition per layer:

| Assembly | Contains | May reference |
|---|---|---|
| `IncrementalGalaxy.Core` | Pure C# domain: simulation, economy, formulas, the number type, progression, the save model. Set `noEngineReferences: true`. | no project assemblies |
| `IncrementalGalaxy.Runtime` | Unity side: the composition root, ScriptableObject configs, MonoBehaviour views and presenters, input, the persistence adapter, the Unity logger | Core |
| `IncrementalGalaxy.Editor` | Editor tooling, inspectors, and validation menus (Editor platform only) | Runtime, Core |
| `IncrementalGalaxy.Tests.EditMode` / `.PlayMode` | Tests | whatever they test |

- Dependencies point inward toward Core. Split Runtime into feature assemblies only when an ADR justifies it.
- Folder layout: `Assets/_Project/` contains `Scripts/` (with `Core/`, `Runtime/`, and `Editor/`), `Tests/` (with `EditMode/` and `PlayMode/`), `Config/`, `Prefabs/`, `Scenes/`, `Placeholders/`, and `UI/`. Namespaces mirror the folders, as in `IncrementalGalaxy.Core.Economy`.
- Objects communicate through C# events and interfaces. Presenters subscribe to Core state and push it to passive views (MVP). Always unsubscribe in `OnDisable` or `Dispose`. Don't use `SendMessage`, string lookups, or inspector-wired `UnityEvent`s for game logic.
- Each scene has one bootstrap MonoBehaviour as its composition root. It builds the Core services and injects them. Don't add a DI framework without an ADR and the user's approval.

## Incremental-game domain rules
- **Numbers:** never use `float` for resources, costs, or rates. All game quantities use the project's number type, which the first economy ADR decides. Galaxy-scale growth will probably outgrow `double`'s ~1.8e308, so expect a mantissa/exponent type. All number display goes through one formatter.
- **Simulation:** deterministic and frame-rate independent.
  - Core advances via `Tick(double deltaSeconds)` or fixed steps. Views only read and interpolate.
  - There is no gameplay logic in a view's `Update`. One ticking system drives many objects, so there is no per-asteroid `Update`.
- **Time:** inject the time source (`ITimeProvider`), using UTC. Core never reads the system clock directly.
- **Offline progress:** computed by the same Core rules, in closed form where possible and in coarse steps otherwise. Clamp negative or excessive elapsed time. Caps come from the design.
- **Saves:**
  - Format: plain DTOs with an explicit `Version`, and one migration per version step. Write round-trip and migration tests.
  - Storage: write atomically (to a temp file, then replace) under `Application.persistentDataPath` and keep the last good save as a backup. Never use `PlayerPrefs` for progress.
  - References: saved content uses stable IDs, never list indices or asset names.
- **Balance data:** every number from the design lives in config (ScriptableObjects or data tables), so the designer can tune it without code. Formulas are named functions that match the design doc's names, and their tests reproduce the doc's worked examples.
- **Scale:** plan for thousands of orbiting bodies, using data-oriented updates, pooling, and instanced rendering (`Graphics.RenderMeshInstanced`). Decide the approach in an ADR when the feature arrives, and profile before optimizing further.
  - No loop over all bodies inside a loop over bodies in a tick. Find neighbours through `SpatialGrid`, and pair bodies by group (sort by host) instead of all against all.
  - Compute a value that several systems read in one step (scores, ownership, depth) once per step and cache it.
  - Measure performance on a late-game scene (a full orbit with nested moons), before and after the change, under the same conditions.
- **One path per state change:** growing, capturing, and removing a body each go through one shared helper, so evolving, splitting, revaluing, and cleaning up can't be skipped. Removing anything also cleans up everything that refers to it (hosts, counts, values).

## Testing
- Use the Unity Test Framework.
  - Core logic gets EditMode tests. Write them first for formulas and rules.
  - Use PlayMode tests for wiring and integration that matters.
- Name tests `Method_Condition_ExpectedResult` and structure them Arrange-Act-Assert. No test depends on another test or on real time.
- Every bug fix starts with a failing regression test. This includes bugs found in a self-review: run the test against the unfixed code and see it fail before you fix it.
- A test that reads bodies after a tick finds them by what they are (phase, host), not by an index that a removal may have reused.
- How to run them is in `unity-editor.md`.

## Technical docs (yours)
- **`Docs/Architecture.md`:** a living overview of the systems, assemblies, and data flow. Update it whenever they change.
- **`Docs/ADR/NNNN-title.md`:** one per significant decision, such as a new system, assembly, package, number type, save format, UI framework, or rendering approach. Start from `0000-template.md`. Never rewrite an accepted ADR. Supersede it with a new one.
- **`Docs/DesignQuestions.md`:** open design questions and their status. The designer answers them in the vault.
