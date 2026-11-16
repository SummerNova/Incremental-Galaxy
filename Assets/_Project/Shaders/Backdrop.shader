// The space behind everything: layers of stars and a faint nebula, drawn from math on one
// full-screen triangle. The layers shrink as the player grows, which is what makes zooming
// out visible. Placeholder art: no textures.
Shader "IncrementalGalaxy/Backdrop"
{
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "Queue" = "Background" "RenderType" = "Opaque" }

        Pass
        {
            Name "Backdrop"
            Tags { "LightMode" = "SRPDefaultUnlit" }

            Blend Off
            ZWrite Off
            ZTest Always
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma target 3.5
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            float4 _ViewCenter;
            float4 _ViewExtents;
            float _ZoomLog;
            float _BackdropTime;
            float4 _Tint;

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 screen : TEXCOORD0;
            };

            Varyings Vert(uint vertexID : SV_VertexID)
            {
                // One triangle that covers the whole screen.
                float2 corner = float2((vertexID << 1) & 2, vertexID & 2);
                Varyings output;
                output.positionCS = float4(corner * 2.0 - 1.0, UNITY_RAW_FAR_CLIP_VALUE, 1.0);
                output.screen = corner * 2.0 - 1.0;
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
                for (int i = 0; i < 4; i++)
                {
                    value += amplitude * Noise(p);
                    p = p * 2.02 + 31.7;
                    amplitude *= 0.5;
                }
                return value;
            }

            // One layer of stars: a grid with at most one star per cell.
            float3 StarLayer(float2 p, float density, float size, float seedOffset)
            {
                float2 cell = floor(p);
                float2 f = frac(p) - 0.5;
                float chance = Hash21(cell + seedOffset);
                if (chance > density)
                {
                    return float3(0.0, 0.0, 0.0);
                }

                float2 offset = float2(Hash21(cell + seedOffset + 3.1), Hash21(cell + seedOffset + 7.7)) - 0.5;
                float distance = length(f - offset * 0.6);
                float brightness = Hash21(cell + seedOffset + 11.3);
                float twinkle = 0.75 + 0.25 * sin(_BackdropTime * (1.0 + brightness * 3.0) + brightness * 40.0);

                // A sharp point, not a soft disc: soft discs read as things to collect.
                float core = saturate(1.0 - distance / size);
                float star = core * core * core * (0.3 + 1.2 * brightness * brightness) * twinkle;

                // A few stars are warm, a few are cool.
                float3 tone = lerp(float3(1.0, 0.86, 0.72), float3(0.74, 0.86, 1.0), Hash21(cell + seedOffset + 19.9));
                return tone * star;
            }

            // Stars that zoom out for ever. Every layer shrinks as the view widens, fades away
            // once its stars are tiny, and returns as a new layer of large, sparse ones. However
            // far the player grows, the sky never turns to noise and never runs out.
            float3 Stars(float2 world)
            {
                const int layers = 4;
                const float octavesPerLayer = 0.8;
                const float zoomRate = 0.85;
                const float pointSize = 0.034;

                float octaves = _ZoomLog * zoomRate;
                float3 sum = float3(0.0, 0.0, 0.0);
                for (int i = 0; i < layers; i++)
                {
                    float cycle = (octaves + i * octavesPerLayer) / (layers * octavesPerLayer);
                    float phase = frac(cycle);
                    float generation = floor(cycle);
                    float scale = 0.4 * exp2(phase * layers * octavesPerLayer);
                    float fade = smoothstep(0.0, 0.2, phase) * smoothstep(1.0, 0.72, phase);

                    // Stars keep roughly the same size on screen, so near layers are sparse and
                    // far layers are a fine dust.
                    float size = pointSize * scale * lerp(1.7, 0.75, phase);
                    float2 p = world * scale + _ViewCenter.xy * 0.05;
                    sum += StarLayer(p, lerp(0.34, 0.2, phase), size, i * 37.0 + generation * 11.0) * fade * lerp(1.15, 0.5, phase);
                }

                return sum;
            }

            float4 Frag(Varyings input) : SV_Target
            {
                float2 world = input.screen * _ViewExtents.xy;

                // The nebula is far away, so it shrinks only slowly as the view widens.
                float zoomFar = exp(_ZoomLog * 0.1);

                float3 color = float3(0.012, 0.014, 0.03);

                float2 nebulaPoint = (world + _ViewCenter.xy * 0.02) * 0.035 * zoomFar + _BackdropTime * 0.004;
                float cloud = Fbm(nebulaPoint);
                float wisps = Fbm(nebulaPoint * 2.3 + 9.0);
                float3 nebula = lerp(float3(0.08, 0.1, 0.24), _Tint.rgb, 0.45) * smoothstep(0.35, 0.85, cloud) * (0.35 + 0.65 * wisps);
                color += nebula * 0.42;

                color += Stars(world);

                // Darker toward the corners, to keep the eye on the middle.
                float vignette = 1.0 - 0.3 * dot(input.screen, input.screen) * 0.5;
                return float4(color * vignette, 1.0);
            }
            ENDHLSL
        }
    }
}
