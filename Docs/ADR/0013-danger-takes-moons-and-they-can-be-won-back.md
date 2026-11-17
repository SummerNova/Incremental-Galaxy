# 0013: Danger takes moons, and they can be won back

- **Status:** Accepted
- **Date:** 2026-11-17
- **Design source:**
  - The designer's brief in chat: "a real sense of danger, that the player can in fact avoid if they try, and can protect their moons when they do so"; "movement is a puzzle of how to keep the objects that are orbiting you safe, but also possible".
  - [[Run Design]], Desired Feel: "bigger bodies should feel like weather to steer around, not enemies hunting you"; "every run should end with 'just one more', never with 'I lost everything'".
  - [[Run Design]], Orbits: "other space objects can collect orbits too, and if your gravity is stronger, or you get close enough, you can steal their orbiting objects".
  - [[Run Design]], Danger: bigger bodies never chase, and a hit costs time and mass.
  - [[Run Design]], Slingshot is marked "to be reworked", and its open questions ask "Is the slingshot wanted?".

  Builds on ADR 0010 to 0012. Changes what ADR 0007 decided for a bigger body meeting a moon ("bigger bodies take moons").

## Context
With orbits on rails the player's system no longer falls apart by itself, so what danger does to it can be measured (`Logs/feel.txt`, in `Docs/Prototype/DesignDecisions.md`, as merged with ADR 0012):
- One bigger body drifting through a resting system took 7 of its 27 bodies in 8 seconds. A moon it touched was gone for good, eaten.
- A careful pilot lost 10 moons a minute in mid game and a careless one 117. Steering matters there already. The target is under a third.
- In the galaxy the same two pilots lost 2,703 and 3,076 stars a minute. About ten bigger bodies were in the field at once, each 3 to 7.5 radii, around a disc 22 radii wide. The gaps between them were narrower than the disc, so no steering could save it, and the galaxy took two to four runs to finish.
- A new player's probe had no hit and no loss in a minute. The first stage has nothing to steer around that the autopilot cannot avoid without trying, yet two bigger bodies and their bands filled half the screen at 55 s of a near-new save.
- Each bigger body drew a gold band out to 3.6 radii beyond its surface, which paid stardust for flying there: next to the one thing that takes moons.

The genre's lessons (`Docs/Prototype/Research/Genre-Study.md`, Q4):
- a threat has to be understood before it lands, and big threats get a second or more of warning;
- loss the player can win back is accepted, and loss from the system's own randomness is not (Solar 2's reviews, Yoshi's Island, Sonic's rings);
- an escort fails when it is lost to things outside the player's control.

The physics (`Docs/Prototype/Research/Astrophysics-Stars-to-Galaxies.md`, K1): when a massive body passes a system, outer members come loose, and "some bodies leave with the intruder". Close encounters trade satellites far more often than they destroy them, and it is the outer members that go: what sits deep in the system's own pull stays.

## Options considered
1. **Keep eating, add warnings.** The loss stays final, and a system built over a run still goes in one pass.
2. **Knock moons loose for a few seconds** (Sonic's rings). Recoverable, but it has nothing to do with what is happening on screen, and a loose body among hundreds of free ones is hard to find. Built first as the overflow of option 3, and taken out again: see "What a thief cannot keep".
3. **The bigger body takes the moon into its own orbit.** It is what a real flyby does, the vault already describes moons being stolen back, and the stolen moon stays visible, circling the thief, until the player pulls it out.

## Decision
Option 3.

**Taking.** A body too big to absorb that touches one of the player's bodies takes it as its own moon (`MoonTheft`, called from `OrbitCollisionSystem`), if it can keep it. The moon keeps its own moons. Nothing is destroyed.

**What a thief cannot keep, it does not take.** The player's body passes it by when:
- the thief already holds `TakenMoonSlots` moons, its own included;
- the body is not under `TakenHoldRatio` of the thief's size;
- the player holds the body harder than the thief could. The thief's hold is its pull where it first seats the body, and the player's is its own pull at the body, scaled by Recall Reach. This is the flyby rule above: what sits deep in the player's pull stays.

An earlier build knocked such a body loose to fly free for a while (option 2). An independent review and a play check showed what that did: a body shaken out of a full thief was caught again and shaken out again every 0.6 s for as long as the thief stood in the system, the counts of taken and returned bodies ran up together, and a stray next to a bigger body fell back into it. One rule, "a thief takes what it can keep", has none of that.

**Ramming.** One of the player's bodies that meets a rival at `RamSpeed` or more is not taken. It breaks pieces off the rival and keeps its orbit. A bigger body is too heavy to ram at any speed.
- The speed is the two bodies' speed against each other, so the player's own motion counts. Flying at a rival turns the orbit into a ram. Sitting still lets a rival take what it drifts into.
- The pieces weigh `RamChipShare` times the body that struck, and never more than a normal chip. A small moon knocks a small piece off, and a speck too small to break a piece off does not ram.
- Why: how hard two bodies meet decides the outcome for real ones too. Below about the escape speed they merge or capture, and well above it the target is eroded or broken up (`Astrophysics-Orbits-and-Collisions.md`, F1). What the target loses grows with the energy of the impact, which for a small striker goes with the striker's own mass (F2: the lost mass is 0.25 x reduced mass x speed squared over the disruption energy, and the reduced mass of a small body against a large one is the small body's). Drifter Star's players named the orbiting "army" of captured bodies among what they loved, and its moons act as rams ([[Reference Games]], `Genre-Study.md`).
- A ring that turns faster than `RamSpeed` rams by itself. At the default pull only the player's own flying gets a body there: the innermost ring turns at about 4.9 radii a second. As a Neutron Star, whose pull is 1.8 times as strong, the innermost ring goes round at about 6.6. As a Black Hole its bodies pass their closest point at about 6.8. The stages that whirl are the stages whose inner ring cuts.
- A body that has just rammed can't be hit by anything for `RamGraceSeconds`: the two still overlap for a few steps.

**Marked as yours.** A taken body carries a mark (`BodyStore.Lost`): for as long as a thief holds it, and for `StraySeconds` once it flies free. While it is marked:
- the view rings it in the stage's colour, and points to it from the edge of the screen when it is out of view;
- it keeps its size as the player grows, with the moons it carries, as the player's own system does (ADR 0011). Without that a taken body shrank with the rest of the world and was dust within seconds on a fast-growing run;
- nothing else may eat it: rivals and bigger bodies leave it alone, bigger bodies do not pull it in, and the player's own bodies pass it by where they would merge with other matter.

**Winning back.** Taking a body and winning it back are one contest: the player's pull at the body against the hold the thief took it with (`MoonTheft.PlayerOutpulls`, used by both). The hold does not weaken as the body swings out to the thief's lane, so a taken body stays taken until the player does something.
- Flying up to it wins it. `ForagerSystem.StealMoons` frees it, and the player's own capture then takes it.
- The Recall Reach stat scales the distance at which the pull wins, and so also how much of the system cannot be taken at all. It took the place of the slingshot's income stat, and applies only to the player's own taken bodies.
- A gravity surge aimed at the body pulls `SurgePullMultiplier` times as hard, so it wins from further away. It does the same for any other body's moon.
- A shockwave shakes loose what a bigger body in its reach has taken, and breaks up a rival, whose moons then fly free.
- A thief the player has outgrown is too small to hold what it took (the same `TakenHoldRatio`), and lets it go.

**Coming back.** A freed body that reaches the player is given a place in its system again (`ContactSystem.TryTakeBack`), whatever its size, and even right up against the player. The first of these that it fits:
- a free slot in the orbit, with room in the lanes;
- the place of the weakest body in orbit, if it is worth at least as much. Other bodies have to be worth `OrbitReplaceMargin` times the weakest;
- a moon's place round the nearest of the player's bodies that can hold it. One of the player's small moons comes back this way: it is too small to orbit the player itself.

Where the system has no place for it at all, the player absorbs it as matter, without the harm that absorbing a big body by touch does. This is the one way a marked body ends at the player's own hands. Over sixteen careless runs at each of three points in the game, 63%, 73% and 77% of the bodies taken came back, and 4%, 12% and 13% ended this way. Before the second and third steps existed it was up to 26%: the slot a body left is usually filled by the time it is fetched, and a small moon was eaten as dust.

Its mark comes off in one place, `MoonTheft.WelcomeReturned`, at the end of every step, for any body that is the player's again by any route: captured, caught as a moon by one of the player's bodies, or brought in with the body that carried it. For `ReturnGraceSeconds` after that it can't be taken again, so a thief standing in the system does not take it straight back.

**Weather has gaps.** Dust and rocks still fill the field as densely as before when the view widens. Rivals and bigger bodies now grow in number with the field's width, not its area, so the space between two of them stays wider than the player's system.

**Nothing dangerous starts in view.** At the start of a run bigger bodies begin at least `HazardStartDistance` away, beyond the corner of a 16:9 view, and rivals beyond the safe radius by their own size. A new player's first seconds are for moving and absorbing. On a wider screen a bigger body can start with its edge showing.

**Seen coming.** A bigger body shows where it is heading: a line from its leading edge to where that edge will be in a few seconds. One that is out of view, with it and the player closing on each other, shows as a red glow at the edge it will come in by (`ViewFraming.TryTimeToEnterView`). Both are drawn by `BodyRenderer`, which is told the size of the view.

**The slingshot goes.** The band, its income, its stat and its HUD text are removed. The skill node that raised it now widens Recall Reach. Reason: it paid for sitting next to the thing that takes moons, and its band was the largest shape on screen. The vault marks it for rework and asks whether it is wanted.

## Consequences
- Losing a moon is an event with a way back, not a rule that quietly empties the orbit. A taken body is lost for good only when its thief carries it out of the field, when its time as a stray runs out, or when it comes back to a system that has no place left for it.
- What a thief can do is bounded: four bodies each, and none of the ones the player holds hardest. Steering still matters most, and it is measured by the feel probe's danger pass, before and after.
- Pull and Recall Reach protect the inner rings as well as fetching from further away, so upgrades in them make the system safer from the inside out.
- A thief standing inside the system takes a body, loses it again when the player closes in, and may take it again two seconds later. The loop is slow enough to read, and moving away or ramming the thief ends it.
- Fewer big bodies in a wide view also means fewer foragers to simulate.
- A stolen moon earns nothing until it is back, so a run's income now depends on protecting the system.
- The autopilot goes after what was taken from it, or the balance simulation would undercount what a player keeps: from a rival by flying up to it, and from a bigger body with the shockwave. A pilot that steers round danger leaves what a bigger body holds until its shockwave is ready.
- The skill tree loses its slingshot node's old effect. The tree is rebuilt in the next pass.
