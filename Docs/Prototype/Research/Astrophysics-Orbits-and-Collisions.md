# Astrophysics for Orbits and Collisions: an Evidence Base

Date: 2026-11-17

This document gathers real astrophysical mechanisms for orbits, spacing, damping, growth and collisions, each with its simplest math, a real case and checked sources, for a 2D game about a celestial body that grows from asteroid to supermassive black hole. It supplies physics only; every game hook is an option for the designer, not a decision.

**Notation.** `G`: gravitational constant. `M`: central mass; `mu = G*M`. `r`: distance from the centre; `v`: speed. `a`: semi-major axis (half the long axis of an orbit). `e`: eccentricity (0 is a circle). `n = sqrt(mu/a^3)`: mean angular speed. `T = 2*pi/n`: period. "Worked" marks a number computed here from the cited formulas and data.

## A. Orbit basics

### A1. Kepler's laws, vis-viva, circular and escape speed

**What happens.** A small body bound to a heavy one moves on an ellipse with the heavy body at one focus. It is fastest at the nearest point (periapsis) and slowest at the farthest (apoapsis), sweeping equal areas in equal times. Wider orbits take longer: period squared is proportional to semi-major axis cubed.

**Simplest math.** `T = 2*pi*sqrt(a^3/mu)`. Vis-viva: `v^2 = mu*(2/r - 1/a)`. Circular speed `v_circ = sqrt(mu/r)`. Escape speed `v_esc = sqrt(2*mu/r) = 1.414*v_circ`.

**Real example.** A geostationary satellite circles Earth 42,164 km from its centre at 3.075 km/s (`mu` = 398,600 km^3/s^2). Escape from there takes 4.35 km/s (worked).

**Game hook (option).** Spawn speed alone could set the orbit type: circle at `v_circ`, ellipse up to `v_esc`, flyby above.

**Sources.** [NASA: Kepler's laws](https://science.nasa.gov/resource/orbits-and-keplers-laws/) · [Wikipedia: Vis-viva equation](https://en.wikipedia.org/wiki/Vis-viva_equation) · orbital-mechanics.space: [circular](https://orbital-mechanics.space/the-orbit-equation/circular-orbits.html), [elliptical](https://orbital-mechanics.space/the-orbit-equation/elliptical-orbits.html), [escape](https://orbital-mechanics.space/the-orbit-equation/parabolic-trajectories.html)

### A2. From position and velocity to an orbit, and back

**What happens.** One position and one velocity fix the whole orbit. Energy sets its size, angular momentum its roundness and direction, and the eccentricity vector points at periapsis. The reverse mapping gives position and velocity anywhere on the ellipse.

**Simplest math (2D).** For position `(x, y)` and velocity `(vx, vy)`:

- Energy per unit mass `E = v^2/2 - mu/r`; `a = -mu/(2*E)`; bound if `E < 0`.
- Angular momentum `h = x*vy - y*vx` (positive is counter-clockwise).
- Eccentricity vector `(ex, ey) = (vy*h/mu - x/r, -vx*h/mu - y/r)`; its length is `e`, its direction `w = atan2(ey, ex)` points at periapsis.
- Back: at true anomaly `f` (angle from periapsis), `r = (h^2/mu)/(1 + e*cos(f))`, position `r*(cos f, sin f)`, velocity `(mu/h)*(-sin f, e + cos f)`; rotate both by `w`.
- In time: mean anomaly `Ma = n*t`; solve Kepler's equation `Ma = EA - e*sin(EA)` by Newton's method; `tan(f/2) = sqrt((1 + e)/(1 - e))*tan(EA/2)`.

**Real example (worked).** At the geostationary radius, a sideways speed of 3.5 km/s instead of 3.075 gives `a` = 59,900 km and `e` = 0.30; the period grows from 23.9 to 40.5 hours.

**Game hook (option).** Orbiters could be stored as elements and moved "on rails", converting to position and velocity only when disturbed: exact and cheap for thousands of bodies.

**Sources.** orbital-mechanics.space: [elements from state vector](https://orbital-mechanics.space/classical-orbital-elements/orbital-elements-and-the-state-vector.html), [elliptical orbits](https://orbital-mechanics.space/the-orbit-equation/elliptical-orbits.html), [Kepler's equation](https://orbital-mechanics.space/time-since-periapsis-and-keplers-equation/elliptical-orbits.html)

### A3. What a sudden kick does

**What happens.** A forward push does not make a body circle faster. It raises the far side of the orbit; the larger orbit has a longer period, so the body falls behind. A backward push does the reverse. A push straight in or out leaves the orbit's size unchanged to first order and only makes it oval.

**Simplest math.** Near-circular orbit, small kick (Gauss's planetary equations as `e` goes to 0):

- Along-track `dv_t`: `da/a = 2*dv_t/v`, `de = 2*dv_t/v`, `dT/T = 3*dv_t/v`.
- Radial `dv_r`: `da = 0`, `de = dv_r/v`.

In a frame turning with the orbit (Hill, or Clohessy-Wiltshire, equations; `x` outward, `y` forward): `x'' = 3*n^2*x + 2*n*y'`, `y'' = -2*n*x'`. After a forward kick `dv`: `x = (2*dv/n)*(1 - cos(n*t))`, `y = (dv/n)*(4*sin(n*t) - 3*n*t)`. The body drifts backward at an average `3*dv`.

**Real example.** The DART impact slows the asteroid moon Dimorphos by 2.70 mm/s and cuts its 11 h 55 min period by 33 minutes. `dT/T = 3*dv/v` with `v` = 0.177 m/s (a 1.2 km orbit) gives 33 minutes (worked).

**Game hook (option).** Hits and thrusts could edit orbital elements directly through these rules, without numerical integration.

**Sources.** [J. Hahn, AST 608 notes (PDF)](https://gemelli.spacescience.org/~hahnjm/ast_608/2004spring/4-perturb.pdf) · [Wikipedia: Clohessy-Wiltshire equations](https://en.wikipedia.org/wiki/Clohessy%E2%80%93Wiltshire_equations) · [Cheng et al. 2023](https://arxiv.org/abs/2303.03464) · [Thomas et al. 2023](https://arxiv.org/abs/2303.02077) · [Wikipedia: Dimorphos](https://en.wikipedia.org/wiki/Dimorphos)

### A4. Epicycles and the guiding centre

**What happens.** A slightly oval orbit equals a small loop (epicycle) riding on a point that moves on a perfect circle (the guiding centre). The loop is traced at the epicyclic frequency `kappa`. Around a point mass `kappa` equals the orbital angular speed `Omega`, so the path closes into a fixed ellipse. Where orbital speed is the same at all radii (a flat rotation curve, as in galaxy disks), `kappa = 1.414*Omega` and the path becomes an open rosette.

**Simplest math.** `kappa^2 = R*d(Omega^2)/dR + 4*Omega^2`. Point mass: `kappa = Omega`. Flat rotation curve: `kappa = sqrt(2)*Omega`. Rigid rotation: `kappa = 2*Omega`. Offsets from the guiding centre: radial `x = X*cos(kappa*t)`, forward `y = -(2*Omega/kappa)*X*sin(kappa*t)`, with `X = a*e`: an ellipse of axis ratio `2*Omega/kappa`.

**Real example.** Stars near the Sun make about 5 radial oscillations per 4 trips around the Galaxy.

**Game hook (option).** Each orbiter could be a guiding circle plus an epicycle: damping shrinks `X`, impacts grow it.

**Sources.** [A. Quillen, AST 233 notes (PDF)](https://astro.pas.rochester.edu/~aquillen/ast233/lectures/lecture_Spiral.pdf) · [J. Bovy, galaxiesbook.org 9.3](https://galaxiesbook.org/chapters/II-03.-Orbits-in-Disks_3-Close-to-circular-orbits:-the-epicycle-approximation.html) · [Wikipedia: Epicyclic frequency](https://en.wikipedia.org/wiki/Epicyclic_frequency)

## B. Stability and spacing

### B1. Hill sphere

**What happens.** The Hill sphere is the zone where a body's gravity beats the tidal pull of the larger body it orbits. Moons must stay inside, but only part of it is safe. Prograde moons (circling the way the planet orbits) survive in about the inner half, less on eccentric orbits. Retrograde moons (circling the opposite way) survive almost to the edge.

**Simplest math.** `R_H = a*(m/(3*(M + m)))^(1/3)` for mass `m` orbiting `M` at distance `a`. Fitted limits: prograde `a_max = 0.4895*R_H*(1 - 1.0305*e_p - 0.2738*e_s)`; retrograde `a_max = 0.9309*R_H*(1 - 1.0764*e_p - 0.9812*e_s)`; `e_p`, `e_s`: eccentricities of planet and moon. With both at 0.2 the prograde limit is 0.36 `R_H` (worked).

**Real example.** Earth's Hill radius is 1.5 million km; the Moon orbits at 384,400 km, a quarter of it. The giant planets' irregular moons reach about 0.5 `R_H`.

**Game hook (option).** Each orbiter could own a moon zone of 0.5 `R_H` (0.9 for retrograde); moons pushed beyond pass to the parent body.

**Sources.** [Wikipedia: Hill sphere](https://en.wikipedia.org/wiki/Hill_sphere) · [Domingos, Winter & Yokoyama 2006](https://academic.oup.com/mnras/article/373/3/1227/1065134) · [Jewitt & Haghighipour 2007](https://ar5iv.labs.arxiv.org/html/astro-ph/0703059) · [NASA: Moon facts](https://science.nasa.gov/moon/facts/)

### B2. Roche limit

**What happens.** Close to a heavy body, the tidal stretch across a satellite exceeds the satellite's own gravity and pulls a loosely bound satellite apart. Inside this distance debris stays spread as a ring; outside, it clumps into moons. The limit is not sharp: it depends on the satellite's density, shape and strength.

**Simplest math.** Rigid satellite: `d = R*(2*rho_M/rho_m)^(1/3) = 1.26*R*(rho_M/rho_m)^(1/3)`. Fluid satellite: `d = 2.44*R*(rho_M/rho_m)^(1/3)`. `R`, `rho_M`: radius and density of the primary; `rho_m`: density of the satellite.

**Real example.** For Moon-density material around Earth the limit is about 2.9 Earth radii. Almost all known rings lie inside their planet's limit; the ring of dwarf planet Quaoar, at almost 7.5 Quaoar radii, lies far outside and is not yet explained.

**Game hook (option).** Inside the limit, merging could be off and weak bodies shredded into ring particles; outside, particles clump into moonlets.

**Sources.** [Wikipedia: Roche limit](https://en.wikipedia.org/wiki/Roche_limit) · [Tiscareno, Planetary Rings](https://ar5iv.labs.arxiv.org/html/1112.3305) · [Salmon & Canup 2012](https://ar5iv.labs.arxiv.org/html/1210.0932) · [ESA: Quaoar's ring](https://www.esa.int/Science_Exploration/Space_Science/Cheops/ESA_s_Cheops_finds_an_unexpected_ring_around_dwarf_planet_Quaoar)

### B3. How closely orbits can be packed

**What happens.** Neighbouring planets tug each other at every pass. Two planets on circular orbits can never meet if their gap exceeds a critical value. For three or more there is no such guarantee: wider spacing only delays instability, and the delay grows roughly exponentially with spacing.

**Simplest math.** Mutual Hill radius `R_mH = ((a1 + a2)/2)*((m1 + m2)/(3*M))^(1/3)`; spacing `K = (a2 - a1)/R_mH`. Two planets: no close encounters if `K > 2*sqrt(3) = 3.46`. Many planets: `K` near 10 survives billions of orbits if orbits are circular and coplanar, near 12 with eccentricities of 0.02.

**Real example.** Kepler systems with four or more transiting planets cluster around `K` = 12, at the edge of long-term stability.

**Game hook (option).** Lanes could be spaced by `K` instead of distance, so heavier bodies claim wider lanes: below 3.5 a pair must interact, 10 and above is calm.

**Sources.** [Pu & Wu 2015](https://arxiv.org/abs/1502.05449) ([full text](https://ar5iv.labs.arxiv.org/html/1502.05449)) · [Obertas et al. 2017](https://arxiv.org/abs/1703.08426) · [Wikipedia: Hill sphere](https://en.wikipedia.org/wiki/Hill_sphere)

### B4. Titius-Bode rule

**What happens.** An 18th-century rule matches planet distances to a doubling sequence. It fits Ceres and Uranus, fails for Neptune, and has no accepted physical basis. What survives is weaker: stable systems tend to be regularly spaced, each orbit a similar ratio beyond the last.

**Simplest math.** `a_n = 0.4 + 0.3*2^n` AU, with `n` = minus infinity, 0, 1, 2, ...

**Real example.** Uranus: predicted 19.6 AU, observed 19.22. Neptune: predicted about 39, observed about 30. Random systems built with a stability rule fit such laws about as well as the Solar System.

**Game hook (option).** Geometric lane spacing is defensible as the look of a stable system; the specific Bode numbers are not physics.

**Sources.** [Wikipedia: Titius-Bode law](https://en.wikipedia.org/wiki/Titius%E2%80%93Bode_law) · [Hayes & Tremaine 1998](https://arxiv.org/abs/astro-ph/9710116)

### B5. Mean-motion resonances

**What happens.** Two bodies are in mean-motion resonance when their periods form a small-integer ratio, so they meet at the same places again and again and the tugs add up. If the meetings always fall far from closest approach, the resonance protects both. If the tugs pump eccentricity until orbits cross, it clears a gap.

**Simplest math.** A resonance with period ratio `T/T_p` to a body at `a_p` lies at `a = a_p*(T/T_p)^(2/3)`. Jupiter (5.2 AU), 3:1: `5.2*(1/3)^(2/3)` = 2.50 AU (worked). A chain is held by a resonant angle: `L_Io - 3*L_Europa + 2*L_Ganymede = 180 degrees`, with `L` the mean longitude (average angle along the orbit), so the three never line up on one side.

**Real examples.**

- Io, Europa, Ganymede: 4, 2 and 1 orbits in the same time (Laplace resonance).
- Pluto's small moons Styx, Nix, Kerberos, Hydra: periods near 3, 4, 5, 6 times Charon's.
- Neptune and Pluto, 3:2: the orbits cross, yet the pair never comes within 17 AU.
- TRAPPIST-1: seven planets, neighbour period ratios near 8:5, 5:3, 3:2, 3:2, 4:3, 3:2.
- Kepler-223: four planets, periods in ratio 3:4:6:8.
- Kirkwood gaps: the asteroid belt is depleted at Jupiter's 3:1 (2.502 AU), 5:2 (2.825), 7:3 (2.958) and 2:1 (3.279) resonances, where orbits turn chaotic and become planet-crossing within a few million years.

**Game hook (option).** Near-resonant orbiters could snap to exact ratios and hold the resonant angle with a weak restoring force; chosen ratios could act as gaps that expel small bodies.

**Sources.** [Wikipedia: Orbital resonance](https://en.wikipedia.org/wiki/Orbital_resonance) · [NASA: Europa](https://science.nasa.gov/jupiter/jupiter-moons/europa/europa-facts/) · [NASA: Pluto's moons](https://science.nasa.gov/missions/hubble/hubble-finds-two-chaotically-tumbling-pluto-moons) · [Wikipedia: Pluto](https://en.wikipedia.org/wiki/Pluto) · [Gillon et al. 2017](https://arxiv.org/abs/1703.01424) · [Luger et al. 2017](https://arxiv.org/abs/1703.04166) · [Mills et al. 2016](https://arxiv.org/abs/1612.07376) · [JPL: main-belt histogram](https://ssd.jpl.nasa.gov/diagrams/mb_hist.html) · [Wikipedia: Kirkwood gap](https://en.wikipedia.org/wiki/Kirkwood_gap)

### B6. Co-orbital bodies

**What happens.** Bodies can share one orbit. Trojans sit near the points L4 and L5, 60 degrees ahead of and behind a planet, each forming an equilateral triangle with planet and star. In a horseshoe orbit two bodies on almost the same lane approach, trade inner and outer lanes through mutual gravity, and separate without touching. A Klemperer rosette, equal bodies evenly spaced on one ring, is an exact solution but an unstable one.

**Simplest math.** L4 and L5 are stable only if `M1/M2 > 24.96` (`M1`: central body; `M2`: planet; the Trojan is far lighter). In a rosette any small displacement grows.

**Real example.** Saturn's moons Janus and Epimetheus orbit 50 km apart and swap lanes about every four years.

**Game hook (option).** L4 and L5 could be companion slots on any lane, and two similar bodies could share a lane as a horseshoe pair; rosettes need active damping to survive.

**Sources.** [NASA: Lagrange points](https://science.nasa.gov/resource/what-is-a-lagrange-point/) · [Wikipedia: Lagrange point](https://en.wikipedia.org/wiki/Lagrange_point) · [NASA: Epimetheus](https://science.nasa.gov/saturn/moons/epimetheus/) · [Wikipedia: Klemperer rosette](https://en.wikipedia.org/wiki/Klemperer_rosette)

## C. What damps and organises orbits

### C1. Tides: locking, circularising, migrating

**What happens.** Gravity stretches a neighbour into a slight oval. If the neighbour spins, or its distance varies, the bulge is dragged out of line and friction turns motion into heat. Spins slow until one face points at the partner (tidal locking), oval orbits round off, and orbits drift. A moon orbiting more slowly than its planet spins is pushed outward; one orbiting faster than the planet spins, or retrograde, spirals inward.

**Simplest math.** Tidal stretch across a body of radius `r` at distance `d` from mass `M`: `a_tide = 2*G*M*r/d^3`. Locking time scales as `d^6`.

**Real example.** The Moon recedes 3.8 cm per year. Phobos nears Mars by 1.8 m per century and should crash or break into a ring in about 50 million years. All 19 round moons are locked to their planets. Resonance keeps Io's orbit oval, so tides flex its surface by up to 100 m and power its volcanoes.

**Game hook (option).** Close orbiters could slowly lose eccentricity and spin, with strength falling steeply with distance.

**Sources.** NASA: [tidal locking](https://science.nasa.gov/moon/tidal-locking/), [Phobos](https://science.nasa.gov/mars/moons/phobos/), [Io](https://science.nasa.gov/jupiter/jupiter-moons/io/facts/) · Wikipedia: [Tidal acceleration](https://en.wikipedia.org/wiki/Tidal_acceleration), [Tidal locking](https://en.wikipedia.org/wiki/Tidal_locking), [Tidal force](https://en.wikipedia.org/wiki/Tidal_force), [Tidal circularization](https://en.wikipedia.org/wiki/Tidal_circularization)

### C2. Collisional damping in rings

**What happens.** Ring particles bump gently and often. Each bump is inelastic: energy is lost but angular momentum is kept. For a fixed angular momentum the lowest-energy state is a flat disk of circular orbits, so a ring flattens and rounds itself. Leftover random speeds are about a millimetre per second.

**Simplest math.** Motion across the ring plane obeys `z'' = -n^2*z`, so thickness is about `c/n`, with `c` the random speed. A bounce multiplies relative speed by a restitution factor below 1.

**Real example.** Saturn's rings extend 282,000 km from the planet yet are about 10 m thick. With `c` = 1 mm/s and a 14-hour orbit, `c/n` is 8 m (worked).

**Game hook (option).** Debris could lose a fraction of its velocity relative to the local circular velocity each tick; messy clouds then settle into thin rings and belts by themselves.

**Sources.** [NASA: Saturn facts](https://science.nasa.gov/saturn/facts/) · [Tiscareno, Planetary Rings](https://ar5iv.labs.arxiv.org/html/1112.3305) · [Latter, Ogilvie & Rein, Planetary rings](https://ar5iv.labs.arxiv.org/html/1701.04312)

### C3. Shepherd moons and gaps

**What happens.** A moon and the ring particles it passes exchange angular momentum, and material ends up pushed away from the moon's orbit. A moon inside a ring holds a gap open; a moon beside a ring sharpens its edge. Particles inside the moon's orbit overtake it and those outside lag, so its wavy wakes lead on the inner edge and trail on the outer. Distant moons act through resonances.

**Simplest math.** A particle offset radially by `x` drifts past the moon at `1.5*n*x` (Hill equations, A3), so the wake wavelength is `3*pi*x` (worked). Resonance radius: B5.

**Real example.** Pan (14 km radius) keeps the 325 km Encke Gap open. Daphnis (8 km across) orbits in the 42 km Keeler Gap and raises edge waves 0.5 to 1.5 km high. Prometheus confines the inner edge of the narrow F ring; Pandora, long called its second shepherd, tends to disrupt it. The 4,700 km Cassini Division starts at the B ring's outer edge, where particles orbit twice per orbit of Mimas: 186,000 km times 0.63 is 117,000 km (worked).

**Game hook (option).** Each moon could repel debris within a few of its Hill radii; gaps, sharp edges and wakes then appear at low cost.

**Sources.** NASA: [Pan](https://science.nasa.gov/saturn/moons/pan/), [Daphnis](https://science.nasa.gov/saturn/moons/daphnis/), [Daphnis edge waves](https://science.nasa.gov/photojournal/tiny-moon-looming-shadows), [Prometheus](https://science.nasa.gov/saturn/moons/prometheus/), [Pandora](https://science.nasa.gov/saturn/moons/pandora/), [Mimas](https://science.nasa.gov/saturn/moons/mimas/) · [Hedman et al. 2010](https://ar5iv.arxiv.org/html/0911.2438) · [Wikipedia: Rings of Saturn](https://en.wikipedia.org/wiki/Rings_of_Saturn)

### C4. Disk migration and capture into resonance

**What happens.** A young planet and the gas disk around its star exchange angular momentum, so the planet's orbit drifts, usually inward. Planets that approach each other slowly while drifting can lock into resonance and then travel together. Long resonant chains are the fingerprint. Capture fails when the approach is too fast or the orbits too eccentric.

**Simplest math.** No compact formula. Rule: capture needs converging orbits and slow ("adiabatic") drift, crossing the resonance over many resonant oscillations. Eccentricities near 0.02 already defeat capture for small planets.

**Real example.** TRAPPIST-1's chain is read as evidence that its planets formed farther out and migrated inward. Kepler-223's chain is judged too finely tuned to come from scattering.

**Game hook (option).** Orbiters could drift slowly inward while loose material remains, with resonance snapping (B5); chains then assemble themselves.

**Sources.** [Kley & Nelson 2012](https://arxiv.org/abs/1203.1184) · [Batygin 2015](https://arxiv.org/abs/1505.01778) · [Mills et al. 2016](https://arxiv.org/abs/1612.07376) · [Gillon et al. 2017](https://arxiv.org/abs/1703.01424)

## D. Small bodies

### D1. Rubble piles, the spin barrier, YORP and binaries

**What happens.** Many small asteroids are rubble piles: loose heaps of rock held by weak gravity, up to half empty space, formed when fragments of a shattered parent fall back together. A rubble pile spinning faster than about once per 2.2 hours would throw material off its equator, so almost no asteroid larger than 150 m spins faster. Sunlight slowly changes the spin of small bodies (the YORP effect: a torque from scattered light and emitted heat). At the limit, mass shed from the equator gathers into a small moon.

**Simplest math.** Break-up spin `omega_crit = sqrt(4*pi*G*rho/3)`; period `P = sqrt(3*pi/(G*rho))`, 2.3 hours for `rho` = 2,000 kg/m^3 (worked).

**Real example.** Bennu: 490 m across, 1,190 kg/m^3, 4.3-hour spin. Ryugu: 1.19 g/cm^3, over 50% porosity, a top shape left by faster past spin. Itokawa: 535 by 294 by 209 m, 1.9 g/cm^3. About 15% of near-Earth asteroids larger than 300 m are binaries.

**Game hook (option).** An Asteroid-stage spin meter: over-spinning sheds a moonlet instead of destroying the body.

**Sources.** [Barnouin et al. 2019](https://pmc.ncbi.nlm.nih.gov/articles/PMC6505705) · [Watanabe et al. 2019](https://elib.dlr.de/128400/) · [Wikipedia: Itokawa](https://en.wikipedia.org/wiki/25143_Itokawa) · [Chang et al. 2015](https://ar5iv.labs.arxiv.org/html/1506.08493) · [Margot et al. 2015](https://ar5iv.labs.arxiv.org/html/1504.00034) · [Walsh et al. 2008](https://ideas.repec.org/a/nat/nature/v454y2008i7201d10.1038_nature07078.html) · [Wikipedia: YORP effect](https://en.wikipedia.org/wiki/YORP_effect)

### D2. DART and Dimorphos

**What happens.** In 2022 the DART spacecraft strikes Dimorphos, the 160 m moon of asteroid Didymos, at about 22,500 km/h. The moon slows, drops into a tighter orbit, and its period shortens. Most of the push comes from the recoil of debris blasted off the surface, not from the spacecraft. The debris is shaped first by the gravity of the asteroid pair, then by sunlight pressure, which draws the slowest material into a lasting tail.

**Simplest math.** `beta = (momentum gained by target)/(momentum of impactor)`; `beta` = 1 means no help from ejecta. DART: 3.6 if Dimorphos has density 2,400 kg/m^3 (range 2.2 to 4.9). Period change: A3.

**Real example.** The period falls from 11 h 55 min by 33.0 ± 1.0 minutes; the along-track speed changes by 2.70 ± 0.10 mm/s.

**Game hook (option).** Hits on rubble targets could carry a momentum bonus of 2 to 5 and leave a visible debris tail.

**Sources.** NASA: [release, 11 Oct 2022](https://www.nasa.gov/news-release/nasa-confirms-dart-mission-impact-changed-asteroids-motion-in-space/), [DART](https://science.nasa.gov/mission/dart/) · [Cheng et al. 2023](https://arxiv.org/abs/2303.03464) · [Thomas et al. 2023](https://arxiv.org/abs/2303.02077) · [Li et al. 2023](https://arxiv.org/abs/2303.01700)

### D3. Contact binaries, double systems and rings around small bodies

**What happens.** Two small bodies orbiting each other can spiral together gently and stick, making a two-lobed contact binary. A heavy companion that stays apart makes both bodies circle a balance point (the barycentre) that can lie in open space. Small bodies can also hold rings.

**Simplest math.** Barycentre distance from body 1: `r1 = d*m2/(m1 + m2)`, with `d` the separation.

**Real example.** Arrokoth is a 36 km contact binary whose lobes have aligned poles: a co-orbiting pair that merged at low speed. Charon has 12% of Pluto's mass; with 19,600 km between them the barycentre lies 2,100 km from Pluto's centre, outside its 1,188 km radius (worked), and each keeps one face to the other. Chariklo (250 km) has two rings 7 and 3 km wide. Haumea has a 70 km-wide ring near a 3:1 resonance with its own spin. Quaoar: B2.

**Game hook (option).** Slow aligned contacts could fuse into lobed shapes instead of shattering; a heavy companion could make the player visibly wobble around the barycentre.

**Sources.** [McKinnon et al. 2020](https://arxiv.org/abs/2003.05576) · [Spencer et al. 2020](https://arxiv.org/abs/2004.00727) · [Wikipedia: Charon](https://en.wikipedia.org/wiki/Charon_(moon)) · NASA: [Charon](https://science.nasa.gov/dwarf-planets/pluto/moons/charon/), [Pluto](https://science.nasa.gov/dwarf-planets/pluto/facts/), [Pluto-Charon movie](https://www.nasa.gov/missions/pluto-and-its-moon-charon-now-in-color/) · [ESO: Chariklo](https://www.eso.org/public/news/eso1410/) · [Ortiz et al. 2017](https://osn.iaa.csic.es/node/3992)

## E. Growth

### E1. Accretion and gravitational focusing

**What happens.** A growing body sweeps up what it touches. Its gravity also bends passing paths inward, so it collects from a lane wider than itself. The slower the approach, the stronger this focusing.

**Simplest math.** Collision cross-section `A = pi*R_s^2*(1 + v_esc^2/v_inf^2)`. `R_s`: sum of the two radii. `v_esc`: mutual escape speed at contact. `v_inf`: approach speed while still far apart.

**Real example (worked).** Earth's escape speed is about 11 km/s. For bodies approaching at 1 km/s the cross-section is about 120 times the geometric one.

**Game hook (option).** Pickup radius could scale by `sqrt(1 + v_esc^2/v_rel^2)`: slow drifters curve in, fast ones need a direct hit.

**Sources.** [Armitage, lecture notes on planet formation](https://ar5iv.labs.arxiv.org/html/astro-ph/0701485) · [Wikipedia: Impact crater](https://en.wikipedia.org/wiki/Impact_crater)

### E2. Runaway growth, oligarchic growth and isolation mass

**What happens.** Focusing strengthens with mass, so the largest bodies grow fastest and run away from the rest. Once heavy enough to stir their neighbours, they slow down, and a few similar-sized "oligarchs" grow side by side about 10 Hill radii apart. Each stops when its feeding zone is empty; the mass reached is the isolation mass.

**Simplest math.** Feeding zone half-width `C*r_H`, `C = 2*sqrt(3)`. `M_iso = (8/sqrt(3))*pi^1.5*C^1.5*Sigma^1.5*a^3/sqrt(M_star)`. `Sigma`: mass of solids per unit disk area. `a`: orbit radius. `M_star`: mass of the star.

**Real example.** With 10 g/cm^2 of solids, `M_iso` is 0.07 Earth masses at 1 AU and about 9 Earth masses in Jupiter's region.

**Game hook (option).** Growth by sweeping could stall once the lane within 3.5 Hill radii is empty; more growth then needs mergers or migration, a natural stage gate.

**Sources.** [Armitage, lecture notes](https://ar5iv.labs.arxiv.org/html/astro-ph/0701485) · [Morishima 2017](https://ar5iv.labs.arxiv.org/html/1608.00043)

### E3. The giant impact origin of the Moon

**What happens.** A Mars-sized body, Theia, strikes the young Earth off-centre. In the standard picture the impact leaves a disk of hot debris, up to about two lunar masses, mostly inside the Roche limit. Material spreading across the limit clumps into moonlets, which merge into one Moon near 1.3 Roche radii. Pure particle models build it in under a year; models with a fluid inner disk take about 100 years. A newer view from high-resolution simulations has the impact place a Moon-like satellite directly into orbit within hours.

**Simplest math.** Roche limit (B2): 2.9 Earth radii for lunar-density material.

**Real example.** In the simulations of Kegerreis et al. (2022) the immediate satellite has the Moon's mass and iron content, orbits far outside the Roche limit, and has outer layers that are about 60% Earth material.

**Game hook (option).** A large grazing hit could spawn a debris ring inside the Roche limit with moonlets forming just outside; a big enough hit could spawn the moon at once.

**Sources.** [NASA: Moon in hours](https://www.nasa.gov/solar-system/collision-may-have-formed-the-moon-in-mere-hours-simulations-reveal/) · [Kegerreis et al. 2022](https://arxiv.org/abs/2210.01814) · [Salmon & Canup 2012](https://ar5iv.labs.arxiv.org/html/1210.0932) · [Canup & Asphaug 2001 (abstract record)](https://www.ebi.ac.uk/europepmc/webservices/rest/search?query=DOI:10.1038/35089010&resultType=core&format=json)

### E4. Captured and irregular moons

**What happens.** Regular moons form in a disk around their planet and keep close, circular, prograde orbits. Irregular moons are captured from orbits around the Sun; their orbits are wide, eccentric, tilted and mostly retrograde. A passer-by must lose energy to stay. Proposed ways: gas drag, sudden growth of the planet, or a three-body exchange in which a visiting pair splits and one member carries the energy away.

**Simplest math.** A visitor arrives with `E > 0` relative to the planet (A2) and stays only if the encounter leaves `E < 0`.

**Real example.** Triton, 2,700 km across and retrograde, is probably a captured Kuiper Belt object, perhaps half of a former binary. The giant planets' irregular moons number 88 retrograde against 19 prograde (2007 count).

**Game hook (option).** Capture could require an energy sink: an existing moon, a debris ring, or a visiting pair that splits.

**Sources.** [NASA: Triton](https://science.nasa.gov/neptune/moons/triton/) · [Agnor & Hamilton 2006 (abstract record)](https://www.ebi.ac.uk/europepmc/webservices/rest/search?query=DOI:10.1038/nature04792&resultType=core&format=json) · [Jewitt & Haghighipour 2007](https://ar5iv.labs.arxiv.org/html/astro-ph/0703059)

## F. Collisions between gravity-dominated bodies

### F1. Outcome regimes

**What happens.** For bodies held together by gravity, three numbers decide the outcome: impact speed relative to the mutual escape speed, impact angle, and mass ratio. In the scheme of Leinhardt and Stewart, with rising violence:

| Regime | When | The two bodies | Debris |
|---|---|---|---|
| Perfect merging | Slower than mutual escape speed | Become one | None |
| Graze-and-merge | Grazing, just above escape speed | Hit, part, stay bound, merge at the second hit | Little |
| Hit-and-run | Grazing, faster | Target nearly intact, slightly slowed; projectile escapes, deformed or broken | Surface layers of both |
| Partial accretion | Not grazing, above escape speed | Target gains part of the projectile, mostly its core | Mantle fragments |
| Partial erosion | Faster | Largest remnant smaller than the target | More fragments |
| Catastrophic disruption | Energy reaches `Q*_RD` (F2) | Largest remnant holds half the total mass | Half the total mass |
| Super-catastrophic | Energy above 1.8 `Q*_RD` | Largest remnant under 10% | Nearly everything |

Fragments follow a power law in size: few large, many small.

**Simplest math.** F2.

**Real example.** In simulated late planet formation, giant impacts between embryos split about evenly: 36% partial accretion, 34% graze-and-merge, 28% hit-and-run, at typical speeds of 1 to 3 mutual escape speeds. Debris totals about 15% of the final planet mass.

**Game hook (option).** Each collision could be resolved by a lookup on speed ratio, angle and mass ratio: merge when slow, bounce when grazing, chip or shatter when fast.

**Sources.** [Leinhardt & Stewart 2012](https://arxiv.org/abs/1106.6084) ([full text](https://ar5iv.labs.arxiv.org/html/1106.6084)) · [Stewart & Leinhardt 2012](https://arxiv.org/abs/1109.4588) ([full text](https://ar5iv.labs.arxiv.org/html/1109.4588)) · [Asphaug et al. 2006 (abstract record)](https://www.ebi.ac.uk/europepmc/webservices/rest/search?query=DOI:10.1038/nature04311&resultType=core&format=json)

### F2. Useful formulas

**What happens.** A handful of formulas turn two masses, two radii, a speed and an angle into an outcome.

**Simplest math.**

- Mutual escape speed: `v_esc = sqrt(2*G*(M1 + M2)/(R1 + R2))`.
- Impact parameter: `b = sin(theta)`; `theta` is the angle between the line of centres and the velocity at contact (0 is head-on). Grazing if `b > b_crit = R/(R + r)`, with `R`, `r` the target and projectile radii: the projectile's centre then passes outside the target. Angles are distributed as `sin(theta)*cos(theta)`, so 45 degrees is the most likely.
- Impact energy per unit mass: `Q_R = 0.5*m_red*V_i^2/M_tot`; `m_red = M_p*M_targ/M_tot`; `V_i`: impact speed; `M_tot`: total mass.
- Largest remnant (Leinhardt & Stewart, equation 5): `M_lr/M_tot = -0.5*(Q_R/Q'*_RD - 1) + 0.5`, the same as `1 - 0.5*Q_R/Q'*_RD`. `M_lr`: mass of the largest remnant. `Q'*_RD`: catastrophic disruption criterion, the energy per unit mass that disperses half the total mass, corrected for mass ratio and angle. Beyond `Q_R/Q'*_RD = 1.8`: `M_lr/M_tot = (0.1/1.8^eta)*(Q_R/Q'*_RD)^eta`, `eta` about -1.5.
- Disruption energy, equal masses, head-on: `Q*_RD = c*(4/5)*pi*rho_1*G*R_C1^2`. `rho_1` = 1,000 kg/m^3. `R_C1`: radius of a sphere of density `rho_1` holding the total mass. `c` = 5 ± 2 for small bodies, 1.9 ± 0.3 for planets. Unequal masses: multiply by `((g + 1)^2/(4*g))^(2/(3*m) - 1)`, with `g = M_p/M_targ` and `m` about 0.36.
- Merge or hit-and-run (Kokubo & Genda 2010): merge if `v_imp < v_cr`, where `v_cr/v_esc = 2.43*D^2*S - 0.0408*D^2 + 1.86*S + 1.08`, `D = (M_targ - M_imp)/(M_targ + M_imp)`, `S = (1 - sin(theta))^2.5`. Genda et al. (2012) refit the same form with the same coefficients; their preprint prints `D` unsquared, but their tabulated values match the squared form.

**Real example (worked).** Equal masses merge below 2.94 `v_esc` head-on, 1.41 at 30 degrees and 1.17 at 45 degrees; the simulations give 1.39 and 1.19. At `Q_R = Q'*_RD` half the mass survives in one piece; at half that energy, 75%.

**Game hook (option).** These formulas form a complete, cheap collision resolver, with `c` as a single toughness dial.

**Sources.** [Leinhardt & Stewart 2012, full text](https://ar5iv.labs.arxiv.org/html/1106.6084) ([PDF](https://arxiv.org/pdf/1106.6084)) · [Kokubo & Genda 2010](https://ar5iv.labs.arxiv.org/html/1003.4384) · [Genda, Kokubo & Ida 2012](https://ar5iv.labs.arxiv.org/html/1109.4330)

### F3. What impacts look like

**What happens.** A shock wave spreads from the contact point; the impactor and part of the target melt or vaporise, with a flash. The crater grows as material flows up and out, leaving as a curtain shaped like an inverted cone. Most ejecta lands within a few crater radii; the fastest streaks travel far and draw bright rays. Craters are nearly always circular unless the impact is very shallow. On small bodies slow debris falls back, some lingers in orbit, and the fastest escapes. Debris held in orbit can gather again into moonlets.

**Simplest math.** Typical launch angle 45 degrees, most ejecta within 15 degrees of it. Range on flat ground: `v^2*sin(2*angle)/g`. Debris launched below `v_esc` returns, because its ellipse passes through the launch point again (A1); lasting orbits need a second nudge from collisions between debris, a lumpy or double primary, or sunlight pressure.

**Real example.** On 17 March 2013 a boulder-sized meteoroid hits the Moon with a flash about ten times brighter than any recorded before, leaving an 18.8 m crater, faint rays and surface marks up to 30 km away. The crater Tycho (85 km wide) has rays up to 1,500 km long. The artificial impact on Ryugu throws a curtain at 35 to 50 degrees. Particles thrown off Bennu mostly fall back; some orbit briefly, some escape. Comet Shoemaker-Levy 9 is torn into more than 20 pieces by Jupiter's tides in July 1992; the pieces strike Jupiter on 16 to 22 July 1994, raising plumes 2,000 to 3,000 km high and leaving dark scars.

**Game hook (option).** Flash, then a 45-degree cone of debris, then rays, with slow debris raining back; a body crossing the Roche limit could break into a chain of fragments before impact.

**Sources.** [Wikipedia: Impact crater](https://en.wikipedia.org/wiki/Impact_crater) · [ASU: LROC lunar impacts](https://news.asu.edu/content/lroc-images-reveal-intricate-details-lunar-impacts) · [Singer et al. 2020 (PDF)](https://arxiv.org/pdf/2008.10132) · [Kikuchi et al. 2023](https://pub.confit.atlas.jp/en/event/jpgu2023/presentation/PPS03-20) · [Wikipedia: Tycho](https://en.wikipedia.org/wiki/Tycho_(lunar_crater)) · [NASA: Bennu](https://science.nasa.gov/solar-system/asteroids/101955-bennu/facts/) · [NASA: Shoemaker-Levy 9](https://science.nasa.gov/solar-system/comets/p-shoemaker-levy-9/)

### F4. Collisional cascades

**What happens.** In a crowded belt, collisions break bodies into fragments that collide and break again. Mass flows from large bodies down to dust, and the smallest grains are removed by starlight pressure, stellar wind and drag. In steady state, sizes follow a fixed power law. This grinding keeps debris belts dusty and visible for a long time.

**Simplest math.** Number per unit size `dN/dD` is proportional to `D^-q`, `q` about 3.5. Most mass then sits in the largest bodies and most surface area, hence brightness, in the smallest (worked).

**Real example.** The Solar System has two debris belts, the asteroid belt and the Kuiper Belt; the star Fomalhaut shows a bright debris ring. In asteroid families, fragments of a shattered parent gather again by gravity into the family members, often with satellites.

**Game hook (option).** A belt could be a resource that grinds down: fragments spawn smaller fragments on a `D^-3.5` law and dust below a cut-off size is blown away.

**Sources.** [Hughes, Duchene & Matthews 2018](https://ar5iv.labs.arxiv.org/html/1802.04313) · [Michel et al. 2001 (abstract record)](https://www.ebi.ac.uk/europepmc/webservices/rest/search?query=DOI:10.1126/science.1065189&resultType=core&format=json)

## Mechanism summary

| Mechanism | What the player would see | Cost to simulate |
|---|---|---|
| Kepler orbits on rails (A1, A2) | Closed ellipses, faster near the centre | Cheap |
| Kick rules (A3) | Push forward, drift back; ovals after hits | Cheap |
| Epicycles (A4) | Small loops on circular lanes; rosettes at galaxy scale | Cheap |
| Hill sphere limit (B1) | Moons hold near a parent, peel away farther out | Cheap |
| Roche limit (B2) | Rings inside a radius, moonlets outside | Cheap as a rule, moderate with particles |
| Hill-radius spacing (B3) | Even, mass-aware lanes; crowded lanes break up | Cheap |
| Resonance locking (B5) | Repeating line-ups; empty gap lanes | Moderate |
| Trojans and horseshoes (B6) | Companions 60 degrees ahead and behind; lane-swapping pairs | Cheap to moderate |
| Tides (C1) | Orbits round off, faces lock, slow drift | Cheap |
| Collisional damping (C2) | Debris clouds settle into thin rings | Moderate |
| Shepherds and gaps (C3) | Sharp ring edges, gaps, wavy wakes | Moderate |
| Migration and capture (C4) | Bodies drift, then lock into chains | Moderate |
| Spin fission (D1) | Over-spun rubble sheds a moonlet | Cheap |
| Ejecta momentum boost (D2) | Hits on rubble push harder, leave a tail | Cheap |
| Barycentre, contact binaries (D3) | Pairs waltz; gentle contacts fuse | Cheap |
| Gravitational focusing (E1) | Slow material curves in | Cheap |
| Isolation mass (E2) | Growth stalls when the lane is empty | Cheap |
| Debris disk to moon (E3) | Ring after a big hit, then a moon | Heavy with particles, cheap if scripted |
| Capture (E4) | Passers-by stay only with a third body or drag | Moderate |
| Collision regimes (F1, F2) | Merge, bounce, chip or shatter | Cheap |
| Ejecta and rays (F3) | Flash, debris cone, rays, fall-back | Moderate |
| Collisional cascade (F4) | Belts grinding down to dust | Moderate; heavy if every fragment is a body |
| Full mutual gravity between all orbiters | Everything above, emergent but untidy | Heavy |

## Common misconceptions to avoid

- "A forward push makes a body orbit faster." It raises the orbit and lengthens the period, so the body falls behind (A3).
- "Orbits spiral in or out by themselves." A Kepler orbit is a closed ellipse; it changes only when tides, drag, collisions or other bodies act (A1, C1).
- "A moon can orbit anywhere inside the Hill sphere." Prograde moons hold only in about the inner half (B1).
- "The Roche limit is a hard wall." It depends on density and strength, and one known ring lies far outside it (B2).
- "Resonance means stability." It protects Pluto and empties the Kirkwood gaps (B5).
- "Titius-Bode is a law of nature." Only regular spacing is real (B4).
- "Evenly spaced bodies on one ring are stable." Rosettes fall apart; only L4 and L5 beside a dominant central mass hold (B6).
- "Tides always push moons outward." Phobos spirals inward (C1).
- "Asteroids are solid rocks." Many are loose rubble, up to half empty space (D1).
- "The larger body stays still." Both circle the barycentre, which can lie outside the larger one (D3).
- "Colliding bodies either merge or explode." A third to a half of similar-sized collisions are hit-and-run (F1).
- "Debris thrown off a surface goes into orbit." Its path returns to the launch point unless something nudges it again (F3).
- "Oblique impacts dig elongated craters." Craters are nearly always circular (F3).
