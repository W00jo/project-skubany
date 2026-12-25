Shader "ProjectSkubany/URP/OutlineShell"
{
    Properties
    {
        _OutlineColor ("Outline Color", Color) = (1.0, 0.84, 0.34, 1.0)
        _OutlineWidth ("Outline Width (World)", Range(0.001, 0.08)) = 0.015
        _PulseSpeed ("Pulse Speed", Float) = 3.2
        _PulseAmplitude ("Pulse Amplitude", Range(0.0, 0.4)) = 0.10
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Transparent"
            "Queue" = "Transparent-1"
            "IgnoreProjector" = "True"
        }

        Pass
        {
            Name "OutlineShell"
            Tags { "LightMode" = "UniversalForward" }

            Cull Off
            ZWrite Off
            ZTest LEqual
            Blend SrcAlpha OneMinusSrcAlpha

            Stencil
            {
                Ref 1
                Comp NotEqual
            }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _OutlineColor;
                float _OutlineWidth;
                float _PulseSpeed;
                float _PulseAmplitude;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float3 smoothNormalOS : TEXCOORD3;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;

                float3 chosenNormalOS = dot(input.smoothNormalOS, input.smoothNormalOS) > 0.0001
                    ? input.smoothNormalOS
                    : input.normalOS;

                float3 posWS = TransformObjectToWorld(input.positionOS.xyz);
                float3 normalWS = normalize(TransformObjectToWorldNormal(chosenNormalOS));

                float dist = distance(_WorldSpaceCameraPos, posWS);
                float distanceScale = clamp(dist * 0.45, 0.75, 1.65);
                float pulse = 1.0 + sin(_Time.y * _PulseSpeed) * _PulseAmplitude;

                posWS += normalWS * (_OutlineWidth * distanceScale * pulse);
                output.positionCS = TransformWorldToHClip(posWS);
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                return _OutlineColor;
            }
            ENDHLSL
        }
    }
}
