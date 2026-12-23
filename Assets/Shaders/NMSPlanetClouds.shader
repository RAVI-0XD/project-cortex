Shader "Cortex/NMSPlanetClouds"
{
    Properties
    {
        _CloudColor ("Cloud Color", Color) = (0.95, 0.98, 1.0, 1.0)
        _CloudScale ("Cloud Scale", Range(1.0, 10.0)) = 3.2
        _DriftSpeed ("Drift Speed", Range(0.01, 0.5)) = 0.06
        _Coverage ("Cloud Coverage", Range(0.1, 0.9)) = 0.48
        _Opacity ("Cloud Opacity", Range(0.1, 1.0)) = 0.72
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
            Name "NMSPlanetClouds"
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Back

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
                float3 dirOS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
            };

            CBUFFER_START(UnityPerMaterial)
                half4 _CloudColor;
                float _CloudScale;
                float _DriftSpeed;
                half _Coverage;
                half _Opacity;
            CBUFFER_END

            float Hash31(float3 p)
            {
                p = frac(p * 0.1031);
                p += dot(p, p.yzx + 33.33);
                return frac((p.x + p.y) * p.z);
            }

            float Noise3D(float3 p)
            {
                float3 i = floor(p);
                float3 f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                float n000 = Hash31(i + float3(0,0,0));
                float n100 = Hash31(i + float3(1,0,0));
                float n010 = Hash31(i + float3(0,1,0));
                float n110 = Hash31(i + float3(1,1,0));
                float n001 = Hash31(i + float3(0,0,1));
                float n101 = Hash31(i + float3(1,0,1));
                float n011 = Hash31(i + float3(0,1,1));
                float n111 = Hash31(i + float3(1,1,1));
                return lerp(
                    lerp(lerp(n000, n100, f.x), lerp(n010, n110, f.x), f.y),
                    lerp(lerp(n001, n101, f.x), lerp(n011, n111, f.x), f.y),
                    f.z
                );
            }

            float Fbm3D(float3 p)
            {
                float v = 0.0;
                float a = 0.5;
                for (int i = 0; i < 4; i++)
                {
                    v += a * Noise3D(p);
                    p *= 2.1;
                    a *= 0.5;
                }
                return v;
            }

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                VertexPositionInputs posInputs = GetVertexPositionInputs(IN.positionOS.xyz);
                OUT.positionHCS = posInputs.positionCS;
                OUT.dirOS = normalize(IN.positionOS.xyz);
                OUT.normalWS = TransformObjectToWorldNormal(IN.normalOS);
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float t = _Time.y * _DriftSpeed;
                float3 samplePos = IN.dirOS * _CloudScale + float3(t, t * 0.25, -t * 0.6);
                // Stretch slightly along latitude for realistic planetary weather bands
                samplePos.y *= 1.6;
                float swirl = Fbm3D(samplePos + Fbm3D(samplePos * 1.4) * 0.6);

                float alpha = smoothstep(1.0 - _Coverage, 1.0 - _Coverage + 0.26, swirl) * _Opacity;

                Light mainLight = GetMainLight();
                float ndotl = dot(normalize(IN.normalWS), mainLight.direction);
                float lightFactor = smoothstep(-0.15, 0.65, ndotl);

                half3 col = _CloudColor.rgb * mainLight.color * lerp(0.10, 1.15, lightFactor);
                return half4(col, alpha * lerp(0.35, 1.0, lightFactor));
            }
            ENDHLSL
        }
    }
}
