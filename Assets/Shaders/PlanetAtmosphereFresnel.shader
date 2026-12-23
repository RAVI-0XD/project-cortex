Shader "Cortex/PlanetAtmosphereFresnel"
{
    Properties
    {
        [HDR] _AtmosphereColor ("Atmosphere Color", Color) = (0.2, 0.75, 1.0, 1.0)
        _FresnelPower ("Fresnel Power", Range(0.5, 8.0)) = 3.2
        _Intensity ("Intensity", Range(0.1, 4.0)) = 1.6
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Transparent"
            "Queue" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
        }

        Pass
        {
            Name "AtmosphereGlow"
            Blend SrcAlpha One
            ZWrite Off
            Cull Back

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
                float3 viewDirWS : TEXCOORD1;
            };

            CBUFFER_START(UnityPerMaterial)
                half4 _AtmosphereColor;
                half _FresnelPower;
                half _Intensity;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                VertexPositionInputs posInputs = GetVertexPositionInputs(IN.positionOS.xyz);
                OUT.positionHCS = posInputs.positionCS;
                OUT.normalWS = TransformObjectToWorldNormal(IN.normalOS);
                OUT.viewDirWS = GetWorldSpaceNormalizeViewDir(posInputs.positionWS);
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float3 N = normalize(IN.normalWS);
                float3 V = normalize(IN.viewDirWS);
                float ndotv = saturate(dot(N, V));
                float fresnel = pow(1.0 - ndotv, _FresnelPower) * _Intensity;
                // Soften the very outer edge slightly
                fresnel *= smoothstep(0.0, 0.25, ndotv);
                return half4(_AtmosphereColor.rgb * fresnel, saturate(fresnel));
            }
            ENDHLSL
        }
    }
}
