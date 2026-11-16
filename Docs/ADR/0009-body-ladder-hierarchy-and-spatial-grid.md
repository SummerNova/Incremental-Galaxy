# 0009: Bodies climb a ladder, systems re-parent themselves, and neighbour searches use a grid

- **Status:** Accepted
- **Date:** 2026-11-16
- **Design source:** The designer's playtest notes in chat:
  - moons should be able to evolve: a gas giant grown to a star's size orbited the player as an equal of suns and black holes;
  - two moons in close orbit, where one makes sense as the other's moon, can change their hierarchy;
  - there are performance issues late in a run.

  Builds on ADR 0008. Nothing in it is superseded.

## Context
- **Evolution.** A body's kind (asteroid, gas giant, star, ...) was set when it spawned and never changed. Moons grew by merging, so a late-game orbit was full of gas giants the size of stars.
- **Hierarchy.** A body's parent was fixed when it was caught. Two bodies in the player's orbit could circle each other for a whole run without the smaller one ever becoming the larger one's moon, and a moon flung far from its host stayed its host's moon.
- **Performance.** Collisions, moon capture and moon pressure each compared every body with every other, so a late-game galaxy of a few hundred bodies cost about 22 ms per step, more than a 60 Hz frame.
- **Review.** A self-review of ADR 0008's code found several bugs:
  - absorbing or merging a host flung its moons loose;
  - the moons of a captured system earned nothing;
  - growth didn't rescale moons deeper than `MaxMoonDepth`;
  - a body that fell into its host could grow it past its size limit without splitting;
  - a split had no guard against a full body store;
  - the spawn clean-up absorbed other bodies' tiny moons into the player.

## Options considered
1. **Evolution:** a size table per body kind in config, or the stages' own rocks as rungs. A table is one more thing for the designer to keep in step with the stages. The rungs follow the stages automatically.
2. **Hierarchy:** a full N-body integration, where parents emerge from the forces; or patched conics with a rule for switching parents. N-body is far too costly for thousands of bodies. Patched conics is what the physics already does.
3. **Neighbour search:** a quadtree, or a hashed uniform grid. The bodies are similar in size and move every step, so rebuilding a grid each step is cheaper and simpler than keeping a tree balanced.

## Decision
- **Body ladder** (`BodyLadder`):
  - Each stage's first Rock and rich Rock spawn are its rungs.
  - A body's real size is its radius against the player plus the player's log scale. When it reaches a higher stage's start plus `CaptureMinRatio` (the smallest body that stage spawns), it becomes that stage's rock, rich bodies taking the rich rung.
  - Stage starts are first estimated from the mass factors, then corrected with the player's real size when it enters each stage, so skill-tree growth keeps them in step.
  - Bodies only climb. Shrinking never turns a star back into a planet.
  - Every growth of a body in the player's system (a merge, a fall-in, a split) goes through `SystemShaping.Grow`, which evolves, then splits if the body is past its limit, then revalues it.
- **Hierarchy** (`HierarchySystem`), patched conics with Hill spheres (r_H = d·cbrt(m / 3M), mass as area):
  - **Adopt:** a body takes a smaller sibling as its moon when the sibling is inside the body's Hill sphere, between `MoonMinRatio` and `MoonMaxRatio` of its size, bound to it (relative speed below escape speed), and the body has a free moon slot and isn't at `MaxMoonDepth`.
  - **Promote:** a moon more than `PromoteMargin` Hill radii from its host, and unbound from it, moves up to its host's parent, if that parent has room.
  - Systems are only rearranged inside the player's system. Foreign systems keep the parents they spawned with.
- **Spatial grid** (`SpatialGrid`, Teschner et al. 2003): a hashed uniform grid of `GridCellSize` cells over the live bodies, rebuilt once a step after contacts, with a counting sort and no allocation. Collisions, moon capture and adoption ask it for nearby bodies instead of scanning all of them. Moon pressure is grouped by host, so a moon is only pushed by its own siblings.
- **Cached per step:** the galaxy score, ownership flags in collisions, and each body's depth in growth are worked out once per step.
- **Review fixes:**
  - `OrbitRings.HandOverMoons` gives a removed body's moons to whoever took it, or to the player's orbit when there is room, or sets them free.
  - `OrbitRings.Place` revalues a captured system's moons.
  - Growth rescales every depth that occurs.
  - Falling in grows the host through `SystemShaping.Grow`.
  - A split keeps the body whole at its limit when the store is nearly full.
  - The clean-up only absorbs the player's own tiny moons.
  - Tethers drawn are budgeted, so they can't crowd bodies out of the renderer.

## Consequences
- A late-game test orbit (about 1,100 bodies, about 100 of them in the orbit, with moons) steps in about 3 ms, down from about 22 ms. The cost now grows with the number of bodies, not its square.
- Grid indices are only valid until the body store next sweeps. A body added during a step isn't in the grid until the next one.
- The ladder needs every stage's spawn list to name a Rock. A stage without one is skipped as a rung.
- Re-parenting changes which systems earn and how many slots are used, so the balance bot was rerun (see `Docs/Prototype/DesignDecisions.md`).
- Open questions: the evolution threshold and the adopt and promote rules are placeholders (Docs/DesignQuestions.md, 16 and 17).
