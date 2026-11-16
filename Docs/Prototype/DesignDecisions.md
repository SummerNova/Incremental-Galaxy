# Prototype design decisions

Placeholder design, made while the designer had delegated it for the first playable build (15-16 November 2026). Nothing here is final. The design vault is the source of truth the moment it covers a topic, and none of this goes into the vault.

Every decision names its evidence in [Evidence.md](Evidence.md). "Convention" marks a choice with no evidence for or against, which was made the usual way. Section 11 lists the ideas the evidence overturned.

## 1. Run structure

| Decision | Evidence |
|---|---|
| A run is timed: 60 seconds at first, never more than 300. | C1: short timed rounds with a spend screen are the proven shape. A 10-15 s opening reads as an automatic loss, and 5 minutes is the long edge. |
| Every run starts as a lone asteroid. Early stages shrink to seconds as the player gets stronger. | C10: restarting is what makes power growth felt, but only if early stages do not stay slow. Simulated: with most of the tree bought, the first five stages take 12 seconds. |
| Evolving adds seconds to the clock. The amount is fixed per evolution and the run is capped. | C2: time extension works as a reward when it is deterministic and capped. Chance-based and uncapped versions are criticised. |
| A run can't be lost. The player keeps everything, including when they end it early or quit. | C3: keeping the haul is preferred, and fits a cozy game. |
| A new player goes straight into a run. The skill tree first appears after it. | C11: teach by doing. |

## 2. Size and danger

| Decision | Evidence |
|---|---|
| Smaller bodies are food, bigger ones are dangerous. Bodies the player's own size bounce and chip. | B1: eat-smaller, fear-larger is the genre norm. Katamari adds the bounce band. |
| A bigger body costs seconds, not the run. The run ends early only if the clock empties. | C4 and B1: instant death conflicts with a cozy brief. Time as health has precedent. |
| Bigger bodies never chase. They drift, and they are marked with a red outline. | B3: pursuit by every larger body is the top complaint about the closest reference. Danger must be readable. |
| Yesterday's danger becomes food: the player is always radius 1 and the world shrinks around it. | B2: hazards turning into pickups is the payoff of the genre. |
| After a hit or an evolution the player is briefly safe. | B3: attacks need to be fair. Convention for the durations. |

## 3. Orbit is currency

| Decision | Evidence |
|---|---|
| Bodies of the right size that come close are captured into orbit by themselves, with no button. | B6: automatic capture, with one complaint found against a capture key. |
| Orbits are fixed rings, not simulated gravity. | B6: fixed orbits are the stable, readable choice in comparable games. |
| Each orbiting body pays stardust every second. A full orbit swaps its weakest body for a clearly better one. | Designer's brief (orbiting is how currency is collected). The swap rule came from play: without it, early captures shrank to specks and income stalled. |
| The player earns extra while holding a band around a bigger body. The band starts outside the contact distance, and pays more the closer in. | B7: near-miss rewards work, but the earning band must sit outside the kill radius. |
| That extra is a share of the player's own orbit income, plus a small amount of its own. | B7 says risk must pay. As a flat amount it dwarfed the orbit early (405 a second against a handful, in the first play check) and then fell under 1% of income late in the simulator. As a share it stays between 3% and 17% for an autopilot that is not even seeking it. |

## 4. Growth and stages

| Decision | Evidence |
|---|---|
| Eight stages: asteroid, dwarf planet, rocky planet, gas giant, star, neutron star, black hole, supermassive black hole. | B11: each threshold is a real one. Names and order are the designer's brief. |
| Mass is area, so radius grows with the square root of mass. | B1: the same rule as the reference implementation of Agar.io. |
| Inside a stage the player visibly swells on screen. Each evolution releases that in one camera pull-back. | B9: no reference keeps the player a constant size, and a size-locked zoom hides growth. |
| Each stage takes three times more matter to grow through than the one before. | C8 and C10: costs grow exponentially and upgrades buy them back. See section 6 for how the number was chosen. |
| The first time a stage is ever reached it awards elements ("new materials"). Repeats pay stardust and time only. | C5 and C6: a scarce milestone currency is better supported when granted once. Paying it every run produced replay-for-currency complaints. |

## 5. Skill tree

| Decision | Evidence |
|---|---|
| 46 nodes and 159 levels in six branches around a root. | C9: 40-70 nodes and 150-300 levels fit a 1-3 hour game. |
| Most nodes have several levels and cost stardust. Ten milestone nodes cost elements and are bought once. | C5 and C7: the same mix as Nodebuster's 64 multi-level and 24 one-time upgrades. |
| Elements: 16 can ever be earned and the milestones cost 15 in all. No milestone needs another milestone's reward. | C5: a scarce currency needs a guaranteed supply above its total cost, with nothing circular. A test checks both. |
| Prices overlap across branches, so every shopping trip offers at least two different purchases. | C7: a branch layout with one affordable path is the most repeated complaint found. A test checks every price band. |
| The whole tree's shape shows from the start. A node one step beyond reach shows its details, and nodes further out are silhouettes. | C7: an unfolding tree is praised, while fully hidden nodes block planning. No evidence was found on silhouettes themselves. |
| A level costs 1.55 to 2.5 times the one before. | C8: modest per-level growth, with the steeper end kept to economy nodes. |

## 6. Pacing

The numbers below came from the playthrough simulator (Incremental Galaxy / Balance / Simulate Playthroughs), which plays the whole game with an autopilot and a shopper that buys the cheapest thing it can.

| Setting | Value | What the simulator showed |
|---|---|---|
| First balance pass | none of the settings below | A win in 2 runs and 3 minutes. |
| Growth cost per stage | x3 | Without it, any upgraded player crossed all stages in one run. |
| Income per stage | x3 | Income as a power of mass (x8 per stage) outran every price by mid-game. |
| Stardust price scale | x50 | The first run buys 5 levels. At x20 it bought 11, and by run 5 the tree was done. |
| Price stretch per ring | x2 | Without it the last three stages fell in three runs. |
| Bodies to gather in the last stage | 300 | At 60 the final goal took 3 seconds. |

Result: a win in 15 to 16 runs and about 40 minutes of simulated play, with 97% of the tree bought. Stages are first reached in runs 1, 2, 7, 10, 12 and 14. A person will be slower than the autopilot, so expect about an hour.

That is the short edge of the genre (C9: "too short" is the top complaint at 2.5-4 hours, and refunds apply under two). It is deliberate for a first build whose job is to show the whole loop in one sitting. The three dials in section 12 lengthen it.

## 7. Controls and abilities

| Decision | Evidence |
|---|---|
| Move with WASD or the left stick. Aim with the mouse or the right stick. | B8: the twin-stick layout is documented convention. |
| Movement is direct, with no drifting or momentum to fight. | B4: awkward thrust controls are the top complaint about the inertia-based reference. |
| Dash, Gravity Surge and Shockwave are unlocked in the tree with elements. | Designer's brief (milestone abilities). B5 supports an aimed pull for satisfaction. |
| The dash gives no protection from bigger bodies. | B8: no reference has an invulnerable dash, and one would undercut the size rule. |
| A controller works without changing a setting. Whichever device was used last decides the prompts. | A3: players must not need a setting to enable a controller, and prompts must match the device. |

## 8. Screens and feedback

| Decision | Evidence |
|---|---|
| Main menu with Continue first whenever a save exists, and a Quit button. | A12. |
| Lasting HUD at the screen edges. Short-lived messages near the middle. | A8: a centred HUD "gets in the way", while temporary information belongs near the player's eye line. |
| Results screen: numbers count up in 0.7 s, the first press only finishes the count, and the next leaves. | A11 and A7: fast, skippable, with separate presses. |
| No tutorial screen. Each rule gets one line of eight words or fewer the first time it matters, for a player's first three runs. | C11. The danger rule and the second currency each get their line. |
| Screen transitions take 180 ms and never block input. | A7. |
| Feedback is moderate: short freezes on big hits, shake that scales with the event, bursts on absorbing. | A1: no juice and extreme juice both test worse than a medium dose. |
| Skill tree focus moves to the nearest node at any angle. | A5: four-way snapping on a graph is a named complaint. |
| The game has an ending screen, and the player can keep playing after it. | C12. |

## 9. Settings, saves and comfort

| Decision | Evidence |
|---|---|
| Separate master, music and effects volume. | A3. The build has no sound yet, and the screen says so. |
| Every action can be rebound, for keyboard and mouse and for controller. | A3: remapping is one of the best-value accessibility features. |
| A rebind that collides with another control swaps the two. | Convention. It can never leave a control without a binding. |
| Screen shake is an amount from 0 to 100%, not a switch. Reduced motion stills the background and makes the camera jump instead of glide. | A2. |
| Floating numbers can be turned off. | A9. |
| Short number names (K, M, B, T) up to a point, scientific beyond it, and an option for scientific throughout. | A6. |
| Pause on losing focus is an option, on by default, and only during a run. | A10: the default is unsettled, and auto-pause is defensible only during play. |
| Fullscreen, VSync and reset to defaults. | Convention (A3 found no guideline). |
| Three save slots. | A4: weak evidence, one request found. |
| Progress saves itself after every purchase and run. Each save keeps a backup. | A4: lost saves are a recurring complaint. |
| Deleting a save asks first, and the deleted save can be restored. | A4: a confirmation alone did not stop losses. |

## 10. Astrophysics as flavour

Stage names, the order of the thresholds, the materials (silicates, iron, hydrogen, helium, gold, exotic and dark matter) and the mass shown on the HUD follow B11. The HUD mass maps the player's progress through a stage onto that stage's real range in kilograms, Moons, Earths, Jupiters and Suns. None of it drives the rules.

## 11. What the evidence changed

- The dash started as an invulnerable dodge. B8 removed the invulnerability.
- Bigger bodies ended the run on contact. C4 changed that to a time cost.
- Elements were paid on every evolution. C6 made them first-time-only.
- The slingshot band reached the surface of the bigger body. B7 moved it clear of the contact distance.
- The camera kept the player a constant size. B9 replaced that with swelling and a pull-back.
- Runs could be extended without limit. C2 capped them.

## 12. Dials for the designer

All in `Assets/_Project/Scripts/Editor/Content/PlaceholderContent.cs`, then Incremental Galaxy / Content / Rebuild Placeholder Content. The same values can be edited on the assets under `Assets/_Project/Config/`, but a rebuild overwrites those.

| Dial | Effect |
|---|---|
| `GrowthCostPerStage` | How much harder each stage is. The main control on the length of the game. |
| `StardustCostScale` | How many levels one run buys. |
| `RingCostStretch` | How much dearer each ring of the tree is. Slows the late game. |
| `IncomePerStage` (in `SimTuning`) | How fast income climbs. |
| `GalaxyTarget` on the last stage | How long the final goal takes. |

Run the simulator after any change. It takes about a minute.
