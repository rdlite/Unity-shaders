Shader "Custom/MasterPBRLit"
{
    Properties
    {
        [MainTexture] _BaseMap("Albedo", 2D) = "white" {}
        [MainColor] _BaseColor("Color", Color) = (1.0, 1.0, 1.0, 1.0)
        [MainTexture] _MetallicMap("Metallic", 2D) = "white" {}
        _Smoothness("Smoothness", Range(0.0, 1.0)) = 1.0
        [MainTexture] _BumpMap("Normal Map", 2D) = "bump" {}
        _BumpScale("Normal Scale", float) = 1.0
        _OcclusionMap("Occlusion", 2D) = "white" {}
        _OcclusionStrength("Strength", Range(0.0, 1.0)) = 1.0
        _EmissionMap("Emission", 2D) = "white" {}
        [HDR] _EmissionColor("Color", Color) = (0.0, 0.0, 0.0)
    }

    SubShader
    {
        Tags 
        { 
            "RenderType" = "Opaque" 
            "RenderPipeline" = "UniversalPipeline"
            "UniversalMaterialType" = "Lit"
            "IgnoreProjector" = "True"
        }

        Pass
        {
            Name "ForwardLit"
            Tags
            {
                "LightMode" = "UniversalForward"
            }

            HLSLPROGRAM

            #pragma vertex LitVertex
            #pragma fragment LitFragment

            #pragma shader_feature_local_fragment _EMISSION

            #include "../Common/LitForward.hlsl"
            ENDHLSL
        }
    }

    CustomEditor "ShadersShowreel.LitShader"
}