# 0012: Each stage has its own orbit regime

- **Status:** Accepted
- **Date:** 2026-11-17
- **Design source:**
  - The designer's brief in chat: "perhaps the orbiting logic should also change between each stage, so things make sense for each step"; the physical mechanics should "take inspiration from real astrophysics, and use a simplified and manageable version"; the orbiting objects "keep inside of the screen with visible playable areas"; the game "increases its scale from asteroids up to a whole galaxy".
  - [[Run Design]], Orbits: rings hold a number of bodies that "depends on the type of object in the ring", and "some stages may have a bigger base amount".
  - [[Progression Overview]]: the eight stages and what each one is.

  Builds on ADR 0010 (orbits on rails) and ADR 0011 (the view frames the system). Replaces the two lane values ADR 0010 kept in `SimTuning` (`OrbitMaxLanes`, `OrbitLaneRatio`).

## Context
After ADR 0010 and 0011 every stage laid its system out the same way: up to four round lanes, 2:1 apart. Three things showed that one layout can't serve eight scales.

- **The system outgrew the screen.** A lane widens to clear the biggest body in it, and bodies with moons are big. With the whole tree the fourth lane sat at 11 radii, the system held 663 bodies and the view was 30 radii half-high (`Logs/timing.txt`, before). The field of matter is as wide as the view (ADR 0011), so it then held about 110 rivals and bigger bodies, and one simulation step cost 13.3 ms.
- **The galaxy could not be formed.** Four lanes hold a few dozen bodies with their moons. The last stage asks for a galaxy count of 1,000, so the balance simulation never finished a playthrough.
- **A galaxy is not a big solar system.** Stars in a galaxy do not sit on a few rings, do not collide, and do not orbit a point mass. Nothing in the layout could say so.

Real systems differ by scale in ways that are simple to state (`Docs/Prototype/Research/`, sections G2, I4, J3, J5, B5):
- moons of a giant planet lock into period ratios such as 2:1;
- orbits close to a black hole are eccentric, and their long axes drift forward;
- a galaxy's disc turns at the same speed at every radius, and its spiral arms are a pattern that stars pass through.

## Options considered
1. **One layout, tuned harder.** Fewer moons per body and a smaller lane step. Keeps the code as it is, but the galaxy still can't hold hundreds of stars and every stage still looks the same.
2. **A layout class per stage** (an interface with a lanes layout, a disc layout and so on). The most freedom, but the stages share almost everything: lanes, spacing along a lane, kicks and settling. The differences are a handful of numbers.
3. **One layout driven by per-stage data.** Each stage carries an `OrbitRegime`: how many lanes, how far they reach, how they are spaced, and the shape they rest in. The code path is the same for every stage.

## Decision
Option 3. `StageDef.Orbits` is an `OrbitRegime`, a plain data object the stage's config asset holds. `OrbitShape` turns it and the run's clock into the shape of this step, which both the simulation and the view read.

**Room.** `MaxLanes` and `MaxReach` bound the system.
- A body joins the lane being filled while there is room along it and the lane, widened for it, stays within the reach. Otherwise it opens the next lane, if there is one in reach. A body that can do neither stays on the lane it was dealt to, and counts as not fitting.
- A body that fits, but would push its lane outward, opens the next lane all the same when the lane pushed out that far would leave no room for another beyond it. Without this, a first lane that lost one rock let the bodies with moons in. They pushed it out until no second lane fitted inside the reach, and the whole system crowded onto one lane. A body leaving must not cost the system a lane.
- **A body only joins a system it fits into.** Before a capture, a swap, a moon caught or adopted by one of the player's bodies, or a split, `OrbitLanes` packs the system again with the change made (`HasRoomFor`, `HasRoomToGrow`, `HasRoomToSplit`) and compares how much does not fit with how much did not fit before. If more would have to be squeezed in, the change doesn't happen. The first play check without this rule had 29 bodies clumped on top of each other in two lanes.
  - The trial takes out the body that is changing and every body that has left the orbit earlier in the same step. Two bodies that merge past the size limit and split again get their own two places back, in a system with no room for a third.
  - A body's room is its own radius, or the reach of its moons' lane however deep its moons go. The lanes measure it, and how deep each body's moons go, once a step (`OrbitRings.FootprintOf`, `OrbitRings.HeightOf`).
  - Every change made in a step is told to the lanes at once: a capture, a moon gained (`OrbitRings.Attach` is the one place a body becomes a moon), a body that grew or split. The next question in the same step then counts it. Two bodies that each catch a moon in one step are not both let in where only one fits.
  - The same question is asked for a moon: its host's system must have the room (`OrbitRings.HasRoomForMoon`), and the moon, with any moons it brings, must sit no deeper than moons may go (`OrbitRings.CanNestUnder`).
- Slots and room are now two limits. `OrbitRings.HasFreeSlot` is the count, and `OrbitRings.CanTake` asks both. `RunState.RoomRefusedAt` is the moment a body was last turned away for room with a slot free, and the HUD shows "no room" beside the count for a moment after it. `OrbitLanes.IsPacked` is true when not even the smallest body the stage captures would fit. With clear lanes a bigger body may still fit then, by pushing its lane outward, so the HUD does not go by it.
- A system can still be over-full after a stage changes its lanes. Its extra bodies then share the last lane until there is room. No stage in the placeholder content has less room than the one before it.
- The reach sets the view (ADR 0011), so each stage's `MaxReach` is also how much of space that stage shows.

**Spacing.** `LaneRatio` is the least step between lanes: 1.587 for a 2:1 rhythm, 1.31 for 3:2. `KeepsLanesClear` set to false spaces lanes by the ratio alone, which packs them into a disc where neighbouring lanes overlap. No lane of a disc moves for a body, the innermost included: it sits where the biggest loose rock clears the player. `HeaviestInside` fills the lanes from the biggest bodies outward, as heavy bodies sink to the middle of a galaxy (dynamical friction, research J7).

**Places along a lane.** Bodies sharing a lane keep the order they have round it. Each is given its place, so that the gaps between neighbours match their sizes and the lane as a whole doesn't turn, and it rides a little above or below the lane to fall back or catch up to that place (ADR 0010). ADR 0010 had each body even out the gaps next to it, which spread a clump of twelve new captures about as slowly as heat spreads. A body still travelling to its lane may ride up to `OrbitTransitLift` off it, which is a phasing orbit: lower to catch up, higher to fall back.

**Shape at rest.** Orbits still run as Kepler ellipses and still take kicks (ADR 0010). What changes is the shape they settle back to.
- **Ellipses on a shared axis** (`Eccentricity`, `Precession`). Every orbit around the player settles to the same eccentricity vector, which turns at the precession rate. Ellipses of one eccentricity on one axis are scaled copies of each other, so their lanes can never cross. Lanes are spaced for their near side, where they come closest, and hold fewer bodies, because bodies bunch at the far end where they move slowest (Kepler's second law).
- **Twisted ovals** (`Oval`, `Twist`, `PatternSpeed`). Each body's place is stretched into an oval centred on the player, r = a(1 + eps cos 2 psi), and each oval is turned by -K ln(a) against the one inside it. The ovals crowd along two spiral arms with pitch angle atan(1/K). This is Kalnajs's kinematic density wave (research J5): the arms are a pattern, and the bodies pass through it. `DefinitionValidator` rejects a stretch and twist at which the ovals would cross (eps sqrt(1 + 4K^2) >= 1). A body joining the system is seated on the round orbit its place on the oval is drawn from (`OrbitShape.Unwarp`), so it stays where it was caught.
- **Pull** (`Pull`, `HaloRadius`). A stage can pull harder, which turns every orbit faster. Beyond the halo radius the pull grows with distance, as the mass inside an orbit does in a galaxy, so orbital speed stays the same at every radius: a flat rotation curve (research J3).
- Moons of the player's bodies always rest on circles.

**Rules between the player's bodies.**
- `BodiesCombine` set to false lets them pass through each other and through loose matter, and stops them adopting each other as moons. Stars in a galaxy practically never collide. Bigger bodies still hit them.
- `GathersDust` lets the stage capture dust-sized bodies too, and `BodiesPerSlot` lets each orbit slot hold several, for a stage that gathers crowds of small bodies.
- `CapturesAtItsEdge` captures anything that comes inside the system, not only what passes close to the player, so a wider system sweeps up more.
- `SwapsInBetterBodies` set to false turns off the swap of a better body for the weakest in a full system. With dust-sized bodies of every size arriving, the swap fired about 8,500 times in one run of the last stage.

**A new stage re-forms the system.** The lanes and the resting shape change at an evolution, and bodies cross paths while they travel. For `OrbitTransitSeconds` they can't collide with each other. The same holds for a body that has just joined, from the step it arrives in: it may land right on top of one that is already there. And it holds for the moons such a body carries, which cross the inner lanes with it.

**The stages** (placeholder values in `PlaceholderContent`, evidence in `Docs/Prototype/DesignDecisions.md`):

| Stage | Lanes | Reach | What is different |
|---|---|---|---|
| Asteroid | 1 | 3.4 | one ring of small rocks |
| Dwarf Planet | 2 | 5.2 | a second ring |
| Rocky Planet | 2 | 6 | bodies in orbit hold moons (a stat, not the regime) |
| Gas Giant | 3 | 7.2 | three rings in a 2:1 rhythm |
| Star | 4 | 8.5 | four rings |
| Neutron Star | 4 | 8.5 | rings 3:2 apart, pull x1.8 |
| Black Hole | 4 | 11.5 | eccentricity 0.15 on a shared axis that turns once in 52 s, pull x1.4 |
| Supermassive Black Hole | 16 | 11.5 | a disc: lanes 1.11 apart that overlap, heaviest inside, ovals of 0.12 twisted by 2.75, flat rotation beyond 2.5, stars pass through each other and are never swapped out, dust joins, the whole disc captures, ten bodies a slot |

**Not built: one big body to a ring.** [[Run Design]] says a body with significant mass is alone in its ring. With the lanes bounded for the view, that would cap a system at three or four big bodies. Bodies are sorted by the room they need instead, so small ones share the inner lanes as a belt and big ones share the outer lanes. Logged as a design question.

## Consequences
- The view is bounded at every stage: 25 radii half-high at the most, where it reached 30 and had no bound. The heaviest step fell from 13.3 ms to between 2.5 and 2.7 ms (`Logs/timing.txt`, Incremental Galaxy / Balance / Time The Simulation), helped by three fixes found with the new step timer: foragers take turns to look around, pulls are ruled out by squared distance, and collisions only check the big bodies near the system.
- The last stage can hold a galaxy, and it looks like one: about 450 stars in an oval disc within 50 seconds of reaching it, in the play check.
- Trying a change before making it means packing the system again. That is one pass over the bodies in orbit, with no sorting, because their footprints are kept in packing order.
  - Where lanes are kept clear, every attempt is tried. A bigger body can fit where a smaller one did not: it pushes its lane outward, and the longer lane holds more.
  - In a disc the lanes sit by their ratio whatever is on them, a full one holds hundreds of bodies, and as many pass through it every step. There a size that did not fit rules out every bigger size until the lanes are next worked out.
- A stage is now a different thing to look at and to fly, not only a bigger number. Changing one is a change to its config asset.
- Orbit slots can now exceed the room. The skill tree sells slots, so its text has to say what happens when the system is full. That is part of the upgrade work that follows.
- The oval is applied to a body's place, not to its orbit. A body's stored velocity is that of its round orbit, which is close enough for what reads it (effects, and the state of a body that leaves the system).
- Lane lines are circles in the shader. Ellipses are drawn as dots, and the galaxy draws no lanes.
