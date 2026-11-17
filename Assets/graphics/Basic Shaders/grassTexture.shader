Shader "Custom/grassTexture"
{
	    Properties
    {
        _BladeTex ("Grass Blade RGBA", 2D) = "white" {}
        _Density ("Density", Range(1, 300)) = 8
        _BladeSize ("Blade Size", Range(0.01, 20)) = 0.15
        _DarkGreen ("Dark Green", Color) = (0.05, 0.2, 0.02, 1)
        _LightGreen ("Light Green", Color) = (0.4, 0.8, 0.1, 1)
        _NoiseScale ("Noise Scale", Float) = 8
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "TransparentCutout"
            "Queue" = "AlphaTest"
        }

        Pass
        {
            Cull Off
            ZWrite On

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_BladeTex);
            SAMPLER(sampler_BladeTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _BladeTex_ST;
                float _Density;
                float _BladeSize;
                float4 _DarkGreen;
                float4 _LightGreen;
                float _NoiseScale;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 worldPos : TEXCOORD1;
            };

            Varyings vert(Attributes v)
            {
                Varyings o;
                VertexPositionInputs p =
                    GetVertexPositionInputs(v.positionOS.xyz);

                o.positionCS = p.positionCS;
                o.worldPos = p.positionWS;
                o.uv = v.uv;
                return o;
            }

            float hash21(float2 p)
            {
                p = frac(p * float2(123.34, 456.21));
                p += dot(p, p + 45.32);
                return frac(p.x * p.y);
            }

            float noise(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                f = f * f * (3.0 - 2.0 * f);

                return lerp(
                    lerp(hash21(i), hash21(i + float2(1, 0)), f.x),
                    lerp(hash21(i + float2(0, 1)),
                         hash21(i + float2(1, 1)), f.x),
                    f.y
                );
            }

            half4 frag(Varyings i) : SV_Target
            {
                float2 grid = i.uv * _Density;
                float2 cell = floor(grid);
                float2 local = frac(grid);

                float2 center = float2(
                    hash21(cell + 2.3),
                    hash21(cell + 7.1)
                );

                float angle = hash21(cell + 11.7) * 6.2831853;
                float cs = cos(angle);
                float sn = sin(angle);

                float2 p = local - center;
                p = float2(
                    cs * p.x - sn * p.y,
                    sn * p.x + cs * p.y
                );

                float size = _BladeSize *
                    lerp(0.75, 1.25, hash21(cell + 18.4));

                float2 bladeUV = p / size + 0.5;

                // Keep the background transparent.
                clip(bladeUV.x);
                clip(bladeUV.y);
                clip(1.0 - bladeUV.x);
                clip(1.0 - bladeUV.y);

                half4 blade = SAMPLE_TEXTURE2D(
                    _BladeTex, sampler_BladeTex, bladeUV
                );

                clip(blade.a - 0.1);

                float n = noise(i.worldPos.xz * _NoiseScale);
                float3 tint = lerp(
                    _DarkGreen.rgb,
                    _LightGreen.rgb,
                    n
                );

                return half4(blade.rgb * tint * 2.0, 1);
            }
            ENDHLSL
        }
    }
}
