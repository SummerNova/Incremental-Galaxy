---
team: Solstice Studios
release date: N/A
version: N/A
status: Drafting
tags:
  - design
---

> [!note] From the first playable build (Nov 2026)
> This page describes what the prototype does, so it can be changed from here. Numbers are the ones in the build.

# Goal Overview

## Desired Feel

the player should feel like they are climbing a ladder of scales, where every stage makes the last one look tiny.
- every run starts as a rock again, but the early stages fly by faster each time, so the restart feels like a victory lap.
- the first time you reach a new stage should feel like a discovery: a new material, a new look, a new world around you.
- the skill tree should always offer a few things worth buying, never one forced path.

# Mechanics Definition

## Primary Mechanics

### Growth

The player is always size 1 on the inside of the game. When it absorbs mass, the world shrinks around it instead.
- Mass is area: doubling your mass grows your radius by about 41%.
- Within a stage the player **visibly swells** on screen. At each evolution the camera pulls back in one big move, and the swell resets (see [[Presentation Design#Camera]]).

Why: no reference game keeps the player the same size on screen. Agar.io's view grows slower than the cell, so the cell swells, and Katamari's designer listed losing the sense of growth as a failure.

### Stages

Eight stages. To evolve, grow to the stage's **mass factor** times the mass you entered it with.

| # | Stage | Grow to | Growth cost | Real mass | New material (elements) | What changes |
|---|---|---|---|---|---|---|
| 1 | Asteroid | x100 | 1 | up to 5e20 kg | - | A lone rock. Pull in dust to grow. |
| 2 | Dwarf Planet | x100 | 3 | up to 4 Moons | Silicates (1) | +2 orbit slots |
| 3 | Rocky Planet | x110 | 9 | up to 10 Earths | Iron (1) | pull reaches 15% further |
| 4 | Gas Giant | x120 | 27 | up to 13 Jupiters | Hydrogen (2) | pull +30%, +4 orbit slots |
| 5 | Star | x130 | 81 | up to 2 Suns | Helium (2) | orbiting bodies pay 50% more |
| 6 | Neutron Star | x140 | 243 | up to 2.3 Suns | Gold (3) | pull +50%, bigger bodies tug you 30% less |
| 7 | Black Hole | x150 | 729 | up to 1e5 Suns | Exotic Matter (3) | reach +30%, hits cost half the time |
| 8 | Supermassive Black Hole | - | 2187 | up to 4e9 Suns | Dark Matter (4) | +12 orbit slots. gather 300 bodies to win |

- **Growth cost:** each stage takes **3 times** more matter to grow through than the one before. Every absorbed body adds 1/3 as much mass as it would one stage earlier. This is what makes each stage a bigger task, and what the skill tree buys back.
- **Stage traits stack.** A Star still has everything the Dwarf Planet, Rocky Planet and Gas Giant gave it.
- **Real mass** is for show only. The HUD maps your progress through a stage onto the real range, in kg, Moons, Earths, Jupiters or Suns.

Why these stages: each threshold is a real one. Dwarf planets are heavy enough to pull themselves round, gas capture runs away at 5-10 Earth masses, fusion starts at 0.08 Suns, neutron stars sit at 1.2 - 2.3 Suns, and supermassive black holes start above 100,000 Suns.

#### Evolving Breakdown

Whenever *the player reaches the mass factor*:
1. the game freezes for a tenth of a second.
2. three rings burst out from the player in the new stage's colour, with particles and a strong shake.
3. the player changes look, and the camera pulls back.
4. a banner shows the stage name and what changed.
5. the clock gets +6 seconds, and the wallet gets 8 seconds' worth of income as stardust.
6. **the first time ever** the player reaches this stage, the banner names the new material and gives its elements.
7. the player is safe from hits for 1.6 seconds.

### Currencies

| Currency | Where it comes from | What it buys |
|---|---|---|
| **Stardust** | orbiting bodies (every second), the slingshot, evolving | most skill tree levels |
| **Elements** ("new materials") | reaching a stage for the **first time ever** | the ten milestone nodes |

- **Income per stage:** all stardust income multiplies by **3** over each stage, rising smoothly as you grow through it. It doesn't jump at the evolution.
- **Elements are scarce on purpose.** 16 can ever be earned, and the milestones cost 15 in all. No milestone needs another milestone's reward to reach.
- A run's earnings are always kept, however the run ends.

Why elements only on the first visit: Nodebuster's cores and Hades' Titan Blood work the same way, and Chef Knight's repeatable gems got "replay for gems" complaints.

### Skill Tree

One tree of **46 nodes** and **159 levels**, in six branches around a root.

- **The whole shape shows from the start.** A node one step past what you can buy shows its name and details. Anything further is a silhouette ("?").
- **Most nodes have levels** (3 - 5) and cost stardust. Each level costs 1.55 - 2.5 times the last.
- **Milestone nodes** (◆) cost elements, are bought once, and are square. Each needs a stage to have been reached.
- **Prices overlap across branches**, so every shopping trip offers at least two different things.
- **Outer rings cost more.** Each ring out costs twice as much again.

Why: 40 - 70 nodes and 150 - 300 levels fit a 1 - 3 hour game. A tree with one affordable path was the most repeated complaint in the genre (A Game About Feeding A Black Hole, Space Rock Breaker).

#### Branches

**Root**
- First Light (250): pull reaches 0.3 further.

**Gravity** (reach and pull)

| Node | Effect per level | Levels | First price |
|---|---|---|---|
| Wider Pull | +0.3 reach | 5 | 600 |
| Stronger Pull | +15% pull | 5 | 4.5K |
| Steady Course | bigger bodies pull you 10% less | 4 | 30K |
| Deep Well | +8% reach | 4 | 160K |
| Tidal Grip | absorb bodies 0.04 bigger | 3 | 2.8M |
| Crushing Gravity | +25% pull | 4 | 120M |

**Mass** (growing faster)

| Node | Effect per level | Levels | First price |
|---|---|---|---|
| Dense Core | +12% mass from absorbing | 5 | 500 |
| Accretion | +15% mass | 5 | 16K |
| Easy Evolution | each stage needs 4% less growth | 5 | 150K |
| Runaway Growth | +25% mass | 5 | 5.6M |
| Compression | each stage needs 5% less growth | 4 | 280M |
| ◆ Fusion Spark | twice the mass | 1 | 1 element, Dwarf Planet |
| ◆ Stellar Furnace | 2.5 times the mass | 1 | 2 elements, Star |
| ◆ Singularity | 3 times the mass | 1 | 3 elements, Black Hole |

**Orbit** (more slots, more stardust)

| Node | Effect per level | Levels | First price |
|---|---|---|---|
| Extra Orbit | +1 slot | 4 | 750 |
| Rich Orbits | +20% orbit income | 5 | 3.5K |
| Slingshot | +50% slingshot income | 4 | 28K |
| Heavy Moons | +25% orbit income | 3 | 80K |
| Moon Rings | +2 slots | 4 | 1M |
| Stardust Prism | +15% all stardust | 5 | 18M |
| Galactic Arms | +6 slots | 4 | 3.2B |
| ◆ Resonance | 2.5 times orbit income | 1 | 1 element, Gas Giant |
| ◆ Golden Age | 3 times all stardust | 1 | 2 elements, Neutron Star |

**Time** (a longer clock)

| Node | Effect per level | Levels | First price |
|---|---|---|---|
| Long Night | +6 s on the clock | 5 | 1K |
| Second Wind | +2 s at each evolution | 5 | 13K |
| Thick Crust | hits cost 1 s less | 4 | 26K |
| Comets | comets appear, +3 s each | 1 | 120K |
| Comet Tails | +1 s per comet | 4 | 1.3M |
| Deep Time | +15 s on the clock | 5 | 26M |
| ◆ Magnetosphere | the first hit of each run costs nothing | 1 | 1 element, Rocky Planet |

**Cosmos** (more matter, richer matter)

| Node | Effect per level | Levels | First price |
|---|---|---|---|
| Dust Clouds | +12% matter | 5 | 900 |
| Rich Veins | +4% rich matter chance | 5 | 9.5K |
| Dense Fields | +20% matter | 4 | 1M |
| Treasure Belt | +6% rich matter chance | 4 | 26M |
| Galactic Core | +30% matter | 3 | 1.2B |
| ◆ Nebula | 60% more matter | 1 | 1 element, Gas Giant |

**Abilities** (tools against danger)

| Node | Effect per level | Levels | First price |
|---|---|---|---|
| Thrusters | +6% speed | 5 | 1.3K |
| Quick Dash | dash recharges 0.5 s faster | 4 | 52K |
| Long Surge | +0.5 s of surge | 4 | 840K |
| Surge Recharge | surge recharges 1 s faster | 4 | 1.7M |
| Wide Shockwave | +1 shockwave reach | 4 | 17M |
| Shockwave Recharge | shockwave recharges 2 s faster | 4 | 26M |
| ◆ Dash | unlocks the [[Run Design#Abilities|Dash]] | 1 | 1 element, Dwarf Planet |
| ◆ Gravity Surge | unlocks the Gravity Surge | 1 | 1 element, Rocky Planet |
| ◆ Shockwave | unlocks the Shockwave | 1 | 2 elements, Gas Giant |

### Winning

- **The goal:** as a Supermassive Black Hole, gather **300 bodies** into orbit in one run. The stage bar turns into a counter.
- The first win gets its own screen ("A Galaxy Is Born") with lifetime stats.
- After it, the player can keep playing. Later wins are ordinary results.

Why: a fixed, visible finish drives completion (Magic Archery 91%, A Game About Feeding A Black Hole 83%), and players of Shelldiver, Nodebuster and Astro Prospector all asked to keep playing after the end.

## Additional Features

### Pacing

The build was balanced with a bot that plays every run and buys the cheapest thing it can afford.

| | |
|---|---|
| Runs to win | 15 - 16 |
| Time to win | about 40 minutes for the bot, so about an hour for a person |
| New stage reached in run | 1, 2, 7, 10, 12, 14, 14 |
| Skill tree bought by the end | 97% |
| First run | 66 s, reaches Dwarf Planet, buys about 5 levels |
| With the whole tree | the first five stages take 12 seconds |

**The dials:**
- **Growth cost per stage** (3): how much harder each stage is. The main control on the game's length.
- **Price scale** (all stardust prices x50): how many levels one run buys.
- **Ring stretch** (x2 per ring): how much dearer the outer tree is. Slows the late game.
- **Income per stage** (3): how fast income climbs.
- **Bodies to win** (300): how long the final goal takes.

The first balance pass could be won in 2 runs and 3 minutes. Each dial above came from fixing that.

### First Session

There's no tutorial screen.
- A new player goes straight into a run. The skill tree first shows up after it.
- Each rule gets one line, eight words or fewer, the first time it matters, for the first three runs:
  - "WASD to move. Absorb smaller rocks." (uses your real keys)
  - "Orbiting bodies earn stardust."
  - "Red rings are bigger. Hits cost time."
  - "Skim the gold band for bonus stardust."
  - "Elements unlock milestones in the skill tree." (always shown, the first time elements drop)
- A new line waits until the last one has been up for 4.5 seconds.

Why: George Fan's Plants vs. Zombies tips (teach by doing, cap text at eight words).

# Open Questions

- How long should a full playthrough take? The build is about an hour, and comparable games run 2 - 5 hours.
- Is the win "gather 300 bodies as a supermassive black hole", or something about the galaxy's size or shape?
- What does each new material do? Right now they're one pooled currency, and the names are only names.
- Should anything carry over between runs besides the skill tree, like starting from a stage you've reached?
