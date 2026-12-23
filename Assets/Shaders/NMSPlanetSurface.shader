Shader "Cortex/NMSPlanetSurface"
{
    Properties
    {
        _LowColor ("Lowland / Basin Color", Color) = (0.12, 0.42, 0.35, 1.0)
        _MidColor ("Plains / Mid Biome Color", Color) = (0.20, 0.72, 0.48, 1.0)
        _HighColor ("Mountain / Ridge Color", Color) = (0.48, 0.42, 0.38, 1.0)
        _PeakColor ("Peak / Snow / Ash Color", Color) = (0.88, 0.94, 0.98, 1.0)
        [HDR] _NightGlowColor ("Night / Vein Glow", Color) = (0.0, 0.0, 0.0, 1.0)
        _PlanetRadius ("Approx Local Radius", Float) = 8.0
        _NoiseScale ("Detail Noise Scale", Range(0.5, 12.0)) = 2.6
        _Smoothness ("Surface Smoothness", Range(0.0, 1.0)) = 0.28
        _AtmoTint ("Horizon Haze Tint", Color) = (0.25, 0.85, 1.0, 1.0)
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
            Name "NMSPlanetSurface"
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
                float3 posOS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float3 viewDirWS : TEXCOORD2;
            };

            CBUFFER_START(UnityPerMaterial)
                half4 _LowColor;
                half4 _MidColor;
                half4 _HighColor;
                half4 _PeakColor;
                half4 _NightGlowColor;
                float _PlanetRadius;
                float _NoiseScale;
                half _Smoothness;
                half4 _AtmoTint;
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

                float nx00 = lerp(n000, n100, f.x);
                float nx10 = lerp(n010, n110, f.x);
                float nx01 = lerp(n001, n101, f.x);
                float nx11 = lerp(n011, n111, f.x);
                return lerp(lerp(nx00, nx10, f.y), lerp(nx01, nx11, f.y), f.z);
            }

            float Fbm3D(float3 p)
            {
                float v = 0.0;
                float a = 0.5;
                for (int i = 0; i < 4; i++)
                {
                    v += a * Noise3D(p);
                    p *= 2.07;
                    a *= 0.5;
                }
                return v;
            }

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                VertexPositionInputs posInputs = GetVertexPositionInputs(IN.positionOS.xyz);
                OUT.positionHCS = posInputs.positionCS;
                OUT.posOS = IN.positionOS.xyz;
                OUT.normalWS = TransformObjectToWorldNormal(IN.normalOS);
                OUT.viewDirWS = GetWorldSpaceNormalizeViewDir(posInputs.positionWS);
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float3 N = normalize(IN.normalWS);
                float3 V = normalize(IN.viewDirWS);
                float3 dirOS = normalize(IN.posOS);

                // Elevation relative to planet base radius + organic 3D biome noise
                float dist = length(IN.posOS);
                float elev = saturate((dist - (_PlanetRadius * 0.96)) / (_PlanetRadius * 0.14));
                float detail = Fbm3D(dirOS * _NoiseScale);
                float micro = Noise3D(dirOS * (_NoiseScale * 6.5));
                float h = saturate(elev * 0.72 + detail * 0.38);

                // Multi-band biome blending
                half3 col = lerp(_LowColor.rgb, _MidColor.rgb, smoothstep(0.18, 0.45, h));
                col = lerp(col, _HighColor.rgb, smoothstep(0.45, 0.72, h));
                col = lerp(col, _PeakColor.rgb, smoothstep(0.72, 0.92, h));
                col *= lerp(0.84, 1.16, micro);

                // Directional Sun lighting
                Light mainLight = GetMainLight();
                float ndotl = dot(N, mainLight.direction);
                float diffuse = smoothstep(-0.12, 0.85, ndotl);

                // Specular highlight on icy/rocky ridges
                float3 H = normalize(mainLight.direction + V);
                float spec = pow(saturate(dot(N, H)), lerp(8.0, 48.0, _Smoothness)) * _Smoothness * 0.35 * saturate(ndotl);

                // Subtle atmospheric horizon haze on sunlit rim
                float fresnel = pow(1.0 - saturate(dot(N, V)), 3.2);
                half3 horizonHaze = _AtmoTint.rgb * fresnel * saturate(ndotl * 0.7 + 0.35) * 0.55;

                // Ambient cosmic fill + optional night-side bioluminescent / magma veins
                half3 ambient = half3(0.06, 0.08, 0.16) * col;
                float veinMask = smoothstep(0.62, 0.78, detail) * (1.0 - saturate(ndotl + 0.2));
                half3 nightGlow = _NightGlowColor.rgb * veinMask;

                half3 finalCol = col * mainLight.color * diffuse + ambient + spec + horizonHaze + nightGlow;
                return half4(finalCol, 1.0);
            }
            ENDHLSL
        }
    }
}
