# 0006: Orbits are sprung rings sorted by size, with moons one level deep

- **Status:** Superseded in part by 0007 (rings, ring capacity, trailing centre)
- **Date:** 2026-11-16
- **Design source:** [[Run Design]], Orbits: rings by object type, "your moons have moons", "soft follow". Replaces the "fixed rings" line of ADR 0002 for orbits only.

## Context
ADR 0002 put captured bodies on fixed rings that move rigidly with the player, filled inside out by how many fit. The designer's new Orbits section asks for three things that model can't do:
- A ring's capacity depends on what is on it. Small bodies share one ring, like a belt. A big body has a ring to itself, unless the tree or a stage allows more.
- Captured bodies catch their own moons, which earn too.
- The rings bend as the player moves, and the bodies on them follow but may fail to keep up.

The body store swaps the last body into a removed one's place, so indices change at every sweep. A moon needs a reference to its host that survives that.

## Options considered
1. **A tree of orbit objects** (a ring class holding bodies, each holding moons): easy to read, but it moves bodies out of the flat arrays every system loops over, and allocates per capture.
2. **Stable body IDs and a lookup per tick**: keeps the arrays, but every moon lookup costs a dictionary access, and the map needs rebuilding.
3. **A host index per body, kept right by the sweep**: the sweep keeps the bodies' order and writes an old-to-new index map as it compacts, then rewrites every host index from it. One extra pass, no allocation.

For the motion:
1. **Integrated gravity per orbiter**: real, but unstable at a 60 Hz step and hard to keep on a ring.
2. **A trailing ring centre plus a spring**: the centre eases toward the player, and each body is sprung toward its place on its ring. Past a set distance it breaks away and flies free.

## Decision
Option 3 for references, and the trailing centre with a spring for motion.

- `BodyPhase.Moon` is a new phase. `BodyStore.Host` and `BodyStore.MoonCount` hold the relationship. A moon whose host is gone, absorbed or sinking flies free.
- Ring 0 is the belt, shared by every body under `MajorOrbiterRatio`. Each ring outside it holds `BodiesPerMajorRing` big bodies. The player's orbit slots still cap the total.
- Every body is still captured just outside the belt, and big ones then move out to their ring. Capturing from the big rings' own radius made the capture zone so wide that the orbit filled with the best bodies at once, and the balance bot won in 11 runs instead of 15.
- Moons are one level deep: only bodies in the player's orbit catch them. Their income is `MoonValueShare` of a normal orbiter's.
- All of the numbers are in `SimTuning` and marked DESIGN-TBD.

## Consequences
- Every system that deals with captured bodies has to handle `Moon` as well as `Orbiting`. `OrbitRings.IsPlayersMoon` is the one check for "earns for the player".
- The sweep now copies every body after the first removed one, instead of one body per removal. That is one linear pass per sweep and has not shown up in the balance runs.
- Bodies in orbit have real velocities now, so later rules (collisions with orbiters, stealing) can use them.
- Rivals and bigger bodies can hold moons too once they collect them, because the host check accepts free hosts.
