Shader "Custom/DissolveLit"
{
    Properties
    {
        [MainTexture] _BaseMap("Base Map", 2D) = "white" {}
        _NoiseTiling("Noise Tiling", Float) = 1
        _Dissolve("Dissolve", Range(0.0, 1.0)) = 0
        [HDR] _OutlineColor("Outline Color", Color) = (1, 1, 1, 1)
        _DissolveOutlineWidth("Outline Width", Range(0.5, 20.0)) = 2.0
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
            };

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            CBUFFER_START(UnityPerMaterial)
                half4 _OutlineColor;
                float4 _BaseMap_ST;
                half _Dissolve;
                half _NoiseTiling;
                half _DissolveOutlineWidth;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = TRANSFORM_TEX(IN.uv, _BaseMap);

                VertexNormalInputs normalInput = GetVertexNormalInputs(IN.normalOS, IN.tangentOS.xyzz);
                OUT.normalWS = normalInput.normalWS;
                
                return OUT;
            }

            // unity noise generation code
            float2 unity_gradientNoise_dir(float2 p)
            {
                p = p % 289;
                float x = (34 * p.x + 1) * p.x % 289 + p.y;
                x = (34 * x + 1) * x % 289;
                x = frac(x / 41) * 2 - 1;
                return normalize(float2(x - floor(x + 0.5), abs(x) - 0.5));
            }

            float unity_gradientNoise(float2 p)
            {
                float2 ip = floor(p);
                float2 fp = frac(p);
                float d00 = dot(unity_gradientNoise_dir(ip), fp);
                float d01 = dot(unity_gradientNoise_dir(ip + float2(0, 1)), fp - float2(0, 1));
                float d10 = dot(unity_gradientNoise_dir(ip + float2(1, 0)), fp - float2(1, 0));
                float d11 = dot(unity_gradientNoise_dir(ip + float2(1, 1)), fp - float2(1, 1));
                fp = fp * fp * fp * (fp * (fp * 6 - 15) + 10);
                return lerp(lerp(d00, d01, fp.y), lerp(d10, d11, fp.y), fp.x);
            }

            half4 CalculateNoise(half2 uv)
            {
                half4 noise = half4(0.0, 0.0, 0.0, saturate(unity_gradientNoise(uv * _NoiseTiling) + 0.5));
                float fw = max(fwidth((float)noise.w), 0.00001);
                half widthInNoise = (half)(_DissolveOutlineWidth * fw);

                noise.y = lerp(-widthInNoise - 0.1, 1.001, _Dissolve);
                noise.z = noise.w - noise.y;

                float distInPixels = (float)noise.z / fw;
                noise.x = step(distInPixels, _DissolveOutlineWidth);

                return noise;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                Light mainLight = GetMainLight();
                float3 normalWS = normalize(IN.normalWS);
                half4 albedo = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, IN.uv);
                half shadingInterpolator = (dot(mainLight.direction, normalWS) + 1.0) / 2.0;
                half4 shadedAlbedo = albedo * shadingInterpolator;

                half4 noise = CalculateNoise(IN.uv);
                clip(noise.z - 0.0001);

                return lerp(shadedAlbedo, _OutlineColor, noise.x);
            }
            ENDHLSL
        }
    
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
        UsePass "Universal Render Pipeline/Lit/DepthNormals"
    }
}
