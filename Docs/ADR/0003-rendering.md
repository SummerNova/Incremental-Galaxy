# 0003: Bodies are instanced quads drawn by a shader

- **Status:** Accepted
- **Date:** 2026-11-15
- **Design source:** Technical only

## Context
Thousands of bodies must be drawn every frame, and the project has no art. The art policy allows shaders that draw an effect in code and forbids creating texture files.

## Options considered
1. **A SpriteRenderer per body**: needs sprites, which do not exist, and a GameObject per body.
2. **Instanced quads with every look drawn in the fragment shader**: one draw call, no textures, no GameObjects.
3. **Particle system per body type**: no per-body control over look and state.

## Decision
Option 2. `BodyRenderer` fills a `GraphicsBuffer` with one 64-byte record per thing to draw and issues one `Graphics.RenderPrimitives` call per camera. `Bodies.shader` picks a look by number: asteroid, planet, gas giant, star, black hole, rings, glows and the markers around them. `Backdrop.shader` draws the stars and nebula on one full-screen triangle.

The look numbers are the `BodyLook` enum and must match the shader.

Short-lived bursts use one shared `ParticleSystem` with Unity's default particle material. Bloom and a vignette come from a URP volume. The camera is a Cinemachine camera with an impulse listener for shake.

## Consequences
- Draw cost does not depend on the number of GameObjects, because there are none.
- Everything visual is a placeholder. Real art would replace looks in the shader or swap the renderer for sprites, behind the same `Render(simulation, ...)` call.
- A look is shader code, so an artist cannot change one without a programmer.
- The backdrop's star layers cycle as the view widens. Fixed layers turned to sub-pixel noise after a few stages of growth.
