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
| Definitions | `GameDefinition`, `StageDef`, `OrbitRegime`, `BodyTypeDef`, `SkillNodeDef`, `SimTuning`, `LessonTuning`, `DefinitionValidator` | Plain data the rules run on. Built from config assets at start-up. Each stage carries its own `OrbitRegime`: how its system is laid out and moves (ADR 0012). `LessonTuning` holds when the game explains its rules: how long a line stays up, how much quiet follows it, and how close or how late a thing has to be. |
| Simulation | `RunSimulation`, `SimContext`, `BodyStore`, the `Systems` | One run. Fixed 60 Hz step, seeded random, no engine calls. See ADR 0002. Merging: ADR 0007. Nested systems, splitting and the galaxy count: ADR 0008. The body ladder (evolving bodies), adopting moons (`HierarchySystem`), `SystemShaping` and the `SpatialGrid` for neighbour searches: ADR 0009. |
| Orbits | `KeplerOrbit`, `OrbitShape`, `OrbitMotionSystem`, `OrbitLanes`, `OrbitRings` | Every body in a system holds an exact Kepler ellipse, which moves it. Steering kicks the ellipses, and they settle back into lanes. See ADR 0010. A system keeps its size as the player grows: ADR 0011. The stage's `OrbitRegime` sets the lanes, the reach and the shape orbits rest in (circles, ellipses on a shared axis, or ovals that wind into spiral arms), and `OrbitShape` is that shape at one moment: ADR 0012. To move a body in a system, change its orbit or call `OrbitRings.Seat`. Never write its position. To add a body to the player's system, ask `OrbitRings.CanTake` first: a body only joins a system it fits into. To give one of the player's bodies a free body as its moon, ask `OrbitRings.CanCatchMoon`, then call `OrbitRings.CatchMoon`. To move a body that is already in the system under another, ask `OrbitRings.HasRoomForMoon` and `OrbitRings.CanNestUnder`, then call `OrbitRings.Attach`, the one place a body becomes a moon. A body of the player's that changes size tells the lanes (`OrbitLanes.NoteResized`), so the room they hold for it stays true for the rest of the step. Indices kept from one step to the next are checked against `BodyStore.Sweeps`, because a sweep moves bodies down. |
| Danger | `MoonTheft`, `BodyStore.Lost` | What a rival or a bigger body does to one of the player's bodies it touches: it is rammed, or it takes the body as a moon of its own, or the body passes it by. Nothing is destroyed. A taken body carries a mark (`Lost`) while a thief holds it and for a while once it flies free. A marked body keeps its size as the player grows (`MoonTheft.CarriesAMark`, read by `GrowthSystem`), is nobody else's food, and is passed by the player's own bodies. Taking a body and winning it back are one contest, `MoonTheft.PlayerOutpulls`. A freed body that reaches the player is given a place again by `ContactSystem.TryTakeBack`: in the orbit, or as a moon of the nearest body that can hold it. The mark only runs down while the body flies free, and comes off in one place, `MoonTheft.WelcomeReturned`, at the end of every step, for any body that is the player's again. Pulling a moon out of another body's orbit goes through `MoonTheft.SetFree`, and taking one of the player's bodies out of its system through `OrbitRings.Leave`. See ADR 0013. |
| Impacts | `ImpactModel`, `Fragments`, `ShatterEvent` | What a collision breaks off, and what leaves. One rule, `ImpactModel.BrokenMass`, gives the mass an impact breaks off its target, from the two masses, the speed they met at and one toughness, `SimTuning.ImpactShatterSpeed`. The player striking a rival, a body of the player's ramming one and two bigger bodies colliding all ask it. `Fragments` is the one place pieces are made: a falling series of sizes, the smaller the faster, none too big to absorb, flying out to both sides across the hit. Every break adds a `ShatterEvent`, which says whether it was an impact, a blast or a split, how fast the two met and how much broke off. See ADR 0014. |
| View | `ViewFraming` | How much of space the player sees. The camera, the spawning and the feel probe all read it. See ADR 0011. |
| Events | `SimEvents` and its structs | What happened this step. Views read the lists once a frame, then clear them. |
| Stats | `StatBlock`, `ResolvedStats`, `FeatureSet` | (base + added) x multipliers. Skill nodes and stage traits are modifiers. |
| Progression | `SkillTreeState`, `CostFormula`, `Wallet`, `SkillPreview` | What the player owns and what the next level costs. `SkillPreview.NextLevel` gives every stat the next level of a node would move, as a run starts with it now and as it would then, so the tree can show numbers before and after. The tree is a web (ADR 0015): a node opens with any one of the nodes it hangs from, a bridge (`NeedsEveryParent`) with all of them, and a resonance (`ScalesWith`) applies each of its levels once for every level owned in another branch. `SkillTreeState.GetStatus` and `ApplyTo` are the only places that know those rules. |
| Session | `GameSession`, `Profile`, `RunOutcome` | Starts a run with the tree applied, and banks its result. |
| Lessons | `Lesson`, `Lessons`, `RunTutor`, `Profile.Learn` | What the game explains, and when (ADR 0016). A `Lesson` has a stable id, a prompt of eight words or fewer for the moment it first matters, and a longer text for the guide. `Lessons` is the list. The `Profile` remembers which ones a save has been taught, and each is taught once. `RunTutor`, one for each run, is asked every frame for the lesson to show now: one whose subject is on screen right now, never while the last line is still being read, with quiet between two lines about how the game works, and none when the run is about to end. To add a lesson, add it to `Lessons` and, if a run teaches it, give `RunTutor` its condition and its place in the order. Never rename an id. |
| Persistence | `SaveService`, `SaveData`, `SaveMapper`, `SaveMigrator`, `LessonsMigration` | Three slots, versioned, with a backup and a restorable delete. See ADR 0005. The format is at version 2, which added the lessons a save has been taught. `LessonsMigration` upgrades a version 1 file, and every later change of format gets a migration of its own and a test that holds a file as the old version wrote it. |
| Settings | `SettingsService`, `SettingsData` | One settings file shared by all slots. |
| Formatting | `NumberFormatter`, `MassFormatter`, `TimeFormatter`, `StatFormatter` | The only places a number becomes text. `StatFormatter` names every stat in the player's words and writes its value with its unit. A stat added to `StatId` needs an entry there, and a test fails without one. |

A simulation step runs the systems in this order:
1. player movement;
2. free bodies and gravity;
3. orbit motion (lanes, kicks from the player's steering, rounding off, advancing every orbit, falling in);
4. foraging (rivals and bigger bodies turn toward food, eat, catch moons, and lose moons the player out-pulls, which is also how a taken body is won back);
5. collisions between bigger bodies;
6. contacts (absorb, capture, bounce, hit);
7. moons catching moons of their own, and bodies adopting smaller neighbours;
8. collisions of the player's bodies (merging, splitting, ramming a rival, being taken);
9. shockwave (breaks rivals, shoves bigger bodies and shakes loose what they took);
10. income from the orbit;
11. growth (what was absorbed feeds in at the feeding rate), evolution and the win check;
12. spawning;
13. taking the mark off every taken body that is the player's again.

The player's radius is always 1: growing shrinks everything else, except the player's own system, which keeps its size.

## Runtime

| Area | Types | Notes |
|---|---|---|
| Bootstrap | `GameBootstrap` | The scene's composition root. Builds every service, presenter and screen once, in `Start`, and forwards frame and lifetime messages to `GameFlow`. |
| App | `GameFlow` | Which screen is showing and what each button, pause and back does there. Steps the run. The flow between runs is results, then the hub, then the skill tree or the next run. |
| | `HudPresenter`, `TreePresenter`, `SettingsPresenter`, `TutorialPresenter` | Push Core state into passive views and turn view events into Core calls. `TutorialPresenter` queues a card for each unlock, and `GameFlow` holds the run while one shows. `TreePresenter` builds a `SkillNodeDetail` for the node under the pointer: its effect, the numbers before and after the next level, how it is used in a run with the player's own keys, its price or what unlocks it, and where it leads. The view's `SkillDetailCard` only lays that out. |
| | `PlayerProfiles`, `SettingsApplier`, `ControlHints`, `RunSummary`, `HubSummary` | Save slots with autosave, applying settings to the engine, key names for prompts, results text, hub text. |
| | `GuidePresenter`, and the lessons in `HudPresenter`, `GameFlow` and `TutorialCards` | How lessons reach the screen (ADR 0016). `HudPresenter` asks the run's `RunTutor` each frame and shows the prompt it returns. It has no rules of its own. Two lessons are taught where the game already stops, and `GameFlow` marks them: what elements are for, on the card for a new stage, which `TutorialCards` ends with that lesson's line, and the skill tree, as a line on the first results screen. `GuidePresenter` fills the guide for a profile, with the player's own keys. `GameFlow` opens the guide over the pause menu or the hub and gives the screen back when it closes. |
| UI | `ScreenView` and its subclasses, `GameUi`, `Ui` | UI Toolkit views built in C#, styled by `UI/Game.uss`. See ADR 0004. |
| | `GuideView`, `GuideEntry` | "How It Works": every lesson in a scrolling list, one a save has not met yet as a closed line. Its rows take focus, and the list follows the focus, so a controller can read all of it. |
| | `SkillTreeView`, `SkillEdgeLayer`, `SkillNodeElement`, `SkillDetailCard` | The skill tree as a chart of orbits, drawn with the vector painter. `SkillEdgeLayer` draws a faint circle for every tier, the lines between nodes (along the ring when both are on one), a glow under owned lines and a dotted curve from each resonance to the branch it counts. `SkillNodeElement` draws a ring that fills with the node's levels and a halo on what can be bought. Every colour comes from the style sheet. Node positions come from the tree data: a side node sits on its tier's circle. |
| Input | `InputReader`, `KeyBindings`, `BindingSlot` | Input System actions to a `PlayerIntent`, and interactive rebinding. |
| Run | `RunController` | Steps the simulation at a fixed rate whatever the frame rate. |
| Rendering | `BodyRenderer`, `BackdropRenderer`, `CameraRig`, `BurstEffects`, `PulseEffects`, `WorldPresenter` | Draws the run and turns its events into feedback. See ADR 0003. `BodyRenderer` is told the size of the view, and draws what makes danger readable: where each bigger body is heading, a glow on the edge of the screen where one will come in, and a ring on every body taken from the player (ADR 0013). `BurstEffects` sprays particles, in the colour the bodies show. `PulseEffects` holds the rings and flashes that grow and fade, and `BodyRenderer` draws them. |
| | `ImpactEffects`, `ImpactStyles`, `ImpactDose` | What a break looks and feels like (ADR 0014). `ImpactEffects` draws each `ShatterEvent`: an impact from how hard it was, how much it broke off and what was hit, a blast as a spray, a split as a soft parting. `ImpactStyles` is the table of looks, one for each kind of body, found from the body's `BodyLook`. `ImpactDose` says how hard a break shakes the camera, which falls with distance and is nothing out of view, and whether the game holds still for it, which it only does for the player's own impact. |
| Config | `GameConfig`, `StageConfig`, `BodyTypeConfig`, `SkillTreeConfig`, `SimTuningConfig` | ScriptableObjects holding every tunable number. `GameConfig` holds the `LessonTuning` itself. |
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
| Balance / Probe Orbit Feel | Flies a fixed routine at four points in the game and writes how the orbit behaved to `Logs/feel.txt`. |
| Balance / Time The Simulation | Times every part of a simulation step, for a new player and with the whole tree, and writes `Logs/timing.txt`. |
| Tests / Run EditMode Tests | Runs the tests and writes `Logs/test-results.txt`. |

Rebuilding content overwrites edits made on the config assets. Until the design lives in the vault, change `PlaceholderContent` instead.

## Checking the game without playing it

- `PlaythroughSimulator` (Editor/Balance) plays every run with Core's `AutoPilot` and buys upgrades between runs. Use it for pacing. Every finished run is added to `Logs/balance-progress.txt` as it ends, and a playthrough whose runs stop buying anything is stopped as stalled. Its pilot keeps clear of rivals, so it says nothing about what ramming is worth. `new AutoPilot(ramsRivals: true)` charges them, for measuring that.
- `StepTimer` (Editor/Balance) times the parts of a step through `IStepProfiler`, which a run takes when it is started. The whole-tree run it times is the heaviest scene the game has. Use it before and after any change that could cost time in a step.
- `FeelProbe` (Editor/Balance) flies a run through rest, cruise, weave and circle, and measures the orbit in each: bodies owned, gained, lost, taken and won back, its reach against the view, how round and how evenly spread the orbits are. A second pass compares a careful pilot with a careless one. Use it before and after any change to orbits, the camera or danger. The numbers it has to hit are in `Docs/Prototype/Playtest-2026-11-17.md`.
- `PlayDriver` (Editor/Testing) feeds scripted mouse, keyboard and controller input to the game in play mode through the Input System, and writes what is on screen to `Logs/play-driver.txt`. Use it for flow and UI. While the editor is behind other windows the Input System drops mouse events, so a click is sent to its element as a submit, and the log says so. `auto:on` lets the autopilot fly the run, `auto:careless` one that steers round nothing, to see what danger does, and `auto:ram` one that charges rivals. `stage:4,60` waits for the player to reach a stage and `until:4,5` for something to break, so that a `shot` catches it. The driver can't reach into the simulation, so a caller hands it steps of its own: the tests' `Staging.Steps()` adds `hit:radius,speed,distance`, which sends a rival at the player. An impact staged that way is a real one, in view, and is how the impact effects were checked.

## Not built yet

- Sound. No audio files exist, and none may be generated. The volume settings are stored and the master volume is applied.
- PlayMode tests. The flow is covered by `PlayDriver` scripts run by hand, not by an automated test.
- Offline progress. The design has no idle income yet.
