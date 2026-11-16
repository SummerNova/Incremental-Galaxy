# 0002: The run is a fixed-step, data-oriented simulation in Core

- **Status:** Accepted
- **Date:** 2026-11-15
- **Design source:** Technical only. The rules it runs are described in the vault, in [[Run Design]] and [[Progression Design]].

## Context
A run has hundreds to thousands of bodies that are pulled, absorbed, captured and respawned. The brief asks for physics that feel responsive, growth across more than fifteen orders of magnitude of mass, and rules that can be tested and balanced without the engine.

## Options considered
1. **Unity 2D physics, one GameObject per body**: least code, but the rules would live in MonoBehaviours, results would depend on the frame rate, and thousands of rigidbodies with gravity scripts do not scale.
2. **Our own simulation in Core**: more code, but deterministic, engine-free and fast.
3. **DOTS**: scales furthest, but adds packages and a second way of writing everything, for a body count that plain arrays already handle.

## Decision
Option 2.

- `RunSimulation` steps at a fixed 60 Hz. `RunController` feeds it frame time and views draw between steps.
- Bodies live in `BodyStore` as parallel arrays. Each system is one loop over them. No body has an `Update`.
- All randomness comes from one seeded generator, so a seed and the inputs reproduce a run exactly.
- Space is measured in player radii. The player's radius is always 1, and growing shrinks the world around it. This keeps every position and size near 1 however large the player gets, so `float` never loses precision. The camera turns the accumulated scale into zoom.
- Orbits are fixed rings, not integrated gravity.

## Consequences
- Tests place bodies exactly and step one tick. The balance simulator plays a 40-minute playthrough in under a minute.
- The same rules could later compute offline progress.
- Collision is our own code: circles only, with no spatial partition yet. At a few thousand bodies the contact loop is the first thing to profile.
- Nothing uses Unity physics, so its layers, colliders and callbacks are not available to gameplay.
