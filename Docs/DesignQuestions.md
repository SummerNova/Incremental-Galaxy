# Open design questions

These are questions the implementation needs the game designer to answer. Engineering doesn't write in the design vault, so open questions are recorded here. The designer answers in the vault, and the entry is then marked resolved with a link to the note.

Code that relies on an unresolved answer is tagged `// DESIGN-TBD: <question>`, and its values live in config.

The first playable build was made with the design delegated, so every rule in it is a placeholder. What was chosen and why is in [Prototype/DesignDecisions.md](Prototype/DesignDecisions.md). The questions below are the ones where the choice shapes the game most, or where the evidence was thin.

| # | Question | Context | Blocking? | Raised | Status |
|---|----------|---------|-----------|--------|--------|
| 1 | How long should a full playthrough take? | The build takes a simulated 40 minutes, about an hour for a person. Comparable games run 2 to 5 hours, and "too short" is their top complaint. Three dials set it (DesignDecisions section 12). | No | 2026-11-16 | Open |
| 2 | Is the win "gather 300 bodies as a supermassive black hole", or something about the galaxy's size or shape? | The brief says the game is won when the galaxy is sufficiently big. The build counts bodies captured in the last stage. | No | 2026-11-16 | Open |
| 3 | Should a bigger body cost time, mass, or the run? | The build takes seconds off the clock, because instant loss conflicts with a cozy mood (Evidence C4). | No | 2026-11-16 | Open |
| 4 | Is earning from orbiting bigger bodies (the slingshot) wanted? | It is not in the brief. It was added so that risk pays (Evidence B7), and it gives passive drift some tension. | No | 2026-11-16 | Open |
| 5 | What are the abilities, and should there be any? | Dash, Gravity Surge and Shockwave are invented placeholders for "milestone abilities in the skill tree". | No | 2026-11-16 | Open |
| 6 | What does each new material do? | Elements are one pooled currency in the build. The materials (silicates, iron, hydrogen...) are names only. | No | 2026-11-16 | Open |
| 7 | Should anything carry over between runs besides the skill tree? | The build restarts from an asteroid every run, as the brief asks. Evidence C10 is mixed on that. | No | 2026-11-16 | Open |
| 8 | Three save slots, or one? | Evidence for slots is one forum request (A4). | No | 2026-11-16 | Open |
| 9 | What should the game sound like? | No audio exists and none may be generated. Music, absorb, capture, evolve, hit and UI sounds are all missing. | No | 2026-11-16 | Open |
| 10 | What is the art direction? | Every visual is a shader placeholder: bodies, backdrop, markers, UI colours. | No | 2026-11-16 | Open |
| 11 | What is the company name for builds? | Player Settings still say "DefaultCompany". It is part of the save folder path, so it should be set before saves matter. Changing Player Settings needs the designer's go-ahead. | No | 2026-11-16 | Open |
