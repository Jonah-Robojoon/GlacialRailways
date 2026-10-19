Shader "Custom/brick"
{
    Properties
    {
        [MainColor] _BaseColor("Base Color", Color) = (1, 1, 1, 1)
        [MainTexture] _BaseMap("Brick Texture", 2D) = "white" {}

        _TilesX("Bricks Across", Float) = 5
        _TilesY("Bricks Down", Float) = 5

        _UIWidth("UI Width", Float) = 100
        _UIHeight("UI Height", Float) = 100
        _pixelsPerUnit("Pixels Per Unit", Float) = 100
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                float4 _BaseMap_ST;
                float _TilesX;
                float _TilesY;
                float _UIWidth;
                float _UIHeight;
                float _pixelsPerUnit;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;

                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = IN.uv;

                return OUT;
            }

        half4 frag(Varyings IN) : SV_Target
        {
            float _TilesX = (_UIWidth * _pixelsPerUnit) / 38.0;
            float _TilesY = (_UIHeight * _pixelsPerUnit) / 16.0;

            float row = floor(IN.uv.y * _TilesY);

            float2 uv = IN.uv * float2(_TilesX, _TilesY);
            
            if (fmod(row, 2.0) == 1.0)
            {
                uv.x += 0.5;
            }
            
            // NOW calculate which brick we're in
            float column = floor(uv.x);
        
            // Make a random number for THIS brick
            float random = frac(
                sin(dot(float2(column, row), float2(12.9898, 78.233)))
                * 43758.5453
            );
        
            float brightness = lerp(0.5, 1, random);
        
            // Wrap the texture
            uv = frac(uv);
        
            // Get the brick texture
            half4 color = SAMPLE_TEXTURE2D(
                _BaseMap,
                sampler_BaseMap,
                uv
            );
        
            // Give this particular brick its own brightness
            color.rgb *= brightness;

            float gray = dot(color.rgb, float3(0.299, 0.587, 0.114));

            float saturation = 0.8;

            // Make a random number for THIS brick
            float random2 = frac(
                sin(dot(float2(column, row), float2(12.9898, 78.233)))
                * 43278.5378
            );
        
            float saturationMulti = lerp(0.5, 1, random2);

            color.rgb = lerp(gray, color.rgb, saturation * saturationMulti);
        
            return color * _BaseColor;
        }

            ENDHLSL
        }
    }
}