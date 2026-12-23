Shader "Custom/DissolveLit"
{
    Properties
    {
        [MainTexture] _BaseMap("Base Map", 2D) = "white" {}
        [HDR] _TintColor("Tint Color", Color) = (1, 1, 1, 1)
        [NoScaleOffset] _NoiseMap("Noise Map", 2D) = "white" {}
        _NoiseTiling("Noise Tiling", Float) = 1
        _Dissolve("Dissolve", Range(0.0, 1.0)) = 0
        [HDR] _OutlineColor("Outline Color", Color) = (1, 1, 1, 1)
        _DissolveOutlineWidth("Outline Width", Range(0.5, 100.0)) = 2.0
        [Enum(Default, 0, Height, 1)] _DissolveMode ("Dissolve Mode", Float) = 0.0
        _MinHeight("Min Height", Float) = -0.5
        _MaxHeight("Max Height", Float) = 0.5
        _HeightDissolveSmooth("Smoothing", Range(0.0, 1.0)) = 0.75
    }

    SubShader
    {
        Tags { "Queue"="AlphaTest" "RenderType"="TransparentCutout" "RenderPipeline" = "UniversalPipeline" }
        
        Pass
        {
            ZWrite On
            Cull Off

            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #pragma shader_feature_local _ALPHATEST_ON

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float3 tangentOS : TANGENT;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float3 positionWS : TEXCOORD2;
                float objectHeight : TEXCOORD3;
            };

            #define MODE_DEFAULT 0
            #define MODE_HEIGHT 1

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            TEXTURE2D(_NoiseMap);
            SAMPLER(sampler_NoiseMap);

            CBUFFER_START(UnityPerMaterial)
                half4 _OutlineColor;
                half4 _TintColor;
                float4 _BaseMap_ST;
                float4 _NoiseMap_ST;
                half _Dissolve;
                half _NoiseTiling;
                half _DissolveOutlineWidth;
                float _DissolveMode;
                float _MinHeight;
                float _MaxHeight;
                float _HeightDissolveSmooth;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                
                VertexPositionInputs posInputs = GetVertexPositionInputs(IN.positionOS.xyz);
                OUT.positionHCS = posInputs.positionCS;
                OUT.positionWS = posInputs.positionWS;
                OUT.uv = TRANSFORM_TEX(IN.uv, _BaseMap);

                OUT.objectHeight = TransformObjectToWorld(float3(0.0, 0.0, 0.0)).y;

                VertexNormalInputs normalInput = GetVertexNormalInputs(IN.normalOS, IN.tangentOS.xyzz);
                OUT.normalWS = normalInput.normalWS;
                
                return OUT;
            }

            float InverseLerp(float A, float B, float T)
            {
                return (T - A)/(B - A);
            }

            float2 TriplanarWithMetric(Varyings IN)
            {
                float3 node_UV = IN.positionWS * _NoiseTiling;
                float3 node_Blend = pow(abs(IN.normalWS), 2.0);
                node_Blend /= dot(node_Blend, 1.0);

                float noiseX = SAMPLE_TEXTURE2D(_NoiseMap, sampler_NoiseMap, node_UV.zy).x;
                float noiseY = SAMPLE_TEXTURE2D(_NoiseMap, sampler_NoiseMap, node_UV.xz).x;
                float noiseZ = SAMPLE_TEXTURE2D(_NoiseMap, sampler_NoiseMap, node_UV.xy).x;
                float rawNoise = noiseX * node_Blend.x + noiseY * node_Blend.y + noiseZ * node_Blend.z;

                float fwX = length(fwidth(node_UV.zy));
                float fwY = length(fwidth(node_UV.xz));
                float fwZ = length(fwidth(node_UV.xy));
                float uvPixelSize = fwX * node_Blend.x + fwY * node_Blend.y + fwZ * node_Blend.z;

                return float2(rawNoise, uvPixelSize);
            }

            half4 CalculateNoise(Varyings IN)
            {
                float2 tri = TriplanarWithMetric(IN);
                float rawNoise = tri.x;
                int dissolveMode = (int)round(_DissolveMode);
                if (dissolveMode == MODE_HEIGHT)
                {
                    float yPos = IN.positionWS.y;
                    float minHeight = _MinHeight + IN.objectHeight;
                    float maxHeight = _MaxHeight + IN.objectHeight;
                    float remap = InverseLerp(minHeight, maxHeight, yPos) - 0.5;
                    float step = saturate(1.0 - smoothstep(0.0, _HeightDissolveSmooth, remap + _Dissolve));
                    rawNoise *= step;
                }

                float fw = max(tri.y * 0.35, 0.0001);

                float widthInNoise = _DissolveOutlineWidth * fw;
                float threshold = lerp(-widthInNoise - 0.1, 1.0001, _Dissolve);
                float diff = rawNoise - threshold;

                float distInPixels = diff / fw;
                float outlineMask = 1.0 - smoothstep(_DissolveOutlineWidth - 1.0, _DissolveOutlineWidth, distInPixels);

                return half4(outlineMask, threshold, diff, rawNoise);
            }

            void Clip(half val)
            {
                clip(val - 0.0001);
            }

            half4 frag(Varyings IN, FRONT_FACE_TYPE facing : FRONT_FACE_SEMANTIC) : SV_Target
            {
                half4 albedo = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, IN.uv) * _TintColor;

                clip(albedo.a - 0.9);

                half4 noise = CalculateNoise(IN);
                Clip(noise.z);

                if (!facing)
                {
                    Clip(noise.z);
                    return half4(_OutlineColor.xyz, 1.0);
                }

                Light mainLight = GetMainLight();
                float3 normalWS = normalize(IN.normalWS);
                half shadingInterpolator = (dot(mainLight.direction, normalWS) + 1.0) / 2.0;
                half4 shadedAlbedo = albedo * shadingInterpolator;

                return lerp(shadedAlbedo, _OutlineColor, noise.x);
            }
            ENDHLSL
        }
    
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
        UsePass "Universal Render Pipeline/Lit/DepthNormals"
    }
}
