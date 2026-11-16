# 0011: The player's system lasts, and the view frames it

- **Status:** Accepted
- **Date:** 2026-11-17
- **Design source:**
  - The designer's brief in chat: "building something that feels like a very juicy planetarium"; the orbiting objects "keep inside of the screen with visible playable areas"; "the gameplay loop also clashes".
  - [[Run Design]], Orbits: "Orbiting bodies keep their distance as the player grows. They stay rings around you, not specks."
  - [[Presentation Design]], Camera: within a stage the player swells on screen, and each evolution pulls the camera back.

  This departs from the vault in three places, each listed under Decision with its reason.

## Context
`Docs/Prototype/Playtest-2026-11-17.md` measured what happens to captured bodies:
- a body lasted about two seconds in orbit (mid game: 99 captured and 72 lost in 25 s; late game: 1,539 and 1,421 in 30 s);
- standing still lost them as fast as playing;
- a careful pilot lost as many as a careless one.

The causes were rules, not danger:
- everything shrank as the player grew, moons included, and a moon under 0.035 radii fell in;
- a full orbit swapped in any body worth 1.2 times its weakest, and shrunken moons were always the weakest;
- a body's income was fixed when it was captured, so only fresh captures paid at the current scale.

The same study found the orbit reaching 1.1 to 1.4 times the view's half height late on. The camera only read the player's mass.

## Options considered
1. **Let moons shrink, but slow the churn** (bigger floor, wider replace margin). The system would still be temporary, and still pay best when it turns over fastest.
2. **Moons feed and grow by what they catch.** Closer to real accretion, but whether a moon keeps up would depend on luck, and most would still be outgrown.
3. **The system grows with the player.** Bodies in the player's system keep their size against it.

## Decision
Option 3.

**The player's bodies keep their size as it grows.** `GrowthSystem` shrinks everything except the player's own system.
- Real regular moons do grow with their planet: they form from the disk that feeds it, and the satellite systems of the giant planets all hold about one ten-thousandth of their planet's mass (Canup and Ward 2006, Nature 441, 834).
- Departure from [[Progression Design]], Growth ("the world shrinks around it instead"): true for everything free, no longer for what the player holds. Reason: growth was destroying what the player built.

**Bodies evolve with the player.** A kept body's real size grows as the player does, so it climbs the ladder of ADR 0009 by itself: pebbles become asteroids, then planetoids, and in time stars. `SystemShaping.Reconsider` checks each of the player's bodies whenever the player grows.

**Every body pays at the current scale.** A body's stored value no longer includes the run's income scale. `IncomeSystem` applies the scale to the whole orbit each step, so a body captured as an asteroid still earns its share as a star.

**The view frames the system** (`ViewFraming`, read by the camera, the spawning and the feel probe):
- At the start of a stage, the view's half height is the base (`ViewHalfHeight`) or `ViewSystemRoom` times the orbit's reach, whichever is more. The system then takes under half of it.
- Inside a stage the view still closes in as the player swells, but never past `ViewSystemFloor` times the reach.
- The reach is known exactly, because orbits are on rails (ADR 0010). The camera glides to it when a lane opens or empties.
- Departure from [[Presentation Design]], Camera: with a big system the swell stops early. Reason: the swell would otherwise push the player's own moons off screen.

**The field of matter is as wide as the view.** Spawn and despawn distances scale with the view, and the counts with its area, so matter stays as dense and bodies still appear off screen.

**Not changed yet:** the full-orbit swap (a body worth 1.2 times the weakest takes its place). With kept bodies it now only fires for a richer or bigger body, which is what the vault intended.

## Consequences
- A system is worth building, and worth protecting: it lasts until something takes it.
- Income no longer depends on churn, so the whole economy has to be balanced again. The first probe after this change had the bot owning 450 bodies and winning in 18 seconds.
- Depth of nesting, slot growth and the galaxy target were sized for a system that kept emptying. They are revisited in the decisions that follow.
- Wider views hold more bodies. The count is still capped by `MaxBodies`.
- The clean-up that absorbs an outgrown moon no longer fires for the player's bodies. It still removes tiny moons of free bodies.
