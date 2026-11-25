---
team: Solstice Studios
release date: N/A
version: N/A
status: Drafting
tags:
  - design
---

# INTRODUCTION

## Purpose of this Document

> [!todo] To design
> What this document is for, and who reads it. For example: the one place that describes the whole game, which every other design page links back to.

## Target Audience

> [!todo] To design
> Who is the player? Which incremental players is this for (short, polished 2-5 hour games, or long idle games?), and what else do they play?

> [!tbd] TBD
> From [[Reference Games#Drifter Star Evolution|Drifter Star: Evolution]]'s players, the "grow from a rock" fantasy pulls in two crowds:
> - Relaxed players who play one-handed next to a podcast or a video (about 45 review mentions). Chinese players call it an "office slacking" game.
> - Fans of Solar 2, Osmos and Agar.io-style "eat and grow" games.
>
> One reviewer bought it expecting an incremental and was let down that it wasn't one. So incremental fans who like space and physics are a third crowd it didn't serve.
> Chinese-speaking players were a big share of its reviews (90 of 323 sampled), many of them coming from Douyin and Bilibili videos. Chinese localization may be worth planning.
> #TBD

## Game Genre and Platform

 - **Genre:** an incremental with real-time physics action, so closer to an active incremental than an idler. Tag it honestly. Drifter Star: Evolution got complaints for tags that didn't fit (3D Platformer, Open World) and for calling itself a roguelike with no meta progression.
 - **Platform:** PC / Steam (Windows) first. Being Steam Deck verified is a cheap win.
 - **Controls:** full mouse, keyboard *and* controller support from the start, with key rebinding. Drifter Star was keyboard-only, a controller couldn't capture, and keys couldn't be rebound. Players asked for all three.


## High-Level Concept

An incremental game where you start as a lone asteroid that collects other asteroids to spin around it, and build up to being a solar system, and then a galaxy.

## Reference Games and Inspirations

- [[Reference Games#Nodebuster|Nodebuster]]
- [[Reference Games#Chef Knight|Chef Knight]]
- [[Reference Games#Magic Archery|Magic Archery]]
- [[Reference Games#A Game About Feeding A Black Hole|A Game About Feeding A Black Hole]]
- [[Reference Games#The Gnorp Apologue|The Gnorp Apologue]]
- [[Reference Games#Tower Wizard|Tower Wizard]]
- [[Reference Games#Berry Bury Berry|Berry Bury Berry]]
- [[Reference Games#Space Rock Breaker|Space Rock Breaker]]
- [[Reference Games#Unnamed Space Idle|Unnamed Space Idle]]
- [[Reference Games#Drifter Star Evolution|Drifter Star: Evolution]]: the closest in concept, with a different loop #TBD

The full breakdowns, and what these games have in common, are in [[Reference Games]].

> [!todo] To design
> For the ones that matter most, write what we take from each and what we stay away from.

## Brief Market Analysis

Recent incremental hits on Steam (as of November 2026):

| Game | Price | Steam reviews (approx.) | Playtime (approx.) |
|---|---|---|---|
| Nodebuster | \$2.99 | 14,000, 97% | 3-5 h |
| Tower Wizard | \$2.99 | 9,000, 96% | 3-10 h |
| Berry Bury Berry | \$7.99 | 9,100, 97% | 5-12 h |
| The Gnorp Apologue | \$6.99 | 9,700, 95% | 8-15 h |
| Magic Archery | Free | 8,500, 98% | 1 h |
| Space Rock Breaker | \$2.99 | 4,900, 96% | 2-5 h |
| A Game About Feeding A Black Hole | \$6.99 | 3,600, 87% | 2-3 h |
| Chef Knight | \$5.99 | 2,900, 95% | 2-4 h |

- The successful premium ones cost \$3-8, last 2-12 hours, and have a real ending.
- Most launched off a demo. A Game About Feeding A Black Hole's demo got 30k wishlists in under a month.
- Space themes are well represented, and a game about growing through scales would sit right next to them.

> [!todo] To design
> Where does Incremental Galaxy fit: price, length, and what makes it stand out from these?

> [!tbd] TBD
> The closest game in concept is [[Reference Games#Drifter Star Evolution|Drifter Star: Evolution]] (Dec 2025, \$3.99). It has about 1,300 reviews at 73% (Mostly Positive), peaked at 930 players, and has about 34 now.
> - **Its loop:** the same opening fantasy, played as an eat-or-be-eaten survival run of about 20 minutes with no lasting progress. Many players refunded within Steam's 2-hour window, and its top review calls it a "Solar 2 clone".
> - **Support:** no demo, one patch, and no developer replies in its discussions.
> - **What players asked for:** growth that stays between runs, orbits as the core mechanic, building your own system or galaxy, playing past the black hole, upgrades that stack, and saves. That reads like an incremental design, and it's the gap Incremental Galaxy could fill.
> - **The risk:** from screenshots alone, the game will get compared to Solar 2 and Drifter Star. The incremental side has to show from the first second.
> #TBD

# MECHANICS OVERVIEW

## Design Pillars (Core Values)

The Design of the game is going to be done around those core pillars:

- **Juice Above All.** anything the player does should feel impactful. from the click of a button to the collision with other elements inside a play session. everything. 
- **Responsiveness.** while a lot of the gamplay uses physics, the player's control should feel smooth, responsive, and fully controllable. 
- **exponential growth**. the player should feel like they are going from the smallest asteroid that barely affects other asteroids, to a super massive black hole that controls an entire galaxy. 

> [!tip] Suggestion (TBD)
> Two of the things [[Reference Games#Drifter Star Evolution|Drifter Star: Evolution]]'s players complained about most could fit under these pillars:
> - **Fair, readable danger and gravity.**
>   - Its top complaint (about 70 reviews) was bigger bodies that spawn aimed at you and home in like missiles.
>   - Next (about 40) was gravity that felt inconsistent: a big body far away steals debris that's right next to you.
>   - **Responsiveness** could cover gravity and danger behaving predictably, not just the controls.
> - **Time at the top**, under **exponential growth**. Its players said you spend almost the whole game as prey, then become the strongest and it ends, and that the black hole stage "ends right when it gets fun". Make sure the player gets real time to enjoy being huge.
> #TBD

## Game's Unique Selling Proposition (USP)

> [!todo] To design
> The one thing no other incremental does. Why play this instead of the games above?

> [!tbd] TBD
> One option, built from what [[Reference Games#Drifter Star Evolution|Drifter Star: Evolution]] and Solar 2 don't do: the solar system and the galaxy are *playable*, built out of everything you've captured, and your growth stays between runs.
> In Drifter Star, captured bodies only orbit you in the middle stages, and the galaxy is just an ending cutscene. "Build your own system or galaxy" is one of its most requested features.
> #TBD

## Game Hooks

### Pre-Play Hooks


- **Spectacle sells it.** Particles, explosions and collisions were Drifter Star: Evolution's most praised thing (about 50 mentions). That fits **Juice Above All**.
- **Don't show everything.** Its 1-minute trailer showed the whole game, so players felt they'd seen it all. Show the climb, but keep the later scales a mystery.
- **Have a demo.** Drifter Star had none, and players asked for one. A Game About Feeding A Black Hole's demo was its whole marketing.

### Post-Play Hooks

> [!todo] To design
> What makes them come back after the first session: the next stage, the next big unlock, seeing their galaxy grow?

> [!tbd] TBD
> Drifter Star: Evolution had nothing to come back for. Nothing carried over, there were no saves, and death restarted everything. Most players stopped at 1-3 hours, often right after unlocking its 5 endings.
> The things its players asked for are post-play hooks:
> - Start from a stage you've already reached.
> - Upgrades that carry over.
> - An endless or sandbox mode after the ending.
> - Growing past the black hole.
>
> The skill tree and timed sessions already cover the first two.
> #TBD

## Key Features

> [!todo] To design
> The 4-6 features for the store page, one line each.

- movement of the player's celestial body
- gravity as a way to attract different bodies and affect their velocities. 
- collisions, mass gathering, celestial body evolution
- timed sessions
- currency based skill tree
- orbit is currency
- player abilities to deal with danger

> [!tip] Suggestion (TBD)
> Things [[Reference Games#Drifter Star Evolution|Drifter Star: Evolution]]'s players ran into that touch these features:
> - **Dangerous bodies.** Define how bigger bodies move. Its homing chasers were the top complaint, and they lined up behind the player while ignoring each other. Bigger bodies crashing into *each other* and dropping matter was the fun part.
> - **Collisions.** Hitting a same-size body lost more mass than it gave, so playing aggressively never paid off. Decide what a collision with an equal is worth.
> - **Evolution.** Players wanted to choose *when* to evolve, to stay longer in a stage they liked. Its evolution choice also didn't pause the game, so players died while picking.
> - **Orbits.** Players loved building an orbiting "army" that shields them and rams things. A capture failing because the target bumped into something felt broken.
> - **Getting destroyed.** Decide what happens to the run's currency if the player is destroyed before the timer ends. Losing everything on death was one of its top complaints.
> #TBD

## Core Gameplay Loop

moment to moment:
- fly around in space 
- collect matter to grow 
- avoiding bigger celestial bodies to not get destroyed 
- trap smaller objects in your orbit to collect currency

session:
- start a run
- orbit / get orbited by other celestial bodies to gather currency
- absorb smaller celestial bodies to grow your mass and evolve
- try to survive the gravitational pull of bigger celestial bodies to survive longer. 

meta:
 - do a run
 - collect currency
 - use currency in a skill tree
 - skill tree increases your gravity and mass, timer duration, timer restoration mid run, ease of evolution, amount of matter, complexity of matter in space and unlocking of abilities and their upgrades. 

In the first playable build:
- **Moment to moment** (seconds): fly, absorb what's smaller, capture mid-sized things into orbit, steer around what's bigger, skim close to it for bonus stardust. ([[Run Design]])
- **Run** (1 - 5 minutes): start as an asteroid, grow and evolve through as many stages as the clock allows. evolving adds time, hits take it away. ([[Run Design#The Run]])
- **Meta** (about an hour): spend stardust and elements in the skill tree, reach new stages, and win by gathering 300 bodies as a supermassive black hole. ([[Progression Design]])

> [!tip] Suggestion (TBD)
> The moment to moment here is very close to [[Reference Games#Drifter Star Evolution|Drifter Star: Evolution]]: fly, collect matter, avoid bigger bodies, capture into orbit. The session and meta layers (timed runs, currency, the skill tree) are what make it different, so it's worth showing them in the first session.
> Two details from its reviews to watch:
> - After the star stages, its map felt empty because spawning dried up.
> - Late stages flew by in 20-40 seconds.
>
> Keep matter and danger coming at every scale.
> #TBD

# DESIGN DOCUMENTS

The design is split into three areas. Each overview describes its area and links to its design pages:

- [[Gameplay Overview]]: what the player does, and everything in space they do it to.
- [[Progression Overview]]: how the player grows, from a lone asteroid to a galaxy.
- [[Presentation Overview]]: how the game looks, sounds and feels, and how much story it tells.
- [[Reference Games]]: the research behind the design.
- [[Scope & Release Plan]]: the vertical slice, the demo and the full release (not created yet).

How this vault works:

- **Properties.** Every page starts with team, release date, version and status. Status is one of *Not Started*, *Drafting*, *Ready for Dev* or *Done*. *Ready for Dev* means engineering can start building from it.
- **Faded links** are suggested pages that don't exist yet. Clicking one creates it in the same folder. New design pages use the [[System Design Template]] (Goal Overview -> Desired Feel -> Mechanics Definition -> Primary Mechanics -> Additional Features).
- **"To design" boxes** are prompts. Delete them once the section is written.
- **Open Questions** sit at the bottom of a page. That's where engineering looks for what's still undecided.
