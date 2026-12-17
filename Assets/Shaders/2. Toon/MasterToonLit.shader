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
        _BandsCount ("Bands Count", Range(2, 10)) = 3
        
        _SpecularType ("Type", Float) = 0 
        _SpecularColor ("Color", Color) = (1.0, 1.0, 1.0, 1.0)
        _SpecSize ("Size", Range(0.0, 1.0)) = 0.5
        _SpecSmoothing ("Smoothing", Range(0.0, 1.0)) = 0.25
        _HairShiftStrength ("HairShiftStrength", Float) = 0.08
        _HairHighlightStrength ("HairHighlightStrength", Range(0.0, 1.0)) = 1.0
        _HairSpecExponent ("HairSpecExponent", Float) = 100
        _HairHighlihtSpecExponent ("HairHighlihtSpecExponent", Float) = 0.5
        
        _BumpMap("Normal Map", 2D) = "bump" {}
        _BumpScale("Normal Scale", Range(0.0, 2.0)) = 1.0
        
        _EmissionMap("Emission", 2D) = "white" {}
        [HDR] _EmissionColor("Color", Color) = (1.0, 1.0, 1.0, 1.0)

        _RimColor("Color", Color) = (1.0, 1.0, 1.0, 1.0)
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
            #pragma shader_feature_local _SPECULAR_BP _SPECULAR_KK
            #pragma shader_feature_local _SPECULAR_ON
            #pragma shader_feature_local _NORMALMAP
            #pragma shader_feature_local _RIM

            // urp keywords
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile _ EVALUATE_SH_MIXED EVALUATE_SH_VERTEX
            #pragma multi_compile _ _FORWARD_PLUS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_BLENDING
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_BOX_PROJECTION
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_ATLAS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile_fragment _ _SCREEN_SPACE_IRRADIANCE
            #pragma multi_compile_fragment _ _DBUFFER_MRT1 _DBUFFER_MRT2 _DBUFFER_MRT3
            #pragma multi_compile_fragment _ _LIGHT_COOKIES
            #pragma multi_compile _ _LIGHT_LAYERS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #include_with_pragmas "Packages/com.unity.render-pipelines.core/ShaderLibrary/FoveatedRenderingKeywords.hlsl"
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/RenderingLayers.hlsl"

            // unity defined keywords
            #pragma multi_compile _ LIGHTMAP_SHADOW_MIXING
            #pragma multi_compile _ SHADOWS_SHADOWMASK
            #pragma multi_compile _ DIRLIGHTMAP_COMBINED
            #pragma multi_compile _ LIGHTMAP_ON
            #pragma multi_compile_fragment _ LIGHTMAP_BICUBIC_SAMPLING
            #pragma multi_compile_fragment _ REFLECTION_PROBE_ROTATION
            #pragma multi_compile _ DYNAMICLIGHTMAP_ON
            #pragma multi_compile _ USE_LEGACY_LIGHTMAPS
            #pragma multi_compile _ LOD_FADE_CROSSFADE
            #pragma multi_compile_fragment _ DEBUG_DISPLAY
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/ProbeVolumeVariants.hlsl"

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                float3 normalOS : NORMAL;
                float4 tangentOS : TANGENT;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float3 tangentWS : TEXCOORD2;
                float3 bitangentWS : TEXCOORD3;
                float3 positionWS : TEXCOORD4;
                float4 positionOS : TEXCOORD5;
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
                half4 _TintColor;
                half4 _ShadowColor;
                half4 _SpecularColor;
                half4 _EmissionColor;
                half4 _RimColor;
                half _BumpScale;
                half _RampThreshold;
                half _RampSmoothing;
                half _BandsCount;
                half _SpecSize;
                half _SpecSmoothing;
                half _RimMin;
                half _RimMax;
                half _HairShiftStrength;
                half _HairSpecExponent;
                half _HairHighlihtSpecExponent;
                half _HairHighlightStrength;
                half _ReceiveShadows;
            CBUFFER_END

            Varyings ToonLitVertex(Attributes IN)
            {
                Varyings OUT;
                VertexPositionInputs posInputs = GetVertexPositionInputs(IN.positionOS.xyz);
                VertexNormalInputs normalInput = GetVertexNormalInputs(IN.normalOS, IN.tangentOS.xyzz);

                OUT.positionHCS = posInputs.positionCS;
                OUT.positionWS = posInputs.positionWS;
                OUT.positionOS = IN.positionOS;

                OUT.normalWS = normalInput.normalWS;
                OUT.tangentWS = normalInput.tangentWS;
                OUT.bitangentWS = normalInput.bitangentWS;
                
                OUT.uv = TRANSFORM_TEX(IN.uv, _BaseMap);

                return OUT;
            }
            
            half ReceivedShadowAttenuation(half attenuation)
            {
                half oneMinus = 1.0 - _ReceiveShadows;
                return oneMinus + attenuation * _ReceiveShadows;
            }

            half3 CalculateShadingModel(float3 mainLightDir, float3 normalWS)
            {
                half shadingInterpolator = (dot(mainLightDir, normalWS) + 1.0) / 2.0;

            #if defined(_SHADING_RAMP)
                shadingInterpolator = smoothstep(_RampThreshold - _RampSmoothing, _RampThreshold + _RampSmoothing, shadingInterpolator);
            #elif defined(_SHADING_CRISP)
                shadingInterpolator = step(_RampThreshold, shadingInterpolator);
            #elif defined(_SHADING_BANDS)
                float remappedSmoothing = _RampSmoothing / 2.0;
                shadingInterpolator = smoothstep(_RampThreshold - remappedSmoothing, _RampThreshold + remappedSmoothing, shadingInterpolator);
                shadingInterpolator = pow(floor(shadingInterpolator * _BandsCount) / _BandsCount, 2.0);
            #elif defined(_SHADING_TEXTURE)
            #endif
                half3 result = saturate(shadingInterpolator + _ShadowColor);
                return result;
            }

            half3 CalculateRimlight(float3 viewDirWS, float3 normalWS)
            {
                half rimVal = 1.0 - saturate(dot(normalWS, viewDirWS));
                rimVal = smoothstep(_RimMin, _RimMax, rimVal) * _RimColor.w;
                return _RimColor.xyz * rimVal;
            }
            
            half Hash11(half p)
            {
                p = frac(p * 0.1031);
                p *= p + 33.33;
                p *= p + p;
                return frac(p);
            }

            half3 CalculateAdditionalLights(Varyings IN, float3 normalWS)
            {
                half3 additionalColor = half3(0.0, 0.0, 0.0);
            #if defined(_ADDITIONAL_LIGHTS)
                InputData inputData = (InputData)0;
                inputData.positionWS = IN.positionWS;
                inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(IN.positionHCS);

                uint pixelLightCount = GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(pixelLightCount)
                    Light light = GetAdditionalLight(lightIndex, IN.positionWS);
                    half ndotl = saturate(dot(normalWS, light.direction) * 0.5 + 0.5);
                    additionalColor += light.color * (light.distanceAttenuation * ndotl * 0.5);
                LIGHT_LOOP_END
            #endif
                return additionalColor;
            }

            half3 CalculateSpecular(float3 normalWS, float3 viewDirWS, float3 mainLightDir, float3 positionOS, half specularMask, float shadowAttenuation)
            {
                half recievedShadowAttenuation = ReceivedShadowAttenuation(shadowAttenuation);
            #if defined(_SPECULAR_BP) // usual Blinn-Phong
                float3 halfDir = normalize(mainLightDir + viewDirWS);
                half NdotH = saturate(dot(normalWS, halfDir));

                float specularIntensity = smoothstep(
                    _SpecSize - _SpecSmoothing, 
                    _SpecSize + _SpecSmoothing, 
                    NdotH
                );

                return specularIntensity * _SpecularColor.xyz * recievedShadowAttenuation;
            #elif defined(_SPECULAR_KK) // Kajiya-Kay specular for hairs
                half frequency = 20.0;
                float3 hairFlowDir = float3(0.0, -1.0, 0.0);
                float3 strandDir = normalize(hairFlowDir - normalWS * dot(hairFlowDir, normalWS));
                half angle = atan2(positionOS.x, positionOS.z) * frequency;
                    
                half i = floor(angle);
                half f = frac(angle);
                f = f * f * (3.0 - 2.0 * f);
    
                half noise = lerp(Hash11(i), Hash11(i + 1.0), f);
                half shift = (noise - 0.5) * _HairShiftStrength;
                float3 shiftedTangent = normalize(strandDir + normalWS * shift);

                float3 halfDir = normalize(mainLightDir + viewDirWS);
                half TdotH = dot(shiftedTangent, halfDir);
                half sinTH = sqrt(max(0.0, 1.0 - TdotH * TdotH));
                
                half specMain = pow(sinTH, _HairSpecExponent);
                half specHighlight = pow(sinTH, _HairHighlihtSpecExponent);
                half hairSpecMain = smoothstep(1.0 - _SpecSize - _SpecSmoothing, 1.0 - _SpecSize + _SpecSmoothing, specMain);
                half hairSpecHighlight = smoothstep(1.0 - _SpecSize - _SpecSmoothing, 1.0 - _SpecSize + _SpecSmoothing, specHighlight);

                return (hairSpecMain * _SpecularColor.xyz + hairSpecHighlight * _HairHighlightStrength * recievedShadowAttenuation) * specularMask;
            #endif
                return 0;
            }

            float3 CalculateNormalmap(float3 normalWS, float3 tangentWS, float3 bitangentWS, float2 uv)
            {
                half4 packedNormal = SAMPLE_TEXTURE2D(_BumpMap, sampler_BumpMap, uv);
                half3 normalTS = UnpackNormalScale(packedNormal, _BumpScale);
    
                half3x3 tangentToWorld = half3x3(tangentWS, bitangentWS, normalWS);
                return normalize(TransformTangentToWorld(normalTS, tangentToWorld));
            }

            float3 CalculateLightsAndShadows(Varyings IN, Light mainLight, float3 normalWS)
            {
                half3 directLight = mainLight.color * ReceivedShadowAttenuation(mainLight.shadowAttenuation);
                half3 additionalLights = CalculateAdditionalLights(IN, normalWS);
                half3 ambientLight = SampleSH(normalWS);

                return directLight + ambientLight + additionalLights;
            }

            half4 ToonLitFragment(Varyings IN) : SV_Target
            {
                float4 shadowCoord = TransformWorldToShadowCoord(IN.positionWS);
                Light mainLight = GetMainLight(shadowCoord);
                float3 mainLightDir = mainLight.direction;
                float3 mainLightCol = mainLight.color;
                float3 viewDirWS = GetWorldSpaceNormalizeViewDir(IN.positionWS);
                
                float3 normalWS = normalize(IN.normalWS);
                
            #if defined(_NORMALMAP)
                normalWS = CalculateNormalmap(normalWS, IN.tangentWS, IN.bitangentWS, IN.uv);
            #endif

                half4 albedo = SAMPLE_TEXTURE2D(
                    _BaseMap, 
                    sampler_BaseMap, 
                    IN.uv);

                half specularMask = albedo.w;
                albedo *= _TintColor;

                half3 shading = CalculateShadingModel(
                    mainLightDir, 
                    normalWS);

                half3 lightsAndShadows = CalculateLightsAndShadows(IN, mainLight, normalWS);
                half3 resultColor = albedo * shading * mainLightCol * lightsAndShadows;

            #if defined(_RIM)
                resultColor += CalculateRimlight(viewDirWS, normalWS);
            #endif

            #if defined(_EMISSION)
                resultColor += SAMPLE_TEXTURE2D(_EmissionMap, sampler_EmissionMap, IN.uv).xyz * _EmissionColor;
            #endif

            #if defined(_SPECULAR_ON)
                half3 specular = CalculateSpecular(normalWS, viewDirWS, mainLightDir, IN.positionOS, specularMask, mainLight.shadowAttenuation);
                resultColor += specular;
            #endif

            #if defined(_SCREEN_SPACE_OCCLUSION)
                float ao = 1.0;
                float2 screenUV = GetNormalizedScreenSpaceUV(IN.positionHCS);
                AmbientOcclusionFactor aoFactor = GetScreenSpaceAmbientOcclusion(screenUV);
                ao = aoFactor.indirectAmbientOcclusion;
                resultColor *= ao;
            #endif

                return half4(resultColor, 1.0);
            }
            ENDHLSL
        }

        // urp passes

        Pass
        {
            Name "ShadowCaster"
            Tags
            {
                "LightMode" = "ShadowCaster"
            }

            // -------------------------------------
            // Render State Commands
            ZWrite On
            ZTest LEqual
            ColorMask 0
            Cull[_Cull]

            HLSLPROGRAM
            #pragma target 2.0

            // -------------------------------------
            // Shader Stages
            #pragma vertex ShadowPassVertex
            #pragma fragment ShadowPassFragment

            // -------------------------------------
            // Material Keywords
            #pragma shader_feature_local _ALPHATEST_ON
            #pragma shader_feature_local_fragment _SMOOTHNESS_TEXTURE_ALBEDO_CHANNEL_A

            //--------------------------------------
            // GPU Instancing
            #pragma multi_compile_instancing
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DOTS.hlsl"

            // -------------------------------------
            // Universal Pipeline keywords

            // -------------------------------------
            // Unity defined keywords
            #pragma multi_compile _ LOD_FADE_CROSSFADE

            // This is used during shadow map generation to differentiate between directional and punctual light shadows, as they use different formulas to apply Normal Bias
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW

            // -------------------------------------
            // Includes
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/ShadowCasterPass.hlsl"
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags
            {
                "LightMode" = "DepthOnly"
            }

            // -------------------------------------
            // Render State Commands
            ZWrite On
            ColorMask R
            Cull[_Cull]

            HLSLPROGRAM
            #pragma target 2.0

            // -------------------------------------
            // Shader Stages
            #pragma vertex DepthOnlyVertex
            #pragma fragment DepthOnlyFragment

            // -------------------------------------
            // Material Keywords
            #pragma shader_feature_local _ALPHATEST_ON
            #pragma shader_feature_local_fragment _SMOOTHNESS_TEXTURE_ALBEDO_CHANNEL_A

            // -------------------------------------
            // Unity defined keywords
            #pragma multi_compile _ LOD_FADE_CROSSFADE

            //--------------------------------------
            // GPU Instancing
            #pragma multi_compile_instancing
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DOTS.hlsl"

            // -------------------------------------
            // Includes
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/DepthOnlyPass.hlsl"
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormals"
            Tags
            {
                "LightMode" = "DepthNormals"
            }

            // -------------------------------------
            // Render State Commands
            ZWrite On
            Cull[_Cull]

            HLSLPROGRAM
            #pragma target 2.0

            // -------------------------------------
            // Shader Stages
            #pragma vertex DepthNormalsVertex
            #pragma fragment DepthNormalsFragment

            // -------------------------------------
            // Material Keywords
            #pragma shader_feature_local _NORMALMAP
            #pragma shader_feature_local _PARALLAXMAP
            #pragma shader_feature_local _ _DETAIL_MULX2 _DETAIL_SCALED
            #pragma shader_feature_local _ALPHATEST_ON
            #pragma shader_feature_local_fragment _SMOOTHNESS_TEXTURE_ALBEDO_CHANNEL_A

            // -------------------------------------
            // Unity defined keywords
            #pragma multi_compile _ LOD_FADE_CROSSFADE

            // -------------------------------------
            // Universal Pipeline keywords
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/RenderingLayers.hlsl"

            //--------------------------------------
            // GPU Instancing
            #pragma multi_compile_instancing
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DOTS.hlsl"

            // -------------------------------------
            // Includes
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitDepthNormalsPass.hlsl"
            ENDHLSL
        }
    }

    CustomEditor "ShadersShowreel.ToonLitShaderEditor"
}
