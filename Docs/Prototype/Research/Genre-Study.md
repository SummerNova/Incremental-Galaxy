# Genre Study

This study gathers evidence on how comparable games handle orbiting bodies, readable danger, camera, run pacing, skill trees, upgrade screens, tutorials and game feel. For each question it lists what the games do, what their players say, and the options that evidence supports, without choosing between them.

Date: 2026-11-17

Player evidence is paraphrased from the most-helpful English Steam reviews of each game: 250 for Solar 2, 300 for Drifter Star: Evolution, 250 for A Game About Feeding A Black Hole, and 150 each for Osmos, Nodebuster, Astro Prospector, Space Rock Breaker, Chef Knight, Berry Bury Berry and Digseum. Counts are keyword hits in those samples. Unchecked items are marked "unverified" and listed at the end.

## Q1. Orbits and satellites as a game mechanic

### What the games do

**Solar 2 (Murudai, 2011)**

- Growth changes by stage. An asteroid grows by ramming. From the planet stage on, collisions cost mass. Asteroids must be caught in orbit and then absorbed with a key (one key takes every orbiter, another only the smallest). ([strategy guide, planet stage](https://solar2.standardof.net/solar-2-guide/planet-stage/))
- Capture means matching velocity: a body is caught when its speed relative to the player is near zero. Inertia makes this fiddly on a keyboard. ([guide](https://solar2.standardof.net/solar-2-guide/planet-stage/), [Wargamer review](https://gamereviewsbox.blogspot.com/2011/07/solar-2-review.html))
- Orbits sit on numbered rings. Asteroids can only be caught inside the first five. Each capture pushes older orbiters outward. Outer orbiters keep the same lap time, so they move faster. Stars catch planets on rings up to the tenth. ([planet stage](https://solar2.standardof.net/solar-2-guide/planet-stage/), [Asteroid Nursery page](https://solar2.standardof.net/solar-2-guide/planet-stage/nomad-love-missions-the-asteroid-nursery-achievement/), [star stage](https://solar2.standardof.net/solar-2-guide/star-solar-system-stage/))
- Planets are capped (6 reported for a medium star, 10 for a large one). Asteroids are almost uncapped. ([Steam reviews](https://steamcommunity.com/app/97000/reviews/?browsefilter=toprated&filterLanguage=english), [Gameranx](https://gameranx.com/features/id/2380/article/solar-2-video-review/), [Indie Game Reviewer](https://indiegamereviewer.com/?p=5246))
- Orbits are not simulated physics. A player review describes orbiters as attached to the system. Orbit and path lines are overlays on the O and P keys. Behaviour under hard acceleration is unverified. ([Steam reviews](https://steamcommunity.com/app/97000/reviews/?browsefilter=toprated&filterLanguage=english), [planet stage](https://solar2.standardof.net/solar-2-guide/planet-stage/))
- Orbiting planets develop on their own. At about 80 to 90 mass a planet grows life in about 20 seconds: a recharging shield, turrets (2, then 3 after 6 kills, 4 after 18) and AI ships. Planets catch their own asteroids, and a well-fed planet becomes a second star. ([planet stage](https://solar2.standardof.net/solar-2-guide/planet-stage/), [Indie Game Reviewer](https://indiegamereviewer.com/?p=5246), [Wikipedia](https://en.wikipedia.org/wiki/Solar_2))
- Keeping or absorbing is a trade-off. Life planets give the most mass when absorbed, but two life planets with three turrets each give the star a shield. ([star stage](https://solar2.standardof.net/solar-2-guide/star-solar-system-stage/))
- Threats: collisions, enemy ships, rival systems, larger bodies, and the system's own orbits crossing. Bumping another system can knock planets loose. ([Planet Stealer page](https://solar2.standardof.net/solar-2-guide/star-solar-system-stage/planet-stealer-master-thief-achievement/), [Wargamer](https://gamereviewsbox.blogspot.com/2011/07/solar-2-review.html))
- Protection: shields, staying small (large systems spawn bigger objects), and fighting at a distance so only ships engage. Loss is soft: a body falls back one stage, and systems can be saved. ([star stage](https://solar2.standardof.net/solar-2-guide/star-solar-system-stage/), [Mash Those Buttons](https://mashthosebuttons.com/review/solar-2-review))

**Other games**

- Drifter Star: Evolution: capture is a mid-game ability. Moons orbit the player and act as rams against bigger bodies. The ability disappears at the giant stages, and one upgrade eats every moon. ([Steam reviews](https://steamcommunity.com/app/4067130/reviews/?browsefilter=toprated&filterLanguage=english))
- A Game About Feeding A Black Hole: screenshots show a fixed hole in the centre and flat single-colour debris in a loose disc around it, with no orbit lines. Late in the game floating numbers cover most of the field. Moons are short-lived pickups. ([store page](https://store.steampowered.com/app/3694480/A_Game_About_Feeding_A_Black_Hole/), [Steam reviews](https://steamcommunity.com/app/3694480/reviews/?browsefilter=toprated&filterLanguage=english))
- Vampire Survivors, King Bible: projectiles sit on one ring, evenly spaced, turning clockwise. One stat adds bodies and keeps the spacing even. Another widens the ring, which lets enemies slip through. ([wiki](https://vampire.survivors.wiki/w/King_Bible))
- Enter the Gungeon, Guon Stones: stones orbit the player and block bullets. They trail slightly behind a moving player. ([wiki](https://enterthegungeon.wiki.gg/wiki/Guon_Stones))
- Gradius V: a held button changes the follower formation: freeze, rotate around the ship, spread, or aim. ([Wikipedia](https://en.wikipedia.org/wiki/Gradius_V))
- Real physics: Osmos' Force levels use true orbital mechanics around attractors. Universe Sandbox's patterned moon systems, placed evenly on a pre-computed path, still fall apart in time. ([Wikipedia](https://en.wikipedia.org/wiki/Osmos), [developer blog](https://universesandbox.com/blog/?p=5702))
- The Last of Us: the companion picks a slot in a ring-shaped region around the player. Slots are re-rated every frame for distance, exposure and spacing. Small corrections are suppressed to stop jitter. ([Game AI Pro 2, chapter 35](http://www.gameaipro.com/GameAIPro2/GameAIPro2_Chapter35_Ellie_Buddy_AI_in_The_Last_of_Us.pdf))
- Boids: three local rules (separation, alignment, cohesion) give organised group motion with no central plan. ([Craig Reynolds](https://www.red3d.com/cwr/boids/))

### What players say

- Solar 2: 231 of 250 sampled reviews are positive. Players enjoy building tidy systems and strange ones, such as multi-star rings. ([Steam reviews](https://steamcommunity.com/app/97000/reviews/?browsefilter=toprated&filterLanguage=english))
- Solar 2's critics say gravity throws orbiting planets into each other and wipes out progress, capture is imprecise, and fights between systems are automatic. Several wanted control over their planets' ships. ([Wargamer](https://gamereviewsbox.blogspot.com/2011/07/solar-2-review.html), [Wikipedia](https://en.wikipedia.org/wiki/Solar_2))
- Drifter Star: players like a defensive system of moons and say stable orbits with 10 to 12 planets look good. They add that chasing enemies leave no time to enjoy it, the purpose of capturing is unclear, and capture should exist in every stage. ([Steam reviews](https://steamcommunity.com/app/4067130/reviews/?browsefilter=toprated&filterLanguage=english))
- Osmos: the orbital levels divide players most. They report long waits for orbits to line up. ([Steam reviews](https://steamcommunity.com/app/29180/reviews/?browsefilter=toprated&filterLanguage=english))

### Options this suggests

- **Ring slots instead of free gravity.** Orbiters take evenly spaced slots on fixed rings, and new captures push older ones outward. Evidence: Solar 2's rings and attached orbiters, King Bible's even spacing, and the complaints about real physics in Solar 2, Osmos and Universe Sandbox.
- **Slots with soft motion on top.** Orbiters aim for a slot but lag, trail and keep apart, so the formation bends as the player moves. Evidence: Guon Stones, the Last of Us slot rating and smoothing, boids.
- **Formation as a player verb.** A held button tightens, freezes or spreads the formation. Evidence: Gradius V.
- **An explicit keep-or-absorb rule.** Keeping a body pays or protects; absorbing it gives mass. Evidence: Solar 2's life planets, and the Drifter Star players who did not see why to capture.

## Q2. Readable size rules in eat-and-grow games

### What the games do

- Osmos: colour is relative to the player. Smaller motes are blue, larger ones red. As the player grows, red drains out of motes that are no longer a threat. ([Wikipedia](https://en.wikipedia.org/wiki/Osmos), [Kotaku](https://kotaku.com/osmos-hd-review-21st-century-pac-man-5591706))
- Agar.io: no colour cue, only relative size. A cell needs 25% more mass to eat another (33% when split), so near-equal cells cannot eat each other. Viruses have their own green spiky shape. Big cells move slower and lose 0.2% of their mass per second. ([wiki, Mass](https://agario.fandom.com/wiki/Mass), [wiki, Cell](https://agario.fandom.com/wiki/Cell), [Wikipedia](https://en.wikipedia.org/wiki/Agar.io))
- Hole.io: the rule is physical. Objects fall in when they fit. Objects that are too big stay on top and block the hole. ([Wikipedia](https://en.wikipedia.org/wiki/Hole.io))
- Tasty Planet: anything smaller can be eaten; hazards shrink or kill the player. The source describes no edible marker. ([Wikipedia](https://en.wikipedia.org/wiki/Tasty_Planet))
- Katamari Damacy: smaller objects stick, larger ones are obstacles, and fast hits knock collected objects off. Animals chase the ball until it is big enough; then they flee and can be rolled up. The director treated the pickup sound and controller rumble as central to the feel. ([Wikipedia](https://en.wikipedia.org/wiki/Katamari_Damacy), [postmortem](https://gamedeveloper.com/design/postmortem-the-singular-design-of-namco-s-katamari-damacy-2004-))
- Spore, cell stage: every other cell is prey, peer, predator or epic relative to the player. A peer takes 20% of the player's health per hit, a predator 50%, and only an epic kills outright. Growth comes in about five visible spurts. After each, old peers become prey and larger cells drift in from the background, where they could already be seen. ([Spore wiki](https://spore.fandom.com/wiki/Cell_Stage))

### What players say

- Drifter Star: chasing words appear in 32 of 300 reviews. Players say a bigger body always spawns nearby and follows them across the map, and that enemies ignore everything except the player. ([Steam reviews](https://steamcommunity.com/app/4067130/reviews/?browsefilter=toprated&filterLanguage=english))
- Agar.io: teaming in free-for-all led to an anti-team penalty, which also hits solo players by accident. ([wiki, Mass](https://agario.fandom.com/wiki/Mass))
- Hole.io: critics object that the "other players" are bots. ([Wikipedia](https://en.wikipedia.org/wiki/Hole.io))
- Osmos: players call the AI motes' advantages unfair. Frustration words appear in 34 of 150 reviews. ([Steam reviews](https://steamcommunity.com/app/29180/reviews/?browsefilter=toprated&filterLanguage=english))

### Options this suggests

- **Relative colour or outline.** Edible and dangerous bodies get two fixed colours that update as the player grows. Evidence: Osmos.
- **A safety margin plus graded damage.** Near-equal bodies bounce. Bigger classes hurt more, and only the largest is lethal. Evidence: Agar.io's 25% rule; Spore's 20%, 50%, lethal scale.
- **Behaviour as the tell.** Bodies the player has outgrown turn and flee. Evidence: Katamari's animals.
- **Foreshadow the next size class.** Larger bodies are visible in the background before they join play. Evidence: Spore.

## Q3. Camera and scale

### What the games do

- Katamari Damacy: the camera pulls back on its own once the ball fills the screen. The director called the camera a weak point: players do not feel how big they have become, and ideas such as haze or clouds around a huge ball were never built. ([postmortem](https://gamedeveloper.com/design/postmortem-the-singular-design-of-namco-s-katamari-damacy-2004-))
- Spore, cell stage: zoom changes in steps, at each growth spurt. ([Spore wiki](https://spore.fandom.com/wiki/Cell_Stage))
- Agar.io (an open-source server clone, not the official code): view scale is (64 / total size) to the power 0.4, eased by 10% per tick. The view widens more slowly than the cell grows. A cell ten times larger sees about 2.5 times more width and looks about four times larger on screen. ([MultiOgar source](https://raw.githubusercontent.com/Barbosik/MultiOgar/master/src/PlayerTracker.js))
- Solar 2: the view moves outward as more bodies orbit. A marker warns of larger black holes nearby. ([Asteroid Nursery page](https://solar2.standardof.net/solar-2-guide/planet-stage/nomad-love-missions-the-asteroid-nursery-achievement/), [Indie Game Reviewer](https://indiegamereviewer.com/?p=5246))
- Itay Keren, "Scroll Back": names the building blocks (camera window, lerp smoothing, position averaging, zoom-to-fit, forward focus) and three goals: attention, interaction, comfort. A camera window can hide threats that come from behind. For several targets, average their positions and zoom out as they spread, as Super Smash Bros. does. ([article](https://www.gamedeveloper.com/design/scroll-back-the-theory-and-practice-of-cameras-in-side-scrollers), [GDC Vault](https://www.gdcvault.com/play/1022243/Scroll-Back-The-Theory-and))
- Mark of the Ninja: the designer's rule for a readable 2D encounter is one screen plus about 0.5 to 0.75 of a screen in each direction. ([Game Developer](https://gamedeveloper.com/design/-i-mark-of-the-ninja-i-s-five-stealth-design-rules))
- Halo (interface research): an arc at the screen edge shows where an off-screen object is, and its curve shows the distance. Users were 16% to 33% faster than with arrows in map tasks. ([Patrick Baudisch](https://patrickbaudisch.com/projects/halo/))

### What players say

- Solar 2: one player asks for a zoom-out option. Another suggests a camera like Spore's, which pulls back as the player grows. ([Steam reviews](https://steamcommunity.com/app/97000/reviews/?browsefilter=toprated&filterLanguage=english))
- Astro Prospector and Chef Knight: players lose their own character among bullets, enemies and colours. ([Vaporlens summary](https://vaporlens.app/app/3503440/astro_prospector), [Steam reviews](https://steamcommunity.com/app/4304930/reviews/?browsefilter=toprated&filterLanguage=english))

### Options this suggests

- **Zoom-to-fit on the whole system.** The camera frames the player, the outermost ring and a threat margin, with eased zoom. Evidence: Scroll Back; Solar 2's view growing with the orbit.
- **Zoom slower than growth.** The body keeps looking bigger while the view widens. Evidence: the 0.4 exponent in the Agar.io clone; Katamari's players not feeling their size.
- **Zoom in steps at each stage.** Evidence: Spore.
- **Edge markers for threats outside the frame.** Evidence: Halo arcs; Solar 2's black hole warning. Mark of the Ninja's screen rule bounds how far away a live threat should be.

## Q4. Fair, avoidable danger

### What the games do

- The base rule: the player must understand an attack before it lands. Warnings should stack animation, sound and effects. Difficulty should come from overlapping clear threats, not from confusion. ([Mike Stout](https://gamedeveloper.com/design/enemy-attacks-and-telegraphing))
- Minimum warning, measured: in Dark Souls 3 the signal plus the strike last at least 340 ms. The few attacks below that are close to undodgeable. The dodge is safe for 433 ms. ([Jerry Zhang](https://www.gamedeveloper.com/game-platforms/anatomy-of-an-enemy-attack-in-dark-souls-3))
- Warning length, rule of thumb: a boss designer puts the sweet spot at 1 to 1.5 seconds. Past about 2 seconds players count instead of reacting. Two attacks must not share a similar wind-up and sound. ([Mike Birkhead](https://gamedeveloper.com/design/opinion-boss-design---tips-from-a-combat-designer))
- Human limits: the median reaction to one expected signal is 273 ms across 81 million tests. The Model Human Processor puts seeing, deciding and acting at about 240 ms. ([Human Benchmark](https://humanbenchmark.com/tests/reactiontime/statistics), [Stephen Morris](http://www.pocketgamer.biz/best-of-british-stephen-morris-considers-the-split-second-timings-needed-for-intuitive-controls/))
- Hidden forgiveness: Celeste lets the player jump for 0.1 s after leaving a ledge. In BioShock an enemy's first shot always misses, and a lethal hit at the last point of health gives 1 to 2 seconds of invulnerability. Dead Cells is reported to have 30 to 40 such assists. ([Celeste source](https://raw.githubusercontent.com/NoelFB/Celeste/master/Source/Player/Player.cs), [Game Developer](https://gamedeveloper.com/design/tricks-of-the-trade-devs-reveal-how-their-games-fool-players), [80 Level](https://80.lv/articles/dead-cells-hidden-tricks-that-make-the-game-feel-fair))
- Focus mode and near misses: in Touhou 6, holding Shift slows the player and narrows the shots. The hitbox is about 5 by 5 pixels, far smaller than the sprite. A bullet that passes close (a "graze") scores 500. Burnout 3 pays boost for near misses in the same spirit. ([Touhou Wiki](https://en.touhouwiki.net/wiki/Embodiment_of_Scarlet_Devil/Gameplay), [Wikipedia](https://en.wikipedia.org/wiki/Burnout_3:_Takedown))

Games where the player protects something that follows them:

- Why escorts fail: designers say the player fails for things outside their control, the escort gets stuck, and its speed does not match the player's. ([The Escapist](https://www.escapistmagazine.com/escort-missions-suck/))
- The Last of Us: the companion stays close, so if she is seen the player was seen too and blames themselves. She is also useful, which stopped her feeling like an escort quest. ([Game AI Pro 2, chapter 35](http://www.gameaipro.com/GameAIPro2/GameAIPro2_Chapter35_Ellie_Buddy_AI_in_The_Last_of_Us.pdf))
- Yoshi's Island: a hit knocks Baby Mario into a floating bubble and starts a countdown (up to 30 seconds). Catching him ends it. One reviewer called the system revolutionary. Several disliked the crying alarm. ([Wikipedia](https://en.wikipedia.org/wiki/Super_Mario_World_2:_Yoshi%27s_Island))
- Sonic: a hit scatters the rings, and some can be picked up again for a short time. ([Wikipedia](https://en.wikipedia.org/wiki/Rings_%28Sonic_the_Hedgehog%29))
- Pikmin: up to 100 followers. A whistle recalls them and saves those on fire or in panic. ([Wikipedia](https://en.wikipedia.org/wiki/Pikmin_%28video_game%29), [Pikmin wiki](https://www.pikminwiki.com/Whistle))
- Satellites as shields: R-Type's indestructible Force pod and the Guon Stones block fire. They protect the player instead of needing protection. ([Wikipedia](https://en.wikipedia.org/wiki/R-Type), [wiki](https://enterthegungeon.wiki.gg/wiki/Guon_Stones))

### What players say

- Drifter Star: the main complaint is pursuit that cannot be shaken off (see Q2). ([Steam reviews](https://steamcommunity.com/app/4067130/reviews/?browsefilter=toprated&filterLanguage=english))
- Solar 2: reviewers accept losing planets, because the setback is one stage and systems can be saved. The complaint is random loss from the system's own orbits. ([Mash Those Buttons](https://mashthosebuttons.com/review/solar-2-review), [Wargamer](https://gamereviewsbox.blogspot.com/2011/07/solar-2-review.html))

### Options this suggests

- **A warning-time budget.** No threat hits sooner than about 0.35 s after its tell. Large threats get 1 to 1.5 s. Edge arcs cover threats outside the frame. Evidence: Zhang, Birkhead, Human Benchmark, Halo.
- **Recoverable loss.** A hit knocks a moon loose for a few seconds instead of destroying it. Evidence: Yoshi's Island, Sonic, Solar 2's planets knocked out of orbit.
- **A brace button.** Holding it slows the player and pulls the moons in tight. Evidence: Touhou's focus mode; Gradius V.
- **Moons that defend themselves, plus a near-miss reward.** Evidence: Solar 2's shields and turrets; Touhou's graze; Burnout's boost.

## Q5. Pacing of repeated runs

### What the games do

- Nodebuster: after each boss kill the player may pick a higher prestige level before a run, and may step back down to farm. ([guide](https://www.mejoress.com/the-nodebuster-bible-complete-walkthrough-skill-tree-and-prestige-strategy/))
- Solar 2: a new game can start as any form already reached. ([Wargamer](https://gamereviewsbox.blogspot.com/2011/07/solar-2-review.html))
- Vampire Survivors: Hurry mode doubles the clock speed and adds 25% XP. The same events arrive in half the time. ([wiki](https://vampire.survivors.wiki/w/Hurry))
- Dead Cells: the early levels carry optional skill targets. The first timed door opens only if reached within 2 minutes. Other doors need 60 kills without being hit (30 in the first level). Both pay gear and currency. ([wiki](https://deadcells.wiki.gg/wiki/Timed_Door))
- Katamari Damacy: the director wanted no time limit but could not make the game fun without one. He also rejected a single finishing target, so that growing stayed the point. ([postmortem](https://gamedeveloper.com/design/postmortem-the-singular-design-of-namco-s-katamari-damacy-2004-))
- Anthony Pecorella (Kongregate), GDC talks: after a reset the player should move fast early, feel the gain in power and get clearly further than last time. A common reset point is a prestige gain of +50% to +200%. Runs that get slower become tiresome. Smooth curves are boring, so add bumps. Resets that change the rules keep the game fresh instead of only faster. Active skills on cooldowns give the player something to do. ([GDC Europe 2016 slides](https://www.slideshare.net/slideshow/quest-for-progress-gdc-europe-2016/65405507), [GDC 2016 slides](https://www.slideshare.net/AnthonyPecorella/idle-chatter-gdc-2016-59734260))
- Pecorella, "The Math of Idle Games": doubling the prestige currency takes about 4 times the previous run's earnings in Realm Grinder and about 8 times in Cookie Clicker. ([Part III](https://gamedeveloper.com/design/the-math-of-idle-games-part-iii))

### What players say

- Nodebuster: from about prestige 12 the game plays itself. The last 45 minutes need no input, and players miss the aiming of the early game. ([Steam reviews](https://steamcommunity.com/app/3107330/reviews/?browsefilter=toprated&filterLanguage=english))
- Astro Prospector: a negative review objects to spending the first 5 to 10 minutes of every run grinding the first stage. Others say upgrades make the lower stages trivial. ([Steam reviews](https://steamcommunity.com/app/3503440/reviews/?browsefilter=toprated&filterLanguage=english))
- Space Rock Breaker: slow until sector 15, then a walk to sector 100 with no challenge. ([Steam reviews](https://steamcommunity.com/app/4035270/reviews/?browsefilter=toprated&filterLanguage=english))
- Drifter Star: once strong, players pass late stages in 30 to 40 seconds each. They ask to choose when to evolve and to stay longer in the last stages. ([Steam reviews](https://steamcommunity.com/app/4067130/reviews/?browsefilter=toprated&filterLanguage=english))
- Digseum: fast prestige is praised. Players ask to skip the result screen and the start animation after the first reset. ([Steam reviews](https://steamcommunity.com/app/3361470/reviews/?browsefilter=toprated&filterLanguage=english))
- Berry Bury Berry and Chef Knight: negative reviews say missing or late automation made the late game drag. ([Berry Bury Berry reviews](https://steamcommunity.com/app/3370870/reviews/?browsefilter=toprated&filterLanguage=english), [Chef Knight reviews](https://steamcommunity.com/app/4304930/reviews/?browsefilter=toprated&filterLanguage=english))

### Options this suggests

- **Start later, by choice.** The player may begin a run at a stage already reached, or at a higher difficulty. Evidence: Solar 2, Nodebuster, the Drifter Star requests.
- **Keep the early stages, but make them a skill test.** Timed or no-hit targets pay a bonus. Evidence: Dead Cells doors; Pecorella on bumps.
- **Compress time instead of skipping content.** A faster clock for strong players, with a reward. Evidence: Vampire Survivors' Hurry mode.
- **Evolve on the player's action.** Growth fills the bar; the player triggers the change. Evidence: Drifter Star players; Pecorella on active skills.

## Q6. Skill tree design

### What the games do

- Path of Exile: one web of 1,325 nodes shared by all classes, each starting at a different point. Named "notable" nodes anchor each cluster. "Keystones" change a rule and usually pair a benefit with a drawback: one sets maximum life to 1 and makes the character immune to chaos damage. Some keystones cancel others, because one removes a stat the other needs. ([official tree](https://www.pathofexile.com/passive-skill-tree), [wiki](https://www.poewiki.net/wiki/Keystone))
- Grim Dawn, Devotion: constellations need "affinity" in five colours. Finishing a constellation grants affinity, which lights up others. A constellation cannot be refunded while another depends on it. ([official guide](https://www.grimdawn.com/guide/character/devotion/))
- Skyrim: 18 constellations hold 180 perks. Most perks need a skill level and an earlier perk. Where a perk has two parents, either one unlocks it. Points cannot be refunded in the base game. ([UESP](https://en.uesp.net/wiki/Skyrim:Skills#Perks))
- Civilization-style tech trees: every item above the first tier has more than one prerequisite, so branches must be combined. ([Wikipedia](https://en.wikipedia.org/wiki/Technology_tree))
- Final Fantasy X: the sphere grid has 828 nodes but is mostly a line. Some characters go more than 50 nodes without a branch. The winding layout hides this. ([Kotaku](https://kotaku.com/final-fantasy-x-was-less-complex-than-it-seemed-5766535), [Shamus Young](https://www.shamusyoung.com/twentysidedtale/?p=33974))
- The Gnorp Apologue: 41 talents. New groups open at 2, 5, 8, 11, 14 and 17 total points. Several talents carry a drawback. Several rewrite other systems; one lets fire and ice effects coexist. ([wiki](https://gnorp.wiki.gg/wiki/Talents))
- Cookie Clicker: synergy upgrades tie two buildings together. One gains 5% per unit of the other; the other gains 0.1% back. They need 15 or 75 of both. Kitten upgrades scale with the number of achievements. ([wiki](https://cookieclicker.wiki.gg/wiki/Upgrades))
- Nodebuster: the tree unfolds as nodes are bought. Some neighbours need one point in the parent, others a maxed parent. One branch opens a side system. ([guide](https://www.mejoress.com/the-nodebuster-bible-complete-walkthrough-skill-tree-and-prestige-strategy/))
- Game Maker's Toolkit, "Building Better Skill Trees": common faults are trees where everything can be bought (so only the order matters), small percentage upgrades, basic abilities locked away, filler, and slow menus. Good trees ask for real costs: drawbacks, skills that interact, or exclusive picks. ([written summary](https://www.digikala.com/mag/gmtk-skill-trees/))

### What players say

- A Game About Feeding A Black Hole: the linear tree is the second largest complaint, after repetition. ([Vaporlens](https://vaporlens.app/app/3694480/a_game_about_feeding_a_black_hole.md))
- Chef Knight, Astro Prospector, Space Rock Breaker: reviews use the words "illusion of choice" and "linear". ([Chef Knight](https://steamcommunity.com/app/4304930/reviews/?browsefilter=toprated&filterLanguage=english), [Astro Prospector](https://steamcommunity.com/app/3503440/reviews/?browsefilter=toprated&filterLanguage=english), [Space Rock Breaker](https://steamcommunity.com/app/4035270/reviews/?browsefilter=toprated&filterLanguage=english))
- Nodebuster and Astro Prospector: players like a tree that reveals itself and hands out new weapons at a steady pace. A negative Nodebuster review still finds no real decisions and no builds. ([Nodebuster](https://steamcommunity.com/app/3107330/reviews/?browsefilter=toprated&filterLanguage=english), [Astro Prospector](https://steamcommunity.com/app/3503440/reviews/?browsefilter=toprated&filterLanguage=english))

### Options this suggests

- **Shared gates.** Outer nodes need totals earned in more than one branch. Evidence: Grim Dawn's affinity; Gnorp's point thresholds.
- **Two-parent nodes.** Either both parents are needed (Civilization) or one of two (Skyrim).
- **Cross-branch synergies.** A node in one branch scales with progress in another. Evidence: Cookie Clicker.
- **A few keystones with drawbacks, refundable.** Evidence: Path of Exile; Game Maker's Toolkit; the team's earlier note on Gnorp's irreversible trap builds.

## Q7. Upgrade UX

### What the games do

- Into the Breach: the team dropped interesting weapons that playtesters could not understand. Tooltips play a short animation of the weapon in use, which the designer found far better than text. ([Game Developer](https://gamedeveloper.com/design/-i-into-the-breach-i-dev-on-ui-design-sacrifice-cool-ideas-for-the-sake-of-clarity-every-time-))
- Path of Exile 2: holding a key over an unbought node shows how it would change the character's stats. ([PoE Vault](https://www.poe-vault.com/poe2/news/skill-tree-preview-trick-see-node-effects-before-investing-points))
- Crusader Kings 3: a term inside a tooltip opens its own tooltip. A designer who studied it suggests two or three levels at most. ([Philip Ardeljan](https://philip.design/blog/tooltips-in-tooltips))
- Mark of the Ninja: effects are drawn in the world (sound rings, sight), not only described. ([Game Developer](https://www.gamedeveloper.com/design/reinventing-stealth-in-2d-with-i-mark-of-the-ninja-i-))
- Jakob Nielsen's heuristics: show system status, prefer recognition to recall, and use the user's own words. ([NN/g](https://www.nngroup.com/articles/ten-usability-heuristics/))
- A Game About Feeding A Black Hole: the end-of-round panel splits the result by object type. ([store page](https://store.steampowered.com/app/3694480/A_Game_About_Feeding_A_Black_Hole/))

### What players say

- Nodebuster: a review lists effects with no visual sign in play, such as critical hits and auto-collect. ([Steam reviews](https://steamcommunity.com/app/3107330/reviews/?browsefilter=toprated&filterLanguage=english))
- Space Rock Breaker: one run can unlock dozens of things at once, and players stop reading them. ([Steam reviews](https://steamcommunity.com/app/4035270/reviews/?browsefilter=toprated&filterLanguage=english))
- Astro Prospector: early on, players do not understand where the tree is heading. ([Vaporlens](https://vaporlens.app/app/3503440/astro_prospector))
- Drifter Star: a player does not know what capturing is for. ([Steam reviews](https://steamcommunity.com/app/4067130/reviews/?browsefilter=toprated&filterLanguage=english))

### Options this suggests

- **Before and after on every node.** Current value, next value, and the change on hover. Evidence: Path of Exile 2; Nielsen.
- **A short looping demo in the tooltip.** Evidence: Into the Breach.
- **A visible mark in play.** Each upgrade has a colour or icon that shows when it triggers, and a line in the end-of-run summary. Evidence: the Nodebuster complaint; Mark of the Ninja; the black hole game's summary panel.
- **Few unlocks at a time, with defined terms.** Evidence: Space Rock Breaker; nested tooltips; George Fan's eight-word limit (Q8).

## Q8. Tutorials and onboarding

### What the games do

- George Fan, "How I Got My Mom to Play Through Plants vs. Zombies" (GDC 2012), ten tips ([GDC Vault](https://gdcvault.com/play/1015541/How-I-Got-My-Mom), [talk notes](https://notes.hamatti.org/Sources/Talks/How-I-got-my-mom-to-play-through-Plants-vs.-Zombies)):
  1. Blend the tutorial into the game.
  2. Let the player do it instead of reading it.
  3. Spread the teaching out.
  4. Get the player to do it once.
  5. Use fewer words (about eight on screen at a time).
  6. Use unobtrusive messages that need no click.
  7. Use adaptive messages, shown only when the player goes wrong.
  8. Do not create noise.
  9. Use visuals to teach; a unit should explain itself at a glance or after one action.
  10. Use what people already know.
- Portal, developer commentary: each mechanic is introduced alone and then combined. One chamber taught too many ideas at once and frustrated testers, so two chambers were added before it. "Gates" force the player to notice a new thing. Later rooms test a skill with the hints removed. ([Portal wiki](https://theportalwiki.com/wiki/Portal_developer_commentary))
- Super Mario 3D World: each idea gets four steps in about five minutes. It starts in a safe spot, develops, twists, and is then dropped. ([Engadget](https://www.engadget.com/2015/03/17/super-mario-3d-world-design/))
- Andersen and others (CHI 2012): eight tutorial designs, three games, over 45,000 players. Tutorials raised play time by up to 29% in the most complex game and made no significant difference in the two simpler ones. ([project page](https://grail.cs.washington.edu/projects/game-abtesting/chi2012/))
- Sheri Graner Ray: some players learn by trying, others want to watch first. The second group needs a demonstration and a chance to repeat. The first group needs a skip. ([Game Developer](https://www.gamedeveloper.com/design/tutorials-learning-to-play))
- Systems the player cannot see: Mark of the Ninja draws them (sound rings, guard states). Into the Breach's team found that what was obvious to them was not obvious to new players. ([Game Developer](https://gamedeveloper.com/design/-i-mark-of-the-ninja-i-s-five-stealth-design-rules), [Game Developer](https://gamedeveloper.com/design/-i-into-the-breach-i-dev-on-ui-design-sacrifice-cool-ideas-for-the-sake-of-clarity-every-time-))

### What players say

- Solar 2: mission briefings are short, sometimes vague, and the mission starts at once. Mission difficulty is the most common critic complaint. ([Wargamer](https://gamereviewsbox.blogspot.com/2011/07/solar-2-review.html), [Wikipedia](https://en.wikipedia.org/wiki/Solar_2))
- Berry Bury Berry: one player says some things are explained again and again, while others can only be found by accident or looked up. ([Steam reviews](https://steamcommunity.com/app/3370870/reviews/?browsefilter=toprated&filterLanguage=english))
- Drifter Star and Astro Prospector: the purpose of capturing, and the direction of the tree, are not understood early. ([Steam reviews](https://steamcommunity.com/app/4067130/reviews/?browsefilter=toprated&filterLanguage=english), [Vaporlens](https://vaporlens.app/app/3503440/astro_prospector))

### Options this suggests

- **One verb per step in the first run.** Each ability is taught alone in a safe spot, used once, then combined. Evidence: Portal; Fan's tips 2 to 4; Super Mario 3D World.
- **Hints only after a failure.** For example, after the first lost moon. Evidence: Fan's tip 7; Portal's playtests.
- **Draw the hidden rules.** Pull range, capture zone and income are shown in the world. Evidence: Mark of the Ninja; Into the Breach.
- **Demonstration cards that can be replayed or skipped.** Evidence: Graner Ray. The CHI 2012 study is a caution against long tutorials for simple mechanics.

## Q9. Juice and game feel

### What the games do

- "Juice it or lose it" (Martin Jonasson and Petri Purho, 2012) turns a plain Breakout clone into a lively one. A university lecture lists its techniques: colour; tweening and easing of position, rotation and scale; random delays; stretch by velocity; wobble; colour and scale change on impact; a sound per surface; music; impact particles; shatter; ball trail; screen shake; eyes and a smile on the paddle; screen colour; more balls. ([lecture slides](https://medienwissenschaft.uni-bayreuth.de/wp-content/uploads/GxD-10-Game-Feel.pdf), [GDC Vault](https://www.gdcvault.com/play/1016487/Juice-It-or-Lose), [demo source](https://github.com/grapefrukt/juicy-breakout))
- "The art of screenshake" (Jan Willem Nijman, 2013) applies 30 small changes to a plain shooter. In order: basic animation and sound; lower enemy HP; more shooting and enemies; bigger bullets; muzzle flash; faster bullets; less accuracy; impact effect; hit animation; enemy knockback; permanence (corpses); camera lerp; camera position; screen shake; player knockback; sleep (a short pause on hit); gun delay; strafe; more permanence (shells); more bass; super machine gun; random explosions; faster enemies; more enemies; higher rate of fire; camera kick against the shot; bigger explosions; more permanence (smoke); meaning (a game-over screen); slow motion. ([lecture slides](https://medienwissenschaft.uni-bayreuth.de/wp-content/uploads/GxD-10-Game-Feel.pdf), [Game Developer](https://gamedeveloper.com/design/vlambeer-co-founder-shares-advice-on-building-better-action-games))
- Steve Swink, "Game Feel": feel comes from real-time control, a simulated space and polish. He measures six parts: input, response, context, polish, metaphor and rules. ([2007 article](https://www.gamedeveloper.com/design/game-feel-the-secret-ingredient), [lecture slides](https://medienwissenschaft.uni-bayreuth.de/wp-content/uploads/GxD-10-Game-Feel.pdf))
- Response time: a reply within 50 to 100 ms feels tight, more than 100 ms is noticed, and about 200 ms feels sluggish. ([Jerry Zhang](https://www.gamedeveloper.com/game-platforms/anatomy-of-an-enemy-attack-in-dark-souls-3))
- How much is too much: a study with 3,018 players compared four versions of one action RPG. No juice and extreme juice both gave less play time, lower enjoyment and worse performance than medium and high. ([Kao, 2020](https://www.sciencedirect.com/science/article/pii/S1875952118300879))
- Two smaller studies agree only in part. Visual embellishment improved looks in every game tested, but the feeling of competence only in some. In another, players rated the juicy version higher and played it worse. ([Hicks and others, 2019](https://dl.acm.org/doi/10.1145/3311350.3347171), [Juul and Begy, 2016](https://adk.elsevierpure.com/en/publications/good-feedback-for-bad-players-a-preliminary-study-of-juicy-interf))
- Practitioner cautions: juice only helps a core that already works, and excess annoys players. A related idea, "oil", removes friction instead of adding effects. ([Nathan Lovato](https://gamedeveloper.com/design/squeezing-more-juice-out-of-your-game-design-), [lecture slides](https://medienwissenschaft.uni-bayreuth.de/wp-content/uploads/GxD-10-Game-Feel.pdf))

### What players say

- Solar 2: players praise the music and calm far more than the impacts. One critic calls the effects small and simple. Another enjoys the screen filling with explosions when two systems collide. ([Steam reviews](https://steamcommunity.com/app/97000/reviews/?browsefilter=toprated&filterLanguage=english), [Wargamer](https://gamereviewsbox.blogspot.com/2011/07/solar-2-review.html), [PC Gamer](https://pcgamer.com/solar-2-review))
- Osmos: absorbing smaller motes is called satisfying. A critic praises the smooth, lava-lamp motion and the colour shift that shows growing power. ([Steam reviews](https://steamcommunity.com/app/29180/reviews/?browsefilter=toprated&filterLanguage=english), [Kotaku](https://kotaku.com/osmos-hd-review-21st-century-pac-man-5591706))
- Drifter Star: about 30 of 300 reviews praise the effects and explosions, and one notes that collisions respect speed and mass. Complaints: stars shed rocks like solid objects, and chasing enemies leave no time to watch a supernova. ([Steam reviews](https://steamcommunity.com/app/4067130/reviews/?browsefilter=toprated&filterLanguage=english))

### Options this suggests

- **An impact kit scaled by mass.** A short pause, knockback, shake, debris that stays, and bass. Evidence: Nijman's list; Drifter Star's praise for collisions that respect mass.
- **An absorb kit.** Stretch toward the eater, a colour and scale pulse, rising pitch on chains, a trail. Evidence: Jonasson and Purho's list; Katamari's pickup sound (Q2); Osmos.
- **A medium default with a slider and toggles.** Evidence: Kao's study; Hicks; the team's earlier note on missing comfort options.
- **Oil before more juice.** Skippable result screens and instant restarts. Evidence: the "oil" idea; Digseum players' requests (Q5).

## Not verified

- Solar 2: how orbiters behave under hard acceleration; whether orbit lines are off by default; the planet cap for a small star (the 6 for a medium star comes from one player review); the exact life threshold (sources give 80 and 90). IGN's review could not be opened.
- Osmos manual zoom, Hole.io camera behaviour, and how Tasty Planet marks edible objects.
- The Agar.io zoom rule comes from a community server clone, not the official game.
- God of War's off-screen indicators, and any Vlambeer rule about off-screen attackers.
- George Fan's tips come from the GDC Vault abstract and a third party's notes. The Game Maker's Toolkit video was read through a written summary. The two juice lists come from a lecture's summary, not the recordings. The "oil" article itself was not opened.
- Steam counts show what gets mentioned in samples of most-helpful reviews, not shares of all players.
