Shader "Custom/UI/Metallic"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}

        _BaseColor ("Base Color", Color) = (0.55, 0.58, 0.65, 1)
        _ShadowColor ("Shadow Color", Color) = (0.15, 0.17, 0.21, 1)
        _HighlightColor ("Highlight Color", Color) = (1, 1, 1, 1)

        _MetallicStrength ("Metallic Strength", Range(0, 1)) = 0.4

        [Enum(Left To Right, 0, Right To Left, 1, Center To Edges, 2, Edges To Center, 3)]
        _GradientDirection ("Gradient Direction", Float) = 0

        _ShinePosition ("Shine Position", Range(0, 1)) = 0.5
        _ShineWidth ("Shine Width", Range(0.01, 0.5)) = 0.2

        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
            "IgnoreProjector" = "True"
            "RenderPipeline" = "UniversalPipeline"
            "CanUseSpriteAtlas" = "True"
        }

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            Name "MetallicUI"

            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float4 _ShadowColor;
                float4 _HighlightColor;

                float _MetallicStrength;
                float _GradientDirection;
                float _ShinePosition;
                float _ShineWidth;
            CBUFFER_END

            Varyings vert(Attributes input)
            {
                Varyings output;

                output.positionHCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                output.color = input.color;

                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float4 tex = SAMPLE_TEXTURE2D(
                    _MainTex,
                    sampler_MainTex,
                    input.uv
                );

                float gradient = 0.0;

                // グラデーション方向
                if (_GradientDirection < 0.5)
                {
                    // 左が明るく、右が暗い
                    gradient = 1.0 - input.uv.x;
                }
                else if (_GradientDirection < 1.5)
                {
                    // 右が明るく、左が暗い
                    gradient = input.uv.x;
                }
                else if (_GradientDirection < 2.5)
                {
                    // 中央が明るく、両端が暗い
                    gradient = 1.0 - abs(input.uv.x * 2.0 - 1.0);
                }
                else
                {
                    // 両端が明るく、中央が暗い
                    gradient = abs(input.uv.x * 2.0 - 1.0);
                }

                gradient = smoothstep(0.0, 1.0, gradient);

                // 金属の基本グラデーション
                float3 metalColor = lerp(
                    _ShadowColor.rgb,
                    _BaseColor.rgb,
                    gradient
                );

                // ハイライト
                float shine = exp(
                    -pow(
                        (input.uv.x - _ShinePosition) / _ShineWidth,
                        2.0
                    ) * 2.0
                );

                metalColor = lerp(
                    metalColor,
                    _HighlightColor.rgb,
                    shine * _MetallicStrength * 0.35
                );

                float4 color = float4(metalColor, _BaseColor.a);

                color *= input.color;
                color *= tex;

                return color;
            }

            ENDHLSL
        }
    }
}