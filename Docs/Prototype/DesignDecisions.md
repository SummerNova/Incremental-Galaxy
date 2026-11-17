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

# Danger pass, 17 Nov 2026 (placeholder design)

The designer asked for "a real sense of danger, that the player can in fact avoid if they try, and can protect their moons when they do so", and for movement to be "a puzzle of how to keep the objects that are orbiting you safe, but also possible". What was wrong is in `Playtest-2026-11-17.md` (findings 3 and 8) and in the last rows of the Orrery pass's measurements. The decision record is ADR 0013. Everything here is placeholder until the vault covers it, and nothing goes in the vault. The numbers live in `SimTuning`.

## What was wrong
- A rival or a bigger body that touched one of the player's bodies ate it. One bigger body drifting through a resting system of 27 took 7 of them in 8 seconds, for good.
- In the galaxy a careful pilot lost 2,382 stars a minute and a careless one 3,318. About ten bigger bodies, each 3 to 7.5 radii, surrounded a disc 22 radii wide. The gaps between them were narrower than the disc, so no steering could save it.
- A gold band around every bigger body paid stardust for flying next to it.
- Nothing showed where a bigger body was heading, and nothing said that a moon was gone.
- A new save's first frame had two bigger bodies over half the screen.

## Decisions

### What danger does (ADR 0013)
| What | Was | Now | Why |
|---|---|---|---|
| A rival or bigger body touching one of the player's bodies | Ate it | Takes it as a moon of its own, with whatever moons it has, if it can keep it. Nothing is destroyed | A massive body passing a system strips its outer members, and "some bodies leave with the intruder" (Stars K1). Close encounters trade satellites far more often than they destroy them. Loss the player can win back is accepted, and loss to the game's own randomness is not (Genre Q4: Solar 2's reviews, Yoshi's Island, Sonic's rings). The vault already has stealing: "other space objects can collect orbits too, and ... you can steal their orbiting objects" ([[Run Design]], Orbits). |
| What a thief can keep | - | Four moons, its own included. Only bodies under 0.8 of its own size. Nothing the player holds harder than it could. What it can't keep passes it by | The same flyby: it is the outer members that leave, and what sits deep in the system's own pull stays (Stars K1). It also bounds what one careless pass can cost: four bodies a thief, not the whole system. "Never 'I lost everything'" ([[Run Design]], Desired Feel). |
| A taken body while the player grows | - | Keeps its size, with the moons it carries, for as long as it is marked. A thief the player has outgrown is too small to hold it, and lets it go | The player's own bodies keep their size as it grows (ADR 0011), and a taken body is still the player's to win back. Outgrowing a thief and getting back what it took is the game's own promise: "yesterday's danger becomes today's food" ([[Run Design]], Space Objects). |
| Winning a body back | - | Fly up to it: the player's pull at the body against the hold the thief took it with. It comes free, and the normal capture takes it. A Gravity Surge aimed at it pulls 3.5 times as hard. A Shockwave shakes loose everything a bigger body in its reach has taken | The pull rule is the one the game already had for stealing a rival's moon (design question 9), so there is nothing new to learn. Taking and winning back are one contest, so a taken body stays taken until the player does something. Each ability gets a second use that protects the system: upgrades that change behaviour beat percentages (Balance pass goals, the Gnorp Apologue interview). |
| A body pulled free or shaken loose | - | Flies free, still marked as the player's for 12 s. Nothing else may eat it, bigger bodies do not pull it in, and the player's own bodies pass it by | Sonic's rings: what is knocked out can be picked up again for a few seconds (Genre Q4). Without the mark, a rival ate the stray before the player could turn round. |
| A body coming back | - | Is given a place again, even right up against the player: a free slot, or the place of the weakest body in orbit if it is worth as much, or a moon's place round the nearest body that can hold it. With no place at all it is absorbed, without the harm a big body does. For 2 s it can't be taken again | The slot it left is usually filled by the time it is fetched, and a small moon of the player's is too small to orbit the player itself. A rescue that ended with the body eaten was no rescue. The 2 s are the vault's own rule for the player, "after a hit the player is safe for 1.5 seconds", given to what the player just won back. |
| One of the player's bodies meeting a rival fast | Taken like any other | At 6 radii a second or more against the rival, it breaks pieces off the rival and keeps its orbit. The pieces weigh as much as the body that struck, and never more than a normal chip (40% of the rival) | How hard two bodies meet decides what happens to real ones: below about escape speed they merge or capture, above it the target is eroded (Orbits F1), and what it loses goes with the mass of what struck it (Orbits F2). Flying at a rival turns the orbit into a ram, and sitting still lets the rival take what it drifts into: "movement is a puzzle". Drifter Star's players named "building an orbiting army of captured planets" among what they loved, and its moons act as rams ([[Reference Games]], Genre study). |
| Bigger bodies and rams | - | A bigger body cannot be rammed at any speed | Its escape speed is far above anything in the player's orbit, so every meeting with one is a capture. It also keeps bigger bodies what the vault calls them: "weather to steer around". |
| How many rivals and bigger bodies | Their count grew with the area of the field: about ten bigger bodies around a galaxy | It grows with the width of the field | "Weather to steer around" has to leave a way round. With the count following the width, the space between two of them stays wider than the player's system at every stage. |
| Where danger starts a run | From 8 radii (rivals) or 14.4 (bigger bodies), measured to its centre. A 7.5-radius body could start with its surface 7 radii from the player, inside a view 9 radii half-high | Bigger bodies from 26 radii, beyond the corner of the view (18.4). Rivals from the safe radius plus their own size | A threat has to be understood before it lands (Genre Q4). A new player's first seconds are for moving and absorbing. |
| The slingshot | A gold band from 0.35 to 3.6 radii off every bigger body, paying a quarter of the orbit's income for flying in it | Removed, with its income, stat, HUD text and first-session line. Its tree node is now Recall: +25% Recall Reach a level | It paid for sitting next to the one thing that takes moons, and its band was the largest shape on screen (finding 8). The vault marks it "to be reworked" and asks "Is the slingshot wanted?". Near-miss rewards work when the miss is the player's own skill (Burnout, Touhou's graze, cited in the vault). Here the reward now is keeping what the player built. Departs from [[Run Design]], Slingshot, as written. Design question 32. |

### Seeing it
| What | Was | Now | Why |
|---|---|---|---|
| Where a bigger body is heading | Not shown | A line from its leading edge to where that edge will be in 3 s | Big threats get a second or more of warning (Genre Q4). The vault's bigger bodies "drift slowly ... in straight lines", so where one will be is known exactly, and showing it is honest. |
| A bigger body off screen | Not shown | A red glow on the edge of the screen it will come in by, from 5 s before, counting how fast it and the player close on each other | The same warning, for the ones the player cannot see yet. A bigger body drifts at 1 radius a second at most and the player flies at 7, so it is mostly the player that closes the gap. |
| A body taken from the player | Looked like any other | Ringed in the stage's colour, pulsing, for as long as it is marked. When it is out of view, a glow in that colour on the edge of the screen toward it | The way back has to be findable among hundreds of bodies. |
| That something was taken, or came back | Not shown | "-N taken" and "+N back" float up from the player, added up over half a second | In a galaxy dozens can go in a second, so they are counted, like the steady income. |
| First-session lines | "Red rings are bigger. Hits cost time." and "Skim the gold band for bonus stardust." | "Red rings are bigger. Hits cost time, and they take what orbits you." and, on the first loss of a run, "One of yours was taken. Fly close to pull it back." | The rule changed, so the line has to. Both are over the vault's eight words. The tutorial pass rewrites them. |
| The autopilot | Ignored what it lost | Flies up to what a rival took. Goes for what a bigger body holds only with the Shockwave ready, and fires it in reach | The balance simulation and the probe would otherwise count a player who never tries to get anything back. Without a shockwave only a hit gets a body back from a bigger body, so a pilot that steers round danger leaves it. |

### After an independent review and a play check
The first build of this pass knocked a body loose when a thief could not hold it, and let a taken body shrink with the rest of the world. A review of the code and a careless flight in the editor both found what that did. Each is fixed, with a test that fails without the fix.

| What | Was | Now | Why |
|---|---|---|---|
| A taken body while the player grows | Shrank with the world | Keeps its size | On a late-game save the play check counted 4 bodies taken in the first 10 s and none of them left to find. The player doubles its mass every 1.5 s there, so a body of 0.3 is too small to capture again in under 3 s and gone in under 10. At a new player's pace it was too small after 6 to 15 s. |
| A body a thief could not hold | Knocked loose, to fly free | Passes the thief by | In the galaxy a body shaken out of a full thief was caught by the disc and shaken out again every 0.6 s, for as long as the thief stood in it: a careless flight counted 747 bodies taken and 650 back in its ten seconds at the last stage. Next to a bigger body the stray fell back into it. |
| The thief's hold | Its pull at the body, wherever the body was | Its pull where it first seats the body | A taken body moves out to its thief's lane within a second, where the pull is under half as strong. Bodies came back by themselves, and were taken again. |
| A body the player holds harder than the thief | Taken, and pulled back on the next step | Not taken | With the pull upgrades the inner rings bounced straight back from every rival, and each bounce counted as a loss and a return. |
| Marks | Taken off where a body was captured | Taken off at the end of every step, from any body that is the player's again | A thief chipped down to food size was captured with what it held, and the held body kept its ring, its edge glow and the autopilot's attention for the rest of the run. |
| A marked body next to the player's own | Merged like any matter, or was absorbed | Is passed by, and captured even right up against the player | It was gone without a return being counted, which is the eating the mark is there to stop. |
| The moons of a taken body | Stripped off it by the player's pull as it was won back | Come back with it | The player's pull frees any free body's moons. A body just pulled free is a free body. |
| A body coming back to a full orbit, or a small moon coming back | Absorbed by the player: up to 26% of everything taken, in sixteen careless runs with eight runs of upgrades | Takes a moon's place round the nearest body that can hold it. 13% are still absorbed, where the system has no place at all | The orbit refills while the player flies to the rescue. And a moon of 0.1 can't orbit the player, which takes nothing under 0.17, so it was eaten as dust with a slot standing free. |
| The edge warning | Counted only the bigger body's own drift | Counts how fast the two close on each other, and measures to the corner | Flying at a bigger body that drifts across the path gave no warning at all. |
| Recall Reach | Scaled the pull on every free body's moon | Scales it on the player's own taken bodies | With the node maxed, the late-game pull stripped the moons off a rock system from 10 radii away. |
| Shakes and sparks from rams | One shake and one burst for every ram | One shake a frame, the strongest, and six bursts | A ring of bodies can ram one rival many times in a frame. |
| The autopilot near a thief | Hovered beside a bigger body that held one of its bodies | Leaves it until the shockwave is ready | Steering round the bigger body cancelled the approach, so the pilot followed the thief instead of playing. |

### Balance
Nothing the player builds is eaten any more, so the orbit stays full and so does its income, and a ram is a new source of matter. The first simulation with the danger rules, where a ram broke a normal chip off the rival, won in 9, 8 and 9 runs: 19 to 21 minutes, half of what the vault asks for.

| What | Was | Now | Why |
|---|---|---|---|
| What a ram breaks off | A normal chip, 40% of the rival, whatever struck it | As much as the body that struck weighs, and no more than a normal chip | The physics, above. A pebble in orbit knocked 40% off every rival it met, and all of it was food the player did nothing for. |
| Growth cost per stage | 3.4 times the stage before for the first two steps, then 2.4 times | 4.5 times for the first two steps, then 3.2 times | The vault names this "the main control on the game's length". Three tries, each with rams at the striker's mass: 4 and 3 gave 12, 12 and 13 runs; 4 and 3.4 gave 12, 13 and 15; 4.5 and 3.2 gave 15, 16 and 15. The second try showed where the game ran short against the vault's table: Rocky Planet and Gas Giant, the stages the first two steps price. So the cost went to those, and came off the later steps. With the review's fixes in, the same costs give 13, 14 and 16. |

The stage costs are now 1, 4.5, 20, 65, 207, 664, 2,123 and 6,795, where the vault's flat 3 gives 1, 3, 9, 27, 81, 243, 729 and 2,187. The vault's dial was set for a system that lost its moons. This one keeps them and feeds the player, and the tree's prices are unchanged, so the same length takes a higher cost. The tree is rebuilt in a later pass, and the balance is set again after it.

## Not changed, and why
- **How big bigger bodies are (3 to 7.5 radii).** The designer asked for them to stay intimidating (Balance pass, above). One that is close still fills much of a first-stage view. What changed is that none starts in view, each shows where it is heading, and there are fewer of them around a wide system.
- **What a hit on the player costs.** Time and mass, the vault's own rule ([[Run Design]], Danger).
- **Rivals and bigger bodies eating loose matter and catching moons of their own.** The vault wants them to "move around collecting moons and mass". They only may not eat what is marked as the player's.
- **The tree.** Only the slingshot node changed, to Recall. The tree is rebuilt in a later pass.
- **How long the last stage takes.** It got much shorter, and that is not fixed here. With the whole tree a run reaches the last stage at 35 s and has its galaxy 4 s later, where bigger bodies used to eat it for a minute and more. The bot's three winning runs spend 4, 8 and 62 s there. The disc takes in every star inside it at once, so the count of 1,000 is reached as soon as there are slots enough: the goal has become a check of slots, not something the player does. The feeding rate holds every other stage at 5 s, and nothing holds this one. What the goal should be belongs with the tree, which is where the slots come from, so it waits for the tree's pass and the balance after it. Design questions 23 and 28.

## Measured
From the feel probe, the step timer, the playthrough simulator (`Logs/feel.txt`, `Logs/timing.txt`, `Logs/balance.txt`) and a trace of what becomes of every taken body, on the pass as merged. "Before" is the Orrery pass as merged.

| Target | Before | After |
|---|---|---|
| A careful pilot loses under a third as many bodies as a careless one, mid game | 55 against 205 | 12 against 120. Taken by a rival or bigger body: 1 against 59 |
| The same in the galaxy | 2,382 against 3,318: not met | 14 against 76, of about 500 gathered. Taken: 4 against 79 |
| Bodies taken at rest | One bigger body ate 7 of a resting 27 in 8 s | None, for a new player, mid game, and in a galaxy once it has formed. In the 8 s in which a galaxy forms, 13 were taken and 9 came back |
| A new player's first 18 s | Two bigger bodies over half of the first frame | Gathers 3 of 3. No hit, and nothing taken |
| Bodies taken that come back, for a careless pilot over 16 runs: new player, 4 runs of upgrades, 8 runs | None. They were eaten | 63%, 73% and 77%. Absorbed by the player for want of a place: 4%, 12% and 13%. The rest were still held when the run ended, or left with their thief |
| Orbit's reach over the view's half height: 0.3 to 0.6 | 0.29 to 0.65 | 0.27 to 0.56 |
| Bodies off screen: 0% | 0% | 0% |
| Time of one step in the heaviest scene | 2.5 to 2.7 ms, with 1,111 bodies on average, 300 of them in systems | 4.3 ms, with 1,762 bodies on average, 479 of them in systems. The galaxy is no longer eaten, and the view round it is wider |
| EditMode tests | 320 | 353 |

A blind flight is still punished, as it should be. The probe's new player, flown in a straight line for 6 s with no steering, ran into a bigger body twice and lost all 3 of its bodies to it. A careless pilot on a near-new save was out of time after 15 s: it chased what a bigger body had taken straight into the bigger body, six times.

**The playthrough:** 13, 14 and 16 runs on the three seeds, 35 to 43 minutes: a mean of 14 runs and 38 minutes, where the vault asks for 15 to 16 runs and about 40. At the last merge it was 13, 17 and 20. The seeds agree better now, because the late game no longer turns on how much of a galaxy the bigger bodies happen to eat.

| Stage first reached | Run | The vault's table |
|---|---|---|
| Dwarf Planet | 1 | 1 |
| Rocky Planet | 2 | 2 |
| Gas Giant | 6 to 7 | 7 |
| Star | 7 to 8 | 10 |
| Neutron Star | 10 to 12 | 12 |
| Black Hole | 12 to 14 | 14 |
| Supermassive Black Hole | 13 to 15 | 14 |

**Lost at rest to nothing dangerous.** In the mid-game probe a resting system lost 0, 1, 5 and 0 bodies in its four rests while nothing was taken. In the middle of this pass a late-game system of about 70 lost 3 in each rest the same way. What takes them is not established: my assumption is the system's own merging and making room as matter drifts into it, which the Orrery pass left in place.

**Played in the editor,** with a pilot that steers round nothing (new in the play driver, to see danger on purpose) and with the careful one:
- The late-game save, careless, for 55 s and seven stages. Bodies taken by a star showed their rings in the stage's colour beside it, the star its red ring and a line running ahead of it, the edge of the screen red glows where bigger bodies were coming in, and the HUD "-1 taken" and "One of yours was taken. Fly close to pull it back."
- The near-new save, careless, for 15 s: three bigger bodies on screen, two of them about 12 radii across, with the player wedged between them. Their size is the designer's call, and it is a lot.
- The near-new save, careful, for 66 s: no hit, nothing taken, Dwarf Planet at 35 s with 5 of 5 in orbit, a rival with moons of its own passing below, and red glows on the left edge for two bigger bodies before they came into view.
- Nothing of the project's was logged as an error or exception.

Three things the frames show that are not fixed here, and belong to the effects pass:
- A thick ring, such as the shockwave's, is cut off square where it is wider than the quad it is drawn on.
- A black hole's glow shows the square of its quad against the backdrop.
- A taken body's ring is thin, and in a stage whose colour is close to a star's it is easy to miss against the star that holds it.

# Impact pass, 17 Nov 2026 (placeholder design)

The designer asked for "the effects in the game and the collisions to feel like they are inspired by how astral bodies actually hit each other", and to "feel that action and power as I do stuff". The decision record is ADR 0014. Everything here is placeholder until the vault covers it, and nothing goes in the vault. The numbers of the rule live in `SimTuning`. The numbers of the looks are constants in `ImpactStyles` and `ImpactEffects`, because they stand in for effects an artist will build.

## What was wrong
- How hard two bodies met did not matter. A rival nudged at 2.4 radii a second and one rammed at 12 both lost 40% of themselves. A body of the player's that rammed a rival broke off its own mass at any speed over 6.
- Two bigger bodies that touched at 0.9 knocked 40% off the smaller. The pieces could carry 3.5 of the player's areas at most, and a bigger body weighs 9 to 56, so up to five sixths of what broke off vanished.
- Every piece of a break was the same size and left at about the same speed.
- A pebble striking a rival and two stars colliding drew the same cone of sparks and shook the camera the same, wherever on the map they were. A body of the player's that split in two shook it as well.
- Sparks were far darker than the body they came off, so the dust off a pale rock looked like soot.
- A thick ring was cut off square, and a neutron star's beams and a black hole's glow ended at the square they are drawn on.
- Nothing had ever measured what the player's own impacts do: neither test pilot rammed anything on purpose.

## Decisions

### What an impact breaks off (ADR 0014)
| What | Was | Now | Why |
|---|---|---|---|
| The rule | Fixed shares: 40% for a hit by the player, the striker's own mass for a ram, 40% between bigger bodies | One rule everywhere: the share of the pair's mass that is left outside the largest remnant, never more than the target | The outcome of a real impact is set by its energy for each unit of mass against the energy that disperses half of the pair, and the largest remnant holds `1 - 0.5 * Q_R / Q*_RD` of the mass (Orbits F1 and F2: Leinhardt and Stewart). The tests reproduce the research's worked examples: half the pair at `Q*_RD`, a quarter at half of it, a tenth left at 1.8 times. |
| How tough bodies are | - | One number, `ImpactShatterSpeed`: the speed at which two equal bodies leave half of their mass in pieces. 8.5 | 8.5 is the value at which a ram at the ram speed of 6 still breaks off the striker's own mass, which is what ADR 0013 set and what the last balance was run with. So the rule begins where the game was, and adds speed to it. |
| The player striking a rival | 40% at any speed from 2.4 up | Under a tenth of a rival its own size at 2.4, two thirds at the starting top speed of 7, all of it with the Thrusters bought up. A dash still shatters at any speed | "Ram one fast enough and it shatters" ([[Run Design]], Rivals). For a small striker what breaks off goes with the square of the speed (Orbits F2). Speed is the one thing the player controls in a collision, so it is what should count: "I want to feel that action and power as I do stuff". |
| A body of the player's ramming a rival | Its own mass, at any speed over 6 | Its own mass at 6, four times that at 12 | The same rule. A fast inner ring, as a Neutron Star's, cuts deeper for it. |
| Two bigger bodies colliding | 40% of the smaller, most of it lost | A few hundredths of the smaller, all of it as pieces | They meet at 1 to 2 radii a second, far under the 8.5 that halves them. Real bodies that meet near their escape speed merge or graze (Orbits F1). They keep bouncing here, because the designer liked them crashing and dropping matter, and what they drop is now all there to collect. |

### The pieces
| What | Was | Now | Why |
|---|---|---|---|
| Sizes | All the same | A falling series: each piece has 0.55 of the area of the one before | Fragments of a real break-up follow a power law in size, few large and many small (Orbits F2, F4). One big piece and a spray reads as a break. Equal pieces read as a split. |
| Speeds | All about the same | The biggest leaves at half the fragment speed and the smallest at 1.6 times | The fastest ejecta are the finest (Orbits F3: "the fastest streaks travel far"). The big piece stays near, to be picked up, and the spray scatters. |
| How many | Four, or as many as it took to keep each small enough to absorb | Four for a small break, and one more for each piece of the biggest size the break could fill, up to twelve | A bigger break throws more. |
| A break too big for a steep series | - | The sizes fall more slowly, until the pieces carry all of it. Past twelve pieces of the biggest size the rest is lost, as before | A piece must stay small enough to absorb, which is the game's rule, not the physics'. A first build kept the series steep and lost up to two thirds of a big break. A test caught it. |
| Where they fly | To both sides, across the hit | The same | The designer asked for exactly that (ADR 0008). Real ejecta leave at 45 degrees to the surface. The dust shows that, below. |

### What it looks like
All of it is drawn with what the game has: particles, rings and glows. Which body throws what is my choice from the research, and the artist's to change.

| What | Was | Now | Why |
|---|---|---|---|
| The point of impact | Nothing | A flash, bigger for a harder hit and a bigger break, gone in 0.14 s | An impact starts with a flash (Orbits F3: the lunar impact of 2013). It marks where the bodies met, which the pieces alone do not. |
| Rock and ice | A cone of sparks along the hit | Two sprays of dust, each 45 degrees off the way out of the body and 15 degrees wide, and four fast streaks. Ice is paler and leaves a puff of vapour | The ejecta curtain is an inverted cone at about 45 degrees, most of it within 15 degrees of that, and the fastest streaks draw the rays (Orbits F3). Seen from above, a cone is its two edges. |
| A gas giant | The same cone | No grit: a plume straight out of where it was struck, drawn as three puffs of glow in its own colour, each further out and later than the last, with a few soft, slow particles and a dim flash | It has no surface to throw. The pieces of comet Shoemaker-Levy 9 raised plumes 2,000 to 3,000 km above Jupiter (Orbits F3). |
| A star | The same cone | The same plume in its own light: four puffs, bright enough to bloom, and a strong flash. No particles | A star is a ball of gas too. I found no account of what a struck star throws, so it gets the gas giant's plume in its own light, and not a look of its own. A first try drew it with particles, which showed as dull dots in the play check: the built-in particles can't glow. |
| A neutron star | The same cone | A blue-white flash, no debris, and one ring that spreads and turns red | The cloud thrown out when two neutron stars merge is blue for a day and then reddens (Stars H3: GW170817). |
| A black hole | The same cone | No flash and no debris: two thin ripples | Two black holes that merge give off waves, not light (Stars I5). |
| A blast, as the shockwave's | A cone of sparks along the throw | The same | Not a collision. |
| A body of the player's splitting in two | A cone of sparks and a shake | A little dust each way along the parting line, and a ring. No shake | Not a collision either, and nothing is lost: the player's system growing should not feel like a hit. |
| The colour of every particle | The body's colour, darkened on the way to the screen | The colour the body shows | The body shader uses a colour as it is, and the particle system takes it for a display colour and converts it. Dust off a pale rock came out dark grey. This changes every burst in the game, absorbing and capturing included. |

### How much of it reaches the player
| What | Was | Now | Why |
|---|---|---|---|
| Shake | 0.14 for any chip and 0.28 for any shatter, anywhere on the map | From 0.05 to 0.32 with the size of what broke off. In full within 2 radii of the player, falling away to nothing at the edge of the view | "Shake is in proportion to the event", and "a medium dose" ([[Presentation Design]], Game Feel). No juice and extreme juice both played worse than medium in a study of 3,018 players (Genre Q9: Kao). Two bigger bodies colliding off screen shook the camera as hard as the player's own ram. |
| Several breaks in one frame | Share the strongest shake, and six are drawn | The same | From the danger pass. |
| The freeze of 0.03 s | For any shatter, anywhere | Only for the player's own impact, when it breaks off a fifth of the player's area or shatters the rival | A freeze says "you did that" (Genre Q9: hit stop in "The art of screenshake"). Holding the game for something the player neither did nor saw only reads as a stutter. |
| Flashes with Reduced Motion on | - | Left out | A ring of bodies can ram several times a second. Each flash is small, well under the area that the three-flashes rule is about, but a player who asked for less motion is the one most likely to mind them. The vault does not ask for this. |

### Drawing
| What | Was | Now | Why |
|---|---|---|---|
| A thick ring | Cut off on the outside, 0.06 of its radius past the line | Drawn whole | The quad it is drawn on was a fixed size. It now grows with the ring's thickness. |
| How thick the thick rings are | Shockwave 0.14 of its radius, evolution 0.12, a hit 0.09 | 0.1, 0.09 and 0.075 | Whole, they are heavier than they have ever looked: in the play check the evolution's two rings lay across the screen as broad bands. Each came down by half of what used to be cut, which keeps the weight the designer has seen. |
| A star's corona, a neutron star's beams, a black hole's glow, a comet's tail | Ended at the square they are drawn on | Fade to nothing before it | The beams reach 3.4 radii at a seventh of their strength, which showed as a straight edge. |
| The ring on a taken body | One thin ring in the stage's colour, drawn with the body, so under whatever was drawn after it | The same ring over a dark one twice as wide, and both drawn after every body | The danger pass left it as easy to miss against the star that holds it. A star drawn later laid its glow over the ring. The dark ring gives it an edge on a bright ground. |

### Checking it
| What | Was | Now | Why |
|---|---|---|---|
| A pilot that rams | Neither pilot went near a rival on purpose | `AutoPilot` can charge the nearest rival in sight, and dashes at it from close | The player's own impacts were never played by anything. |
| An impact in view | Impacts happened wherever they happened | The tests can send a rival at the player in a running game (`Staging`, through the play driver's `hit` step), and the driver can wait for a stage and for a break | To judge an effect it has to happen where it can be seen, when the shot is taken. The impact is the game's own: only the rival is staged. |

## Not changed, and why
- **Where pieces fly.** To both sides, across the hit, as the designer asked (ADR 0008).
- **A dash shatters a rival at any speed, and a hit by a bigger body costs what the vault says.** Both are rules of the game, not of the impact.
- **Bigger bodies bounce off each other.** Real ones meeting this slowly would merge or graze past (Orbits F1). Merging them changes who is where across the whole field, for something the player rarely watches. It stays open.
- **Tides.** A body that passes too close to a much bigger one is pulled into a stream (Stars I3). Nothing of it is built.
- **What ramming is worth.** Measured below for the first time, and left as it is: design question 35.
- **The growth costs.** The playthrough came out at 15, 16 and 17 runs, where the vault asks for 15 to 16.
- **How busy the late stages are.** From the Star stage on, the frames of the play check are so full of light that an impact reads as one more flash. That is the whole picture's problem, not the impact's, and belongs to a pass on presentation.
- **Sound.** There is none, and none may be made here. An impact wants one more than anything else in the game does.

## Measured
From the playthrough simulator, the feel probe and the step timer (`Logs/balance.txt`, `Logs/feel.txt`, `Logs/timing.txt`), a trace of two pilots, and staged impacts played in the editor. "Before" is the danger pass as merged.

| What | Before | After |
|---|---|---|
| The playthrough, on the three seeds | 13, 14 and 16 runs, 35 to 43 minutes | 15, 16 and 17 runs, 40 to 46 minutes. The vault asks for 15 to 16 runs and about 40 minutes |
| A careful pilot loses under a third as many bodies as a careless one, mid game, in 60 s | 12 against 120 | 21 against 73. Taken: none against 49 |
| The same, late game | 14 against 76 | None against 55. Taken: 4 against 70 |
| A new player's first 18 s | Gathers 3 of 3. No hit, and nothing taken | The same |
| Orbit's reach over the view's half height: 0.3 to 0.6 | 0.27 to 0.56 | 0.28 to 0.51 |
| Bodies off screen: 0% | 0% | 0% |
| Time of one step in the heaviest scene | 4.3 ms, with 1,762 bodies on average | 3.9 ms, with 1,734 |
| EditMode tests | 353 | 386 |

| Stage first reached | Run | The vault's table |
|---|---|---|
| Dwarf Planet | 1 | 1 |
| Rocky Planet | 2 | 2 |
| Gas Giant | 6 to 7 | 7 |
| Star | 8 | 10 |
| Neutron Star | 11 to 13 | 12 |
| Black Hole | 13 to 15 | 14 |
| Supermassive Black Hole | 14 to 16 | 14 |

The playthrough is one to three runs longer than at the last merge, which is inside what the seeds differ by, and nearer the vault. Bigger bodies now drop a few hundredths of themselves when they collide, where they dropped as much as twelve pieces could carry, so there is less loose matter lying about.

**Bodies taken at rest.** The danger pass measured none for a mid-game system at rest. This probe's mid-game system had 6 taken and 2 back in its first rest of 8 s, and none in its other three rests. The world is not the same one as before: what breaks off decides what is where a minute later. One rest is not a rate, so this is recorded and not explained.

**What ramming is worth.** Two pilots flew a 90 s run on the same profiles, twice each. Both keep clear of bigger bodies. One keeps clear of rivals as well, and the other charges every rival in sight and dashes at it from close.

| In one run, on average | 3 runs of upgrades, keeps clear | 3 runs, charges | 9 runs, keeps clear | 9 runs, charges |
|---|---|---|---|---|
| Stage reached | 2 | 2 | 4 | 4 |
| Mass at the end, as a power of ten | 5.0 | 4.8 | 6.9 | 6.8 |
| Impacts at the player's surface | 7 | 11.5 | 11 | 29 |
| Their speed | 5.5 | 4.2 | 14.1 | 10.7 |
| The share of the rival they broke off | 8% | 18% | 2% | 28% |
| Rivals shattered whole | 0.5 | 1.5 | 0 | 5 |
| Broken off that way, in the player's own areas | 0.3 | 1.4 | 0.2 | 6.3 |
| Impacts of its moons on rivals | 7 | 21 | 24.5 | 28.5 |
| Broken off by its moons | 1.9 | 10.2 | 9.1 | 16.5 |
| Hits taken from bigger bodies | 0 | 0 | 0 | 0 |

- The pilot that charges ends no bigger than the one that keeps clear. Loose matter is everywhere, and a charge is time not spent eating it.
- The player's moons break more off rivals than the player does, on every profile. The orbit is the better weapon.
- An early player meets a rival at about 4, not at its top speed of 7: it has to turn and speed up, and the rival moves. At 4 the rule breaks off a fifth to a quarter of the rival, where the fixed chip gave 40%. At 7 it gives two thirds.
- The impacts "at the player's surface" of the pilot that keeps clear are mostly its inner moons striking a rival that is touching it: a speed of 14 with a share of 2% is a small moon in a fast ring.

**Checked by breaking it.** With five of the new behaviours switched off, one line each (the rule, the falling speeds, the slower falloff, the shake's distance, the charging pilot), 10 of the new tests fail. With them back, all 386 pass.

**Played in the editor,** with rivals sent at the player by the tests' staging step, and four frames of each impact in slow motion:
- A near-new save, a rival of 0.9 at a closing speed of 8: a moon on the first lane struck it first, with a small flash where they met. Then it struck the player and came apart into pieces on both sides of the hit, with a flash between the two bodies and two sprays of pale dust, one each way.
- The same at 3.2: a small flash, two small pieces, and the rival whole enough to take three of the player's bodies, which showed their rings.
- The late-game save, a rival at 8 from 9 radii out, at each of the last five stages. The rival is a body of the stage's own kind, and it met the outer ring. As a Gas Giant: pieces, and a faint puff in the giant's colour, easy to miss. As a Star: a white burst where the rival broke, the brightest thing on screen for a moment. As a Neutron Star: a thin pale ring spreading from the break. As a Black Hole: thin ripples, and no flash.
- Nothing of the project's was logged as an error or exception.

What the frames show that is not fixed:
- Before the colour fix, every particle in the game showed as a dark speck. They are pale now, and still small: at the width of a late-stage view a spray of dust is a few pixels.
- The gas giant's plume is hard to see against the giant.
- The frames can't show shake or the freeze. Those are covered by tests of the rule that sets them, and not by eye.

# Tree pass, 17 Nov 2026 (placeholder design)

The designer asked for "much better UX to understand what each upgrade is doing, and how to use it", and for "a much more pretty skill tree, with more interesting and entangled progression". The evidence is in `Research/Genre-Study.md`, Q6 (skill trees) and Q7 (upgrade screens). Everything here is placeholder until the vault covers it, and nothing goes in the vault.

## Part 1: what an upgrade does, and how to use it

### What was wrong
- The card for a node held its name, one sentence such as "+15% pull strength per level", and its price. Nothing said what the player has now, what the level would make it, or what "pull strength" does in a run.
- The tree said nothing about where a branch leads. Three players of comparable games wrote that they did not understand where the tree was heading (Genre Q7: Astro Prospector, Drifter Star).
- An ability's node did not say which key uses it. A separate card says so once, when it is bought.

### Decisions
| What | Was | Now | Why |
|---|---|---|---|
| The numbers | "+0.3 reach per level" | The same sentence, and under it the stat as a run starts with it now and with the next level: "Pull reach 3.8 radii → 4.1 radii" | "Before and after on every node" (Genre Q7: Path of Exile 2 shows how a node would change the character before it is bought). Recognition over recall, and show the system's status (Nielsen, same section): the player should not have to add up what they own. |
| Numbers that mean nothing alone | - | Written as a share of what the stat starts at: a pull of 13.8 reads "115%" | "Use the user's own words" (Nielsen). Only the designer knows that the pull starts at 12. |
| Which numbers | - | The stats a run starts with, with the tree applied. Stage traits are left out, and the card says so in its heading: "at the start of a run" | The traits come and go within a run, so a number that included them would be true at one stage only. |
| How it is used | Not said | One line under "IN A RUN", for every node: what to press, or what to look for. Abilities name the player's own keys: "Press Space while moving. It shatters any rival you hit." | Players list upgrades they can't see at work (Genre Q7: Nodebuster). The line points at the mark the game already draws: the faint circle is the reach, a red ring is a bigger body, a ring in the player's colour is a taken body. The keys follow the device and any rebinding, as the first-session lines do. |
| Levels | "2/5" inside the node | The same, and a row of marks on the card, lit for the levels owned | Status at a glance. |
| Why it can't be bought | One line | The same line, in grey. The line turns gold only when the node can be bought now | The colour says "ready" before the words are read. |
| Where it leads | Not said | "Leads to Stronger Pull, Steady Course." Nodes the player can't see yet read "something not yet revealed" | The direction of the tree is not understood early (Genre Q7). The vault keeps far nodes as silhouettes, so their names stay hidden. |
| The branch | Colour only | Named on the card, with "milestone" for the nodes bought with elements | Colour alone is not a label. |

The how-to lines are up to thirteen words, over the vault's eight for a first-session line. They are read on a paused screen, by a player who asked.

### Not built, and why
- **A short looping demo of the ability on its card** (Genre Q7: Into the Breach found it far better than text). It needs a second, small simulation drawn into the card. It is the next thing I would add here.
- **A mark in the run for every upgrade when it triggers, and a line for it in the run summary** (Genre Q7). The how-to lines point at the marks that exist. Passive upgrades such as "+12% mass" still have none.

## Part 2: a web, and a chart of orbits

The decision record for the structure is ADR 0015.

### What was wrong
- Six chains that never met. Every node had one parent. The only choice was which chain to advance, and nothing bought in one branch mattered to another. Players of comparable games call this "linear" and an "illusion of choice" (Genre Q6).
- Flat discs on straight spokes. A node off the spoke sat a fixed distance to its side, so the tiers were not circles, and two side nodes of neighbouring branches overlapped.
- A node too far off to know was a full-size disc with a "?": 40 of them on a new save, the same weight as the six that matter.
- A level was only the text "2/5". Nothing showed which nodes could be bought now except the colour of a thin border.

### Decisions: structure
| What | Was | Now | Why |
|---|---|---|---|
| Ties between branches | None | One for each pair of neighbouring branches: three cross-links and three bridges. And three resonances across the wheel | "Never one forced path" ([[Progression Design]], Desired Feel). Two-parent nodes are how Skyrim and Civilization tie a tree together, and synergies how Cookie Clicker does (Genre Q6). |
| Cross-link | - | A node that either of two parents opens: Steady Course from Wider Pull or Dense Core, Thick Crust from Long Night or Dust Clouds, Gravity Assist from Thrusters or Stronger Pull | The rule the data always had. A branch can now be entered from its neighbour, so there is more than one way to every part of the tree. |
| Bridge | - | A node between two branches that needs a node of each. It shows its details when either side is one step away | "Every item above the first tier has more than one prerequisite, so branches must be combined" (Genre Q6: Civilization). Showing it early tells the player what joining the two branches buys. |
| What a bridge does | - | Something neither branch does alone, see below | "Upgrades that change behaviour beat percentages" (Balance pass, goals: the Gnorp Apologue's designer). A bridge that gave +10% of something would be a node with two prices. |
| Resonance | - | A node whose effect counts the levels owned in another branch, across the wheel. One level each | "One gains 5% per unit of the other" (Genre Q6: Cookie Clicker). It makes the order of buying matter, and it makes every level in the counted branch worth a little more. |
| Keystones with a drawback | - | Not built | The strongest answer to "no builds" (Genre Q6: Path of Exile, Game Maker's Toolkit). But this tree is bought almost whole, so a drawback is only a choice if it can be switched off again. Design question 39. |

The six new nodes. Prices are for the first level.

| Node | Between | Does | Why this |
|---|---|---|---|
| Long Orbits (bridge, 3 levels, 100K) | Orbit and Time: Rich Orbits and Second Wind | Each evolution gives 0.1 s more for every body in orbit, per level | Second Wind gives time at an evolution, Rich Orbits pays for what orbits. Together: a full orbit carried through an evolution is worth time. It rewards keeping the system safe, which is the game's puzzle. |
| Deep Systems (bridge, 1 level, 1M, needs Gas Giant reached) | Mass and Orbit: Easy Evolution and Heavy Moons | One more level of moons around the bodies in orbit | Nesting was left for the tree (design question 22). Real moons of moons are not known, but a body heavy enough holds a system of its own, which is the Mass branch's part. |
| Salvage (bridge, 3 levels, 120K) | Cosmos and Abilities: Rich Veins and Quick Dash | Breaking pieces off a rival pays stardust: 30 s of one orbiter's income for each of the player's own areas broken off, per level | Ramming paid nothing a careful player could not get by grazing (Impact pass, measured; design question 35). This is the smallest thing that makes it pay, and only for a player who went looking for it. |
| Gravity Assist (resonance, 70K) | Abilities, counting Orbit | +1% speed for each Orbit level owned | A small body that swings past a moving planet leaves with speed taken from the planet's motion (Stars K2). Speed is also what the impact rule rewards, so the orbit branch now feeds ramming. |
| Time Dilation (resonance, 600K) | Time, counting Gravity | +0.25 s on the clock for each Gravity level owned | The tie is the design, and the name is flavour: clocks run slower in a deeper gravity well. That is textbook relativity and is not in my research notes. |
| Metallicity (resonance, 400K) | Mass, counting Cosmos | +1% mass for each Cosmos level owned | Again the name is flavour: each generation of stars is richer in heavy elements than the last. Textbook, and not in my research notes, which only have the heavy elements made when neutron stars merge (Stars H3). |

### Decisions: look
All of it is drawn in code with UI Toolkit's vector painter and the style sheet. No art.

| What | Was | Now | Why |
|---|---|---|---|
| Layout | Side nodes a fixed distance off the spoke | Every node of a tier on one circle around the root | The tree is the game in small: bodies on orbits around a centre. It also ends the overlap between neighbouring branches. |
| The rings | Not drawn | A faint circle for every tier | They make the orbits readable as orbits, and show how far out a node is, which is what its price follows ("outer rings cost more"). |
| A line between two nodes of one ring | Straight | Along the ring | A straight line across a circle reads as a chord cutting the chart. |
| Owned lines | Brighter | The same, over a soft wide glow | The path the player has built should be the first thing seen. |
| A node's levels | Text | The text, and a ring around the node in the branch's colour that fills with the levels owned | Status at a glance, at any zoom (Genre Q7: show the system's status). |
| What can be bought now | A gold border | The same, and a gold halo | On a new save six nodes are on offer among fifty. The halo finds them. |
| An owned node | A green border | The same, and a faint halo in its branch's colour | A first try gave owned nodes the full halo. On a late save, where nearly everything is owned, the whole tree glowed and nothing stood out. The play check caught it. |
| A node too far off to know | A full-size disc with "?" | A dim point | The whole shape still shows from the start, as the vault asks, without fifty question marks. |
| A bridge | - | A rounded square, larger border, between two rings on the line between its branches | It should look like neither branch's node. |
| A resonance | - | A dotted curve from it, across the wheel, to the first node of the branch it counts | The tie has to be seen to be understood. |
| The card | Half see-through | Opaque | Node names behind it showed through its text. |
| The card when the tree opens | Still showed the last node looked at, even from another save | Shows the help line | Found in the play check: a new save's tree opened on "Time Dilation, owned". |

### On the card
- A bridge reads "Bridge", and while it is shut: "A bridge between two branches. Buy Rich Orbits and Second Wind to open it." Any other locked node now names what opens it as well: "Buy Wider Pull or Dense Core to open it."
- A resonance reads "Resonance with Gravity", and its sentence ends with the count: "You own 7."
- The numbers on a card now include every stat the level moves. With Time Dilation owned, a level of Wider Pull shows the clock rising as well as the reach.

### Measured
"Before" is the impact pass as merged.

| What | Before | After |
|---|---|---|
| The tree | 46 nodes, 159 levels, 45 lines | 52 nodes, 169 levels, 57 lines and 3 dotted links |
| The playthrough, on the three seeds | 15, 16 and 17 runs, 40 to 46 minutes | 13, 13 and 15 runs, 34 to 41 minutes. The vault asks for 15 to 16 runs and about 40 minutes |
| Tree bought at the win | 157 to 159 of 159 | 164 to 167 of 169 |
| EditMode tests | 386 | 415 |

- **The new nodes make the game shorter, and that is not settled here.** The first build of them won in 12, 13 and 13 runs and 32 to 36 minutes: Long Orbits gave 0.2 s for each body at each evolution, per level, and Time Dilation 0.4 s for each Gravity level, and between them a late run grew from about 180 s to 290 s. Both were halved (0.1 s, and 0.25 s) and Metallicity cut from 1.5% to 1%, which is the second column. Two of the three seeds are still two runs short. The growth costs are the vault's dial for the game's length, and they are set again in the final balance pass, with everything else in.
- **Salvage is not in these numbers.** The simulator's pilot does not ram, so it never earns any. A pilot that charges rivals broke 1.4 to 6.3 of its own areas off them in a run (Impact pass, measured). At 30 s of an orbiter's income for each area, a level of Salvage would have paid it 42 to 190 orbiter-seconds a run, against an orbit of 5 to 15 bodies paying for 90 s. That is a guess at its size from two measurements, not a measurement of it.
- **Checked by breaking it.** With six of the new behaviours switched off, one line each (a bridge opening with one parent, a resonance not counting, the preview not listing what else moves, no salvage, no time for bodies in orbit, the validator letting a bridge be reached through one parent), 8 of the new tests fail. With them back, all 415 pass.

**Played in the editor,** on the late-game save and the near-new one:
- The late save's tree: rings, level rings and halos as described, three dotted links across the wheel, Deep Systems and Gravity Assist in gold. Bought Long Orbits and Time Dilation: the cards read "Bridge" and "Resonance with Gravity ... You own 25", with the numbers before and after.
- The near-new save's tree: six nodes in gold around the root, far nodes as dim points, Salvage one step off and shut: "A bridge between two branches. Buy Rich Veins and Quick Dash to open it."
- Nothing of the project's was logged as an error or exception.

Not checked: moving through the new layout with a controller (the rule that picks the next node is unchanged), a tree drawn at other screen shapes than 16:9, and what Deep Systems looks like in a run with moons of moons.

# Guide pass, 18 Nov 2026 (placeholder design)

The designer asked for "better tutorials that explain wtf is happening in the game". The evidence is in `Research/Genre-Study.md`, Q8. The decision record is ADR 0016. Everything here is placeholder until the vault covers it, and nothing goes in the vault.

It is built in two changes: the lessons taught in a run, and then the screen that lists them.

## What was wrong
- **Four lines for the whole game.** [[Progression Design]], First Session, lists five. One was about the slingshot, which the danger pass removed. The four left said how to move, that orbiting bodies earn stardust, that red rings are bigger, and what elements are for.
- **Nothing built since was explained:** rivals and their orange ring, bodies being taken and how to win them back, the orbit filling up, "no room" beside the orbit count, moons of moons, what happens when the clock reaches zero.
- **Only the first three runs taught anything.** Moons open at the planet stage, which the vault's own pacing table puts in run 7.
- **Nothing could be read again.** The lines were flags inside the HUD, and no save kept them.

## Decisions
| What | Was | Now | Why |
|---|---|---|---|
| What is explained | 4 rules | 13: flying, the pull, growing, the orbit, orbit slots, no room, moons, rivals, bigger bodies, taken bodies, the clock, elements, the skill tree | Players of comparable games say the purpose of capturing is not understood early, and that some things can only be found by accident (Genre Q8: Drifter Star, Berry Bury Berry). The game already draws its hidden rules (the faint circle, the rings). Each line says what one of those marks means. |
| Which runs | The first three | Any run. Each rule once for a save, the first time it matters | The vault's own rule without the limit that left later rules unexplained. "Messages shown only when they are needed" (Fan, tip 7). |
| While it can be seen | A line could come after its moment | A line is given only while the thing is there: a body in orbit, a rival within 7 radii, a taken body that still carries its mark. A moment that passes while another line is up is left for the next time it comes | "Use visuals to teach" (Fan, tip 9): every line names a mark on the screen, so the mark has to be on the screen. The first build kept a moment until there was room for its line. In the play check "Fill the bar to evolve" then came eight seconds after the player had evolved. |
| Words | Eight or fewer | The same, and a test counts them. The vault's own sentences are used where it has them | Fan, tip 5, and the vault. My first wording ran to sixteen words a line. |
| How often | A new line once the last has been up 4.5 s | 4.5 s still, for a line about what is happening to the player right now: the controls, a body just taken, a bigger body close, the clock about to run out. A line about how the game works also waits for 12 s since the last line of its kind | "Spread the teaching out", "do not create noise" (Fan, tips 3 and 8), one idea at a time (Portal). In the first play check a save with twelve runs of upgrades was told eight things back to back in 34 seconds. |
| Too late to read | - | No line starts with less than 4.5 s on the clock | In a play check a line came up 2.6 s before the run ended, and counted as taught. |
| Elements | A line in the run | On the card for a new stage, which now ends with the vault's sentence. No line in the run | The designer asked for the card, and the run waits for it. The line came up right behind the card and said the same thing. |
| The skill tree | Opened after the first run, with no word | One line among the discoveries on the first results screen | "The direction of the tree is not understood early" (Genre Q8: Astro Prospector). |
| Reading it again | Not possible | A screen, "How It Works", from the pause menu and from the hub. It lists every rule with a longer text. One the save has not met yet is a closed line | Some players learn by trying, and others want to read first and again (Genre Q8: Graner Ray). The closed lines keep "the first time it matters" true: nothing is told early, and the player sees how much is left. |
| Saves from before | - | Marked as having met the skill tree, if a run was finished, and elements, if a new stage was reached. The lines of a run are all given once more | Several of the rules are newer than those saves: taken bodies, ramming, no room. |

### The lines
"In a run" is the line shown the first time. `{move}` is the player's own keys or stick.

| Rule | In a run | In the guide |
|---|---|---|
| Flying | {move} to move. Absorb smaller rocks. | {move} to fly. Anything smaller than you is food: touch it to absorb it and grow. |
| Your pull | The faint circle is your pull. | The faint circle around you is your pull. Dust inside it drifts in by itself. Bigger food has to be touched, and a big bite chips a little off you. |
| Growing | Fill the bar to evolve. | What you absorb fills the bar at the top. A full bar evolves you into the next kind of body and adds time to the clock. |
| Your orbit | Orbiting bodies earn stardust. | A body big enough to keep is caught into orbit when it comes close, instead of being absorbed. Everything in orbit pays stardust for as long as it stays. |
| Orbit slots | Orbit full. Better bodies replace the weakest. | The orbit count shows bodies held out of slots. With every slot taken, only a clearly better body is caught, and it takes the place of the weakest. |
| No room | No room: this stage's rings are full. | Bodies orbit on rings, and each stage has only so many. When the rings are full a body is turned away, even with a slot free. Later stages have more rings and reach further. |
| Moons of moons | Your orbiters catch moons. Those pay too. | Bodies in your orbit catch moons of their own, and each moon pays stardust too. A body that is taken from you goes with its moons. |
| Rivals | Orange ring: your size. Ram it fast. | An orange ring marks a body about your size, too big to absorb. Hit it fast, or with a dash, and pieces break off for you to absorb or catch. It takes the bodies in your orbit that it touches. |
| Bigger bodies | Red rings are bigger. Hits cost time. | A red ring marks a body bigger than you. Touching it costs time and mass, and it carries off the bodies in your orbit that it touches. Steer your whole system clear of it. |
| Taken bodies | Taken! Fly close to pull it back. | A body taken from you circles its taker, ringed in your colour. Fly close and your pull wins it back. Nothing can eat it while it carries the ring. |
| The clock | Clock at zero ends the run. Earnings stay. | The run ends when the clock runs out. Evolving adds time, and a hit from a bigger body takes some. Everything you earned stays yours. |
| Elements | (on the card for a new stage) Elements unlock milestones in the skill tree. | Reaching a stage for the first time ever gives elements. They buy the milestones in the skill tree: new abilities and one-time upgrades. |
| The skill tree | (on the first results screen) Spend stardust in the skill tree. | Between runs, spend stardust in the skill tree. Levels are kept for good, so every run starts stronger than the last. |

## Where this departs from the vault
- **"For the first three runs"** became "once for each save, in whichever run it first matters". With the limit, a rule met in run 7 was never explained, which is what the designer's brief complains of.
- **"There's no tutorial screen"** still holds for a player who does not ask: a new player goes straight into a run, and no line stops play. The guide is a screen, and it opens only from the pause menu or the hub.
- **"Skim the gold band for bonus stardust"** went with the slingshot (ADR 0013).
- **The texts in the guide are longer than eight words.** They are read on a paused screen by a player who asked, as the how-to lines of the upgrade card are.

## Not built, and why
- **A scripted first run** that teaches one verb at a time in a safe spot (Genre Q8: Portal). The evidence for it is the strongest in the study. It goes against the vault's "straight into a run", and it is a second mode of the game to keep in step with every rule (ADR 0016, option 2).
- **Something to watch.** Graner Ray's second group wants a demonstration, and the guide is text. A looping demo needs a second, small simulation, which the upgrade card wants as well (Tree pass, part 1).
- **A line for each ability.** The card shown when an ability is bought and the how-to line on its node already say what to press.
- **The wording as data.** It is in code (`Lessons`), where the designer can't edit it in the inspector. The numbers are data.

## Measured
| What | Before | After |
|---|---|---|
| Rules explained | 4 | 13 |
| Runs in which a rule can be explained | the first 3 | any |
| EditMode tests | 415 | 446 |

**Checked by breaking it.** The lines that decide what is taught and when were each changed on purpose, 30 changes in five rounds (the reading time, the quiet, the order, every condition, the marking as taught, the save and its upgrade, the card's text, the word count). In every round exactly the tests written for those lines failed: 16, 10, 6, 2 and 3 of them. With the lines back, all 446 pass.

**Played in the editor.** A pilot flew, so nobody was confused by anything. What follows is what the screen said and when.
- A brand-new save, first run of 66 s. With the clock at 0:59: "WASD to move. Absorb smaller rocks." At 0:53, with three rocks in orbit: "Orbiting bodies earn stardust." At 0:50: "Red rings are bigger. Hits cost time." At 0:41: "Fill the bar to evolve." At 0:29: "Orbit full. Better bodies replace the weakest." On evolving, the card for Dwarf Planet, and after it "Orange ring: your size. Ram it fast." At 0:14: "Clock at zero ends the run. Earnings stay." At 0:11: "The faint circle is your pull." Nothing in the last five seconds. The results screen ended with "Spend stardust in the skill tree."
- The guide after that run: 10 of 13 met, the other three closed. With a controller the focus walks the rows, the list follows it, and the Back button is one step past the last row. The cancel button closes it, and focus returns to the screen underneath.
- The second run of that save said nothing: nothing new happened.
- A third run with a pilot that steers round nothing: a rival took a body about four seconds in, and "Taken! Fly close to pull it back." was up within two seconds.
- The late-game save, which is from before lessons: the guide read 2 of 13 met. In 60 s of a run it was told eight things, 9 to 12 seconds apart, among them "Your orbiters catch moons. Those pay too." at the black hole stage.
- A save with 12 runs, with the first build of the lines: the guide opened from the pause menu and the run went on afterwards.
- Nothing of the project's was logged as an error or exception.

Not checked:
- **Whether the lines are understood.** No person has read them in play.
- **"No room"** never came up as a line in a played run. Its moment lasts 1.5 s and has to fall in a quiet stretch. Tests cover the rule.
- The arrow keys in the guide. The editor ran behind other windows, where it drops keyboard input, so the controller's D-pad was used.
- The guide at other screen shapes than 16:9.

# Final pass, 18 Nov 2026 (placeholder design)

The last pass sets the game's length again with everything in, tries to give the last stage more to do, finds out what a resting system loses, and measures every target of `Playtest-2026-11-17.md` one more time. Everything here is placeholder until the vault covers it.

## Decisions
| What | Was | Now | Why |
|---|---|---|---|
| Growth cost of the later stages | 3.2 times the stage before | 3.7 times | The tree pass's bridges and resonances made the game two runs short on two of three seeds: 15, 13 and 13 runs. Growth cost is the vault's dial for length ([[Progression Design]], the dials). At 3.5 every seed won in 14 runs and 38 minutes. At 3.7 they win in 16, 15 and 15, which is the vault's 15 to 16. The first three stages are untouched, so the first run and the second are as they were. |
| The time it takes | 34 to 41 minutes | 42 to 48 minutes for the simulator's pilot | Longer than the vault's "about 40". The vault's own open question asks whether an hour for a person is too short, so I kept the run count and let the time run a little long. Design question 45. |

## Tried and dropped: a bigger galaxy
The last stage is over quickly: on the late-game save with a pilot it lasted 17 s, from 37 stars to 304, after 45 s spent as a black hole. To make it last, I gave the disc twenty stars to a slot and a target of 2,000 where it has ten and 1,000.

It can't be won that way. The disc filled to 316 stars in ten seconds and had only reached 348 after ninety, with "no room" beside its count. Its sixteen lanes were full. So the galaxy's size is bounded by its lanes and not by its slots, and a longer last stage needs a design of its own, not a number. Both values are back where they were. Design question 28 has the measurements and a suggestion.

## What a resting system loses
The danger pass found a resting system losing bodies with nothing taken, and could only guess why. Traced step by step now, on three profiles, for 20 s of rest after 25 to 30 s of gathering. Each body that left the system was looked up in the step it left.

| Profile | Bodies | First 12 s of rest | The next 8 s |
|---|---|---|---|
| 8 runs, Rocky Planet | 25 to 27 | 4 merged inside the system in the first 4 s, 5 joined. Then none | None |
| 13 runs, Star | 61 to 73 | 30 merged inside the system, 7 fell into the player, 4 were set free. 4 were taken, 11 bodies with their moons, and 4 came back. The player's mass grew fifteen-fold in those seconds, from matter still feeding in | 2 merged, then none |
| Whole tree, Neutron Star | 84 to 113 | 41 merged inside the system, 2 fell into the player, 21 were carried off | None merged. 24 were carried off, 2 fell into the player |

- **A system settles, and then it holds.** What a system loses at rest it loses in the seconds after heavy gathering, while the matter the player has swallowed is still feeding in and the system is being re-sorted round a growing body. Bodies merge with their neighbours. Once that is over a resting system loses nothing. That is the Orrery pass's merging at work, and not a leak.
- **Sitting still is not safe late on.** With the whole tree, rivals took about 7 bodies every 4 s from a system of about 100 whose player did not move, and about 5 came back by themselves. No bigger body hit the player. That is the danger rule doing what it says, to a player who does nothing about it. Whether a finished tree should make a resting system safe is design question 46.

## Where the game stands
Against the targets of `Playtest-2026-11-17.md`. "At the start" is that study, made before the first pass. "Now" is the feel probe, the step timer and the playthrough simulator on this pass as merged (`Logs/feel.txt`, `Logs/timing.txt`, `Logs/balance.txt`).

| Target | At the start | Now |
|---|---|---|
| Moons lost in 8 s at rest, nothing dangerous near: 0 | 10 (mid game), 197 (late) | 0 for a new player and mid game, in every rest of the probe. Late on, 0 once the system has settled, see above |
| Moons lost while cruising, weaving and circling in open space: 0 | 3 to 25 in each part | 0 where the flight met nothing: a new player and a mid-game player weaving, and the whole tree weaving and circling. The probe flies these blind. Where it ran into rivals or bigger bodies it lost 2 to 42, of which 2 to 27 were carried off |
| A careful pilot loses under a third as many as a careless one | the same (156 against 162) | Mid game 33 against 112. Late 34 against 192. Carried off: 0 against 61, and 9 against 112 |
| Orbit's reach over the view's half height: 0.3 to 0.6 | 0.45 to 1.4 | 0.28 to 0.49 across all four profiles |
| Bodies off screen: 0% | up to 28% | 0% in every part of every profile |
| Lopsidedness at rest: under 0.15 | 0.1 to 0.8 | 0.05 to 0.11 mid game. 0.04 to 0.21 for a new player, who has 2 to 5 bodies. 0.07 to 0.26 late on, where bodies are being carried off, and as a black hole, whose orbits share one long axis by design |
| Radial swing at rest: under 0.03, or the stage's own shape | 0.04 to 0.17 | 0.01 to 0.03 for a new player. 0.02 to 0.09 mid game once settled, 0.20 in the 8 s after gathering. 0.05 to 0.17 late on. 0.08 to 0.16 as a black hole, whose ellipses are 0.15 by design |
| Swing while moving shows, and settles | 0.11 to 0.24, never settled | 0.02 to 0.16 |
| A turn of the inner ring: 3 to 10 s | 12 to 30 s late on | 2.6 s for a new player's one ring, a little quicker than the target. 5.3 s mid game, 8.9 s late on |
| Evolutions in the first 2 s of a run: 0 | 2 with the whole tree | 0. The first comes at 5.0 s |
| Shortest stage with the whole tree: 4 s or more | 0 s | 4.9 s (5.0, 9.9, 14.8, 19.9, 25.1, 30.3) |
| Time of one step in the heaviest scene | 13.3 ms | 4.3 ms, with 1,832 bodies on average. A frame has 16.7 ms |

**The playthrough,** on the three seeds: 16, 15 and 15 runs, and 48, 42 and 44 minutes. The vault asks for 15 to 16 runs and about 40 minutes. The tree is bought to 167 or 168 of its 169 levels at the win. The first run lasts 66 s, reaches Dwarf Planet at 29 s and buys 7 levels.

| Stage first reached | Run, on the three seeds | The vault's pacing table |
|---|---|---|
| Dwarf Planet | 1 | 1 |
| Rocky Planet | 2 | 2 |
| Gas Giant | 6 to 7 | 7 |
| Star | 8 to 9 | 10 |
| Neutron Star | 11 to 12 | 12 |
| Black Hole | 13 to 14 | 14 |
| Supermassive Black Hole | 15 to 16 | 14 |

**What is still not right.**
- **The last stage is short**: 15 s in the simulator's winning run, 13 s with the whole tree, 17 s on the late-game save. The win comes in the run that first reaches the stage, where the vault has a run or two between them. Design question 28.
- **The middle of the tree is a long stay at one stage.** The simulator's pilot is a Rocky Planet from its second run to its sixth.
- **Late runs spend their length in the last two stages.** With 13 runs of upgrades the first five stages take 7 s each, which is the feeding rate's floor, and the Neutron Star and Black Hole stages take 80 to 130 s each. Design question 23.
- **The higher cost falls on the Black Hole stage.** Played on the late-game save with these numbers: stages three to six came 6.3 s apart, the Black Hole stage took 150 s where it had taken 45, the galaxy 15 s, and the run was won with 39 s on the clock. The run count is the vault's, but two and a half minutes in one stage is a long time to look at the same sky.
- The remaining items of earlier passes stand: stars glow enough to wash out a ring of them, the gas giant's plume is hard to see, and ramming pays only with Salvage bought.

**Not checked.** No person has played any of this. Every number above is from a pilot or a simulator, and every look from frames I read.
