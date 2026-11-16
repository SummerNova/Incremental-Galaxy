# Open design questions

These are questions the implementation needs the game designer to answer. Engineering doesn't write in the design vault, so open questions are recorded here. The designer answers in the vault, and the entry is then marked resolved with a link to the note.

Code that relies on an unresolved answer is tagged `// DESIGN-TBD: <question>`, and its values live in config.

The first playable build is documented in the vault, in [[Run Design]], [[Progression Design]] and [[Presentation Design]]. Their design questions are in each page's Open Questions section.

| # | Question | Context | Blocking? | Raised | Status |
|---|----------|---------|-----------|--------|--------|
| 1 | What is the company name for builds? | Player Settings still say "DefaultCompany". It is part of the save folder path, so it should be set before saves matter. Changing Player Settings needs the designer's go-ahead. | No | 2026-11-16 | Open |
| 2 | Which food is safe to absorb by touch, and how much does a risky touch cost? | [[Run Design]] says touching absorbs, but big things damage your mass. Built: food up to 0.35 player radii is safe and is taken in by the pull from 1.5 radii without a touch. Bigger food still absorbs on touch, and breaks off up to half of what it gave (none at 0.35, half at the absorb limit). Values in `SimTuning`. | No | 2026-11-16 | Open |
| 3 | How much mass does a hit by a bigger body cost? | Built: a hit breaks the same area off both bodies (0.15 x its area / (1 + its area), in player areas), so a body twice your radius takes 12% of your mass and 3% of its own. The player never drops below the mass it entered its stage with. | No | 2026-11-16 | Open |
| 4 | What can a body in your orbit absorb, and does it grow? | [[Run Design]] says orbiting objects absorb things passively. Built: an orbiter absorbs free bodies up to 0.6 of its own radius that it touches, and the mass goes to the player. The orbiter itself doesn't grow. | No | 2026-11-16 | Open |
| 5 | What counts as an object with "significant mass", and how many share a ring? | [[Run Design]] Orbits. Built: bodies of 0.4 player radii or more take a ring of their own, one per ring. Smaller ones share the belt. The skill tree and stages don't raise the per-ring count yet, as there are no nodes or traits for it. | No | 2026-11-16 | Open |
| 6 | How many moons can a body hold, and what do they earn? | Built: two moons per body in your orbit, from 0.15 to 0.5 of its radius, earning 30% of a normal orbiter. The 30% keeps the bot's playthrough at 15-16 runs, about 39 min. Moons don't take your orbit slots. Only bodies in your orbit catch moons, one level deep. | No | 2026-11-16 | Open |
| 7 | How loose is the soft follow, and when does a body fail to keep up? | Built: the rings' centre trails the player, and each body is sprung toward its place. One more than 2.5 radii from its place breaks away and flies free. | No | 2026-11-16 | Open |
