# 0007: Orbits are integrated physics with pressure and orbit keeping, drawn as tethers, and moons merge on contact

- **Status:** Accepted. Superseded in part by 0008 (breaking apart, escaping)
- **Date:** 2026-11-16
- **Design source:** The designer's playtest notes in chat:
  - the rings were far too wide;
  - each orbiting body should have its own orbit, elliptical if need be, that changes with how the player moves, speeds up and slows down as real orbits do, and spreads away from the others "like a pressure simulation";
  - a body whose orbit hits the player is absorbed, but bodies try not to crash;
  - moons merge on collision, and bigger bodies take moons;
  - tethers from parent to child instead of rings, and orbits may cross;
  - an overgrown merge breaks apart;
  - the aim is whole solar systems around the player, and later galaxies of them.

  [[Run Design]] Orbits still describes ADR 0006's rings. This ADR supersedes ADR 0006's rings, ring capacity and trailing ring centre. Moons of moons and the host index from ADR 0006 stay.

## Context
ADR 0006 put captured bodies on fixed rings. A first replacement placed them in evenly spread shells, but each body was still pulled to an assigned place rather than orbiting. The designer wants real orbits that a whole solar system, and later a galaxy, can be built from.

Research for this decision (sources in the PR):
- Semi-implicit (symplectic) Euler is what most game engines use. Unlike plain Euler or RK4, it keeps orbital energy within a bounded band (Gaffer on Games, "Integration Basics").
- Plummer softening keeps gravity finite near the centre.
- Patched conics, as in Kerbal Space Program, give every body a single parent, so gravity costs O(N) and the hierarchy can go as deep as needed.
- Planetary systems stay stable with spacing of several mutual Hill radii (Chambers, Wetherill and Boss 1996), and rings stay spread by short-range pushes. A compact-support repulsion (as in SPH or boids separation) is the game version of that.
- The lowest point of an orbit follows from position and velocity: periapsis = h² / (μ(1 + e)).

## Options considered
1. **Evenly spread shells with sprung places** (built first): tidy, but nothing really orbits, ellipses are impossible, and it doesn't scale to systems of systems.
2. **Full N-body gravity**: the most real, but O(N²), chaotic, and moons would be flung out all the time.
3. **One parent per body, integrated, with small extra forces** for pressure and orbit keeping.

## Decision
Option 3, in `OrbitPhysicsSystem`.
- **Gravity:** each body orbiting the player feels only the player's softened gravity (`OrbitGravity`). Each moon of a moon feels only its host's, scaled by the host's area. Integrated with semi-implicit Euler, in `OrbitSubsteps` substeps per 60 Hz step.
- **The parent's motion:** a body is carried with its parent's acceleration. For the player, the share it is not carried with (`1 - OrbitCarry`) acts as a push the other way, capped at `OrbitMaxShake`, so steering stretches and swings the orbit without throwing it away. A host's own orbital motion carries its moons fully, as patched conics assume.
- **Pressure:** siblings within `PressureRange` of each other's summed radii push apart, with strength (1 - d/h)² and the lighter giving way more, so bodies spread out by themselves.
- **Orbit keeping:** each body computes its periapsis. If that is below a safe height (`SafePeriapsisGap`, in parent radii), it speeds up toward the circular speed at its height (gain `OrbitKeepGain`, capped at `OrbitKeepThrust`), and pushes outward if it is already below that height. Its radial motion is damped (`OrbitRounding`), which rounds ellipses off, and a slight drag (`OrbitSettling`) lets it settle inward until the crowd's pressure holds it, so the orbit is densest close in.
- **Falling in and escaping:** a body that reaches its parent's surface falls in. The player absorbs it, or a host grows by it. One further than `OrbitEscapeRadius` parent radii flies free.
- **Capture:** a captured body is set on a circular orbit from where it is, going round the same way as every other orbit, so orbits rarely meet head on.
- **Merging** (`OrbitCollisionSystem`), when a player's moon touches something:
  - two of the player's moons: the bigger takes the smaller;
  - anything the player could absorb: the moon takes it and grows;
  - a body too big to absorb: it takes the moon;
  - dust too small to capture: it passes through moons;
  - past the absorb limit: the merged moon breaks into slow pieces near the orbit, which can't be absorbed for a moment.
- **Moons of moons:** bodies catch moons of their own only once the player's orbit is full, so a passing rock goes to the player's own capture first.
- **Drawing:** a tether from each body to its parent (`BodyLook.Tether`, a line drawn in the body shader) replaces the rings.
- All numbers are in `SimTuning`.

## Consequences
- Pressure is O(n²) per parent. That is fine for tens of moons. For hundreds around one parent, a uniform grid with cells about the pressure range wide makes it about O(n) (Teschner et al. 2003).
- Galaxies can use the same parent chain: stars around the player, planets around stars. A flat rotation curve (a halo term added to gravity) and drawing spiral arms are not built yet.
- The orbit-keeping forces are not physical. They are capped, and they only act when an orbit would hit its parent, so most of the motion stays Keplerian.
- The vault's ring rules (belt, one big body per ring) no longer match the game. They should be rewritten in [[Run Design]].
