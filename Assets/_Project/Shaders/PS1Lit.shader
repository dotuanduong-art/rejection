// Look PS1 theo ART_STYLE.md: texture lọc point (do import), rung đỉnh theo lưới 426×240,
// ánh sáng Lambert không bóng loáng, sương tuyến tính (RenderSettings). Thay cho URP Lit trên mọi đồ dựng bằng code.
// Rung đỉnh chỉ bật khi Ps1Camera đặt _PS1SnapRes (bàn bài giữ nét để đọc chữ).
Shader "Rejection/PS1Lit"
{
    Properties
    {
        [MainTexture] _BaseMap ("Texture", 2D) = "white" {}
        [MainColor] _BaseColor ("Color", Color) = (1,1,1,1)
        _Smoothness ("Smoothness (không dùng)", Range(0,1)) = 0
        _Emission ("Tự phát sáng (đồng hồ, màn hình)", Range(0,1)) = 0
        _Unlit ("Không nhận sáng, sương về đen (luồng đèn cộng sáng)", Float) = 0
        [HideInInspector] _SrcBlend ("", Float) = 1
        [HideInInspector] _DstBlend ("", Float) = 0
        [HideInInspector] _ZWrite ("", Float) = 1
        [HideInInspector] _Cull ("", Float) = 2
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }
            Blend [_SrcBlend] [_DstBlend]
            ZWrite [_ZWrite]
            Cull [_Cull]

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fog

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                half4 _BaseColor;
                half _Smoothness;
                half _Emission;
                half _Unlit;
            CBUFFER_END
            float4 _PS1SnapRes;   // xy = lưới snap (vd 213, 120 = nửa 426×240); 0 = tắt

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; float2 uv : TEXCOORD0; };
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
                half3 normalWS : TEXCOORD2;
                half fog : TEXCOORD3;
            };

            Varyings vert(Attributes v)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
                float4 cs = TransformWorldToHClip(o.positionWS);
                if (_PS1SnapRes.x > 0 && cs.w > 0)
                {
                    cs.xy = round(cs.xy / cs.w * _PS1SnapRes.xy) / _PS1SnapRes.xy * cs.w;
                }
                o.positionCS = cs;
                o.normalWS = TransformObjectToWorldNormal(v.normalOS);
                o.uv = TRANSFORM_TEX(v.uv, _BaseMap);
                o.fog = ComputeFogFactor(cs.z);
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                half4 albedo = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv) * _BaseColor;
                half3 n = normalize(i.normalWS);
                half3 light = SampleSH(n);

                Light main = GetMainLight(TransformWorldToShadowCoord(i.positionWS));
                light += main.color * main.distanceAttenuation * main.shadowAttenuation * saturate(dot(n, main.direction));

                #if defined(_ADDITIONAL_LIGHTS)
                InputData inputData = (InputData)0;
                inputData.positionWS = i.positionWS;
                inputData.normalWS = n;
                inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.positionCS);
                uint count = GetAdditionalLightsCount();
                #if USE_CLUSTER_LIGHT_LOOP
                for (uint li = 0; li < min(URP_FP_DIRECTIONAL_LIGHTS_COUNT, MAX_VISIBLE_LIGHTS); li++)
                {
                    Light l = GetAdditionalLight(li, i.positionWS, half4(1,1,1,1));
                    light += l.color * l.distanceAttenuation * l.shadowAttenuation * saturate(dot(n, l.direction));
                }
                #endif
                LIGHT_LOOP_BEGIN(count)
                    Light l = GetAdditionalLight(lightIndex, i.positionWS, half4(1,1,1,1));
                    light += l.color * l.distanceAttenuation * l.shadowAttenuation * saturate(dot(n, l.direction));
                LIGHT_LOOP_END
                #endif

                half3 col = albedo.rgb * (_Unlit > 0.5 ? _Emission : light + _Emission);
                col = _Unlit > 0.5 ? MixFogColor(col, half3(0, 0, 0), i.fog) : MixFog(col, i.fog);
                return half4(col, 1);
            }
            ENDHLSL
        }

        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
        UsePass "Universal Render Pipeline/Lit/DepthNormals"
    }
    FallBack "Universal Render Pipeline/Lit"
}
