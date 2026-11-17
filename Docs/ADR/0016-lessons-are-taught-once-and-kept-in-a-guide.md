# 0016: Lessons are taught once per save, while they can be seen, and kept in a guide

- **Status:** Accepted
- **Date:** 2026-11-18
- **Design source:**
  - The designer's brief in chat: "I want better tutorials that explain wtf is happening in the game."
  - [[Progression Design]], First Session: no tutorial screen; a new player goes straight into a run; each rule gets one line of eight words or fewer the first time it matters, for the first three runs; a new line waits until the last has been up for 4.5 seconds.
  - `Docs/Prototype/Research/Genre-Study.md`, Q8.

## Context
The game explained four rules: how to move, that orbiting bodies earn stardust, that red rings are bigger, and what elements are for. A fifth line was about the slingshot, which ADR 0013 removed. They were shown in the first three runs only, from flags inside `HudPresenter` that no save kept.

Since those lines were written the game gained rivals that take bodies, taken bodies that can be won back, orbit slots that fill, rings that run out of room, and moons of moons. None of it was explained. A rule first met after the third run, such as moons at the planet stage in run 7, could never be.

Nothing that had been explained could be read again.

What the genre study says (Q8):
- George Fan's tips for Plants vs. Zombies: blend the teaching into the game, spread it out, about eight words on screen at a time, messages that need no click, messages shown only when they are needed, no noise.
- Portal: one idea at a time. A room that taught several at once frustrated testers.
- Sheri Graner Ray: some players learn by trying and others want to read first and again. The second group needs something it can repeat.
- Andersen and others (CHI 2012): tutorials did not raise play time in the two simpler games of three.
- Players of comparable games say that the purpose of capturing is not understood early (Drifter Star), and that some things are explained again and again while others have to be found by accident (Berry Bury Berry).

## Options considered
1. **More lines of the same kind.** Add a flag and a line for each new rule, still in the first three runs. Cheap. Rules met later are still never explained, the third run is the last chance for all of them at once, and nothing is remembered between sessions or can be read again.
2. **A scripted first run.** A safe space that teaches one verb at a time (Portal). The evidence for it is strong. But the vault sends a new player straight into a run, the CHI study warns against long tutorials for simple mechanics, and it is a second mode of the game to keep in step with every rule.
3. **A card that pauses the game for every rule.** The cards for a new stage and for an unlock work this way, and the designer asked for those. A dozen more would stop the first runs again and again, against "blend in" and "no click".
4. **Lessons as data, taught once for a save while the thing is on screen, paced, and listed in a guide.**

## Decision
Option 4.

**A lesson** (`Core/Session/Lesson`) has a stable id, a title, a prompt of eight words or fewer for the moment it first matters, and a fuller text for the guide. `Lessons` lists the thirteen there are. The prompt keeps the vault's cap, and uses the vault's own sentences where the vault has them. The longer text is only read on a paused screen, by a player who asked for it.

**The save remembers** which lessons it has been taught: `Profile.Learn`, and `SaveData.Lessons`, which takes the save format to version 2. `LessonsMigration` upgrades a version 1 save. It marks the two lessons such a save has already met in the old build's own way (the skill tree, if it has finished a run; elements, if it has reached a new stage) and leaves the rest untaught, so each is explained once more. Several of the rules are newer than any version 1 save. A lesson id that a build does not know is dropped at load, as an unknown skill node is.

**The tutor** (`Core/Session/RunTutor`, one for each run) is asked once a frame for the lesson to show now. Its rules:
- A lesson can be taught only while the thing it is about is there: a body is in orbit, a rival is close, a taken body still carries its mark. Nothing is remembered from an earlier frame. A moment that passes while another line is up is left for the next time it comes, so a line never speaks of something that is no longer on screen.
- A line stays up for 4.5 seconds before another may replace it, as the vault says.
- Four lessons are about what is happening to the player right now: the controls, a body just taken, a bigger body closing in, a clock about to run out. They only wait for the last line to be read.
- The others are about how the game works. They are also held back until there has been some quiet since the last line of their kind (12 seconds, a placeholder), so the lines do not come as a stream.
- No line starts when the clock has less than the reading time left.
- The numbers are data: `LessonTuning`, held by the `GameConfig` asset.

**Where the game already stops, it teaches there.** What elements are for is on the card for a new stage, which now carries that lesson's line. The skill tree is a line on the first results screen. Neither is a prompt during a run.

**The guide** (`GuideView`, `GuidePresenter`) is a screen called "How It Works", opened from the pause menu and from the hub. It lists every lesson in a fixed order. One the save has not met yet shows as a closed line, so the player sees how much there is left to find without being told it early.

`HudPresenter` loses its flags and its own timing. It asks the tutor and shows what it returns.

## Consequences
- The vault's "for the first three runs" is replaced by "once for each save, whenever it first matters", and its "no tutorial screen" by "no tutorial screen in the player's way": the guide opens only when the player asks. Both are design questions (42 and 43).
- The save format has its first real migration, and the tests hold a version 1 file as it was written.
- A lesson's id can never be renamed once a save holds it.
- The tutor looks at every body once a frame while one of four lessons is still untaught, after the last line has been read. It allocates nothing. On a late save that is about 1,700 bodies, for the first runs after the upgrade.
- The wording is in Core (`Lessons`), as the names of the stats are (`StatFormatter`). The designer cannot edit it in the inspector. Moving it to a config asset is a small follow-up.
- The two lessons taught outside a run are marked by `GameFlow`, where the card and the results screen are shown.
