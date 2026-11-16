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
