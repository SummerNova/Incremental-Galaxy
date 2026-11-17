# 0014: Impacts follow one rule, and look like what was hit

- **Status:** Accepted
- **Date:** 2026-11-17
- **Design source:**
  - The designer's brief in chat: "I want the effects in the game and the collisions to feel like they are inspired by how astral bodies actually hit each other", and "I want to feel that action and power as I do stuff".
  - [[Run Design]], Rivals: "Ram one fast enough and it shatters into fragments you can absorb. Bump one slowly and you both bounce, and it chips off 4 fragments."
  - [[Presentation Design]], Game Feel: "Rival shatters: a cone of fragments, a shake, a 0.03 s freeze"; "feedback should be strong but never too much. A medium dose"; "shake is in proportion to the event".
  - The designer's playtest note behind ADR 0008: "collision pieces start at the point of impact and fly out to both sides, across the hit".

  Builds on ADR 0013. Replaces its `RamChipShare`.

## Context
What a collision does did not depend on how hard it was, and every collision looked the same.
- A rival bumped at 2.4 radii a second and one rammed at 12 both lost 40% of themselves. Two bigger bodies meeting at 0.9 chipped 40% off the smaller, of which the pieces could carry at most a seventh: the rest vanished. A ram broke off the striker's own mass at any speed over 6.
- Pieces were all one size and left at about one speed.
- A pebble striking a rival and two stars colliding drew the same cone of particles and the same shake, in another colour. Every shatter anywhere shook the camera as hard as one next to the player.
- Two things were drawn wrong: a thick ring, such as the shockwave's, was cut off square, and a neutron star's beams and a black hole's glow ended at the square they are drawn on.

The physics (`Docs/Prototype/Research/Astrophysics-Orbits-and-Collisions.md`, F1 to F3):
- What decides the outcome of an impact between bodies held together by gravity is its energy for each unit of mass, `Q_R = 0.5 * m_red * v^2 / M_tot`, against the energy that disperses half of the pair, `Q*_RD`.
- The largest remnant holds `1 - 0.5 * Q_R / Q*_RD` of the mass, down to a tenth at 1.8 times `Q*_RD`, and then falls away as a power law (Leinhardt and Stewart, equation 5). At `Q_R = Q*_RD` half the mass survives in one piece, and at half that energy, 75%.
- For a small striker the reduced mass is the striker's own. So what a target loses goes with the striker's mass and with the square of the speed.
- Fragments follow a power law in size: few large, many small.
- An impact starts with a flash. The debris leaves as a curtain, an inverted cone at about 45 degrees to the surface, most of it within 15 degrees of that. Most lands close by, and the fastest streaks travel far and draw rays.

And for the later stages (`Astrophysics-Stars-to-Galaxies.md`, H3, I3, I5): two neutron stars that collide flash, and throw out a cloud that is blue for a day and then reddens; two black holes that merge give off one burst of ripples and no light; a star torn up by a black hole stretches into a stream.

## Options considered
1. **Keep the fixed amounts, change only the effects.** The designer asked for the collisions as well as the effects, and to feel the power of what they do: a harder ram has to break off more.
2. **A full resolver for every pair:** merge below escape speed, hit-and-run when grazing, erosion, disruption. Real, and the research has the formulas. But it changes who merges with whom across the whole field (bigger bodies meeting slowly would merge, where the designer liked them crashing and dropping matter), for something the player rarely watches.
3. **One energy rule for what breaks off, wherever something breaks off today.** The outcomes the vault describes stay, and their size follows the physics.

## Decision
Option 3.

**The rule** (`ImpactModel`, pure Core). An impact breaks `BrokenMass` off its target: the share of the pair's mass that Leinhardt and Stewart's law leaves outside the largest remnant, never more than the target. Mass is area, as everywhere in the game. One number sets how tough bodies are: `ImpactShatterSpeed`, the speed at which two equal bodies leave half of their mass in pieces (`Q*_RD = ImpactShatterSpeed^2 / 8`). For a striker much smaller than its target this comes to twice the striker's mass at that speed, and a quarter of that at half the speed.

It is used where something already broke off:
- **The player striking a rival.** Below `ShatterSpeed` they bounce, as before. Above it the rival loses what the rule gives. With the toughness at 8.5, a nudge at the 2.4 that just breaks takes under a tenth of a rival the player's own size, the starting top speed of 7 takes two thirds, and the top speed with the Thrusters bought up, over 11, takes all of it: the vault's "ram one fast enough and it shatters".
- **One of the player's bodies ramming a rival** (ADR 0013). At the ram speed of 6 a small body still breaks off about its own mass, which is what `RamChipShare` was set to. Faster, it breaks off more.
- **Two big bodies colliding.** The smaller loses what the rule gives, all of it as pieces. Nothing vanishes.

A dash still shatters a rival whatever the speed, and a hit by a bigger body still costs what the vault says. Both are rules of the game, not of the impact.

**The pieces** (`Fragments`). They still start at the point of impact and fly out to both sides, across the hit: the designer asked for exactly that. What changes is their sizes and speeds. They come in a falling series, each a share smaller than the last (`FragmentSizeFalloff`), and the smaller a piece is, the faster it leaves. One big slow piece and a spray of small quick ones is what a real break-up throws out.

A piece still may not be too big for the player to absorb. So a bigger break makes more pieces, up to twelve, and where the biggest would still be too big the sizes fall more slowly, until the pieces carry all that broke off. Only what twelve pieces of the biggest size can't carry is lost, as before.

**What is seen** (`ShatterEvent`, `WorldPresenter`). The event now says how fast the two met, how much broke off, and whether it was an impact, a blast or a split. The view draws an impact from that and from what was hit:
- a flash at the point of impact, bigger for a harder hit;
- a curtain of particles leaving at 45 degrees to the surface on both sides, and a few fast, long-lived ones for the rays;
- rock and ice throw dust and grit; a gas giant throws a plume, drawn as puffs of glow rising from where it was struck; a star throws the same plume in its own light; a neutron star flashes blue-white and then throws a ring that turns red; a black hole gives no flash at all, only two thin ripples.

Which body throws what is a table, `ImpactStyles`, found from the look the body is drawn with. A blast, such as the shockwave's, stays a spray along the throw. A body of the player's that splits in two is not a collision, so it no longer shakes the camera: it parts with a little dust each way and a ring.

**The dose** (`ImpactDose`). Shake goes with how much broke off, and falls away with distance from the player: an impact out of view does not shake the screen. Several in one frame share the strongest. Only an impact the player itself is part of freezes the game, and only one that breaks off a real piece or shatters the rival. With Reduced Motion on, the flashes are left out.

**Drawing.**
- A ring's quad is as wide as the ring is thick. The rings that were cut off had never been seen whole, and whole they are heavier, so their thickness came down by what was cut: the shockwave's from 0.14 to 0.1 of its radius, the evolution's from 0.12 to 0.09.
- A star's corona, a neutron star's beams, a black hole's glow and a comet's tail fade to nothing before the edge of the quad they are drawn on.
- Particles were far darker than the body they came off: the body shader uses a colour as it is, and the particle system takes it for a display colour and darkens it. `BurstEffects` now hands particles the colour the bodies show, for every burst, not only for impacts.
- The ring on a body taken from the player is drawn after every body, over a dark ring twice as wide, so a star's glow can't hide it.

## Consequences
- Speed pays: the same rival gives a tenth of itself to a nudge and all of itself to a charge. The balance simulation has to be run again, since rivals are food.
- A ram at twice the ram speed breaks off four times as much. A fast-turning inner ring, as a Neutron Star's, cuts deeper for it.
- Big bodies wear down more slowly than before, and what they lose is all there to collect.
- `RamChipShare` is gone. `ChipFraction` is now only what a shockwave takes off.
- The designer's rule for where pieces fly is kept, though real ejecta leave at 45 degrees and not sideways. The particles show the 45 degrees.
- The effects are placeholders drawn with the shapes the game has: particles, rings and glows. Which body throws what is a choice of mine from the research, and is the artist's to change. The numbers of the looks are constants in `ImpactStyles` and `ImpactEffects`, not config: they stand in for effects an artist will build.
- Nothing here merges bodies that bounced before, or tears a body up by tides. Both are real, and both are open as later steps.
- Neither test pilot rammed anything on purpose, so nothing had measured what the player's own impacts are worth. `AutoPilot` can now charge rivals (`ramsRivals`), the play driver can fly it, and the tests can stage a rival flying at the player in a running game. Measured that way, ramming pays little whatever the rule (design question 35). This decision does not change that.
