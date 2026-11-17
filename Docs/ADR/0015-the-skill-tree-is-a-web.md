# 0015: The skill tree is a web of branches, bridges and resonances

- **Status:** Accepted
- **Date:** 2026-11-17
- **Design source:**
  - The designer's brief in chat: "I want a much more pretty skill tree, with more interesting and entangled progression."
  - [[Progression Design]], Desired Feel: "the skill tree should always offer a few things worth buying, never one forced path." Skill Tree: one tree in six branches around a root, the whole shape showing from the start, outer rings costing more.
  - `Docs/Prototype/Research/Genre-Study.md`, Q6.

## Context
The tree was six chains that never met. Each node had one parent, so the only choice was which chain to advance, and nothing bought in one branch mattered to another. Players of comparable games call such a tree "linear" and an "illusion of choice" (Genre Q6: A Game About Feeding A Black Hole, Chef Knight, Astro Prospector, Space Rock Breaker).

The data already allowed more than it used: a node's `Requires` is a list, and owning any one of them opens it.

What the genre does to tie branches together (Genre Q6):
- two-parent nodes, where either parent opens the node (Skyrim) or both are needed (Civilization);
- an upgrade in one branch that grows with what is owned in another (Cookie Clicker's synergies);
- gates on totals earned across branches (Grim Dawn, The Gnorp Apologue);
- keystones with a drawback, which make builds (Path of Exile).

## Options considered
1. **Cross-links only.** A second parent on some nodes, from the neighbouring branch. Cheap, and it gives routes. It does not make one branch matter to another.
2. **Cross-links, bridges and resonances.** Three kinds of tie, each drawn differently, and each with a rule a card can state in a sentence.
3. **Keystones with drawbacks.** The strongest answer to "no builds". But the game is one where the tree is bought almost whole (97% in the vault's pacing table), so a drawback is only a choice if keystones can be switched off again. That is a new screen state and a second balance problem. Left as a suggestion.
4. **Gates on totals.** They force breadth, which the price bands already do.

## Decision
Option 2.

**Cross-link.** A node with two parents that either one opens. This is the rule `Requires` always had. Three nodes get a second parent in the neighbouring branch, so a branch can be entered from the side.

**Bridge.** A node between two branches that needs both of its parents (`SkillNodeDef.NeedsEveryParent`). It shows its details as soon as either side is one step away, so the player sees what joining the two branches buys. Each bridge does something neither branch does alone.

**Resonance.** A node whose effect counts the levels owned in another branch (`SkillNodeDef.ScalesWith`): each of its levels applies its modifiers once for every level owned there. The tree draws a dotted line from it to that branch, and the card shows the number moving when a level is bought on either side.

`SkillTreeState` holds both rules: `GetStatus` asks whether every parent or any parent is owned, and `ApplyTo` multiplies a resonance's level by the levels of the branch it counts. `SkillPreview` now lists every stat that the next level changes, not only the node's own, so a level bought in a counted branch shows what it does to the resonance.

The six ties, one for each pair of neighbouring branches, and three resonances across the wheel, are content (`PlaceholderContent`). Two of the bridges need a number the simulation did not have, so two stats are added at the end of `StatId`: stardust paid for what the player's own impact breaks off a rival, and time given at an evolution for every body in orbit.

## Consequences
- A node can now be locked for two different reasons, and the card has to name the parents that are missing.
- A resonance makes the order of buying matter: it is worth more the later it is bought, and every level in the branch it counts is worth a little more once it is owned.
- The shop bot of the balance simulator buys whatever is cheapest, so it reaches bridges by accident. The balance has to be run again.
- Saves hold levels by node id. New nodes start unowned, and no old id changes.
- Keystones with drawbacks stay a suggestion (design question 39).
