Shader "Custom/NodeFx"
{
    Properties
    {
        [MainColor] _BaseColor("Base Color", Color) = (1, 1, 1, 1)
        [MainTexture] _BaseMap("Base Map", 2D) = "white"
    }

    SubShader
    {
        Tags { "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" }
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        ZWrite Off
        ZTest Always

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

                float _alpha;
                float _proceed;
                int _visitMode;
            CBUFFER_END

            // 유명한 랜덤 함수
            float hash(float2 p)
            {
                return frac(sin(dot(p ,float2(12.9898F,78.233F))) * 43758.5453123F);
            }

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = TRANSFORM_TEX(IN.uv, _BaseMap);
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                half4 color = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, IN.uv) * _BaseColor;
                float2 uv = IN.uv;

                clip(color.a - 0.001F);

                if (_visitMode == 0)
                {
                    float lum = dot(color.rgb, float3(0.299F, 0.587F, 0.114F));
                    float3 grey = lerp(color.rgb, lum.xxx, 0.6F);
                    color.rgb = lerp(grey, float3(0.1F, 0.1F, 0.1F), 0.5F);
                }
                else if (_visitMode == 1)
                {
                    half4 centerColor = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, uv) * _BaseColor;

                    float offset = 1.0F / 27.0F;

                    half4 up    = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, uv + float2(0, offset));
                    half4 down  = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, uv + float2(0, -offset));
                    half4 left  = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, uv + float2(-offset, 0));
                    half4 right = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, uv + float2(offset, 0));
                    
                    half4 avg = (centerColor + up + down + left + right) / 5.0F;

                    float maxAlpha = 0.75F;

                    float lum = dot(color.rgb, float3(0.299F, 0.587F, 0.114F));
                    float3 grey = lerp(color.rgb, lum.xxx, 0.6F);
                    float3 a = lerp(grey, color.rgb, 0.25F);

                    color.rgb = lerp(a, avg.rgb * float3(0.4F, 0.02F, 0.02F), maxAlpha * _proceed);
                }
                else if (_visitMode == 2)
                {
                    float lum = dot(color.rgb, float3(0.299F, 0.587F, 0.114F));
                    float3 grey = lerp(color.rgb, lum.xxx, 0.6F);
                    float3 a = lerp(grey, color.rgb, 0.25F);

                    color.rgb = a;
                }

                return color;
            }
            ENDHLSL
        }
    }
}
