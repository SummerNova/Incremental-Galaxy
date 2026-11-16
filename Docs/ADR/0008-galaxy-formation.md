# 0008: The orbit grows into a galaxy: tether, spiral arms, nested systems, and a galaxy count to win

- **Status:** Accepted
- **Date:** 2026-11-16
- **Design source:** The designer's playtest notes in chat:
  - the endgame should be gathering smaller black holes and solar systems, not a capture count the player mostly absorbs;
  - the orbit should form a Milky Way look as it grows;
  - an overgrown moon splits in two and both stay, and with no slots left the smallest in orbit is taken in, which can be one of the halves;
  - moons are pulled back harder the further they stray while tethered, and the galaxy's spreading makes room;
  - fractal structures should build up into a full galaxy, with many more bodies, and bigger ones, and ones with moons, counting more;
  - collision pieces start at the point of impact and fly out to both sides, across the hit;
  - and two answers to my questions: slots grow with mass from the Black Hole stage on, and the galaxy count is a count of bodies, moons included, with bigger ones counting a little more (1, 3, 5).

  Supersedes ADR 0007's breaking apart and escaping. The rest of ADR 0007 stands.

## Context
After ADR 0007, playtesting showed four problems:
- moons left the player when it moved;
- an overgrown moon breaking up felt wrong;
- the win (capture 300 bodies) didn't match play, because the player absorbed most of them;
- nothing about the orbit looked like a galaxy.

The designer wants the endgame to be a galaxy of systems within systems.

## Decision
- **Tether** (`OrbitPhysicsSystem.Tether`): past a start distance, a body is pulled back toward its parent with a force that grows with the square of how far past it is, and its radial speed is damped like a spring's. The start distance grows with the square root of the number of bodies around that parent, so a big orbit has room to spread. Escaping is now only a safety net at 40 parent radii.
- **Floor:** below a safe height over the parent's surface, a body is pushed out, at full strength at contact. Without this, the pressure of a crowd squeezed the inner bodies into the player.
- **Spiral arms** (`OrbitPhysicsSystem.Arms`): around a parent with at least `ArmMinBodies` bodies, each body is nudged along its orbit toward the nearest of `ArmCount` logarithmic spiral arms (pitch `ArmPitchDegrees`). The nudge is a share of local gravity, fading in until `ArmFullBodies`. The arm pattern turns slower than the bodies, as density waves do in real spiral galaxies, so bodies drift through the arms, crowding in them. This is a game version of density-wave theory, not an N-body simulation.
- **Nested systems:** a moon can host moons down to `MaxMoonDepth` (3). Physics moves moons a level at a time, so each host has moved before its moons. Growth rescales nested moons relative to their hosts, deepest first.
- **Splitting** (`OrbitCollisionSystem.Split`): a body past its size limit (the absorb limit in the player's orbit, or half its host for a moon) splits into two halves of equal area. Both stay, and they can't merge again for `SplitGraceSeconds`. If the system then has more bodies than slots, its smallest is taken in.
- **Merging needs an impact:** two of the player's bodies only combine when they meet at least `MoonMergeSpeed` fast. Slower touches push them apart. Without this, a crowded spiral arm merged itself away.
- **Collision pieces** (`Fragments.ChipAtImpact`, `EjectSideways`): pieces start at the point of impact and spray to both sides, across the line of the hit, with a short no-absorb grace so an impact next to the player doesn't hand them straight to it. Blasts (the shockwave) still throw pieces away from the blast.
- **Endgame:**
  - From the first stage with `GrowsOrbitSlots` (Black Hole), orbit slots grow by `SlotsPerMassDoubling` for every doubling of mass, and keep growing.
  - Rocks in the late stages spawn with up to `SystemMoons` moons, so space holds whole systems, and the black-hole stages' rich rock is a small black hole.
  - The win is `GalaxyCount.Score`, the number of bodies in the player's system at every depth, each worth 1, 3 or 5 by size. Size is measured against the player as it was when it entered the stage, so growing doesn't lower the count.

## Consequences
- Pressure is still O(n²) per parent. Galaxies in the hundreds of bodies will want the uniform-grid neighbour search noted in ADR 0007.
- The arm look depends on the number of bodies around one parent. Small systems stay round by design.
- `RunState.StageCaptures` is now only a statistic for the balance bot. The vault's "Winning" section (300 bodies) no longer matches.
