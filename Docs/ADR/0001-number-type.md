# 0001: Game quantities are doubles

- **Status:** Accepted
- **Date:** 2026-11-15
- **Design source:** Technical only

## Context
Stardust, costs, income and the player's mass all grow exponentially. The rules ask for one number type for every quantity, and expected that galaxy-scale growth might outgrow `double`.

## Options considered
1. **`double`**: fast, built in, exact enough for 15 digits, tops out near 1.8e308.
2. **A mantissa and exponent type**: no ceiling, but slower, more code, and every formula and formatter has to use it.

## Decision
`double`, for every quantity in Core. `float` is used only for positions, radii and other things measured in player radii.

The numbers stay far below the ceiling by construction. The player's mass is tracked relative to the starting asteroid and reaches about 1e15 by the last stage. Income multiplies by a fixed amount per stage, and the largest wallet a simulated playthrough reached was about 2e10. The mass shown on the HUD is mapped onto each stage's real range for display and never used in a rule.

## Consequences
- Formulas are ordinary arithmetic, and saves store plain numbers.
- If the design adds unbounded prestige layers, quantities could pass 1e308. That would need a new number type and a new ADR. `NumberFormatter` is the only place that turns a quantity into text, so the display side is already in one spot.
