// Draws every space body, and the rings and glows around them, as instanced quads.
// Each instance comes from a buffer filled by BodyRenderer. Nothing here samples a texture:
// every look is drawn from math, so it is placeholder art that real art can replace.
// The "look" numbers must match the BodyLook enum.
Shader "IncrementalGalaxy/Bodies"
{
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent-10" "RenderType" = "Transparent" }

        Pass
        {
            Name "Bodies"
            Tags { "LightMode" = "SRPDefaultUnlit" }

            // Premultiplied alpha: glows add light, solid bodies cover what is behind them.
            Blend One OneMinusSrcAlpha
            ZWrite Off
            ZTest Always
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma target 4.5
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct BodyInstance
            {
                float2 position;
                float radius;
                float seed;
                float4 colorA;
                float4 colorB;
                float look;
                float extent;
                float param;
                float alpha;
            };

            StructuredBuffer<BodyInstance> _Bodies;
            float _GameTime;

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 local : TEXCOORD0;
                nointerpolation float4 colorA : TEXCOORD1;
                nointerpolation float4 colorB : TEXCOORD2;
                nointerpolation float4 data : TEXCOORD3;
                nointerpolation float extent : TEXCOORD4;
            };

            static const float2 Corners[6] =
            {
                float2(-1.0, -1.0), float2(1.0, -1.0), float2(1.0, 1.0),
                float2(-1.0, -1.0), float2(1.0, 1.0), float2(-1.0, 1.0)
            };

            static const float3 LightDirection = float3(-0.42, 0.52, 0.74);

            Varyings Vert(uint vertexID : SV_VertexID, uint instanceID : SV_InstanceID)
            {
                BodyInstance body = _Bodies[instanceID];

                // "local" is measured in body radii, so 1 is the body's surface.
                float2 local = Corners[vertexID] * body.extent;
                float3 world = float3(body.position + local * body.radius, 0.0);

                Varyings output;
                output.positionCS = TransformWorldToHClip(world);
                output.local = local;
                output.colorA = body.colorA;
                output.colorB = body.colorB;
                output.data = float4(body.look, body.seed, body.param, body.alpha);
                output.extent = body.extent;
                return output;
            }

            float Hash21(float2 p)
            {
                p = frac(p * float2(123.34, 456.21));
                p += dot(p, p + 45.32);
                return frac(p.x * p.y);
            }

            float Noise(float2 p)
            {
                float2 cell = floor(p);
                float2 f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                float a = Hash21(cell);
                float b = Hash21(cell + float2(1.0, 0.0));
                float c = Hash21(cell + float2(0.0, 1.0));
                float d = Hash21(cell + float2(1.0, 1.0));
                return lerp(lerp(a, b, f.x), lerp(c, d, f.x), f.y);
            }

            float Fbm(float2 p)
            {
                float value = 0.0;
                float amplitude = 0.5;
                for (int i = 0; i < 3; i++)
                {
                    value += amplitude * Noise(p);
                    p = p * 2.03 + 17.1;
                    amplitude *= 0.5;
                }
                return value / 0.875;
            }

            // 1 inside a disc of the given radius, 0 outside, with a soft one-pixel edge.
            float Disc(float distance, float radius)
            {
                float soft = max(fwidth(distance), 0.0001) * 1.2;
                return smoothstep(radius + soft, radius - soft, distance);
            }

            // 1 near a body, falling to 0 at the edge of the square it is drawn on. A glow that
            // reaches past the body is multiplied by this, so it never ends in a straight line.
            float EdgeFade(float distance, float extent)
            {
                return smoothstep(extent, lerp(1.0, extent, 0.6), distance);
            }

            // Lights a flat disc as if it were a ball.
            float3 Sphere(float2 p, float3 albedo, float ambient)
            {
                float z = sqrt(saturate(1.0 - dot(p, p)));
                float diffuse = saturate(dot(normalize(float3(p, z)), normalize(LightDirection)));
                return albedo * (ambient + (1.0 - ambient) * diffuse);
            }

            float4 Rock(float2 local, float distance, float seed, float3 colorA, float3 colorB, float veins, float glow)
            {
                // A lumpy outline: the radius changes with the angle.
                float2 direction = local / max(distance, 0.0001);
                float lump = Fbm(direction * 1.7 + seed * 37.0);
                float edge = 0.76 + 0.32 * lump;
                float mask = Disc(distance, edge);

                float grain = Fbm(local * 3.2 + seed * 91.0);
                float3 color = lerp(colorB, colorA, grain);
                float crater = smoothstep(0.6, 0.72, Noise(local * 4.6 + seed * 13.0));
                color *= 1.0 - 0.28 * crater;
                color = Sphere(local / edge, color, 0.22);

                if (veins > 0.5)
                {
                    float vein = 1.0 - smoothstep(0.0, 0.09, abs(Fbm(local * 3.4 + seed * 5.0) - 0.5));
                    color = lerp(color, colorB * (1.0 + glow), vein);
                }

                return float4(color * mask, mask);
            }

            float4 RoundWorld(float2 local, float distance, float seed, float3 colorA, float3 colorB, float icy)
            {
                float mask = Disc(distance, 1.0);
                float grain = Fbm(local * 2.6 + seed * 61.0);
                float3 color = lerp(colorB, colorA, grain);
                float crater = smoothstep(0.62, 0.74, Noise(local * 5.2 + seed * 29.0));
                color *= 1.0 - (0.3 - 0.2 * icy) * crater;
                color = Sphere(local, color, 0.2);

                // Ice catches the light.
                float z = sqrt(saturate(1.0 - distance * distance));
                float3 halfVector = normalize(normalize(LightDirection) + float3(0.0, 0.0, 1.0));
                float shine = pow(saturate(dot(normalize(float3(local, z)), halfVector)), 28.0);
                color += icy * shine * 0.7;
                return float4(color * mask, mask);
            }

            float4 Planet(float2 local, float distance, float seed, float3 sea, float3 land, float glow)
            {
                float mask = Disc(distance, 1.0);
                float continents = smoothstep(0.5, 0.56, Fbm(local * 2.1 + seed * 43.0));
                float3 color = lerp(sea, land, continents);
                float clouds = smoothstep(0.58, 0.74, Fbm(local * 3.6 + seed * 17.0 + _GameTime * 0.02));
                color = lerp(color, float3(1.0, 1.0, 1.0), clouds * 0.55);
                color = Sphere(local, color, 0.2);

                // A thin atmosphere glows just beyond the surface.
                float rim = smoothstep(0.72, 1.0, distance) * mask;
                color += sea * rim * (0.35 + glow);
                float halo = saturate(1.0 - (distance - 1.0) / 0.22) * step(1.0, distance);
                float haloAlpha = halo * halo * (0.25 + 0.5 * glow);
                return float4(color * mask + sea * 1.4 * haloAlpha, saturate(mask + haloAlpha * 0.6));
            }

            float4 GasGiant(float2 local, float distance, float seed, float3 colorA, float3 colorB, float ringed)
            {
                float mask = Disc(distance, 1.0);
                float swirl = Fbm(local * float2(1.4, 6.0) + seed * 23.0) * 1.6;
                float band = 0.5 + 0.5 * sin(local.y * 9.0 + swirl * 3.0 + seed * 20.0);
                float3 color = Sphere(local, lerp(colorB, colorA, band), 0.24);
                float4 result = float4(color * mask, mask);

                if (ringed > 0.5)
                {
                    // A tilted ring: squash the y axis so a circle reads as an ellipse.
                    float ringDistance = length(float2(local.x, local.y * 3.4));
                    float ring = smoothstep(1.32, 1.4, ringDistance) * smoothstep(2.15, 2.05, ringDistance);
                    ring *= 1.0 - 0.7 * smoothstep(0.03, 0.0, abs(ringDistance - 1.72));

                    // The far half of the ring passes behind the planet.
                    float inFront = step(local.y, 0.0);
                    float ringAlpha = ring * 0.75 * lerp(1.0 - mask, 1.0, inFront);
                    float3 ringColor = lerp(colorA, float3(1.0, 1.0, 1.0), 0.25);
                    result.rgb = result.rgb * (1.0 - ringAlpha) + ringColor * ringAlpha;
                    result.a = saturate(result.a + ringAlpha);
                }

                return result;
            }

            float4 Star(float2 local, float distance, float seed, float3 colorA, float3 colorB, float extent)
            {
                float mask = Disc(distance, 1.0);
                float granules = Fbm(local * 4.2 + seed * 11.0 + _GameTime * 0.12);
                float heat = saturate(1.15 - distance * distance * 0.75) * (0.75 + 0.5 * granules);
                float3 surface = lerp(colorA, colorB, heat);

                // The corona flickers a little with the angle and time.
                float2 direction = local / max(distance, 0.0001);
                float flicker = 0.75 + 0.25 * Noise(direction * 3.0 + _GameTime * 0.5 + seed * 7.0);
                float corona = exp(-max(distance - 1.0, 0.0) * 3.4) * flicker * (1.0 - mask) * EdgeFade(distance, extent);
                return float4(surface * mask + colorA * corona * 0.9, saturate(mask + corona * 0.35));
            }

            float4 NeutronStar(float2 local, float distance, float seed, float3 colorA, float3 colorB, float extent)
            {
                float mask = Disc(distance, 1.0);
                float3 core = lerp(colorA, colorB, saturate(1.2 - distance));

                // Two opposite beams that sweep round, like a pulsar.
                float axis = _GameTime * 3.6 + seed * 6.283;
                float angle = atan2(local.y, local.x);
                float fade = (1.0 - mask) * EdgeFade(distance, extent);
                float beam = exp(-abs(sin(angle - axis)) * 16.0) * exp(-max(distance - 1.0, 0.0) * 0.85) * fade;
                float halo = exp(-max(distance - 1.0, 0.0) * 2.6) * fade;
                float3 light = colorB * beam * 1.2 + colorA * halo * 0.8;
                return float4(core * mask + light, saturate(mask + (beam + halo) * 0.35));
            }

            float4 BlackHole(float2 local, float distance, float seed, float3 colorA, float3 colorB, float extent)
            {
                // A dark centre, a thin bright ring of trapped light, then the glowing disc of infalling matter.
                float horizon = Disc(distance, 0.5);
                float photonRing = smoothstep(0.045, 0.0, abs(distance - 0.54));

                float2 direction = local / max(distance, 0.0001);
                float spin = _GameTime * 0.7 - distance * 3.2 + seed * 6.283;
                float2 swirl = float2(direction.x * cos(spin) - direction.y * sin(spin), direction.x * sin(spin) + direction.y * cos(spin));
                float streaks = Fbm(swirl * 2.6 + distance * 1.5);
                float disc = smoothstep(0.52, 0.62, distance) * smoothstep(1.12, 0.78, distance);

                // The side spinning toward the viewer looks brighter.
                float doppler = 1.0 + 0.45 * direction.x;
                float3 discColor = lerp(colorA, colorB, streaks) * disc * (0.55 + 0.9 * streaks) * doppler;
                float glow = exp(-max(distance - 1.0, 0.0) * 4.0) * step(1.0, distance) * 0.35 * EdgeFade(distance, extent);

                float3 color = (discColor + colorB * photonRing * 1.3 + colorA * glow) * (1.0 - horizon);
                float alpha = saturate(horizon + disc * 0.92 + photonRing + glow * 0.4);
                return float4(color, alpha);
            }

            float4 Comet(float2 local, float distance, float tailAngle, float3 colorA, float3 colorB, float extent)
            {
                float head = Disc(distance, 1.0);
                float2 tail = float2(cos(tailAngle), sin(tailAngle));
                float along = dot(local, tail);
                float across = dot(local, float2(-tail.y, tail.x));
                float fade = EdgeFade(distance, extent);
                float tailGlow = step(0.0, along) * exp(-across * across * (2.2 + along * 0.25)) * exp(-along * 0.42) * fade;
                float halo = exp(-max(distance - 1.0, 0.0) * 3.0) * (1.0 - head) * fade;
                float3 color = colorA * head + colorB * (tailGlow * (1.0 - head) + halo * 0.6);
                return float4(color, saturate(head + (tailGlow + halo) * 0.35));
            }

            float4 Dust(float distance, float seed, float3 colorA, float glow)
            {
                float alpha = smoothstep(1.0, 0.35, distance);
                float3 color = colorA * (0.7 + 0.5 * Hash21(float2(seed, seed * 3.7))) * (1.0 + glow);
                return float4(color * alpha, alpha);
            }

            float4 Ring(float distance, float4 color, float thickness)
            {
                float soft = max(fwidth(distance), 0.0001);
                float alpha = smoothstep(thickness + soft, thickness * 0.35, abs(distance - 1.0)) * color.a;
                return float4(color.rgb * alpha, alpha * 0.6);
            }

            float4 Glow(float distance, float4 color, float power)
            {
                float alpha = pow(saturate(1.0 - distance), max(power, 0.1)) * color.a;
                return float4(color.rgb * alpha, alpha * 0.25);
            }

            float4 Cone(float2 local, float distance, float4 color, float direction, float halfAngle)
            {
                float angle = atan2(local.y, local.x) - direction;
                angle = abs(atan2(sin(angle), cos(angle)));
                float wedge = smoothstep(halfAngle, halfAngle * 0.6, angle);
                float reach = smoothstep(1.0, 0.75, distance) * smoothstep(0.02, 0.12, distance);
                float streaks = 0.7 + 0.3 * sin(distance * 26.0 - _GameTime * 14.0);
                float alpha = wedge * reach * streaks * color.a;
                return float4(color.rgb * alpha, alpha * 0.2);
            }

            // A line through the middle of the quad, from -direction to +direction. Used to show
            // where a bigger body is heading.
            float4 Tether(float2 local, float4 color, float thickness, float2 direction)
            {
                float along = clamp(dot(local, direction), -1.0, 1.0);
                float distance = length(local - along * direction);
                float soft = max(fwidth(distance), 0.0001);
                float alpha = smoothstep(thickness + soft, thickness * 0.3, distance) * color.a;
                return float4(color.rgb * alpha, alpha * 0.6);
            }

            float4 Frag(Varyings input) : SV_Target
            {
                float look = input.data.x;
                float seed = input.data.y;
                float param = input.data.z;
                float distance = length(input.local);
                float3 colorA = input.colorA.rgb;
                float3 colorB = input.colorB.rgb;
                float4 result;

                if (look < 0.5) { result = Rock(input.local, distance, seed, colorA, colorB, 0.0, param); }
                else if (look < 1.5) { result = RoundWorld(input.local, distance, seed, colorA, colorB, 0.0); }
                else if (look < 2.5) { result = Planet(input.local, distance, seed, colorA, colorB, param); }
                else if (look < 3.5) { result = GasGiant(input.local, distance, seed, colorA, colorB, 0.0); }
                else if (look < 4.5) { result = Star(input.local, distance, seed, colorA, colorB, input.extent); }
                else if (look < 5.5) { result = NeutronStar(input.local, distance, seed, colorA, colorB, input.extent); }
                else if (look < 6.5) { result = BlackHole(input.local, distance, seed, colorA, colorB, input.extent); }
                else if (look < 7.5) { result = Comet(input.local, distance, param, colorA, colorB, input.extent); }
                else if (look < 8.5) { result = Dust(distance, seed, colorA, param); }
                else if (look < 9.5) { result = RoundWorld(input.local, distance, seed, colorA, colorB, 1.0); }
                else if (look < 10.5) { result = Rock(input.local, distance, seed, colorA, colorB, 1.0, param); }
                else if (look < 11.5) { result = GasGiant(input.local, distance, seed, colorA, colorB, 1.0); }
                else if (look < 20.5) { result = Ring(distance, input.colorA, param); }
                else if (look < 21.5) { result = Glow(distance, input.colorA, param); }
                else if (look < 22.5) { result = Cone(input.local, distance, input.colorA, param, input.colorB.x); }
                else { result = Tether(input.local, input.colorA, param, input.colorB.xy); }

                return result * input.data.w;
            }
            ENDHLSL
        }
    }
}
