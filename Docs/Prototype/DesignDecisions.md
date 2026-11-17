# Balance pass, 16 Nov 2026 (placeholder design)

The designer asked for "a balance pass according to the design philosophy of this type of game", after changing the orbit model and asking for much bigger, more intimidating bodies. These are my decisions, each with the genre evidence behind it. They are placeholders until the vault covers them, and they never go in the vault. The numbers live in `SimTuning` and in `PlaceholderContent` (rebuilt into the config assets).

## Goals, from the vault and the genre
- **The vault's target:** a playthrough of 15-16 runs, about 40 minutes ([[Progression Design]], Pacing).
- **Early income outpaces costs, and later costs catch up.** Multipliers then restore the pace, so the wait for the next upgrade grows over the game rather than staying flat. Source: Pecorella, "The Math of Idle Games, Part I" (primary), https://www.gamedeveloper.com/design/the-math-of-idle-games-part-i, and Eric Guan, "Idle game design principles" (primary), https://ericguan.substack.com/p/idle-game-design-principles.
- **There is always a next goal close enough to reach.** Source: bugnet.io, "How to design an idle or incremental game" (secondary). A player critique on itch.io says slow first upgrades break the genre's promise of instant feedback (secondary). Measured here as upgrades bought per run: no dead runs.
- **Players notice relative change, not absolute.** +20% registers, +1% does not. Source: Eric Guan (primary). Milestones that double output are the classic pattern (AdVenture Capitalist, in Pecorella Part I).
- **Upgrades that change behaviour beat percentages.** Source: The Gnorp Apologue's designer, in the Game Developer interview (primary), https://www.gamedeveloper.com/design/interview-the-gnorp-apologue. Players found Nodebuster's invisible stat upgrades weak (Laura Michet, secondary).

## Decisions
| What | Was | Now | Why |
|---|---|---|---|
| Bigger bodies' size | 1.6-3.4 player radii | 3-7.5 | The designer asked for bigger bodies to stay intimidating. The stage above the player's should look like it. |
| Bigger bodies' pull reach | 5 of their radii | 3 | At 7.5 radii, a reach of 5 would cover the whole screen. 3 keeps the pull's area about where it was. |
| How far bigger bodies can grow by eating | 4 player radii | 9 | They now spawn up to 7.5, so the old cap shrank them. |
| Nothing dangerous starts closer than | 6 radii | 8 | Room for the bigger bodies at the start of a run. |
| Rocks' largest size | 0.55 | 0.4 | Two moons merge into one, and past the absorb limit (0.6) the result breaks. With rocks up to 0.55, almost every merge broke at once, so moons never grew. Two 0.4 bodies make 0.57, which still holds. |
| Thrusters, per level | +6% speed | +12% | Under the "+20% registers" rule. These were the weakest steps in the tree. |
| Deep Well, per level | +8% reach | +15% | As above. |
| Easy Evolution, per level | 4% less growth | 6% | As above. Kept below +10%, because together with Compression it compounds into much shorter stages. |
| Compression, per level | 5% less growth | 8% | As above. |
| Rich Veins, per level | +4% chance | +8% | As above. |
| Treasure Belt, per level | +6% chance | +10% | As above. |
| Base mass gain | 1 | 3.5 | Moons now merge rocks instead of feeding the player, and bigger bodies eat more of the field, so growth fell about 6x. At 1 the first run never reached Dwarf Planet. At 3.5 it does within the first 60 s, the "quick first win" the genre promises. Tested: 2 reached it at 49-58 s, 3 at 41-45 s. |
| Base orbit value | 1 stardust a second | 3 | With the new orbit, a Rocky Planet run earned 4-7K where it had earned about 29K. The bot then needed 37-41 runs (about 90 min) and had 1-2-purchase runs for ten runs in a row. |

## Not changed, and why
- **Cost growth per level (1.55-2.5).** The well-sourced 1.07-1.15 range is for idle games with hundreds of levels per upgrade. These nodes have 1-5 levels, and I found no solid source for short trees, so I left the curve alone and tuned income instead.
- **Run length and the clock.** These are the vault's own numbers.

## Measured
- **Before this pass, with the new orbit:** 37-41 runs, 87-99 minutes. Rocky Planet held for 10 runs, and many runs bought only 1-2 upgrades.
- **After:** 17-19 runs, 41-46 minutes. Every run buys at least 4 upgrades, and the first run reaches Dwarf Planet. That is a little longer than the vault's 15-16 runs. I stopped there rather than tune further with the bot alone.

# Galaxy pass, 16 Nov 2026 (placeholder design)

After the tether, galaxy arms, splitting and nested systems (ADR 0008), moons stopped getting lost. Income snowballed, and the bot won in 10-12 runs (22-26 minutes), reaching the old 300-body target 52 s into its last run.

| What | Was | Now | Why |
|---|---|---|---|
| Base orbit value | 3 | 2 | With moons kept, income ran away late (284M, then 2.23B stardust in the last two runs). |
| Galaxy target | 300 bodies captured | 1000, counting every body in the system at 1, 3 or 5 | The designer asked for a much larger count. 300 fell within a minute of reaching the last stage. At 1000, the galaxy takes the last run or two. |
| Bodies' own merges | Any touch | Only impacts of 3 radii a second or faster | In a crowded spiral arm, gentle touches merged the galaxy away: 36 moons went down to 6 in 10 s. Real rings and disks damp gentle contacts rather than merging them (Lithwick and Chiang on planetary rings, in the research for ADR 0007). |
| Safe height above the parent | 0.15 parent radii | 0.25, pushing out at full strength at contact | A crowd's pressure squeezed the inner moons into the player. With this, 36 of 36 held. |

**Measured after:** 14-16 runs, 31-35 minutes. Every run buys at least 3 upgrades, and the last run wins in about 90 s. That is a little shorter than the vault's target (15-16 runs, about 40 minutes).

# Orrery pass, 17 Nov 2026 (placeholder design)

The designer asked: "study how it feels, and figure out what's wrong. The orbiting doesn't work. The gameplay loop also clashes." What was wrong, measured, is in `Playtest-2026-11-17.md`, with the targets each change is checked against. The research is in `Research/`: two files on astrophysics and one on the genre, cited here by section. These are my decisions for the first half of that work: the orbit itself. Danger, the skill tree, the tutorials and the effects follow in their own passes. Everything is placeholder until the vault covers it, and nothing here goes in the vault. The numbers live in `SimTuning` and in each stage's `OrbitRegime` (in `PlaceholderContent`, rebuilt into the config assets).

## What the vision asks for
- "a very juicy planetarium, that increases its scale from asteroids up to a whole galaxy";
- the orbiting objects "organise themselves in pretty patterns, and keep inside of the screen with visible playable areas";
- "things in the orbit affect each other to keep in pretty formations, but also feel fluid as I move around";
- "the physical mechanics take inspiration from real astrophysics, and use a simplified and manageable version";
- "perhaps the orbiting logic should also change between each stage";
- "even in the late game, I don't want to spawn and just evolve instantly without me doing anything".

## Decisions

### The orbit (ADR 0010)
| What | Was | Now | Why |
|---|---|---|---|
| How a body in orbit moves | Gravity, pressure between bodies, orbit keeping and a tether, all added up as forces every step | An exact Kepler ellipse per body, held as its size, eccentricity vector and place along it | Forces that fight each other never rest: bodies swung 14 to 24% and a turn took 12 to 30 s. An ellipse at rest is at rest. One position and one velocity fix a whole orbit (Orbits A2), so nothing real is lost. Solar 2, the genre's best-loved orbit game, uses numbered rings and no physics at all (Genre Q1). |
| What steering does | Bodies trailed behind on their tethers | The share of the player's change of velocity that the orbits don't follow (2.5%) hits each one as a kick, by the real rule for a sudden kick | A forward push raises the far side of an orbit, a sideways one makes it oval (Orbits A3). The system sways like a real one when the player moves, and the sway is a few percent, so it stays inside its lanes. Asked for: "fluid as I move around". |
| What brings order back | A tether pulling strays in | Eccentricity fades in 1.4 s, and each orbit drifts to its lane in 1.2 s | Tides round real orbits off and make them drift (Orbits C1), and rings flatten and round themselves by gentle bumps (Orbits C2). Both are sped up from millions of years to about a second. Order is where the system rests, not something forces have to win. |
| Where bodies sit | At their own distance each, 3 radii out and further with the count | In lanes, each at least 1.587 times wider than the one inside it | At 1.587 an inner lane turns exactly twice for each turn of the next: the 2:1 rhythm of Io, Europa and Ganymede (Orbits B5, Stars G2). Planets that drift together lock into such chains (Orbits C4). |
| Bodies sharing a lane | Pushed apart by pressure, merged on touch | Dealt out along the lane by size, and never merge with each other | Real bodies share orbits without touching: Trojans, and Janus and Epimetheus, which swap lanes every four years (Orbits B6). A body moves to its place by riding a little lower to catch up or higher to fall back, which is how a real phasing orbit works (Kepler's third law). |
| Two bodies on different lanes meeting | Merged when they touched at more than 3 radii a second | Merge when they touch, which now only happens after rough steering | On rails nothing touches by accident, so the speed threshold has nothing left to protect against. |
| A body flung by a dash | Flew wide, sometimes away | A kick that would unbind an orbit, drop it into the player or carry it out of the system is halved until it doesn't | The designer asked that moving be possible. A dash now leaves a wobble. |

### The system lasts (ADR 0011)
| What | Was | Now | Why |
|---|---|---|---|
| A moon while the player grows | Shrank with the rest of the world, and fell in under 0.035 radii | Keeps its size against the player | A moon lasted about two seconds (finding 1). Real regular moons do grow with their planet: they form from the disk that feeds it, and the moon systems of the giant planets all hold about a ten-thousandth of their planet's mass (Canup and Ward 2006, Nature 441, 834). Departs from [[Progression Design]], Growth. |
| What a kept body is | The kind it was captured as | Climbs the body ladder as the player grows | Its real size grows with the player's, so a pebble kept long enough is a planetoid, and later a star. It also makes the player's own bodies look different from loose ones of the same size. |
| What a body pays | Fixed at capture | The run's income scale, applied every step | Otherwise only fresh captures paid at the current rate, and the game rewarded losing moons. |
| The view | 9 radii half-high, closing to 5 as the player swells | At least 2.2 times the system's reach at the start of a stage, and never under 1.7 times | The orbit reached 0.45 to 1.4 of the view (finding 4). Departs from [[Presentation Design]], Camera: with a big system the swell stops early. |
| The field of matter | A fixed ring around the player | As wide as the view, and as dense | Bodies still appear off screen when the view is wide. |

### Each stage has its own orbit (ADR 0012)
| What | Was | Now | Why |
|---|---|---|---|
| How far a system may reach | No limit: 11 radii with the whole tree, so the view was 30 radii half-high | Set by stage, 3.4 to 11.5 radii | "Keep inside of the screen with visible playable areas". It also bounds the field, which had grown to about 110 roaming bodies and a 13 ms step. |
| How many rings | 4 at every stage | 1 as an Asteroid, 2 as a Dwarf Planet and Rocky Planet, 3 as a Gas Giant, 4 from Star on | A lone asteroid can hold a small moon or two (Ida and Dactyl, Stars summary table). A system should look bigger each time the player becomes something bigger. |
| Gas Giant | - | Rings 2:1 apart, named in its trait text | The Galilean moons (Stars G2). |
| Neutron Star | - | Rings 3:2 apart, pull 1.8 times as strong, so everything whirls | Pulsar planets sit on tight circles close in (Stars H2). 3:2 is the next most common resonance (Orbits B5). |
| Black Hole | - | Orbits rest as ellipses of eccentricity 0.15 on a shared long axis, which turns once in 52 s. Bodies whip past the player and slow at the far end | Orbits near a black hole are eccentric, and their closest point drifts forward every lap: S2 around Sagittarius A* (Stars I4). Sharing one axis is my simplification: ellipses of one shape on one axis are copies of each other at different sizes, so their lanes can never cross. Real ones point every way. |
| Supermassive Black Hole | Four rings of bodies with moons | A disc of 16 thin, overlapping rings holding hundreds of stars. Each ring is an oval turned a little more than the one inside it | This is how spiral arms really work: a pattern that stars pass through, not a fixed set of stars (Stars J4). The ovals are Kalnajs's kinematic density waves, r = a(1 + eps cos 2 psi) turned by -K ln a (Stars J5). K = 2.75 gives a pitch of 20 degrees, inside the range of real spirals. The stretch of 0.12 gives arms about five times as dense as the gaps, by the formula in J5. |
| The galaxy's rotation | - | Beyond 2.5 radii the pull grows with distance, so the rim turns as fast as the middle | A galaxy's flat rotation curve, the sign of its dark matter (Stars J3). The stage's material is Dark Matter. |
| Stars in the galaxy | Merged like moons | Pass through each other, take no moons, heaviest in the middle | Stars in a galaxy practically never collide, and heavy bodies sink to the centre (Stars J7). |
| What the galaxy captures | Rocks near the player, into slots | Stars of every size, dust-sized ones included, anywhere inside the disc, ten to a slot. None is swapped out | A galaxy is a crowd of small stars. Capturing along the whole disc means a bigger galaxy sweeps up more, which is the power the designer asked to feel at the end. The swap of a better body for the weakest fired about 8,500 times in one run here, so nothing stayed. |
| A new stage | Nothing changed | The system re-forms into the new layout over a few seconds | Each evolution is something to watch. |

### Room (ADR 0012)
| What | Was | Now | Why |
|---|---|---|---|
| What a full system is | Out of slots | Out of slots, or out of room: a body is only captured, swapped in or caught as a moon if it fits into the rings without overlapping anything | The first play check with rings had 29 bodies clumped on top of each other in two lanes. A planetarium has to be tidy. |
| Places along a ring | Each body evened out the gaps next to it | Each body is given its place round the ring and travels to it | A clump of new captures spread about as slowly as heat does. Now a ring of eight is even within 20 s from one clump (tested). |
| Moons of moons | Three levels from the start | None as an Asteroid or Dwarf Planet, one level from Rocky Planet on, none in the galaxy | With moons kept, three levels gave a first-run player 23 bodies around 3 slots. Moons of moons are also not known to exist (Orbits B1: the Hill sphere of a moon is small). |
| Slot growth from Black Hole on | 4 per doubling of mass | 1 | With moons kept, 4 gave hundreds of bodies within a minute. |

### After two independent reviews
Two reviews of the orbit work, the second of the first one's fixes, found places where the code did not do what the rules above say. Each is fixed, with a test that failed first.

| What | Was | Now | Why |
|---|---|---|---|
| A body in the step it is captured | Could merge at once with a body it landed on | Can't collide with the player's others until it has travelled to its place | The player caught a body and lost one in the same instant. Bodies that share an orbit trade places without touching (Orbits B6). This was also most of the churn the probe measured: in 25 s of gathering mid game, 31 bodies gained and 13 lost before, 7 gained and none lost after. |
| Whether a body fits | Remembered by size for the rest of the step, and one body's answer was given to another | Every attempt is tried where rings are kept clear | A body with moons pushes its ring outward, and the longer ring holds more. Sixteen bodies fill a ring that still takes a seventeenth with a moon (tested). |
| Two bodies merging past the size limit in a full system | One body, and the mass over the limit, were lost | They split back into the two places they had | Nothing should vanish without a cause the player can see. |
| A moon that brings moons of its own | Could end up deeper than moons may go | Is only taken where the depth allows | How deep moons go is something the player earns by stage. |
| When a rival looks for food | By its place in the body store, which shifts whenever a body stored before it is removed | By its own fixed number, once in eight steps | Some rivals never looked, and others turned eight times too fast. It does not change the pace: with the old schedule and every other fix, 18 to 24 runs. With the new one, 20 to 23. |
| A body caught in the galaxy | Jumped by up to 12% of its distance on its next step | Stays where it was caught | It is seated on the round orbit that its place on the oval is drawn from. |
| Which ring a body with moons takes | An inner ring whenever that had room, pushing it outward | The next ring out, when the inner one pushed out that far would leave no room for a ring beyond it | With one rock gone from a full first ring, three bodies with moons moved into it and pushed it out to 2.9. No second ring fitted inside the reach then, and fourteen bodies crowded onto one ring that could hold 14.7 of their 17. A body leaving must not cost the system a ring (tested). |
| Changes made in the same step | Each was judged against the system as it stood when the step began | Each is told to the rings at once, so the next one counts it | Three bodies each caught a moon in one step where only two fitted (tested). |
| Moons of a body still travelling to its ring | Could merge with what they crossed on the way | Are spared with the body that carries them | A captured system crosses the inner rings as a whole (tested). |
| "No room" beside the orbit count | Not shown | Shown for 1.5 s after a body is turned away for room with a slot free | The count alone did not say why a body was not caught. It goes by real refusals: a full set of rings can still take a body with moons, which pushes its ring outward. |
| The first ring of a disc | Moved outward for its biggest body | Stays where the biggest loose rock clears the player | A disc's rings are spaced by ratio alone. If the first moved, every ring would, and a bigger body could fit where a smaller one had been turned away. |

### Pacing
| What | Was | Now | Why |
|---|---|---|---|
| How fast the player can grow | No limit: seven evolutions in ten seconds with the whole tree, two in the first 0.2 s | What it absorbs feeds in at no more than 0.45 of its log mass a second (a doubling every 1.5 s). The rest waits, and shows as a fainter stretch of the stage bar | "I don't want to spawn and just evolve instantly without me doing anything". Real bodies have the same ceiling: a black hole can only swallow as fast as its own light lets matter fall in, the Eddington limit (Stars I2). Drifter Star's strong players pass stages in 30 to 40 s and ask to stay longer in them (Genre Q5). |
| Evolving on a key press | - | Not built | Drifter Star's players ask to choose when to evolve (Genre Q5). It needs a new input action, which needs the designer's go-ahead. Design question 23. |

### Balance
Keeping moons changed the economy twice over: the orbit is always full, and the system feeds the player (a body that outgrows its limit splits, and what doesn't fit is absorbed). The first simulation after the orbit work won in 8 to 10 runs, about 21 minutes, with 10 to 15 upgrades bought after the first run.

| What | Was | Now | Why |
|---|---|---|---|
| Base mass gain | 3.5 | 2.5 | 3.5 was set when the first run barely reached Dwarf Planet. It now does at 18 to 33 s. At 2.5 it does at 20 to 28 s, still the "quick first win". |
| Growth cost per stage | 3 times the stage before | 4 times for the first two steps, then 2.5 times | The early stages went by in two runs. The later ones need less of a step than the early ones, because the tree's mass upgrades come late and cost a lot. A flat 4 left the simulation at the Star stage after 25 runs. |
| Growth cost per stage, after the review fixes | 4 times, then 2.5 times | 3.4 times for the first two steps, then 2.4 times | A capture used to merge at once with a body it landed on. The merged body outgrew its limit, split, and the overflow fell into the player: a stream of mass the player did nothing for. With that gone the middle stages took two to three runs longer (Gas Giant first reached in run 7 to 8, where it had been run 4 to 6), and the playthrough 20 to 23 runs. At 3.4 and 2.4 it takes 16 to 17. |

## Not changed, and why
- **One big body to a ring.** [[Run Design]] says a body with significant mass is alone in its ring. With rings bounded for the view, that would cap a system at three or four big bodies. Bodies are sorted by the room they need instead. Design question 25.
- **The full-orbit swap** (a body worth 1.2 times the weakest takes its place), except at the last stage. With kept bodies it now only fires for a richer or bigger body, which is what the vault intended.
- **Tree prices and what each node does.** The tree is rebuilt in a later pass. The balance here only makes the game last about as long as before.
- **What bigger bodies do to moons.** They still take every moon they touch. That is the next pass.

## Measured
All from the feel probe, the step timer and the playthrough simulator (`Logs/feel.txt`, `Logs/timing.txt`, `Logs/balance.txt`), against the targets in `Playtest-2026-11-17.md`. The "after" column is the pass as merged, with both reviews' fixes in.

| Target | Before | After |
|---|---|---|
| Moons lost in 8 s at rest, nothing dangerous near: 0 | 10 (mid game), 197 (late) | 0 for a new player, who keeps 3 of 3 through every phase of the probe. Mid game, 0 to 1 once the system has settled. Not in the 8 s straight after gathering, in which the player became a Star: 27 bodies were caught and 35 lost |
| Orbit's reach over the view's half height: 0.3 to 0.6 | 0.45 to 1.4 | 0.29 to 0.65 across all four profiles |
| Bodies off screen: 0% | up to 28% | 0% |
| Lopsidedness at rest: under 0.15 | 0.1 to 0.8 | 0.03 to 0.08 for a new player. 0.09 to 0.38 mid game. 0.02 to 0.66 in the galaxy, which bigger bodies keep eating into |
| Radial swing at rest: under 0.03, or the stage's own shape | 0.04 to 0.17 | 0.01 to 0.04 for a new player. 0.05 to 0.15 later, where bodies are still travelling to their places, and in the galaxy, whose ovals are 0.12 by design |
| Swing while moving shows, and settles | 0.11 to 0.24, never settled | 0.02 to 0.19 |
| A turn of the inner ring: 3 to 10 s | 12 to 30 s late on | 2.7 s on the innermost ring, 5 s on the second. The innermost is a little quicker than the target |
| Evolutions in the first 2 s of a run: 0 | 2 with the whole tree | 0. The first comes at 5.0 s |
| Shortest stage with the whole tree: 4 s or more | 0 s | 5 s (5.0, 9.9, 14.9, 19.9, 25.1, 30.3, 36.1) |
| A careful pilot loses under a third as many moons as a careless one | the same (156 against 162) | Mid game 55 against 205: met. In the galaxy 2,382 against 3,318: not met. Bigger bodies eat a galaxy's stars whatever the pilot does. That is the danger pass |
| Time of one step in the heaviest scene | 13.3 ms, with nothing bounding it | 2.5 to 2.7 ms over four measurements |

Bodies overlapping each other, which the playtest put at up to 15%:
- at rest: 0% for a new player, and 0 to 29% mid game, where the last captures are still travelling to their places;
- while the autopilot is capturing fast: 32% mid game. New captures arrive where the player catches them and travel to their places from there, so a busy system is crowded for a few seconds;
- in the galaxy stars overlap by design: 42 to 85%.

**How big the system gets.** Since the second review's fix to which ring a body takes, a mid-game system uses its outer rings. Its reach was 6.3 to 9.2 radii, where it had been 3.5 to 4.7 with the same number of runs behind it. That is what each stage's rings are for, and the view still frames it: 0.36 to 0.47 of the half height. A wider system meets more of the field, so it catches more and loses more. In a minute of careful flying mid game it caught 99 bodies and lost 55, where it had caught 28 and lost 10.

**The playthrough:** 13, 17 and 20 runs on the three seeds, 33 to 54 minutes: a mean of 17 runs and 44 minutes, where the vault asks for 15 to 16 runs and about 40. Measured just before the second review's fixes it was 16, 17 and 16 runs. Every run buys at least 3 upgrades until the tree is nearly full. The first run reaches Dwarf Planet at 22 to 27 s. Two or three of the runs are spent at the last stage, where bigger bodies keep eating the galaxy as it forms.

The simulator plays three seeds, and they differ by more than I had assumed. Two builds that were the same on average (the rivals' two schedules, above) gave 20, 23 and 21 runs with one and 24, 18 and 21 with the other. A result is good to about two runs, and the balance pass needs more seeds.

| Stage first reached | Run |
|---|---|
| Dwarf Planet | 1 |
| Rocky Planet | 2 |
| Gas Giant | 5 to 7 |
| Star | 7 to 9 |
| Neutron Star | 10 to 14 |
| Black Hole | 11 to 17 |
| Supermassive Black Hole | 12 to 18 |

**Still too fast late on.** With thirteen runs of upgrades, a run passes each of the first seven stages in 5 s, the least the feeding rate allows. The brief asks not to "evolve instantly without me doing anything". The feeding rate holds the floor, but a floor is not pacing. Design question 23.

**Played in the editor:** a late-game save through every stage, and a new save's first minute, with frames captured along the way. The rings read as rings, the player's own bodies read apart from loose ones by their glow and by what they have become, and the galaxy forms as an oval disc of about 450 stars within 50 seconds of reaching the last stage. Two things the frames show that are not fixed here: stars glow so much that a ring of them washes out, and bigger bodies still fill the screen.

Played again on the code as merged, after both reviews' fixes: the late-game save for 90 s, from Rocky Planet to a galaxy that counted 818 of 1,000, with five frames. As a Gas Giant the system read as two rings, small bodies inside and planets with their moons outside. As a Star the count in the corner read "22/33 no room". A fresh run, the one the main menu flies behind its buttons, for 50 s: three rocks evenly round one ring, then five as a Dwarf Planet. Nothing was logged as an error. The near-new save was played after the first review's fixes, but not after the second: the play driver's clicks stopped reaching the game, with either save, before that check could run.
