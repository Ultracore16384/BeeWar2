Shader "Custom/BlockFade"
{
    Properties
    {
        [MainColor] _BaseColor("Base Color", Color) = (1, 1, 1, 1)
        [MainTexture] _BaseMap("Base Map", 2D) = "white" {}
        _From("From", Vector) = (0, 0, 0, 0)
        _Radius("Radius", Float) = 1
        _Pixelisation("Pixelisation", Float) = 1
        _Color("FilledColor", Color) = (0, 0, 0, 1)
    }

    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            ZTest Always

            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                float4 _BaseMap_ST;
                float4 _From;
                float  _Radius;
                float  _Pixelisation;
                half4  _Color;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = TRANSFORM_TEX(IN.uv, _BaseMap);
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float rangeX = floor((_From.x - IN.uv.x) / _Pixelisation) * _Pixelisation;
                float rangeY = floor((_From.y - IN.uv.y) / _Pixelisation) * _Pixelisation;
                float dist = sqrt((rangeX * rangeX) + (rangeY * rangeY));
                float pixelDist = floor(dist / _Pixelisation) * _Pixelisation;

                return (dist < _Radius) ? _Color : half4(0, 0, 0, 0);
            }
            ENDHLSL
        }
    }
}
