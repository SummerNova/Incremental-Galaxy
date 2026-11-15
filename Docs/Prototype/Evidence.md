# Prototype evidence

Research behind the placeholder design in [DesignDecisions.md](DesignDecisions.md). Each section is one research pass, read from real sources in November 2026. A verdict says how well the evidence supports the idea that was checked, and "Counter" lines are the evidence against it.

Limits: most player evidence is single forum threads or samples of ten reviews, aggregator tallies are approximate, and a few points rest on search snippets. Those are marked.

## A. Game feel, UI, settings and saves

### A1. Juice toolkit: supported, with a dose limit
- For: Jan Willem Nijman rescues a dull shooter with about 30 small feedback tweaks ([talk](https://www.youtube.com/watch?v=AJdEqssNZ-U), [summary](https://gamedeveloper.com/design/vlambeer-co-founder-shares-advice-on-building-better-action-games)). Jonasson and Purho do the same to Breakout ([talk](https://www.youtube.com/watch?v=Fy0aCDmgnxg)). Swink: "A little screen shake or spray of particles can make all the difference" ([article](https://www.gamedeveloper.com/design/game-feel-the-secret-ingredient)).
- Counter: Kao (N=3,018) found both no juice and extreme juice worse than medium or high ([survey](https://ar5iv.arxiv.org/html/2011.09201), [paper](https://doi.org/10.1016/j.entcom.2020.100359)). Hicks et al. found embellishment reliably improves only visual appeal ([paper](https://doi.org/10.1145/3311350.3347171)). One team dropped hit-pause because it read as lag ([BlueTengu](https://www.bluetengu.com/2014/12/12/art-of-screenshake-experiments/)). Players of A Game About Feeding A Black Hole asked to disable constant shake on its upgrade boxes ([thread](https://steamcommunity.com/app/3694480/discussions/0/596288556263324687/)).
- Amounts: freezes are "often just a few frames". Scale shake with trauma squared or cubed, decaying, and use rotation sparingly ([recipe](https://kidscancode.org/godot_recipes/3.x/2d/screen_shake/)).

### A2. Accessibility options: options are supported, relying on a flash toggle is not
- Xbox guideline 117: avoid camera shake "or provide an option to turn off these behaviors". It cites 0-100% sliders ([XAG 117](https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/117)).
- Xbox guideline 118 prefers removing seizure-risk content over warnings. Failure is roughly more than three flashes per second over about 20% of the screen ([XAG 118](https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/118), [WCAG](https://www.w3.org/WAI/WCAG22/Understanding/three-flashes-or-below-threshold.html)).
- Nodebuster: "The option to remove the flashing does not remove enough of it". One player reports a seizure, and another names flashing text on the white session-start screen as a migraine trigger ([1](https://steamcommunity.com/app/3107330/discussions/0/4695657408661579374/), [2](https://steamcommunity.com/app/3107330/discussions/0/597398653700691822/)).
- A Game About Feeding A Black Hole: the report was dizziness from orbiting objects, not shake. The particle toggle did not help, so the developer added a movement-off setting ([thread](https://steamcommunity.com/app/3694480/discussions/0/691997369114540188/)).

### A3. Settings menu: supported
- Game Accessibility Guidelines, basic level: separate volume controls, remapping ("one of the best value accessibility features"), and saved settings ([volume](https://gameaccessibilityguidelines.com/provide-separate-volume-controls-or-mutes-for-effects-speech-and-background-music/), [remap](https://gameaccessibilityguidelines.com/allow-controls-to-be-remapped-reconfigured/)).
- Xbox guideline 107: remap all controls in-game, and start, configure, play and exit by keyboard alone ([XAG 107](https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/107)).
- Steam Deck Verified: "Players must not need to adjust any in-game settings in order to enable controller support", and glyphs must match the device ([Valve](https://partner.steamgames.com/doc/steamdeck/compat)). A Space Rock Breaker player "nearly refunded" before finding the input setting ([thread](https://steamcommunity.com/app/4035270/discussions/0/728028898690985576/)).
- No guideline was found for fullscreen, vsync, or reset to defaults. Those are convention only.

### A4. Save system: mixed
- Autosave and backups are supported. Vampire Survivors added "an extra backup system for save data" ([patch](https://gamingbolt.com/vampire-survivors-patch-0-5-1-brings-new-achievements-bug-fixes-and-more)), Space Rock Breaker patched corrupted saves, and Nodebuster has lost-save threads ([thread](https://steamcommunity.com/app/3107330/discussions/0/4695657761337260345/)). .NET's `File.Replace` gives replace-with-backup ([docs](https://learn.microsoft.com/en-us/dotnet/api/system.io.file.replace)).
- Three slots: weak evidence. One request was found: "My wife wants to play this but not on my save game" ([thread](https://steamcommunity.com/app/3107330/discussions/0/4695657408660452026/)). Nodebuster and A Game About Feeding A Black Hole appear to ship one save.
- Deleting: a confirmation alone did not stop losses. In The Gnorp Apologue players clicked Delete instead of Save despite a prompt, and the developer then added "Recover save" ([1](https://steamcommunity.com/app/1473350/discussions/0/4039230885217344670/), [2](https://gnorp.dev/news/15-200k,-Saves-Update-&amp;-Wiki/)). In A Game About Feeding A Black Hole a New Game hotkey erased three hours, and the fix was a confirmation and no hotkeys ([thread](https://steamcommunity.com/app/3694480/discussions/0/846244042087993804/)).
- Better supported: confirmation plus a restorable backup. Xbox guideline 107 advises against long required holds, so no hold-to-confirm.

### A5. Controller navigation: focus-based, but not four-way snapping
- For focus: Xbox guideline 107 requires digital navigation of all UI.
- Counter: A Game About Feeding A Black Hole, "You can only move in 4 direction with the joystick making it very annoying to get diagonal upgrades" ([thread](https://steamcommunity.com/app/3694480/discussions/0/844005426527832980/)). Path of Exile players call node snapping "a little jarring" ([forum](https://pathofexile.com/forum/view-thread/3642737)). Nodebuster has no controller support at all ([thread](https://steamcommunity.com/app/3107330/discussions/0/4697908845434474043/)).
- Better supported: angle-aware nearest-node focus, with right-stick pan and zoom behind a deadzone.

### A6. Number formatting: mixed
- Antimatter Dimensions ships 21 notations and defaults to "Mixed scientific", not letters ([source](https://raw.githubusercontent.com/IvarK/AntimatterDimensionsSourceCode/master/src/core/player.js)). Cookie Clicker has a "Short numbers" option ([wiki](https://cookieclicker.wiki.gg/wiki/Options)).
- Players split: scientific is "much easier ... than all the m, M, B, Bm, Mb Qt q Q" versus "I leave it on default" ([thread](https://steamcommunity.com/app/627690/discussions/0/1482109512313549984)).
- Better supported: K, M, B, T while magnitudes are familiar, scientific beyond, plus an option.

### A7. UI animation timing: supported
- Material: desktop "150ms to 200ms", and "Transitions that exceed 400ms may feel too slow" ([Material](https://m1.material.io/motion/duration-easing.html)). Nielsen Norman Group: about 100 ms for simple feedback, 200-300 ms for large changes, ease-out, shorter when frequent ([NN/g](https://www.nngroup.com/articles/animation-duration/)).
- Apple: "don't make people wait for an animation to complete before they can do anything" ([Apple](https://developer.apple.com/design/human-interface-guidelines/motion)). So count-ups need a skip.

### A8. HUD: mixed, thin evidence
- Drifter Star: Evolution: its UI is "kind of in the middle of the screen" and "still massive and gets in the way" ([thread](https://steamcommunity.com/app/4067130/discussions/0/766309862211861898/)).
- Counter: the Game Accessibility Guidelines accept edges for persistent UI but want essential temporary information near the player's focus ([GAG](https://gameaccessibilityguidelines.com/avoid-placing-essential-temporary-information-outside-the-players-eye-line/)). So the goal bar can sit at an edge, but time-critical warnings should not.

### A9. Floating numbers: toggle supported
- Space Rock Breaker: "Add an option to hide all the numbers" got a toggle the next day ([thread](https://steamcommunity.com/app/4035270/discussions/0/690870825661811182/)). A Game About Feeding A Black Hole has separate toggles for money and damage text. A Vampire Survivors player says disabling damage numbers "helped tremendously" ([thread](https://steamcommunity.com/app/1794680/discussions/0/3820781363199330417)).

### A10. Losing focus: mixed
- Space Rock Breaker defaults to keep running, and its post-launch complaint was the missing pause: "This is not an idle game. Add a genuine pause" ([thread](https://steamcommunity.com/app/4035270/discussions/0/573793348713710256/)). Nodebuster: "why can't i pause the game?" ([thread](https://steamcommunity.com/app/3107330/discussions/0/6610810473928263996/)).
- The option is supported. The default is unsettled, and auto-pause is defensible only during an active run.

### A11. Results screen: fast path supported, contents unevidenced
- "seeing this screen every 4 minutes gets old" ([ResetEra](https://www.resetera.com/threads/victory-results-screens-in-rpgs-are-annoying-please-let-players-completely-disable-them-to-speed-things-up-devs.556687/)). Nodebuster's between-run screen is called a "flashbang" ([thread](https://steamcommunity.com/app/3107330/discussions/0/6929437446232220926/)).
- Pitfalls: Space Rock Breaker's end-screen Continue had no controller focus. Use separate presses to finish the animation and to leave.

### A12. Main menu: supported
- Steve Bromley, games user researcher: Continue should be the default, because players start once and continue many times ([Bromley](https://www.stevebromley.com/blog/2012/06/23/how-to-save-games/)).
- Nodebuster players asked for an Exit button, because quitting needed Esc ([thread](https://steamcommunity.com/app/3107330/discussions/0/624416849890646898/)).

## B. Eat-and-grow, gravity and orbits

### B1. Relative-size rules: supported, with corrections
- Eat-smaller, fear-larger is the genre norm: Osmos (smaller motes blue, larger red), Feeding Frenzy, Tasty Planet, Agar.io ([Osmos](https://en.wikipedia.org/wiki/Osmos), [Tasty Planet](https://en.wikipedia.org/wiki/Tasty_Planet)).
- Katamari alone has a bounce band, where too-big objects knock pieces off. Agar.io needs just 25-30% more mass to eat ([client notes](https://windfis.ch/git/agario-bot/tree/reversing_game_mechanics/game_mechanics.txt)).
- Counter: Katamari, Solar 2 and Tasty Planet mostly punish with mass loss, not death. A Drifter Star reviewer wants an edibility indicator and lighter same-size penalties.
- Mass = area: the Ogar clone uses radius = sqrt(100 x mass) ([source](https://raw.githubusercontent.com/OgarProject/Ogar/master/src/entity/Cell.js)).

### B2. Hazards become food, world rescales: supported
- Katamari: obstacles become pickups, and animals that chased you flee, then get rolled up. Spore's cell stage zooms out after growth, so predators become peers (search snippet).
- Counter: Katamari's designer lists the weak sense of growth as a failure: "when you become big, you instantly forget about when you were small" ([postmortem](https://www.gamedeveloper.com/design/postmortem-the-singular-design-of-namco-s-katamari-damacy-2004-)). Keep old-scale objects visible after transitions.

### B3. Fair, readable danger, no homing: supported (the strongest evidence here)
- Drifter Star: 5 of its 10 top-rated negative reviews and three forum threads complain that every larger body chases the player ([reviews](https://steamcommunity.com/app/4067130/negativereviews/?browsefilter=toprated&amp;filterLanguage=english)).
- Mike Stout: players must know damage is coming, and attacks need a wind-up ([article](https://www.gamedeveloper.com/design/enemy-attacks-and-telegraphing)). Solar 2 shows a warning near larger black holes.
- Counter: 4 of those 10 reviews also call the game too easy. Passive drift needs another source of tension.

### B4. Direct control over inertia: supported, on thin evidence
- Nova Drift (Asteroids-style thrust): awkward controls is its top complaint ([aggregator](https://vaporlens.app/app/858210/nova_drift)). GamesRadar lists Osmos's missing brakes as a con (search snippet).
- Nielsen: about 0.1 s is the limit for feeling instantaneous ([NN/g](https://www.nngroup.com/articles/response-times-3-important-limits/)). Slow time-to-full-speed reads as floaty ([Game feel](https://en.wikipedia.org/wiki/Game_feel)).

### B5. Aimed pull ability: supported for satisfaction, unproven on controller
- Luigi's Mansion's developers say catching several ghosts at once feels best ([Iwata Asks](https://iwataasks.nintendo.com/interviews/3ds/luigis-mansion-dark-moon/0/4/)). Nodebuster and A Game About Feeding A Black Hole are built on sweeping a cursor over objects.
- Counter: negative reviews of both cursor games describe the sweep turning passive late on. Neither lists controller support, so right-stick sweeping has no precedent there.

### B6. Automatic capture, fixed orbits: supported
- Solar 2's capture is not a button press: gravity pulls nearby asteroids into orbit, and a separate input absorbs them (search snippets). Drifter Star uses a key, with one complaint found.
- Fixed orbits: Super Mario Galaxy fakes gravity from surface normals ([article](https://www.gamedeveloper.com/game-platforms/feature-i-super-mario-galaxy-i-demystified)). Angry Birds Space uses uniform circular fields with drag ([Science News](https://www.sciencenews.org/blog/deleted-scenes/newtonian-physics-or-not-angry-birds-space)). Kerbal Space Program players defend on-rails orbits for stability ([forum](https://forum.kerbalspaceprogram.com/topic/165530-why-not-n-body-physics)).

### B7. Income from orbiting near danger: supported, with a conflict
- Burnout 3 awards boost for near misses ([Burnout 3](https://en.wikipedia.org/wiki/Burnout_3:_Takedown)). Touhou adds score per grazed bullet ([Touhou](https://en.wikipedia.org/wiki/Perfect_Cherry_Blossom)). A Drifter Star reviewer complains that risk never pays.
- Counter: Burnout's failure costs seconds, while here the big body is lethal. The earning band must sit outside the kill radius.

### B8. Controls: layout supported, dash mixed
- Twin-stick control (one stick moves, one aims, and keyboard with mouse can substitute) is documented convention ([Twin-stick](https://en.wikipedia.org/wiki/Twin-stick_shooter)).
- Counter: none of the eat-and-grow references has an invulnerable dash. Dashing unharmed through a lethal giant undercuts the size rule.

### B9. Camera: follow supported, size-locked zoom contradicted
- Itay Keren: avoid sudden camera speed changes ([article](https://www.gamedeveloper.com/design/scroll-back-the-theory-and-practice-of-cameras-in-side-scrollers)).
- No reference keeps the player a constant screen size. Katamari zooms out only once the ball fills the screen. Agar.io's view grows slower than the cell, with an exponent near 0.43, so the cell visibly swells ([Ogar view](https://raw.githubusercontent.com/OgarProject/Ogar/master/src/PlayerTracker.js)).
- Better supported: let the body swell on screen within a stage, then zoom out in one punctuated step.

### B10. Readability with many objects: supported
- Chef Knight: a chaotic last level is its second-biggest complaint ([aggregator](https://vaporlens.app/app/4304930/chef_knight)). Vampire Survivors players report effects hiding enemies, and ask for effects layered under key objects ([thread](https://steamcommunity.com/app/1794680/discussions/0/4631482569784862180)).
- Known fixes: fold many small pickups into one, and delete absorbed objects.

### B11. Astrophysics used as flavor
- Dwarf planets are massive enough to pull themselves round ([JPL](https://ssd.jpl.nasa.gov/planets/def.html)).
- Gas giants: gas capture begins at a core of 5-10 Earth masses ([Nebular hypothesis](https://en.wikipedia.org/wiki/Nebular_hypothesis)).
- Brown dwarfs fuse deuterium above about 13 Jupiter masses, and hydrogen fusion starts at 0.07-0.08 solar masses ([Brown dwarf](https://en.wikipedia.org/wiki/Brown_dwarf)).
- Neutron stars run from about 1.2 to 2.3 solar masses. Above the Tolman-Oppenheimer-Volkoff limit they collapse into black holes ([TOV limit](https://en.wikipedia.org/wiki/Tolman%E2%80%93Oppenheimer%E2%80%93Volkoff_limit)).
- Stellar black holes are a few to hundreds of solar masses. Supermassive ones start above 10^5 and reach about 4 x 10^10 ([NASA](https://science.nasa.gov/universe/black-holes/types/)).
- Roche limit: the distance inside which tides pull apart a body held together only by its own gravity ([Roche limit](https://en.wikipedia.org/wiki/Roche_limit)). Hill sphere: the region where a body's gravity dominates over that of the larger body it orbits ([Hill sphere](https://en.wikipedia.org/wiki/Hill_sphere)).
- Elements: the Big Bang made hydrogen, helium and a trace of lithium. Stars fuse elements up to iron and nickel. Neutron-star mergers are the believed main source of gold ([Nucleosynthesis](https://en.wikipedia.org/wiki/Nucleosynthesis)).

### Strongest warnings from this pass
1. A zoom locked to the player's size hides growth.
2. Lethal giants, income for hugging them, and a dash that ignores them collide. Define the kill radius, the earning band and the dash together.
3. Removing pursuit removes tension. Something else has to supply it.
4. "Too short and repetitive" is the top complaint in every comparable game.

## C. Run and meta structure

"Black Hole" below is A Game About Feeding A Black Hole.

### C1. Short timed runs with a spend screen: supported
- Black Hole uses 10-40 s rounds, then an upgrade screen. It has 87% positive reviews, and 82.6% of players beat the main mode ([store](https://store.steampowered.com/app/3694480/A_Game_About_Feeding_A_Black_Hole/), [achievements](https://steamcommunity.com/stats/3694480/achievements)). Brotato waves last 20-90 s with a shop after each ([wiki](https://brotato.wiki.spellsandguns.com/Waves)).
- Counter: negative reviews say the timer adds no stakes, and that a 15 s opening round feels like an automatic loss. A 60 s base is safer than 10-15 s, and 5 minutes is long for this subgenre.

### C2. Time extension as an in-run reward: supported, if deterministic and capped
- Black Hole sells an upgrade that adds seconds each time the hole levels up ([GamesRadar](https://www.gamesradar.com/games/roguelike/help-i-fed-the-black-hole-in-a-game-about-feeding-a-black-hole-and-now-i-cant-stop-the-approaching-galactic-entropy-of-its-steam-next-fest-demo/)).
- Counter: its chance-based extensions are criticised as luck. Uncapped survival upgrades erase the limiter: Shelldiver's oxygen recharge makes air irrelevant by hour two, and Nodebuster's heal-on-kill ends in idle play ([review](https://www.incrementaldb.com/community/review/5808)).

### C3. Keep everything when the run ends: supported
- A Black Hole round cannot be lost. An Astro Prospector player says banked money removes the fear of dying to a boss ([review](https://steamcommunity.com/id/k1ng_n3rd/recommended/3503440/)). A Shelldiver reviewer prefers its forgiveness to Dave the Diver's loss of the haul.
- Counter: the same lack of stakes recurs in Black Hole's negative reviews. For a cozy game the trade is acceptable.

### C4. Instant run end on contact: contradicted for a cozy game
- The Project Horseshoe coziness report: "A cozy game has an absence of danger and risk" ([report](https://www.projecthorseshoe.com/reports/featured/ph17r3.htm)).
- Time as health: in Dave the Diver, attacks reduce oxygen ([Dave the Diver](https://en.wikipedia.org/wiki/Dave_the_Diver)). In Nodebuster, HP is the run clock. Shelldiver's oxygen is a per-dive air supply, and running out returns you to the surface with little loss ([review](https://completexbox.co.uk/reviews/shelldiver-review/)). No source says its hazards drain it.
- Instant absorption belongs to skill or competitive games (Osmos, Agar.io). Softer precedents are Katamari, where objects fall off, and Hole.io, with a respawn after seconds.
- Better supported: contact costs mass or seconds, not the run.

### C5. Scarce milestone currency: supported, with real pitfalls
- Nodebuster: each of 25 bosses yields one core, core nodes cost 1 each, and cores gate the ending ([review](https://mancunion.com/2025/05/08/nodebuster-review-a-short-and-sweet-incremental-game/), [price sheet](https://steamcommunity.com/sharedfiles/filedetails/?id=3533964915)).
- The Gnorp Apologue: one Zybellium per compression event, spent on star-marked upgrades ([guide](https://gamesfuze.com/guides/complete-zybe-guide-in-the-gnorp-apologue-how-to-use/)).
- Pitfalls: a Chef Knight player reports a soft-lock (gems needed chests, chests needed gems), and others an end-game gem grind ([review](https://steamcommunity.com/id/skyeraye/recommended/4304930/)). A Nodebuster reviewer says cores go dead late.

### C6. Milestone currency every run, or first time only: first-time-only is better supported
- Nodebuster bosses can be killed once per level. Hades pays Titan Blood on the first boss kill per weapon ([guide](https://www.thegamer.com/hades-how-to-get-more-titan-blood/)).
- Chef Knight's repeatable gems produced replay-for-gems complaints. No comparable game was found that pays its milestone currency every run.
- Suggestion: grant once per stage, keep total supply above total cost, and pay main currency on repeats.

### C7. Skill tree shape: mixed
- The node mix is supported: Nodebuster's community price sheet lists 88 upgrades, 64 multi-level and 24 one-time.
- The fake-tree complaint dominates Black Hole's most-helpful negative reviews: a branch layout whose costs force one order, with hidden upgrades blocking planning ([review](https://steamcommunity.com/id/Demonancer/recommended/3694480/)). A Space Rock Breaker critic says nodes hidden until the previous one is bought make that tree effectively linear ([review](https://www.incrementaldb.com/community/review/8138)).
- Fix: overlap branch costs, so every run offers at least two different purchases.
- Reveal: Nodebuster's unfolding tree is praised. No direct evidence was found on silhouettes.

### C8. Cost scaling: supported, keep per-level growth modest
- Pecorella: costs grow exponentially while production grows linearly or polynomially, with multipliers supplying temporary jumps. AdVenture Capitalist uses 1.07 and Cookie Clicker 1.15 per purchase ([The Math of Idle Games](https://www.gamedeveloper.com/design/the-math-of-idle-games-part-i), [Cookie Clicker](https://cookieclicker.wiki.gg/wiki/Building)).
- Nodebuster's sheet: the median level-to-level cost is x1.14. Growth of x2-4 per level appears only on five-level economy nodes. First-level cost climbs about x1.35 per node across the tree. Effects per level are flat, and power comes from new tiers.
- Rewards must outrun costs just after each new tier. A Black Hole reviewer complains that 20% more income buying a 20% dearer upgrade never produces a windfall.

### C9. Tree size and length: 1-3 hours is the short edge

| Game | Tree size | Length |
|---|---|---|
| Nodebuster | 97 nodes, about 500 levels | 3-4 h |
| Black Hole | 200+ upgrades | about 2 h main mode |
| Astro Prospector | 200+ upgrades | about 5 h |
| Digseum | not stated | 2.5 h |

- Extrapolated for 1-3 hours: 40-70 nodes and 150-300 levels.
- "Too short" is the top complaint at 2.5-4 hours. Steam refunds apply under two hours, and one developer whose game was often beaten inside that window reported a 21% refund rate ([Dexerto](https://www.dexerto.com/gaming/developer-claims-55000-steam-players-refunded-game-after-beating-it-too-fast-3383390/)).

### C10. Restart from the first stage every run: mixed
- For: Black Hole regrows the hole through levels 1-42 within one session, and its milestone achievements fall only from 92.1% to 83.6%. Pecorella says quick early progress after a reset is what makes power growth felt.
- Counter: most Nodebuster-likes start at the frontier instead. Black Hole reviewers say every run feels the same. Its rounds last seconds, so in a 5-minute run the early stages must shrink to seconds.

### C11. First session without a tutorial: supported
- George Fan's tips: teach by doing rather than reading, spread mechanics out, and cap on-screen text at eight words ([GDC 2012](https://www.gamedeveloper.com/design/gdc-2012-10-tutorial-tips-from-i-plants-vs-zombies-i-creator-george-fan)).
- Counter: unexplained secondary rules confuse players. Give the danger rule and the second currency a one-line prompt when they first appear.

### C12. Win condition plus keep playing: supported
- Tower Wizard advertises a definite ending. In Black Hole 82.6% finish. Players request endless or New Game+ in Shelldiver, Nodebuster and Astro Prospector.
- Counter: endings gated by a currency grind are called anticlimactic (Nodebuster, Space Rock Breaker).

### C13. Automation as a later reward: supported, capped
- Nodebuster prices Magnet and Auto-Collect as early-to-mid purchases, and its drones arrive about halfway.
- Counter: automating the core action ends play. Automate collection near the midpoint, never the core verb.

### Strongest warnings from this pass
1. A branching layout with one affordable path earns fake-tree reviews. It is the most repeated complaint found.
2. Instant run-ending contact conflicts with a cozy brief. Use mass or time loss.
3. A scarce currency needs a guaranteed, non-circular supply above its total cost.
4. A game under two hours invites refunds and "too short" reviews.
5. Restarting from stage one fails if early stages still take minutes late in the game.
6. Uncapped time extension or automation removes the game.
