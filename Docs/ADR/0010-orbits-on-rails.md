# 0010: Orbits run on rails: Kepler ellipses steered into lanes

- **Status:** Accepted
- **Date:** 2026-11-17
- **Design source:**
  - The designer's brief in chat: "the orbiting doesn't work"; "a very juicy planetarium"; the orbiting objects "organise themselves in pretty patterns, and keep inside of the screen"; "things in the orbit affect each other to keep in pretty formations, but also feel fluid as I move around"; "the physical mechanics take inspiration from real astrophysics, and use a simplified and manageable version".
  - [[Run Design]], Orbits: bodies circle the player on rings, small ones sharing a ring like a belt, and "the orbit rings deform as you move".
  - Earlier chat notes that still stand: every body has its own orbit, which can be elliptical, speeds up and slows down as real orbits do, changes with how the player moves, and tries not to crash.

  Supersedes the motion parts of ADR 0007 (integrated gravity, pressure, orbit keeping) and of ADR 0008 (the tether force, the arm nudge). One parent per body, moons of moons, merging, splitting and the galaxy count stay.

## Context
`Docs/Prototype/Playtest-2026-11-17.md` measured the orbit ADR 0007 and 0008 built:
- bodies sit to one side of the player (lopsidedness 0.3 to 0.76) and take 12 to 30 seconds a turn late on;
- there is no shared shape: every body settles at its own distance, and up to 15% overlap;
- the orbit reaches 1.1 to 1.4 times the view's half height late on, with up to 28% of bodies off screen.

The cause is the approach, not the tuning. Every organising idea was a force (pressure, guard thrust, tether, arm nudge) added to integrated gravity. Forces between dozens of bodies feed energy into each other's orbits, so the result is a swarm, and no amount of tuning makes a swarm into rings. The player also moves at 7 radii a second, faster than any orbit (3 to 5), so the free physics is dominated by being dragged along.

## Options considered
1. **Keep integrating, tune the forces.** Tried through two pull requests. The swarm stays a swarm.
2. **Fixed places on rings, with springs** (ADR 0006). Tidy, but nothing orbits and nothing can be elliptical. The designer rejected it.
3. **Orbits on rails.** Each body's orbit is stored as an exact Kepler ellipse. Disturbances change the ellipse by the real rules, and slow, real damping mechanisms steer it back into shape. This is how long-term orbit dynamics is worked out in astronomy: fast motion along the orbit is exact, and only the slow change of the orbit itself is modelled (`Docs/Prototype/Research/Astrophysics-Orbits-and-Collisions.md`, A2 and A3).

## Decision
Option 3, in `OrbitMotionSystem`, with the maths in `KeplerOrbit` and the layout in `OrbitLanes`.

**The orbit.** Every body in a system (in the player's orbit, or a moon of any body) holds a `KeplerOrbit` around its parent: a size, an eccentricity vector that points at its closest point, and a mean longitude. Each step the orbit advances by Kepler's equation, and the body's position and velocity are read from it. So orbits are true ellipses, faster close in and slower far out, and inner lanes lap outer ones (research A1).

**Moving shakes it.** The system follows the player, but not all the way. The share of each change in the player's velocity that the orbits don't follow (`1 - OrbitGrip`) hits every orbit as a kick, and the kick changes the ellipse by the real rule: position stays, velocity changes, and the new orbit follows from both (research A3).
- A start, a stop or a turn stretches the orbits into ellipses, and shifts their size.
- The orbits only register changes of velocity up to `OrbitFollowAcceleration`. A dash or a bounce is spread over several steps, so its start and its end mostly cancel and it leaves a wobble.
- Moons of moons feel a smaller share (`OrbitMoonSway`).
- The grip (0.975) is set against the lane spacing below: setting off and stopping sway the orbits inside their lanes, and a dash or a full reversal makes lanes cross.

**What puts it back in order.** Each is a real mechanism, reduced to one slow rule:
- **Rounding off.** The eccentricity fades with time constant `OrbitRoundingSeconds`. Real orbits round off through tides, and rings through gentle collisions (research C1, C2).
- **Lanes.** Each parent's bodies are sorted into lanes, and each orbit's size drifts to its lane with time constant `OrbitMigrationSeconds`, as young planets migrate until they lock into chains (research C4).
  - Lane radii step by at least `OrbitLaneRatio`. At 1.587 the inner lane turns exactly twice for each turn of the next, the 2:1 rhythm of Io, Europa and Ganymede (research B5).
  - A lane is also pushed out far enough to clear the bodies in it and inside it, moons included, with room for each lane's bodies to sit off it by the spacing lift and by `OrbitLaneSway`. Real systems space heavier bodies wider (research B3).
  - Small bodies fill the inner lanes and share them like a belt. Bodies with systems of their own take the outer lanes, where there is room for them (research B1).
- **Even spacing along a lane.** Bodies sharing a lane trade small changes in orbit size until the gaps between them match their sizes. To fall back, a body rises to a slightly wider, slower orbit. To catch up, it drops. That is how real co-orbital bodies and spacecraft do it (research A3, B6), and it is capped at `OrbitPhaseLift` so lanes stay thin.
- **Trying not to crash.** An orbit whose closest point is below a safe height (`OrbitSafeGap`) rounds off `OrbitRescueRate` times faster. A body that reaches its parent's surface anyway falls in.

**The tether is now exact.** A kick that would unbind an orbit, reverse it, stretch it past `OrbitMaxEccentricity`, carry it beyond `OrbitReachFactor` times the outermost lane, or drop its closest point below the safe height is scaled down until it doesn't. Nothing is thrown away, or into the player, by moving. The orbit's reach is known in advance, which is what lets the camera frame it (ADR 0011).

**When the player's own bodies meet.** They combine only when their orbits cross, which takes rough steering.
- Bodies sharing a lane never combine. Real co-orbital bodies approach, trade places and part without touching (research B6).
- A body that has just joined a lane, by capture or by moving from another lane, can't combine for `OrbitTransitSeconds`, while it travels there.
- The old speed threshold (`MoonMergeSpeed`) is gone. Within a system, bodies meet well below their mutual escape speed, and real collisions that slow merge (research F1).

**Moons of moons** use the same rules around their host, on a lane at `MoonLaneRadius` host radii, with gravity scaled by the host's area and `MoonGravityScale`. A host's own orbit carries its moons fully, as before.

**Removed:**
- softened gravity and its substeps, pressure, the periapsis thrust and floor, the settling drag, the tether force, the spiral arm nudge, and escaping, with `OrbitPhysicsSystem` and their tuning values;
- pushing touching bodies apart: positions come from orbits now;
- a moon stepping up to its host's parent (ADR 0009): on rails a moon never drifts out of its host's reach. Adopting a smaller neighbour as a moon stays.

## Consequences
- The motion is exact and cheap: one Kepler solve per body per step, and one small sort per parent.
- A system left alone comes to rest as evenly filled, resonant lanes. Order is the resting state, not something the forces have to win.
- Other systems must not move a body in a system by writing its position. They change its orbit, or call `OrbitRings.Seat` to read a new orbit from where they put it.
- Stage-specific shapes (rosettes near a black hole, spiral arms in a galaxy) become targets for the same rules: a different resting eccentricity and direction per lane. That is a later decision.
- The galaxy's spiral arms are gone until then.
- Mutual gravity between moons is still not simulated. Bodies only "affect each other" through lanes, spacing and collisions.
