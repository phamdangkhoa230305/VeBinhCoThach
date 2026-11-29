Shader "VeBinhCoThach/Soft Map UI"
{
    Properties
    {
        [PerRendererData] _MainTex ("Map Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _Saturation ("Saturation", Range(0,1)) = .68
        _Contrast ("Contrast", Range(0,1.5)) = .90
        _Brightness ("Brightness", Range(0,2)) = 1.06
        [HideInInspector] _StencilComp ("Stencil Comparison", Float) = 8
        [HideInInspector] _Stencil ("Stencil ID", Float) = 0
        [HideInInspector] _StencilOp ("Stencil Operation", Float) = 0
        [HideInInspector] _StencilWriteMask ("Stencil Write Mask", Float) = 255
        [HideInInspector] _StencilReadMask ("Stencil Read Mask", Float) = 255
        [HideInInspector] _ColorMask ("Color Mask", Float) = 15
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "CanUseSpriteAtlas"="True" }
        Stencil { Ref [_Stencil] Comp [_StencilComp] Pass [_StencilOp] ReadMask [_StencilReadMask] WriteMask [_StencilWriteMask] }
        Cull Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]
        Pass
        {
            HLSLPROGRAM
            #pragma vertex MapVertex
            #pragma fragment MapFragment
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "SoftMapColour.hlsl"
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                float4 _ClipRect;
                half _Saturation, _Contrast, _Brightness;
            CBUFFER_END
            struct Attributes { float3 positionOS:POSITION; float2 uv:TEXCOORD0; half4 color:COLOR; };
            struct Varyings { float4 positionCS:SV_POSITION; float2 uv:TEXCOORD0; half4 color:COLOR; float2 localPosition:TEXCOORD1; };
            Varyings MapVertex(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS);
                output.localPosition = input.positionOS.xy;
                output.uv = input.uv;
                output.color = input.color * _Color;
                return output;
            }
            half4 MapFragment(Varyings input):SV_Target
            {
                half4 colour = SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,input.uv) * input.color;
                colour.rgb = SoftMapColour(colour.rgb,_Saturation,_Contrast,_Brightness);
                #ifdef UNITY_UI_CLIP_RECT
                    float2 clip = step(_ClipRect.xy,input.localPosition) * step(input.localPosition,_ClipRect.zw);
                    colour.a *= clip.x * clip.y;
                #endif
                return colour;
            }
            ENDHLSL
        }
    }
}
