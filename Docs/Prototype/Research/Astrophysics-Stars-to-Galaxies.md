# Astrophysics evidence base: gas giants to galaxies

Date: 2026-11-17

This file collects real astrophysical mechanisms, their simplest math and checked sources for the late growth stages of the game, from Gas Giant to Supermassive Black Hole. It supplies physics only: every "Game hook" is an option for the designer, not a decision.

Conventions: G = gravitational constant; c = speed of light; M_sun, M_Jup = mass of the Sun, of Jupiter; AU = Earth-Sun distance; ly = light-year; pc = parsec = 3.26 ly. "(computed)" marks a number worked out in this file from the stated formula. "Unverified" marks a claim not confirmed in a primary source.

## G. Gas giants and stars

### G1. Mass thresholds: planet, brown dwarf, star

- **What happens:** Mass decides what a gas ball burns. Above about 13 M_Jup it fuses deuterium (heavy hydrogen) for a while and is a brown dwarf. Above about 0.075 M_sun it fuses ordinary hydrogen steadily and is a star.
- **Simplest math:** planet < 13 M_Jup < brown dwarf < 0.075 M_sun (78.5 M_Jup) < star. The first limit shifts between 11.0 and 16.3 M_Jup with composition.
- **Real example:** Jupiter would need 13 times its mass to become a brown dwarf and about 80 times to become a star.
- **Game hook (option):** Two ignition moments between Gas Giant and Star: a dull glow, then full ignition.
- **Sources:** [Spiegel 2011](https://arxiv.org/abs/1008.5150), [IAU definition](https://arxiv.org/abs/2203.09520), [Chabrier 2023](https://arxiv.org/abs/2212.07153)

### G2. Giant-planet systems: rings, resonant moons, captured moons, Trojans

- **What happens:** A giant planet keeps four kinds of company. Rings lie inside the Roche limit, where tides stop loose material clumping into a moon. Regular moons often sit in resonance (orbit periods in whole-number ratios). Irregular moons are captured bodies on distant, often backward orbits. Trojans share the planet's orbit at the L4 and L5 points, the corners of equilateral triangles with planet and star.
- **Saturn in one paragraph:** The rings are billions of ice and rock chunks, dust-sized to house-sized, reaching 282,000 km out yet about 10 m thick. Moons shape them: the B ring's outer edge sits at the 2:1 resonance with Mimas, beside the 4,700 km wide Cassini Division; Prometheus shepherds the inner edge of the F ring; small moonlets carve propeller-shaped wakes; Enceladus vents the ice of the E ring. Far outside, Phoebe orbits backward and is most likely captured.
- **Simplest math:** Roche limit d = 2.44*R*(rho_planet/rho_body)^(1/3) for a fluid body; factor 1.26 for a rigid one. R = planet radius, rho = density. L4 and L5 are stable only if the primary is over 24.96 times heavier than the secondary.
- **Real example:** For each Ganymede orbit Europa makes two and Io four. The repeated tugs keep the orbits oval, tides flex Io, and its heat flow is at least 20 times Earth's.
- **Game hook (option):** Zones by distance: a ring zone, resonant chains, backward captures far out, two Trojan pockets.
- **Sources:** [NASA Saturn](https://science.nasa.gov/saturn/facts/), [Hedman 2010](https://arxiv.org/abs/0911.2438), [NASA Prometheus](https://science.nasa.gov/saturn/moons/prometheus/), [NASA rings](https://science.nasa.gov/mission/cassini/science/rings/), [NASA Phoebe](https://science.nasa.gov/saturn/moons/phoebe/), [Eos, Io](https://eos.org/features/does-io-have-a-magma-ocean), [Roche limit (Wikipedia)](https://en.wikipedia.org/wiki/Roche_limit), [NASA Lagrange](https://science.nasa.gov/resource/what-is-a-lagrange-point/), [NASA asteroids](https://science.nasa.gov/solar-system/asteroids/facts/)

### G3. Planetary systems: frost line, belts, comets, habitable zone

- **What happens:** In a young star's disk, water freezes only beyond the frost line. Inside it planets stay small and rocky; outside, ice adds bulk and giants grow. Leftovers survive as belts. Comets grow a dust tail and a gas tail; sunlight pressure and the stellar wind blow both away from the star.
- **Simplest math:** Frost line: where the disk cools to about 170 K, 2.7 AU for the young Sun (other models: near 3 AU). Habitable zone (liquid water possible): d = sqrt((L/L_sun)/S_eff) AU. L = luminosity, S_eff = starlight relative to Earth's. Sun: 0.99 AU (S_eff 1.014) to 1.70 AU (0.344). Four times the luminosity doubles both (computed).
- **Real example:** Solar System: asteroid belt core at 2.06 to 3.27 AU, bounded by Jupiter resonances, with 3% of the Moon's mass; Kuiper Belt at 30 to 50 AU, Pluto in 3:2 resonance with Neptune; long-period comets from the Oort Cloud, about 100,000 AU out.
- **Game hook (option):** Rock inside the frost line, ice and giants outside, belts with resonance gaps, comet tails that always point away from the player.
- **Sources:** [Frost line (Wikipedia)](https://en.wikipedia.org/wiki/Frost_line_(astrophysics)), [Martin 2012](https://arxiv.org/abs/1207.4284), [Kopparapu 2013](https://arxiv.org/abs/1301.6674), [Asteroid belt (Wikipedia)](https://en.wikipedia.org/wiki/Asteroid_belt), [NASA Kuiper](https://science.nasa.gov/solar-system/kuiper-belt/facts/), [NASA comets](https://science.nasa.gov/solar-system/comets/facts/)

### G4. Mass-luminosity relation, stellar winds, light pressure on dust

- **What happens:** A main-sequence star (fusing hydrogen in its core) is far brighter when heavier, so heavy stars die young. Every star blows a wind of charged gas. Starlight also pushes on dust and can drive out grains near or below a micron.
- **Simplest math:** L/L_sun = (M/M_sun)^3.5 as a rough rule (exponent 4 from 0.43 to 2 M_sun). Lifetime scales as M^(-2.5). Dust: beta = light force / gravity = 0.57*Q/(rho*s) for the Sun. rho = grain density (g/cm^3), s = grain radius (microns), Q = efficiency near 1. Beta scales with L/M and is the same at every distance. A grain freed from a circular orbit escapes if beta > 0.5 (computed).
- **Real example:** The solar wind blows at about 400 km/s (slow) and 500 to 800 km/s (fast). A 10 M_sun star is about 3,200 times brighter than the Sun (computed) and lives about 300 times shorter. Red giant winds are slow (10 km/s) and driven by light pressure on dust.
- **Game hook (option):** Brightness steep in mass; a wind that sweeps fine dust outward while larger bodies stay.
- **Sources:** [UNLV](https://www.physics.unlv.edu/~jeffery/astro/star/diagram/mass_luminosity.html), [Burns 1979](https://ntrs.nasa.gov/citations/19790070469), [NOAA](https://www.spaceweather.gov/phenomena/solar-wind), [Stellar wind (Wikipedia)](https://en.wikipedia.org/wiki/Stellar_wind)

### G5. Binary and multiple stars

- **What happens:** Among Sun-like stars 56% are single, 33% double, 8% triple and 3% higher. A planet in a binary survives close around one star (circumstellar) or well outside both (circumbinary). The zone between is cleared.
- **Simplest math:** a_b = binary semi-major axis, e = binary eccentricity, mu = m2/(m1+m2). Stable around m1: a < a_b*(0.464 - 0.380*mu - 0.631*e + 0.586*mu*e + 0.150*e^2 - 0.198*mu*e^2). Stable around both: a > a_b*(1.60 + 5.10*e - 2.22*e^2 + 4.12*mu - 4.27*e*mu - 5.09*mu^2 + 4.61*e^2*mu^2). Equal stars: inside 0.26 a_b or outside 2.3 a_b (circular binary); 0.12 and 3.7 at e = 0.5.
- **Real example:** Kepler-16b, a Saturn-like planet, circles two stars (0.69 and 0.20 M_sun, 41-day orbit) every 229 days.
- **Game hook (option):** A captured companion star opens a forbidden ring between about 0.26 and 2.3 separations.
- **Sources:** [Raghavan 2010](https://arxiv.org/abs/1007.0414), [Holman 1999](https://arxiv.org/abs/astro-ph/9809315), [Doyle 2011](https://arxiv.org/abs/1109.3432), [NASA Kepler-16b](https://science.nasa.gov/exoplanet-catalog/kepler-16b/)

### G6. Stellar deaths and the origin of the elements

- **What happens:** A nova is a surface blast on a white dwarf (the Earth-sized dead core of a Sun-like star) fed hydrogen by a companion; the star survives and can repeat. A Type Ia supernova destroys a white dwarf pushed past its mass limit. A core-collapse supernova ends a star born above about 8 M_sun: the core collapses, the star explodes, and a neutron star or black hole remains. Hydrogen dates from the Big Bang; carbon and oxygen come from fusion in stars, much iron from supernovae, gold from neutron star mergers.
- **Simplest math:** White dwarf (Chandrasekhar) limit: 1.4 M_sun. Core collapse: birth mass above 8 +/- 1 M_sun. Neutron star (TOV) limit, non-spinning: 2.01 to about 2.16 M_sun; heavier remnants are black holes.
- **Real example:** T Coronae Borealis erupts as a nova about every 80 years. The Crab Nebula is a 10 M_sun star seen exploding in 1054; its filaments still expand at over 3 million mph around a pulsar spinning 30 times a second.
- **Game hook (option):** End states keyed to the Star's mass; the supernova as the gate to the Neutron Star or Black Hole stage.
- **Sources:** [NASA novae](https://science.nasa.gov/universe/whats-a-nova-inside-the-chaos-of-erupting-and-exploding-stars), [NASA white dwarfs](https://imagine.gsfc.nasa.gov/science/objects/dwarfs2.html), [NASA supernovae](https://imagine.gsfc.nasa.gov/science/objects/supernovae2.html), [Smartt 2009](https://arxiv.org/abs/0908.0700), [Rezzolla 2018](https://arxiv.org/abs/1711.00314), [NASA elements](https://science.nasa.gov/image-article/apod-2023-january-8-where-your-elements-came-from), [NASA Crab](https://www.nasa.gov/image-article/into-heart-of-crab-nebula)

## H. Neutron stars

### H1. Size, mass, spin; pulsars, millisecond pulsars, magnetars

- **What happens:** A neutron star packs more than the Sun's mass into a ball about 20 km across. Its magnetic field, trillions of times Earth's, funnels particle beams out of the two magnetic poles. Spin sweeps the beams around like a lighthouse, seen as pulses (a pulsar). Gas from a companion spins old pulsars up to millisecond periods. Magnetars have fields about 1,000 times stronger.
- **Simplest math:** Pulse period = spin period P; frequency f = 1/P. Known range: 1.4 ms (716 Hz, computed) to 75.88 s. Heaviest weighed: 2.08 +/- 0.07 M_sun.
- **Real example:** PSR J0030+0451: 1.3 to 1.4 M_sun, 25.4 to 26 km across, 205 turns per second.
- **Game hook (option):** A tiny body with two sweeping beams; infalling gas raises its spin.
- **Sources:** [NASA neutron stars](https://imagine.gsfc.nasa.gov/science/objects/neutron_stars1.html), [NASA NICER](https://www.nasa.gov/universe/nasas-nicer-delivers-best-ever-pulsar-measurements-1st-surface-map/), [Hessels 2006](https://arxiv.org/abs/astro-ph/0601337), [Caleb 2022](https://arxiv.org/abs/2206.01346), [Fonseca 2021](https://arxiv.org/abs/2104.00880), [Papitto 2013](https://arxiv.org/abs/1305.3884)

### H2. Accretion from a companion, black widows, pulsar planets

- **What happens:** In a close binary a neutron star pulls gas off its partner once the partner fills its Roche lobe (the region its own gravity holds). The gas has sideways motion, so it forms an accretion disk (a flat spiral of gas), heats up and shines in X-rays: an X-ray binary. A spun-up pulsar can later evaporate its partner with wind and radiation (a black widow). Some pulsars have planets.
- **Simplest math:** Energy from mass m landing on the star: E = G*M*m/R, about 16% of m*c^2 for M = 1.4 M_sun, R = 13 km (computed).
- **Real example:** PSR B1957+20 strips a partner that orbits it every 9.2 hours. PSR B1257+12 has planets of at least 3.4 and 2.8 Earth masses at 0.36 and 0.47 AU (periods 66.6 and 98.2 days). One pulsar switches between accreting (X-ray) and spinning (radio) states within days.
- **Game hook (option):** A close captured star leaks a stream into a glowing disk and spins the player up; later the beam wears it down.
- **Sources:** [NASA mass exchange](https://imagine.gsfc.nasa.gov/science/objects/mass_exchange.html), [Chandra B1957+20](https://chandra.harvard.edu/photo/2003/b1957/closer_look.html), [Wolszczan 1992](https://pure.psu.edu/en/publications/a-planetary-system-around-the-millisecond-pulsar-psr1257-12/), [Papitto 2013](https://arxiv.org/abs/1305.3884)

### H3. Neutron star mergers: GW170817 and the kilonova

- **What happens:** Two neutron stars in orbit lose energy to gravitational waves (ripples in space-time), spiral together and collide. The collision makes a short gamma-ray burst and throws out neutron-rich matter. There the r-process (rapid neutron capture) builds heavy elements, whose radioactive glow is a kilonova.
- **Simplest math:** Time to merge from separation a (circular orbit): t = (5/256)*c^5*a^4/(G^3*m1*m2*(m1+m2)). Halving a cuts the time 16-fold (computed).
- **Real example:** GW170817 (17 August 2017), as reported: about 130 million ly away (40 Mpc) in NGC 4993; masses 1.1 to 1.6 M_sun; about 100 s of signal; gamma-ray burst 1.74 +/- 0.05 s after merger; optical glow found within 11 hours; blue light fading within 48 hours, then reddening over about 10 days; X-rays after 9 days, radio after 16. Ejecta: about 0.01 M_sun at 0.3 c plus 0.04 M_sun at 0.1 c, together about 16,600 Earth masses (computed). Strontium is identified in the spectra; the LIGO release reports signatures of gold and platinum. Press figures of about 10 Earth masses of gold and platinum: unverified. A slow case: the Hulse-Taylor pulsar pair (7.75-hour orbit) shrinks 3.5 m per year and merges in about 300 million years.
- **Game hook (option):** Two neutron stars circle faster and closer, then flash; a cloud expands, blue then red, and seeds heavy-element bodies.
- **Sources:** [LIGO release](https://www.ligo.caltech.edu/page/press-release-gw170817), [ESO eso1733](https://www.eso.org/public/news/eso1733/), [Abbott 2017a](https://arxiv.org/abs/1710.05834), [Abbott 2017b](https://arxiv.org/abs/1710.05833), [Cowperthwaite 2017](https://arxiv.org/abs/1710.05840), [Watson 2019](https://arxiv.org/abs/1910.10510), [merger time](https://ar5iv.labs.arxiv.org/html/1905.06086), [Weisberg 2016](https://arxiv.org/abs/1606.02744), [Hulse-Taylor (Wikipedia)](https://en.wikipedia.org/wiki/Hulse%E2%80%93Taylor_pulsar)

## I. Black holes

### I1. Schwarzschild radius, photon sphere, innermost stable orbit, shadow

- **What happens:** A non-spinning black hole has one size: the Schwarzschild radius r_s of its event horizon (the surface of no return). At 1.5 r_s light can circle the hole, unstably (the photon sphere). Stable circular orbits end at 3 r_s, the innermost stable circular orbit (ISCO): inside it circular orbits are unstable, and any nudge sends the orbiter in or out. From afar the hole shows a dark shadow about 2.6 r_s in radius, edged by a ring of bent light.
- **Simplest math:** r_s = 2*G*M/c^2 = 2.95 km * (M/M_sun). Photon sphere 1.5 r_s. ISCO 3 r_s. Shadow radius sqrt(27)*G*M/c^2 = 2.6 r_s.
- **Real example:** Event Horizon Telescope rings: 42 +/- 3 microarcseconds for M87* (6.5 billion M_sun, 16.8 Mpc) and 51.8 +/- 2.3 for Sagittarius A* (about 4 million M_sun). The formula gives shadows of about 40 and 53 (computed).
- **Game hook (option):** Nested circles around the Black Hole: horizon, light ring at 1.5 r_s, "last safe orbit" at 3 r_s.
- **Sources:** [Schwarzschild radius (Wikipedia)](https://en.wikipedia.org/wiki/Schwarzschild_radius), [Hamilton, JILA](https://jila.colorado.edu/~ajsh/insidebh/schw.html), [EHT M87](https://arxiv.org/abs/1906.11238), [EHT Sgr A*](https://arxiv.org/abs/2311.08680)

### I2. Accretion disks, jets, quasars

- **What happens:** Gas falling toward a black hole has sideways motion, so it settles into a hot, fast-spinning disk that glows: the main light source. A billion-degree corona above it emits X-rays. Some gas leaves along the poles as jets near light speed, up to hundreds of thousands of light-years long. A supermassive hole fed this way is an active galactic nucleus; the brightest are quasars.
- **Simplest math:** L = eta*(mass fed per second)*c^2. eta = 5.7% (no spin) to 42% (maximum spin); fusion in stars gives under 1%. Eddington ceiling: L_Edd = 1.26e38 erg/s * (M/M_sun). Disks glow in soft X-rays around stellar-mass holes, in optical and ultraviolet around supermassive ones.
- **Real example:** 3C 273, the first quasar identified: light travel time about 2.5 billion years, jet about 200,000 ly long.
- **Game hook (option):** Swallowed bodies smear into a disk whose brightness follows the feeding rate; heavy feeding switches on polar jets.
- **Sources:** [NASA anatomy](https://science.nasa.gov/universe/black-holes/anatomy/), [Bambi 2017](https://ar5iv.labs.arxiv.org/html/1711.10256), [ESA/Hubble 3C 273](https://esahubble.org/images/potw1346a/)

### I3. Tidal disruption events

- **What happens:** A star passing inside the tidal radius of a massive black hole is pulled apart, because the hole's pull differs too much across the star. It stretches into a thin stream (spaghettification). Half the debris stays bound, falls back and lights a flare; half escapes. Above about 10^8 M_sun a Sun-like star crosses the horizon before it breaks.
- **Simplest math:** r_t = R_star*(M_bh/M_star)^(1/3). Fallback rate proportional to t^(-5/3) (Rees 1988; Phinney 1989). First debris returns after t_fb = 0.11 yr * (M_bh/10^6 M_sun)^(1/2) for a Sun-like star. Sun-like star, 10^6 M_sun hole: r_t = 0.47 AU = 24 r_s (computed).
- **Real example:** AT2019qiz, 215 million ly away: a Sun-mass star lost about half its mass to a hole over a million times heavier; outflows reached 10,000 km/s; the flare was followed for 6 months. Swift J1644+57 launched a jet toward Earth. A 2021 review lists 56 events.
- **Game hook (option):** A star crossing r_t becomes a bright arc; half feeds a flare decaying as t^(-5/3), half leaves as a fading streak.
- **Sources:** [Gezari 2021](https://ar5iv.labs.arxiv.org/html/2104.14580), [ESO eso2018](https://www.eso.org/public/news/eso2018/)

### I4. Relativistic precession and the star S2

- **What happens:** Near a black hole an orbit is not a closed ellipse. Each lap the closest point (pericentre) shifts forward, in the direction of motion, so the path draws a rosette. Tighter and more eccentric orbits shift more.
- **Simplest math:** Shift per orbit = 6*pi*G*M/(c^2*a*(1-e^2)) = 3*pi*r_s/(a*(1-e^2)) radians. a = semi-major axis, e = eccentricity. With a*(1-e^2) = 30 r_s: 18 degrees per lap (computed).
- **Real example:** S2 circles Sagittarius A* every 16.05 years with e = 0.885, passing at 120 AU (about 1,400 r_s) and 7,700 km/s. GRAVITY (2020) measures a forward shift of 12 arcminutes per orbit, 1.10 +/- 0.19 times the prediction.
- **Game hook (option):** Close satellites draw flower-petal paths, turning more per lap as orbits tighten.
- **Sources:** [GRAVITY 2020](https://ar5iv.labs.arxiv.org/html/2004.07187), [ESO eso2006](https://www.eso.org/public/news/eso2006/)

### I5. Black hole mergers

- **What happens:** Two black holes in orbit radiate gravitational waves and close in (inspiral), collide (merger), and the new hole settles (ringdown). The signal is waves, not light. The final hole is lighter than the pair; the missing mass leaves as wave energy. Uneven waves make the new hole recoil (a kick).
- **Simplest math:** E = (m1 + m2 - m_final)*c^2. Inspiral time as in H3. Kicks reach 5,000 km/s in simulations.
- **Real example:** GW150914 (14 September 2015): 36 + 29 M_sun made 62 M_sun; 3.0 M_sun left as waves in a fraction of a second, at a peak power about 50 times that of the visible universe; the signal swept 35 to 250 Hz; the holes met at nearly half light speed. GW200129: kick about 1,542 km/s (at least 698).
- **Game hook (option):** Two holes circle faster, merge with one ripple and no flash, lose about 5% of their mass (computed), and may drift off.
- **Sources:** [LIGO release](https://www.ligo.caltech.edu/news/ligo20160211), [Abbott 2016](https://arxiv.org/abs/1602.03837), [Varma 2022](https://arxiv.org/abs/2201.01302)

### I6. Gravitational lensing near a black hole

- **What happens:** Mass bends light. A compact mass exactly in front of a distant source turns its image into a ring (Einstein ring). Near a black hole, light from the far side of the disk bends over and under the hole, so the disk seems to arch above the shadow and curl below it. A thin photon ring outlines the shadow, and the side of the disk moving toward the viewer looks brighter.
- **Simplest math:** theta_E = sqrt((4*G*M/c^2)*D_LS/(D_L*D_S)). D_L, D_S, D_LS = distances observer-lens, observer-source, lens-source.
- **Real example:** NASA's 2019 visualization (Schnittman) shows the double-humped disk, the photon ring, a shadow about twice the horizon's size and one brighter side. Luminet computed the first such image in 1979.
- **Game hook (option):** A screen distortion that bends background stars into arcs near the player; the disk drawn with a bright arc over the shadow.
- **Sources:** [NASA visualization](https://www.nasa.gov/universe/nasa-visualization-shows-a-black-holes-warped-world/), [Einstein radius (Wikipedia)](https://en.wikipedia.org/wiki/Einstein_radius), [EHT M87](https://arxiv.org/abs/1906.11238)

## J. Galaxies (the Supermassive Black Hole stage)

### J1. Sagittarius A*, the nuclear star cluster, the S-stars, M-sigma

- **What happens:** The Milky Way's centre holds Sagittarius A*, a black hole of 4.30 million M_sun, inside a dense, flattened nuclear star cluster. The innermost stars, the S-stars, swing around the hole on eccentric ellipses; 40 orbits are measured. Across galaxies, black hole mass rises steeply with the random speeds of bulge stars.
- **Simplest math:** Kepler's third law weighs the hole: M/M_sun = (a in AU)^3/(T in years)^2. M-sigma: M_bh proportional to sigma^4.8, sigma = spread of star speeds in the bulge.
- **Real example:** S2: T = 16.05 yr, a = 1,031 AU (computed from its measured angular size and distance), so M = 4.26 million M_sun. The nuclear cluster: 2.5e7 M_sun, half its light within 4.2 pc.
- **Game hook (option):** First companions of the Supermassive Black Hole: a swarm of fast stars on eccentric ellipses at random orientations.
- **Sources:** [GRAVITY 2022](https://arxiv.org/abs/2112.07478), [GRAVITY 2020](https://ar5iv.labs.arxiv.org/html/2004.07187), [Gillessen 2017](https://arxiv.org/abs/1611.09144), [Schödel 2014](https://arxiv.org/abs/1403.6657), [Ferrarese 2000](https://arxiv.org/abs/astro-ph/0006053), [NASA Kepler's laws](https://science.nasa.gov/solar-system/orbits-and-keplers-laws/)

### J2. Structure of a spiral galaxy

- **What happens:** A barred spiral like the Milky Way has a central bulge and bar; a thin rotating disk of stars, gas and dust carrying the arms; and a round halo with globular clusters (dense balls of old stars). Satellite galaxies orbit outside; those that come close are pulled into stellar streams.
- **Simplest math:** Disk brightness: I(R) = I_0*exp(-R/R_d), R_d = scale length.
- **Real example:** Milky Way: disk about 100,000 ly across; Sun at 8.2 kpc; R_d = 2.6 kpc; bar half-length 5.0 kpc; stars 5e10 M_sun; total about 1.3e12 M_sun; 157 catalogued globular clusters; 61 small galaxies within 420 kpc. The Sagittarius dwarf has crossed the disk three times in about 6 billion years.
- **Game hook (option):** Build order: central cluster, bar and bulge, exponential disk with arms, globular clusters on wide loops, satellites that leave streams.
- **Sources:** [NASA Milky Way](https://imagine.gsfc.nasa.gov/science/objects/milkyway1.html), [Bland-Hawthorn 2016](https://ar5iv.labs.arxiv.org/html/1602.07702), [Harris 2010](https://arxiv.org/abs/1012.3224), [Satellites (Wikipedia)](https://en.wikipedia.org/wiki/Satellite_galaxies_of_the_Milky_Way), [ESA Sagittarius](https://www.esa.int/Science_Exploration/Space_Science/Gaia/Galactic_crash_may_have_triggered_Solar_System_formation), [Berg renderer](https://beltoforion.de/en/spiral_galaxy_renderer/)

### J3. Flat rotation curves, differential rotation, the winding problem

- **What happens:** Around one central mass, outer bodies move slower. In a galaxy disk the orbital speed stays nearly the same at all radii (a flat rotation curve, a sign of unseen dark matter). Outer stars therefore take longer per lap (differential rotation), and an arm made of fixed stars would wind up and blur within a few rotations: the winding problem.
- **Simplest math:** v = v_0 at all R. Period T = 2*pi*R/v_0. Omega = v_0/R. Pitch angle i of a material arm after time t: cot(i) = v_0*t/R.
- **Real example:** Milky Way: 229 km/s at the Sun, falling 1.7 km/s per kpc; the Sun's orbit takes about 230 million years. Periods: 107 million years at 4 kpc, 430 million at 16 kpc (computed). A material arm in a 200 km/s disk winds to about 1 degree pitch in a billion years.
- **Game hook (option):** One linear speed for all disk bodies, so inner ones lap outer ones; arms must be a pattern, not a fixed set of objects.
- **Sources:** [Eilers 2019](https://arxiv.org/abs/1810.09466), [NASA Solar System](https://science.nasa.gov/solar-system/solar-system-facts/), [Dobbs 2014](https://ar5iv.labs.arxiv.org/html/1407.5062), [Mihos, CWRU](http://burro.case.edu/Academics/Astr222/Galaxies/Spiral/spiral.html)

### J4. Density wave theory

- **What happens:** Lin and Shu (1964) treat arms as a wave, like a traffic jam that cars drive through. The pattern turns rigidly at pattern speed Omega_p; stars and gas enter an arm, bunch up and leave. Gas is squeezed on entry, so dust lanes line the inner (concave) edge and stars form just behind. The hottest young stars are blue, light up pink hydrogen clouds (H II regions) and die before leaving the arm.
- **Simplest math:** Corotation: Omega(R) = Omega_p. Lindblad resonances for m arms: Omega(R) = Omega_p + kappa/m (inner), Omega_p - kappa/m (outer); kappa = epicyclic frequency (J6). A lasting pattern lives between them.
- **Real example:** Across an arm of M51: dark clouds, then pink star-forming regions, then blue clusters on the outer edge. The Milky Way's bar turns at 43 +/- 9 km/s per kpc (corotation at 4.5 to 7.0 kpc). The same kind of resonance sets the edge of Saturn's B ring.
- **Game hook (option):** Arms as a density pattern turning at one rate; bodies crossing it bunch and light pink and blue, with a dark lane on the inner edge.
- **Sources:** [Lin 1964](https://articles.adsabs.harvard.edu/pdf/1964ApJ...140..646L), [Density wave theory (Wikipedia)](https://en.wikipedia.org/wiki/Density_wave_theory), [Dobbs 2014](https://ar5iv.labs.arxiv.org/html/1407.5062), [Pasha 2004](https://ar5iv.labs.arxiv.org/html/astro-ph/0406143), [ESA/Hubble M51](https://esahubble.org/images/heic0506a/), [Bland-Hawthorn 2016](https://ar5iv.labs.arxiv.org/html/1602.07702)

### J5. Kinematic density waves: spiral arms from nested ovals

- **What happens:** A disk star's orbit is a rosette (J6), but in a frame turning at Omega - kappa/2 it closes into an oval centred on the galaxy. Lindblad noted that Omega - kappa/2 is small and nearly constant across a disk, so ovals keep their relative orientation. Kalnajs (1973): aligned ovals make a bar; ovals each turned a little more than the one inside crowd along two spiral arms. Stars pass through; the pattern stays.
- **Simplest math (the recipe):**
  1. Shape: r = a*(1 + eps*cos(2*psi)). a = mean radius, psi = angle from the oval's long axis. Axis ratio = (1 - eps)/(1 + eps). Kalnajs uses one eccentricity for all ovals and fills each evenly with stars.
  2. Orientation: long axis at phi(a) = phi_0 - K*ln(a/a_0). Kalnajs: "theta = -alpha log(major axis) + constant", drawn for alpha = 0 (bar), 5, 10, 16.7; the log base is not stated.
  3. Pitch: the arms are logarithmic spirals r = r_0*exp(theta*tan(i)) with tan(i) = 1/K. i = pitch angle, between arm and circle.
  4. Motion: screen angle = Omega_p*t + phi(a) + psi, with psi advancing at Omega(a) - Omega_p. With counter-clockwise motion the arms trail, and crowding peaks where stars cross their mean radius moving inward.
  5. Limits, with S = sqrt(1 + 4*K^2): ovals cross if eps > 1/S (shocks in gas, per Kalnajs); arm-to-gap density ratio = (1 + eps*S)/(1 - eps*S). Pitch 12 degrees: K = 4.70, eps < 0.106; eps = 0.053 (axis ratio 0.90) gives ratio 3. Pitch 20 degrees: K = 2.75; eps = 0.09 (axis ratio 0.84) gives 3.

  Steps 3 and 5 are derived from steps 1 and 2 and checked numerically, not quoted. In a flat-curve disk Omega - kappa/2 = 0.29*Omega (computed), so an unforced pattern still winds, 3.4 times slower than material arms.
- **Real example:** Milky Way arms: mean pitch 13.1 +/- 0.6 degrees. Models of other spirals span 4 to 40 degrees (Sa), 8 to 45 (Sb), 10 to 60 (Sc), with long-lived arms up to about 15, 18 and 20. Tighter arms go with heavier black holes: log10(M_bh/M_sun) = 7.01 - 0.171*(i - 15).
- **Game hook (option):** Every disk body follows its oval, so arms appear without stored "arm" state; K is the tightness dial.
- **Sources:** [Kalnajs 1973](https://articles.adsabs.harvard.edu/pdf/1973PASAu...2..174K), [Dobbs 2014](https://ar5iv.labs.arxiv.org/html/1407.5062), [Vallée 2015](https://arxiv.org/abs/1505.01202), [Pérez-Villegas 2013](https://arxiv.org/abs/1305.5847), [Davis 2017](https://arxiv.org/abs/1707.04001), [Berg renderer](https://beltoforion.de/en/spiral_galaxy_renderer/)

### J6. Epicycles and rosette orbits

- **What happens:** A disk star on a nearly circular orbit wobbles around a guiding centre that moves on an exact circle. Seen from there it runs backward around a small ellipse (the epicycle), stretched along the direction of travel. The wobble frequency kappa rarely matches the orbital frequency Omega, so the path is an open rosette.
- **Simplest math:** kappa^2 = R*d(Omega^2)/dR + 4*Omega^2. Flat curve: kappa = sqrt(2)*Omega; single central mass: kappa = Omega, a closed ellipse (both computed). r = R_g + X*cos(kappa*t + alpha); angle = Omega*t - (2*Omega*X/(kappa*R_g))*sin(kappa*t + alpha). R_g = guiding radius, X = wobble size. Epicycle axis ratio (radial / along-track) = kappa/(2*Omega).
- **Real example:** In a flat-curve disk a star turns sqrt(2)*pi = 255 degrees between closest points, so its rosette drifts backward, opposite to the forward drift near a black hole (I4).
- **Game hook (option):** Closed-form motion for thousands of bodies: a circle plus two sine terms. Orbit signatures by stage: closed ellipses, forward rosettes, backward rosettes.
- **Sources:** [Northwestern slides](https://bpb-us-e1.wpmucdn.com/sites.northwestern.edu/dist/2/77/files/2017/02/epicyclic_approx-x53e84.pdf), [Sellwood 2014](https://ar5iv.labs.arxiv.org/html/1310.0403), [Sellwood 2010](https://ar5iv.labs.arxiv.org/html/1006.4855)

### J7. Galaxy mergers, cannibalism, dynamical friction

- **What happens:** When galaxies pass close, tides pull disk stars into narrow features: a bridge toward a small companion with a counter-arm opposite, or a long curving tail when the partner is equal or heavier. A small galaxy that keeps orbiting is stripped into streams and absorbed (cannibalism). A heavy body moving through stars gathers a wake whose pull brakes it (dynamical friction), so merged cores and their black holes sink to the centre, pair up and can merge.
- **Simplest math:** For mass M at speed v, well above the stars' random speeds, in density rho: dv/dt = -4*pi*ln(Lambda)*G^2*rho*M/v^2. ln(Lambda) = a slowly varying factor. Force scales as M^2, rho and 1/v^2: heavy bodies sink faster, fast ones barely notice.
- **Real example:** Toomre and Toomre (1972) reproduce the tails of the Antennae and the Mice with gravity alone. NGC 6240 holds two supermassive black holes 3,000 ly apart, due to merge within a few hundred million years. The Milky Way absorbed a galaxy a quarter of its mass about 10 billion years ago. Pulsar timing shows a gravitational-wave background consistent with supermassive pairs. A merger with Andromeda is uncertain: close to 50% odds of none within 10 billion years.
- **Game hook (option):** A captured dwarf galaxy stretches into tails, wraps into a stream, and its core sinks with drag proportional to M^2/v^2; its black hole joins the player's.
- **Sources:** [Toomre 1972](https://articles.adsabs.harvard.edu/pdf/1972ApJ...178..623T), [Dynamical friction (Wikipedia)](https://en.wikipedia.org/wiki/Dynamical_friction), [Chandra NGC 6240](https://chandra.harvard.edu/photo/2002/0192/), [Helmi 2018](https://arxiv.org/abs/1806.06038), [NANOGrav 2023](https://arxiv.org/abs/2306.16213), [Milosavljević 2003](https://arxiv.org/abs/astro-ph/0212459), [Sawala 2025](https://arxiv.org/abs/2408.00064)

## K. Close encounters as danger (any scale)

### K1. Flybys

- **What happens:** A massive body passing a system pulls harder on outer members than on inner ones. Outer orbits turn eccentric, tilt or come loose; some bodies leave with the intruder, and a shaken system can eject more later. Tight orbits are safest.
- **Simplest math:** After a close, coplanar, same-direction, parabolic pass the surviving disk radius is 0.28*r_peri*m12^(-0.32). r_peri = closest approach, m12 = intruder mass / host mass (fitted for 0.3 to 500). For distant passes the eccentricity given to a circular orbit of size a falls as (a/r_peri)^(5/2).
- **Real example:** Scholz's star (0.15 M_sun) passed the Sun at 52,000 AU about 70,000 years ago with negligible effect on comets. A modelled early pass of a 0.8 M_sun star at 110 AU reproduces the distant and backward orbits beyond Neptune. In open clusters 5 to 15% of planetary systems lose a planet within 100 million years of a flyby.
- **Game hook (option):** A passing rival strips everything beyond about 0.28 of its closest distance (equal masses); a tight inner set survives.
- **Sources:** [Breslau 2014](https://ar5iv.labs.arxiv.org/html/1403.8099), [Heggie 1996](https://arxiv.org/abs/astro-ph/9506082), [Mamajek 2015](https://arxiv.org/abs/1502.04655), [Pfalzner 2024](https://arxiv.org/abs/2409.03342), [Malmberg 2011](https://arxiv.org/abs/1009.4196)

### K2. Three-body slingshots, ejections, gravity assist

- **What happens:** Three bodies of similar pull do not settle: almost always one is thrown out and two remain as a bound pair. With one small body the same exchange is a gravity assist: it swings past a moving planet and leaves with speed taken from the planet's orbital motion.
- **Simplest math:** In the planet's frame, speed in = speed out. In the star's frame the small body gains up to 2*U, U = the planet's orbital speed (a ball bouncing off a moving train).
- **Real example:** Voyager 1 used Jupiter and Saturn to escape the Sun. The star S5-HVS1 moves at 1,755 +/- 50 km/s after ejection from Sagittarius A* 4.8 million years ago; a black hole's tides can split a binary and fling one star out (Hills mechanism).
- **Game hook (option):** Satellites passing a heavy moon can gain speed and escape; a binary thrown at the Black Hole gives one captured star and one ejected streak.
- **Sources:** [Stone 2019](https://arxiv.org/abs/1909.05272), [NASA spaceflight basics](https://science.nasa.gov/learn/basics-of-space-flight/primer/), [Gravity assist (Wikipedia)](https://en.wikipedia.org/wiki/Gravity_assist), [Koposov 2020](https://arxiv.org/abs/1907.11725), [Kenyon 2008](https://arxiv.org/abs/0801.3479)

### K3. Tidal breakup and tidal stripping

- **What happens:** A body held together only by its own gravity breaks up inside the Roche limit of something much heavier (G2); the pieces spread along the orbit. Farther out the same tide strips a satellite's loose outskirts: material beyond its Hill radius is lost into tails on both sides.
- **Simplest math:** Roche limit as in G2. Hill radius r_H = a*(m/(3*M))^(1/3). a = orbit radius, m = satellite mass, M = primary mass.
- **Real example:** Comet Shoemaker-Levy 9, after about a decade in orbit around Jupiter, was torn into more than 20 pieces at a close pass in July 1992. The pieces, up to 2 km across, struck at 60 km/s on 16 to 22 July 1994, raising plumes 2,000 to 3,000 km high. Palomar 5, a globular cluster, trails tails 2.6 degrees long holding about a third of its stars. Earth's Hill radius is 1.5 million km.
- **Game hook (option):** A loose body crossing a Roche line breaks into a string of pieces that rain down or spread into a ring; clusters and dwarf galaxies shed twin tails.
- **Sources:** [NASA Shoemaker-Levy 9](https://science.nasa.gov/solar-system/comets/p-shoemaker-levy-9/), [NSSDC](https://nssdc.gsfc.nasa.gov/planetary/comet.html), [Hill sphere (Wikipedia)](https://en.wikipedia.org/wiki/Hill_sphere), [Odenkirchen 2001](https://arxiv.org/abs/astro-ph/0012311)

## Stage -> the 4 to 6 real mechanisms that fit it best

| Stage | Mechanisms |
|---|---|
| Asteroid | (1) Rubble pile: loose rocks held by weak gravity (Bennu). (2) Asteroid moons (Ida and Dactyl). (3) Binary asteroids: about 16% of near-Earth asteroids over 200 m may be pairs, made by spin-up and fission. (4) Orbit change by impact: DART cut Dimorphos's orbit from 11 h 55 min to 11 h 23 min. |
| Dwarf Planet | (1) Double system: Charon, half Pluto's size, 19,640 km away, 6.4-day orbit; each keeps one face to the other around a point between them. (2) Small moons in resonance (Styx, Nix, Hydra) that tumble chaotically. (3) A ring and two moons around fast-spinning Haumea. (4) Resonance with a giant: Pluto 3:2 with Neptune. |
| Rocky Planet | (1) One large moon born from a giant impact about 4.5 billion years ago. (2) Tides push it outward: the Moon recedes 3.8 cm per year. (3) A low moon spirals in: Phobos nears Mars by 1.8 m per century and crashes or becomes a ring in 50 million years. (4) Hill radius as capture limit (Earth: 1.5 million km). (5) Roche limit as breakup line. |
| Gas Giant | (1) Rings inside the Roche limit. (2) Resonant moon chains with tidal heating (Io, Europa, Ganymede 4:2:1). (3) Shepherd moons and resonance edges. (4) Captured backward moons (Phoebe). (5) Trojans at L4 and L5. (6) Tidal breakup of captured comets (Shoemaker-Levy 9). |
| Star | (1) Frost line splitting rock from ice. (2) Belts with resonance gaps. (3) Comet tails pointing away. (4) Habitable zone scaling with sqrt(L). (5) Light pressure blowing out fine dust. (6) Stable and forbidden zones around a binary partner. |
| Neutron Star | (1) Lighthouse beams. (2) Roche-lobe overflow into an accretion disk, with spin-up. (3) Black widow ablation of the companion. (4) Pulsar planets on tight circles. (5) Gravitational-wave inspiral. (6) Kilonova. |
| Black Hole | (1) Last stable orbit at 3 r_s and the photon ring. (2) Accretion disk and jets. (3) Tidal disruption with a t^(-5/3) flare. (4) Forward rosette precession. (5) Lensing of background and disk. (6) Merger with ringdown and kick. |
| Supermassive Black Hole | (1) S-star swarm. (2) Flat rotation curve. (3) Spiral arms from nested ovals. (4) Epicycle rosettes. (5) Dynamical friction sinking heavy bodies. (6) Tidal tails, streams and cannibalism. |

Sources for the first three rows: [NASA Bennu](https://www.nasa.gov/solar-system/surprise-again-asteroid-bennu-reveals-its-surface-is-like-a-plastic-ball-pit/), [NASA Ida](https://science.nasa.gov/solar-system/asteroids/243-ida/), [Margot 2002](https://seti.ucla.edu/jlm/publications/Margot02.science296.binaryNEAs.pdf), [NASA DART](https://www.nasa.gov/news-release/nasa-confirms-dart-mission-impact-changed-asteroids-motion-in-space/), [NASA Charon](https://science.nasa.gov/dwarf-planets/pluto/moons/charon/), [NASA Pluto moons](https://science.nasa.gov/missions/hubble/nasas-hubble-finds-plutos-moons-tumbling-in-absolute-chaos/), [NASA Haumea](https://science.nasa.gov/dwarf-planets/haumea/), [NASA Moon](https://science.nasa.gov/moon/formation/), [NASA laser ranging](https://eclipse.gsfc.nasa.gov/help/ApolloLaser.html), [NASA Phobos](https://science.nasa.gov/mars/moons/phobos/)

## What each event would look like

- **A star falling into a black hole:** The star stretches into a thin stream as it crosses the tidal radius. Half swings back, wraps around the hole and lights a disk; half leaves as a fading streak. The flare lasts months and declines as t^(-5/3), with outflows near 10,000 km/s.
- **Two neutron stars merging:** The pair circles ever faster; the last 100 s are loud in gravitational waves. A gamma-ray flash follows 1.7 s after contact. A cloud then expands at 0.1 to 0.3 c, blue for a day or two, reddening over about ten days.
- **Two black holes merging:** Nothing shines. The pair closes at nearly half light speed, sends one burst of ripples in a fraction of a second, and the new hole rings briefly and goes quiet, about 5% lighter and possibly recoiling.
- **A supernova:** The core collapses first: in SN 1987A neutrinos arrived two to three hours before the light ([Wikipedia](https://en.wikipedia.org/wiki/SN_1987A)). The star becomes a point billions of times as bright as the Sun. Debris then expands at thousands of km/s (over 7,000 in SN 1987A) and can leave a pulsar at the centre, as in the Crab Nebula.
- **A galaxy swallowing a smaller one:** The small galaxy stretches into tails that wrap around the large one as streams. Each pass strips it further, ripples the large disk and triggers new stars (Sagittarius: three passes in about 6 billion years). Its core sinks inward by dynamical friction.

## Verification notes

- Derived in this file, not quoted: every "(computed)" number, and steps 3 and 5 of the J5 recipe.
- Unverified: the mass of gold made in GW170817 (H3).
- Cited through later reviews, not opened directly: Rees 1988, Phinney 1989, Hills 1988, Hayashi 1981, Luminet 1979.
