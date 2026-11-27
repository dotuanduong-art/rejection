// Ảnh thấp phân giải của Ps1Camera khi phóng ra màn hình: giảm màu xuống 15-bit (5 bit mỗi kênh)
// có dithering Bayer 4×4 theo từng pixel của ảnh gốc 426×240 (ART_STYLE.md mục 1).
Shader "Rejection/PS1Screen"
{
    Properties
    {
        [PerRendererData] _MainTex ("Texture", 2D) = "white" {}
        _Levels ("Mức mỗi kênh", Float) = 32
        _DitherStrength ("Độ dither", Range(0, 2)) = 1
    }
    SubShader
    {
        Tags { "Queue"="Overlay" "RenderType"="Opaque" "IgnoreProjector"="True" }
        Cull Off ZWrite Off ZTest Always

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            float _Levels, _DitherStrength;

            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; float4 color : COLOR; };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };

            v2f vert(appdata v) { v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.uv = v.uv; return o; }

            static const float bayer[16] = { 0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5 };

            fixed4 frag(v2f i) : SV_Target
            {
                // Project ở linear: giảm màu trong không gian gamma như máy PS1 thật, kẻo vùng tối bị dải màu.
                float3 c = LinearToGammaSpace(tex2D(_MainTex, i.uv).rgb);
                uint2 p = (uint2)floor(i.uv * _MainTex_TexelSize.zw) % 4;
                float d = (bayer[p.y * 4 + p.x] / 16.0 - 0.5) * _DitherStrength;
                float steps = _Levels - 1;
                c = floor(saturate(c) * steps + 0.5 + d) / steps;
                return fixed4(GammaToLinearSpace(saturate(c)), 1);
            }
            ENDCG
        }
    }
}
