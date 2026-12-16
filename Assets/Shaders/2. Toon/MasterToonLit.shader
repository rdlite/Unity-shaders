Shader "Custom/MasterToonLit"
{
    Properties
    {
        _BaseMap("Base Map", 2D) = "white" {}
        _TintColor("Tint Color", Color) = (1, 1, 1, 1)
        _ShadowColor("Shadow Color", Color) = (0.5, 0.5, 0.5, 1.0)
        
        _ShadingType ("Type", Float) = 0 
        _RampThreshold ("Threshold", Range(0.0, 1.0)) = 0.5
        _RampSmoothing ("Smoothing", Range(0.0, 1.0)) = 0.25

        _SpecularColor ("Color", Color) = (1.0, 1.0, 1.0, 1.0)
        _SpecSize ("Size", Range(0.0, 1.0)) = 0.5
        _SpecSmoothing ("Smoothing", Range(0.0, 1.0)) = 0.25
        
        _BumpMap("Normal Map", 2D) = "bump" {}
        _BumpScale("Normal Scale", Range(0.0, 2.0)) = 1.0
        
        _EmissionMap("Emission", 2D) = "white" {}
        [HDR] _EmissionColor("Color", Color) = (1.0, 1.0, 1.0, 1.0)

        _RimColor("Color", Color) = (1.0, 1.0, 1.0)
        _RimMin ("Min", Range(0.0, 1.0)) = 0.0
        _RimMax ("Max", Range(0.0, 1.0)) = 0.5

        _ReceiveShadows("Receive Shadows", Float) = 1.0
    }

    SubShader
    {
        Tags 
        { 
            "RenderType" = "Opaque" 
            "RenderPipeline" = "UniversalPipeline" 
        }

        Pass
        {
            HLSLPROGRAM

            #pragma vertex ToonLitVertex
            #pragma fragment ToonLitFragment

            #pragma shader_feature_local _SHADING_RAMP _SHADING_CRISP _SHADING_BANDS _SHADING_TEXTURE
            #pragma shader_feature_local _EMISSION
            #pragma shader_feature_local _SPECULAR_ON
            #pragma shader_feature_local _NORMALMAP
            #pragma shader_feature_local _RIM

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
            };

            TEXTURE2D(_BaseMap);
            TEXTURE2D(_BumpMap);
            TEXTURE2D(_EmissionMap);
            SAMPLER(sampler_BaseMap);
            SAMPLER(sampler_BumpMap);
            SAMPLER(sampler_EmissionMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                float4 _BumpMap_ST;
                float4 _EmissionMap_ST;
                half4 _TintColor;
                half4 _ShadowColor;
                half4 _SpecularColor;
                half4 _EmissionColor;
                half3 _RimColor;
                half _BumpScale;
                half _RampThreshold;
                half _RampSmoothing;
                half _SpecSize;
                half _SpecSmoothing;
                half _RimMin;
                half _RimMax;
            CBUFFER_END

            Varyings ToonLitVertex(Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = TRANSFORM_TEX(IN.uv, _BaseMap);
                OUT.normalWS = mul(IN.normalOS, (float3x3)unity_WorldToObject);
                return OUT;
            }

            half3 CalculateRimlight(float3 cameraForward, float3 normalWS)
            {
                half rimVal = (dot(cameraForward, normalWS) + 1.0) / 2.0;
                rimVal = smoothstep(_RimMin, _RimMax, rimVal);
                return _RimColor * rimVal;
            }

            half4 ToonLitFragment(Varyings IN) : SV_Target
            {
                float3 cameraForward = -UNITY_MATRIX_IT_MV[2].xyz;
                half4 color = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, IN.uv) * _TintColor;
                return color;
            }
            ENDHLSL
        }
    }

    CustomEditor "ShadersShowreel.ToonLitShaderEditor"
}
