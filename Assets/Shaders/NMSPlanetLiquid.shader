Shader "Cortex/NMSPlanetLiquid"
{
    Properties
    {
        _DeepColor ("Deep Ocean / Crust Color", Color) = (0.04, 0.25, 0.65, 1.0)
        _ShallowColor ("Shallow / Crest Color", Color) = (0.12, 0.72, 0.85, 1.0)
        [HDR] _EmissionColor ("Molten / Biolum Glow", Color) = (0.0, 0.0, 0.0, 1.0)
        _WaveSpeed ("Wave / Flow Speed", Range(0.05, 2.0)) = 0.35
        _WaveScale ("Wave Scale", Range(2.0, 24.0)) = 9.0
        _Smoothness ("Specular Gloss", Range(0.1, 1.0)) = 0.9
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
            "Queue" = "Geometry"
            "RenderPipeline" = "UniversalPipeline"
        }

        Pass
        {
            Name "NMSPlanetLiquid"
            Tags { "LightMode" = "UniversalForward" }
            Cull Back
            ZWrite On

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
                float3 viewDirWS : TEXCOORD2;
            };

            CBUFFER_START(UnityPerMaterial)
                half4 _DeepColor;
                half4 _ShallowColor;
                half4 _EmissionColor;
                float _WaveSpeed;
                float _WaveScale;
                half _Smoothness;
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

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                VertexPositionInputs posInputs = GetVertexPositionInputs(IN.positionOS.xyz);
                OUT.positionHCS = posInputs.positionCS;
                OUT.dirOS = normalize(IN.positionOS.xyz);
                OUT.normalWS = TransformObjectToWorldNormal(IN.normalOS);
                OUT.viewDirWS = GetWorldSpaceNormalizeViewDir(posInputs.positionWS);
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float t = _Time.y * _WaveSpeed;
                float n1 = Noise3D(IN.dirOS * _WaveScale + float3(t, -t * 0.5, t * 0.7));
                float n2 = Noise3D(IN.dirOS * (_WaveScale * 1.9) - float3(t * 0.8, t, 0.0));
                float wave = saturate(n1 * 0.6 + n2 * 0.4);

                half3 baseCol = lerp(_DeepColor.rgb, _ShallowColor.rgb, wave);

                float3 N = normalize(IN.normalWS);
                float3 V = normalize(IN.viewDirWS);
                Light mainLight = GetMainLight();
                float ndotl = smoothstep(-0.1, 0.85, dot(N, mainLight.direction));

                float3 H = normalize(mainLight.direction + V);
                float spec = pow(saturate(dot(N, H)), lerp(16.0, 96.0, _Smoothness)) * _Smoothness * saturate(dot(N, mainLight.direction));

                float fresnel = pow(1.0 - saturate(dot(N, V)), 3.0) * 0.35;
                half3 emit = _EmissionColor.rgb * smoothstep(0.45, 0.85, wave);

                half3 finalCol = baseCol * mainLight.color * (0.12 + 0.88 * ndotl) + spec * mainLight.color + fresnel * _ShallowColor.rgb + emit;
                return half4(finalCol, 1.0);
            }
            ENDHLSL
        }
    }
}
