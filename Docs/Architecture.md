# Architecture

How the code is put together, and where to change what. The rules behind it are in `.claude/rules/architecture.md`. The reasons for the bigger choices are in `Docs/ADR/`.

## The loop

```
Main menu ──> Save slots ──> Run ──> Results ──> Skill tree ──> Run ...
    ^   (the game plays itself behind it)  |          |
    └──────────────────────────────────────┴──────────┘         Ending (first win)
```

A run is one simulation from a lone asteroid until the clock runs out. Stardust and elements earned in it are spent in the skill tree, which makes the next run reach further. Reaching the last stage and gathering enough bodies wins the game.

## Assemblies

| Assembly | Folder | Holds | References |
|---|---|---|---|
| `IncrementalGalaxy.Core` | `Scripts/Core` | The rules: simulation, economy, skill tree, saves, settings, formatting. No engine references. | nothing |
| `IncrementalGalaxy.Runtime` | `Scripts/Runtime` | Unity side: config assets, input, rendering, UI, the game flow, the composition root. | Core |
| `IncrementalGalaxy.Editor` | `Scripts/Editor` | Content and scene builders, the balance simulator, test tools. | Core, Runtime |
| `IncrementalGalaxy.Tests.EditMode` | `Tests/EditMode` | Tests. | Core, Runtime |

## Core

| Area | Types | Notes |
|---|---|---|
| Definitions | `GameDefinition`, `StageDef`, `BodyTypeDef`, `SkillNodeDef`, `SimTuning`, `DefinitionValidator` | Plain data the rules run on. Built from config assets at start-up. |
| Simulation | `RunSimulation`, `SimContext`, `BodyStore`, the `Systems` | One run. Fixed 60 Hz step, seeded random, no engine calls. See ADR 0002. Moons of moons: ADR 0006. Physical orbits, pressure, tethers and merging: ADR 0007. Tether, spiral arms, nested systems, splitting and the galaxy count: ADR 0008. The body ladder (evolving bodies), re-parenting (`HierarchySystem`), `SystemShaping` and the `SpatialGrid` for neighbour searches: ADR 0009. |
| Events | `SimEvents` and its structs | What happened this step. Views read the lists once a frame, then clear them. |
| Stats | `StatBlock`, `ResolvedStats`, `FeatureSet` | (base + added) x multipliers. Skill nodes and stage traits are modifiers. |
| Progression | `SkillTreeState`, `CostFormula`, `Wallet` | What the player owns and what the next level costs. |
| Session | `GameSession`, `Profile`, `RunOutcome` | Starts a run with the tree applied, and banks its result. |
| Persistence | `SaveService`, `SaveData`, `SaveMapper`, `SaveMigrator` | Three slots, versioned, with a backup and a restorable delete. See ADR 0005. |
| Settings | `SettingsService`, `SettingsData` | One settings file shared by all slots. |
| Formatting | `NumberFormatter`, `MassFormatter`, `TimeFormatter` | The only places a number becomes text. |

A simulation step runs the systems in this order: player movement, free bodies and gravity, orbit physics (gravity, pressure, orbit keeping, falling in and escaping), foraging (rivals and bigger bodies turn toward food, eat, catch moons, and lose moons the player out-pulls), collisions between bigger bodies, contacts (absorb, capture, bounce, hit), moons catching moons of their own, moon collisions (merging, breaking apart, being taken), shockwave, income, growth and evolution, spawning. The player's radius is always 1: growing shrinks everything else.

## Runtime

| Area | Types | Notes |
|---|---|---|
| Bootstrap | `GameBootstrap` | The scene's composition root. Builds every service, presenter and screen once, in `Start`, and forwards frame and lifetime messages to `GameFlow`. |
| App | `GameFlow` | Which screen is showing and what each button, pause and back does there. Steps the run. The flow between runs is results, then the hub, then the skill tree or the next run. |
| | `HudPresenter`, `TreePresenter`, `SettingsPresenter`, `TutorialPresenter` | Push Core state into passive views and turn view events into Core calls. `TutorialPresenter` queues a card for each unlock, and `GameFlow` holds the run while one shows. |
| | `PlayerProfiles`, `SettingsApplier`, `ControlHints`, `RunSummary`, `HubSummary` | Save slots with autosave, applying settings to the engine, key names for prompts, results text, hub text. |
| UI | `ScreenView` and its subclasses, `GameUi`, `Ui` | UI Toolkit views built in C#, styled by `UI/Game.uss`. See ADR 0004. |
| Input | `InputReader`, `KeyBindings`, `BindingSlot` | Input System actions to a `PlayerIntent`, and interactive rebinding. |
| Run | `RunController` | Steps the simulation at a fixed rate whatever the frame rate. |
| Rendering | `BodyRenderer`, `BackdropRenderer`, `CameraRig`, `BurstEffects`, `WorldPresenter` | Draws the run and turns its events into feedback. See ADR 0003. |
| Config | `GameConfig`, `StageConfig`, `BodyTypeConfig`, `SkillTreeConfig`, `SimTuningConfig` | ScriptableObjects holding every tunable number. |
| Persistence | `FileSaveStorage`, `JsonSaveSerializer` | Files under `Application.persistentDataPath/Saves`. |

Data flows one way each frame: `InputReader` makes a `PlayerIntent`, `RunController` steps the `RunSimulation` with it, `WorldPresenter` and `HudPresenter` read the state and the step's events, and `GameFlow` clears the events.

Nothing looks anything up. Every reference is a serialized field on a prefab or is passed in by `GameBootstrap`. A test scans the code for `GetComponent`, `Find`, `Camera.main`, `Resources.Load` and UI queries by name.

## Content and scene are generated

Config assets, prefabs and the scene are built from code, so they can be rebuilt at any time and never need hand edits.

| Menu (Incremental Galaxy / ...) | Does |
|---|---|
| Content / Rebuild Placeholder Content | Writes the stage, body, skill tree and tuning assets from `PlaceholderContent`. |
| Build / Rebuild Scene And Prefabs | Writes the prefabs, materials, input actions, UI panel settings and `Scenes/Game.unity`. |
| Balance / Simulate Playthroughs | Plays whole playthroughs headless and writes `Logs/balance.txt`. |
| Tests / Run EditMode Tests | Runs the tests and writes `Logs/test-results.txt`. |

Rebuilding content overwrites edits made on the config assets. Until the design lives in the vault, change `PlaceholderContent` instead.

## Checking the game without playing it

- `PlaythroughSimulator` (Editor/Balance) plays every run with Core's `AutoPilot` and buys upgrades between runs. Use it for pacing.
- `PlayDriver` (Editor/Testing) feeds scripted mouse, keyboard and controller input to the game in play mode through the Input System, and writes what is on screen to `Logs/play-driver.txt`. Use it for flow and UI.

## Not built yet

- Sound. No audio files exist, and none may be generated. The volume settings are stored and the master volume is applied.
- PlayMode tests. The flow is covered by `PlayDriver` scripts run by hand, not by an automated test.
- Offline progress. The design has no idle income yet.
