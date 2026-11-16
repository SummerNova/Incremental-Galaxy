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
                float distance = length(f - offset * 0.7);
                float brightness = Hash21(cell + seedOffset + 11.3);
                float twinkle = 0.75 + 0.25 * sin(_BackdropTime * (1.0 + brightness * 3.0) + brightness * 40.0);
                float star = smoothstep(size, 0.0, distance) * (0.35 + 1.4 * brightness * brightness) * twinkle;

                // A few stars are warm, a few are cool.
                float3 tone = lerp(float3(1.0, 0.86, 0.72), float3(0.74, 0.86, 1.0), Hash21(cell + seedOffset + 19.9));
                return tone * star;
            }

            float4 Frag(Varyings input) : SV_Target
            {
                float2 world = input.screen * _ViewExtents.xy;

                // Far layers shrink less than near ones as the view widens.
                float zoomFar = exp(_ZoomLog * 0.1);
                float zoomMid = exp(_ZoomLog * 0.2);
                float zoomNear = exp(_ZoomLog * 0.32);

                float3 color = float3(0.012, 0.014, 0.03);

                float2 nebulaPoint = (world + _ViewCenter.xy * 0.02) * 0.035 * zoomFar + _BackdropTime * 0.004;
                float cloud = Fbm(nebulaPoint);
                float wisps = Fbm(nebulaPoint * 2.3 + 9.0);
                float3 nebula = lerp(float3(0.08, 0.1, 0.24), _Tint.rgb, 0.45) * smoothstep(0.35, 0.85, cloud) * (0.35 + 0.65 * wisps);
                color += nebula * 0.42;

                color += StarLayer((world + _ViewCenter.xy * 0.04) * 0.55 * zoomFar, 0.5, 0.055, 0.0) * 0.55;
                color += StarLayer((world + _ViewCenter.xy * 0.09) * 0.32 * zoomMid, 0.36, 0.07, 41.0) * 0.85;
                color += StarLayer((world + _ViewCenter.xy * 0.16) * 0.17 * zoomNear, 0.2, 0.085, 97.0) * 1.3;

                // Darker toward the corners, to keep the eye on the middle.
                float vignette = 1.0 - 0.3 * dot(input.screen, input.screen) * 0.5;
                return float4(color * vignette, 1.0);
            }
            ENDHLSL
        }
    }
}
