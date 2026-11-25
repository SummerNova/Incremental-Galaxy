---
team: Solstice Studios
release date: N/A
version: N/A
status: Drafting
tags:
  - design
---

> [!note] From the first playable build (Nov 2026)
> This page describes what the prototype does, so it can be changed from here. Every visual is a placeholder drawn by shaders, and there's no sound yet.

# Goal Overview

## Desired Feel

cozy sci-fi. calm space, with every hit and every capture landing with a pop.
- the screen filling up with your orbit is the reward, so nothing should cover the middle.
- feedback should be strong but never too much. a medium dose, with a way to turn it down.
- every screen should work with a mouse, a keyboard alone, or a controller.

Why the medium dose: a study of 3,018 players found both no juice and extreme juice worse than a medium amount, and players of A Game About Feeding A Black Hole asked to turn off its constant shake.

# Mechanics Definition

## Primary Mechanics

### Game Feel

| Event                | Feedback                                                             |
| -------------------- | -------------------------------------------------------------------- |
| Absorb               | a small burst in the body's colour. a light shake for big ones       |
| Capture              | a ring pulse in the stage colour as it snaps into orbit              |
| Rival shatters       | a cone of fragments, a shake, a 0.03 s freeze                        |
| Hit by a bigger body | red ring, red burst, strong shake, 0.08 s freeze, "-8s" floating up  |
| Evolve               | three rings, a big burst, a strong shake, a 0.1 s freeze, the banner |
| Dash                 | a trail of particles behind the player                               |
| Surge                | a cone of pull drawn in front of the player                          |
| Shockwave            | a white ring plus a coloured ring, and a strong shake                |
| Income               | "+12" numbers rising next to the player, at most two a second        |
| Time gained          | "+3s" in cyan                                                        |

- Freezes are a few frames at most. Shake is in proportion to the event.
- Floating numbers can be turned off.

### Camera

- Follows the player with a little lag, so speed reads without feeling loose.
- **Swell and pull-back:** within a stage, a quarter of the player's growth shows as the body getting bigger on screen. The rest becomes zooming out. At each evolution the camera glides out in one move to catch up.
- **Stars behind everything** shrink as the view widens, fade out, and come back as new layers, so the sky never runs out however big you get. The nebula behind takes the stage's colour.

Why: Itay Keren's camera talk (avoid sudden speed changes), and no reference game kept the player one size on screen.

### Screens

The flow:

```
Main Menu -> Save Slots -> Run -> Results -> Skill Tree -> Run ...
                                      \-> Ending (first win)
```

#### Main Menu
- **Continue** first whenever a save exists, showing which save and how far it got.
- Then Save Slots, Settings and Quit.
- The game plays itself behind the menu, so the first thing a player sees is the game.

Why: Steve Bromley (players start once and continue many times), and Nodebuster players asked for an exit button.

#### HUD
- **Top middle:** the clock (it goes red and grows under 10 seconds), the stage name, the stage bar, and the real mass.
- **Top left:** stardust and income per second ("+405/s slingshot").
- **Top right:** orbit slots used ("3/5") and elements found this run.
- **Bottom middle:** the teaching line, and the abilities with their keys and a cooldown fill.
- **Under the clock:** the evolution banner, for about 3 seconds.
- The middle stays clear.

Why: Drifter Star's players disliked its big HUD card in the middle, while short-lived warnings belong near where the player is looking.

#### Results
- The title says how it ended: Time's Up, Run Ended, Out of Time.
- Stardust earned, elements, bodies absorbed and captured, rivals shattered, time in space.
- A line for every stage reached for the first time: "New stage: Dwarf Planet. Discovered Silicates. +1 element".
- Numbers count up in 0.7 seconds. The first press only finishes the count, the next one leaves.
- Buttons: **Skill Tree** (default) and **Run Again**.

Why: a results screen every few minutes gets old fast, so it has to be quick and skippable.

#### Skill Tree
- Stardust and elements at the top, with Menu and **Launch Run**.
- The tree in the middle. Drag to pan, wheel to zoom.
- A detail box bottom left: what the node does, its level, its price, and how much more you need, or what unlocks it.
- Gold border = you can afford it. Green = owned. Red = needs a stage you haven't reached.
- Buying pops the node. A node you can't buy gives a small shake.
- **Controller:** focus jumps to the nearest node in the direction you press, at any angle, and the view glides to it.

Why: A Game About Feeding A Black Hole only moved in four directions on a controller, which made diagonal upgrades "very annoying".

#### Pause
- Resume, Settings, End Run (keeps what it earned), Main Menu.
- The game pauses itself when the window loses focus (a setting).

Why: "add a genuine pause" was the top complaint about Space Rock Breaker.

#### Ending
- "A Galaxy Is Born", with runs played, time played, stardust gathered and final mass.
- Keep Playing or Main Menu.

## Additional Features

### Settings

| Section | Options |
|---|---|
| Sound | master, music and effects volume (in 10% steps) |
| Display | fullscreen, VSync |
| Comfort | screen shake (0 - 100%), reduced motion, floating numbers, number format (12.3K or 1.23e4), pause when the window loses focus |
| Controls | every key and button can be rebound, for keyboard and mouse and for controller |

- Every change applies and saves at once. There's no Apply button.
- **Reduced motion** stills the background and makes the camera jump instead of glide.
- **Rebinding** a key that's already used swaps the two, so nothing is ever left unbound. Escape cancels (Start on a controller).
- Reset Controls and Reset Settings each ask first.

Why: Game Accessibility Guidelines and Xbox guidelines ask for separate volumes, remapping and a shake amount. Space Rock Breaker added a hide-numbers option the day after players asked.

### Saves
- **Three slots**, each with its furthest stage, runs, play time and last played date.
- Saves itself after every purchase and every run. Quitting mid-run keeps the run.
- Every save keeps a backup of the one before.
- **Delete** asks first, and the deleted save can still be restored from its slot.

Why: in The Gnorp Apologue a confirmation alone didn't stop players deleting their saves, so it added a recover option.

### Numbers
- 532, 12.3K, 4.56M, 7.89B, 1.23T, then 1.23e15. Or scientific from 1,000 with the setting.
- Never shows more than you have (rounds down).

### Art & Audio
- **Art:** every body, the background and the markers are drawn by shaders as placeholders. Colours and the UI look are placeholders too.
- **Audio:** none yet. Music and sounds for absorb, capture, evolve, hit, abilities and the UI are all missing.

# Open Questions

- What is the art direction?
- What should the game sound like?
- Three save slots, or one?
