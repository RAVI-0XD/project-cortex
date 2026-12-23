Shader "Cortex/NMSPlanetAtmosphere"
{
    Properties
    {
        [HDR] _DayColor ("Sunlit Atmosphere Color", Color) = (0.30, 0.90, 1.0, 1.0)
        [HDR] _TwilightColor ("Terminator / Rim Color", Color) = (0.18, 0.42, 0.95, 1.0)
        _FresnelPower ("Rim Sharpness", Range(1.0, 8.0)) = 3.2
        _Intensity ("Intensity", Range(0.2, 4.0)) = 1.9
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
            Name "NMSPlanetAtmosphere"
            Blend SrcAlpha One
            ZWrite Off
            Cull Front

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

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
                half4 _DayColor;
                half4 _TwilightColor;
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
                float3 N = normalize(-IN.normalWS);
                float3 V = normalize(IN.viewDirWS);
                float ndotv = saturate(dot(N, V));

                // Soft atmospheric halo peaking just outside the planet limb
                float rim = pow(saturate(1.0 - ndotv), _FresnelPower) * smoothstep(0.0, 0.32, ndotv);

                Light mainLight = GetMainLight();
                float ndotl = dot(N, mainLight.direction);
                float sunMask = smoothstep(-0.35, 0.55, ndotl);
                float twilight = smoothstep(-0.45, 0.15, ndotl) * (1.0 - smoothstep(0.15, 0.65, ndotl));

                half3 col = _DayColor.rgb * sunMask + _TwilightColor.rgb * (twilight * 0.9 + 0.12);
                float alpha = saturate(rim * _Intensity * (0.25 + 0.75 * sunMask));
                return half4(col * alpha, alpha);
            }
            ENDHLSL
        }
    }
}
