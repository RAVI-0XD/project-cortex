Shader "Cortex/BlackHoleLensingHalo"
{
    Properties
    {
        [HDR] _HaloColor ("Lensing Halo Color", Color) = (2.2, 1.1, 0.35, 1.0)
        [HDR] _OuterGlowColor ("Outer Lensing Glow", Color) = (0.95, 0.32, 0.18, 1.0)
        _RingRadius ("Halo Ring Radius", Range(0.2, 0.95)) = 0.62
        _RingWidth ("Halo Ring Width", Range(0.02, 0.4)) = 0.10
        _Intensity ("Intensity", Range(0.1, 5.0)) = 2.4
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
            Name "LensingHalo"
            Blend SrcAlpha One
            ZWrite Off
            Cull Front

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
                half4 _HaloColor;
                half4 _OuterGlowColor;
                half _RingRadius;
                half _RingWidth;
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
                float3 N = normalize(-IN.normalWS);
                float3 V = normalize(IN.viewDirWS);
                float ndotv = saturate(dot(N, V));

                float dist = abs(ndotv - _RingRadius);
                float sharpRing = exp(-(dist * dist) / max(0.0005, _RingWidth * _RingWidth));
                float wideGlow = exp(-(dist * dist) / max(0.002, _RingWidth * _RingWidth * 4.5));
                float edgeFade = smoothstep(0.0, 0.22, ndotv);

                half3 col = _HaloColor.rgb * sharpRing + _OuterGlowColor.rgb * wideGlow * 0.6;
                float alpha = saturate((sharpRing + wideGlow * 0.5) * edgeFade * _Intensity);

                return half4(col * alpha, alpha);
            }
            ENDHLSL
        }
    }
}
