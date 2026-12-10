Shader "CardGame/UI/CardBackFoil"
{
    Properties
    {
        [PerRendererData] _MainTex ("Card back", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _FoilStrength ("Foil intensity", Range(0,1)) = 0.62
        _StencilComp ("Stencil comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil operation", Float) = 0
        _StencilWriteMask ("Stencil write mask", Float) = 255
        _StencilReadMask ("Stencil read mask", Float) = 255
        _ColorMask ("Color mask", Float) = 15
        [Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use alpha clip", Float) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Stencil
        {
            Ref [_Stencil] Comp [_StencilComp] Pass [_StencilOp]
            ReadMask [_StencilReadMask] WriteMask [_StencilWriteMask]
        }
        Cull Off Lighting Off ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #pragma multi_compile_local _ UNITY_UI_ALPHACLIP
            #include "UnityCG.cginc"
            #include "UnityUI.cginc"

            struct Varyings
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
                float2 canvasPosition : TEXCOORD1;
                fixed4 tint : COLOR;
            };

            sampler2D _MainTex;
            fixed4 _Color;
            half _FoilStrength;
            float4 _ClipRect;

            Varyings vert(appdata_full v)
            {
                Varyings o;
                o.position = UnityObjectToClipPos(v.vertex);
                o.uv = v.texcoord.xy;
                o.canvasPosition = v.vertex.xy;
                o.tint = v.color * _Color;
                return o;
            }

            fixed4 frag(Varyings i) : SV_Target
            {
                fixed4 art = tex2D(_MainTex, i.uv);
                half brightness = max(art.r, max(art.g, art.b));
                half foilMask = smoothstep(0.18, 0.70, brightness);
                float diagonal = i.uv.x * 0.85 + i.uv.y * 0.55;
                float wave = abs(frac(diagonal * 1.35 - _Time.y * 0.48) - 0.5);
                half sheen = 1 - smoothstep(0.015, 0.20, wave);
                half3 spectrum = 0.58 + 0.42 * cos(6.28318 *
                    (diagonal * 0.85 - _Time.y * 0.22 + float3(0.0, 0.33, 0.67)));
                half strength = foilMask * sheen * _FoilStrength;
                art.rgb = lerp(art.rgb, spectrum, strength * 0.58) + strength * 0.20;
                art *= i.tint;
                #ifdef UNITY_UI_CLIP_RECT
                art.a *= UnityGet2DClipping(i.canvasPosition, _ClipRect);
                #endif
                #ifdef UNITY_UI_ALPHACLIP
                clip(art.a - 0.001);
                #endif
                return art;
            }
            ENDCG
        }
    }
    Fallback "UI/Default"
}