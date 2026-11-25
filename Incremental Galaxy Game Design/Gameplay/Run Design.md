---
team: Solstice Studios
release date: N/A
version: N/A
status: Drafting
tags:
  - design
---

> [!note] From the first playable build (Nov 2026)
> This page describes what the prototype does, so it can be changed from here. Numbers are the ones in the build. Distances are in **player radii**: the player is always size 1, and the world shrinks around it as it grows.

# Goal Overview

## Desired Feel

the player is a small rock in a busy, cozy space. they should feel like a little gravity well that everything wants to fall into, as long as it's smaller than them.
- pulling things in should feel greedy and satisfying.
- bigger bodies should feel like weather to steer around, not enemies hunting you.
- every run should end with "just one more", never with "i lost everything".

# Mechanics Definition

## Primary Mechanics

### Moving

The player flies the body directly. No drifting, no thrust to fight.
- **Keyboard and mouse:** WASD to move, the mouse aims.
- **Controller:** left stick moves, right stick aims.
- Whichever device was used last decides how aiming works and which buttons the prompts show. There's no setting for it.
- **Speed:** 7 radii a second. Movement settles quickly, so the body stops when you let go.

Why: awkward thrust controls were the top complaint about the inertia-based games in the genre (Nova Drift, Osmos's missing brakes).

### Size Rules

Everything in space is judged by its size compared to the player's.

| Size (in player radii)    | What it is      | What it does                                               |
| ------------------------- | --------------- | ---------------------------------------------------------- |
| up to 0.6                 | **food**        | absorbed on touch                                          |
| 0.17 to 0.6, close to you | **capturable**  | pulled into orbit if there's a free slot (see [[#Orbits]]) |
| 0.6 to 1.25               | **rival**       | your own size. bounces off you and chips into fragments    |
| 1.25 and up               | **bigger body** | dangerous, marked with a red ring (see [[#Danger]])        |

- The 0.6 absorb limit is a stat (*Absorb Ratio*). The skill tree raises it.
- Rivals have an amber ring, so "same size" reads at a glance.

#### Absorbing Breakdown

Whenever *the player touches something smaller than 0.6*:
1. it sinks into the player over 0.14 seconds.
2. the player gains its mass. Mass is area, so a body of radius 0.1 adds 1%.
3. the world shrinks around the player by the same amount (see [[Progression Design#Growth]]).
4. a small burst of particles in the body's colour.

the player passively absorbs the smaller objects in it's orbit, while the objects that orbit it also absorb things passively. 

the goal is that the player stops ramming into other objects with their own celestial body, but they start trading it with other bodies. directly hitting objects with your body is dangerous. 

### Gravity

The player pulls everything around it.
- **Reach:** 3.2 radii (*Gravity Reach* stat).
- **Strength:** 12 (*Gravity Pull* stat). The pull fades with distance.
- Big things are harder to pull, but never fully immune.

Bigger bodies pull the player too, so flying close to one tugs you in. The skill tree and the Neutron Star stage reduce that tug.

### Orbits

Orbit is the currency. Captured bodies circle the player on fixed rings and pay stardust every second.

- **Capture:** automatic. A body between 0.17 and 0.6 that comes just outside the first ring snaps into a free slot. No button.
- **Rings:** each can hold a certain amount of objects. the behavior of how many depends on the type of object in the ring.
	- object has significant mass in relation to the player (usually one or two tiers below like planets around a sun) - the object is the only celestial body in the ring, without counting the bodies orbiting the object. the player can unlock the ability to have multiple of those objects in the same ring with skill trees, and some stages may have a bigger base amount
	- the objects are small enough - they all occupy the same ring, like an asteroid belt. 
- **Slots:** 3 at the start. Stages and the skill tree add more.
- **incremental Orbit:** your moons have moons. the idea is that you can have smaller objects orbit around objects you caputred. their orbiting generates money too. 
- **Full orbit:** a new body that's clearly better (worth 1.2 times more) knocks out the weakest one, which falls in and gets absorbed. Without this, early tiny captures clogged the orbit for the whole run.
- **Value:** bigger bodies pay more. Rich bodies pay 3 times as much (see [[#Space Objects]]).
- Orbiting bodies keep their distance as the player grows. They stay rings around you, not specks.
- **soft follow:** the orbit rings deform as you move, and the objects on those rings also try to follow the ring, but are allowed to fail with physics.

other space objects can collect orbits too, and if your gravity is stronger, or you get close enough, you can steal their orbiting objects. 



### Danger 

Bigger bodies cost **time** and also mass, not the run.
- Getting hit takes **8 seconds** off the clock (*Impact Time Loss*). A red flash, a screen shake and a short freeze sell it.
- some of the mass breaks from both objects, the bigger the object, the less mass is ejected, and vice versa. 
- After a hit the player is safe for 1.5 seconds.
- The run only ends early if a hit empties the clock.
- Bigger bodies **never chase**. They drift slowly (0.25 to 1 radius a second) in straight lines.
- all bodies try to move around collecting moons and mass. they don't try to "fight" the player actively, but they shouldn't feel static in the world. 

Why: homing chasers were Drifter Star's top complaint (about 70 reviews), and the Project Horseshoe coziness report says a cozy game has an absence of danger. Losing seconds keeps some tension without taking the run away (Dave the Diver's oxygen works the same way).

### Slingshot // to be reworked

The player earns extra while flying close around a bigger body.
- **The band:** a gold ring around every bigger body, from 0.35 to 3.6 radii off its surface. It never touches the surface, so earning never needs a hit.
- **Payout:** a quarter of your own orbit income on top, plus a small amount of its own. The closer to the surface, the more it pays (up to 2.5 times at the inner edge).
- The band lights up while you're earning in it.

Why: near-miss rewards work (Burnout's boost, Touhou's graze), and a Drifter Star reviewer complained risk never paid. It's a share of your orbit so it still matters late on.

### The Run

A run is a timed session from a lone asteroid.
- **Clock:** 60 seconds at the start, never more than 5 minutes.
- **Adding time:** each evolution adds 6 seconds, and comets add 3 (once unlocked).
- **Ending:** when the clock runs out, the player keeps everything the run earned. Ending a run from the pause menu keeps it too.
- **Every run starts as an asteroid.** The skill tree is what makes the next run go further.

#### Run Breakdown

Whenever *a run starts*:
1. the player is an asteroid in a fresh field of dust, rocks, rivals and bigger bodies.
2. nothing big spawns within 6 radii of the player.
3. space keeps refilling around the player as they move, so there's always matter at every scale.

Whenever *the clock hits zero*:
1. the run stops.
2. the results screen counts up what was earned (see [[Presentation Design#Results]]).
3. stardust and elements go to the wallet.

## Additional Features

### Space Objects

Each stage fills space with five kinds of body, sized to the player:

| Kind | Size | How many |
|---|---|---|
| Dust | 0.06 - 0.15 | 190 |
| Rocks | 0.2 - 0.55 | 46 |
| Rich rocks | same as rocks | a share of the rocks (*Rich Matter* chance, 0% at the start) |
| Rivals | 0.75 - 1.15 | 6 - 7 |
| Bigger bodies | 1.6 - 3.4 | 3 - 4 |

What each kind *is* changes with the stage, so yesterday's danger becomes today's food:

| Stage | Dust | Rocks | Rich rocks | Rivals | Bigger bodies |
|---|---|---|---|---|---|
| Asteroid | dust | pebble | metal nugget | asteroid | planetoid |
| Dwarf Planet | pebble | asteroid | iron asteroid | planetoid | rocky planet |
| Rocky Planet | asteroid | planetoid | icy moon | rocky planet | gas giant |
| Gas Giant | planetoid | rocky planet | ocean world | gas giant | red dwarf |
| Star | rocky planet | gas giant | ringed giant | star | giant star |
| Neutron Star | gas giant | red dwarf | white dwarf | neutron star | black hole |
| Black Hole | red dwarf | star | blue giant | black hole | black hole |
| Supermassive BH | star | giant star | blue giant | black hole | black hole |

- **Rich bodies** are denser (1.3 - 2 times the mass) and pay 3 times as much in orbit.
- **Comets** (unlocked in the tree) cross space every 13 seconds and add time when absorbed.

### Rivals

Bodies your own size.
- Ram one fast enough and it shatters into fragments you can absorb.
- Bump one slowly and you both bounce, and it chips off 4 fragments.
- The Dash and the Shockwave break them apart.

### Abilities

Three abilities, each unlocked in the skill tree with elements.

| Ability | Keys | Cooldown | What it does |
|---|---|---|---|
| **Dash** | Space / A | 4 s | a 0.16 s burst of speed that breaks rivals. No protection from bigger bodies. |
| **Gravity Surge** | Left click / RT | 9 s | an aimed cone of pull for 2.5 s, with 2.6 times the reach and 3.5 times the strength |
| **Shockwave** | Right click / LT | 14 s | a blast 6 radii wide that shatters rivals and shoves bigger bodies away |

Why the dash has no protection: none of the eat-and-grow games have one, and dashing safely through a giant would break the size rules.

# Open Questions

- Should a bigger body cost time, mass, or the run?
- Is the slingshot wanted? It isn't in the original brief.
- Dash, Gravity Surge and Shockwave are placeholders for "milestone abilities". What should the abilities be?
- Should the run be timed at all, and is 60 seconds the right start?
