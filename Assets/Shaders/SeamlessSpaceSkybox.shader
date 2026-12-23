Shader "Cortex/SeamlessSpaceSkybox"
{
    Properties
    {
        _NebulaTex ("Nebula Texture A (Seamless)", 2D) = "black" {}
        _StarTex ("Starfield Texture A (Seamless)", 2D) = "black" {}
        _NebulaTint ("Nebula Tint A", Color) = (0.85, 0.75, 1.0, 1.0)
        _NebulaIntensity ("Nebula Intensity A", Range(0.0, 2.5)) = 0.75
        _StarIntensity ("Starfield Intensity A", Range(0.0, 3.0)) = 1.1

        _NebulaTexB ("Nebula Texture B (Seamless)", 2D) = "black" {}
        _StarTexB ("Starfield Texture B (Seamless)", 2D) = "black" {}
        _NebulaTintB ("Nebula Tint B", Color) = (0.85, 0.95, 1.0, 1.0)
        _NebulaIntensityB ("Nebula Intensity B", Range(0.0, 2.5)) = 0.75
        _StarIntensityB ("Starfield Intensity B", Range(0.0, 3.0)) = 1.1

        _Blend ("Crossfade A -> B", Range(0.0, 1.0)) = 0.0
        _Tiling ("Nebula Tiling", Range(0.5, 4.0)) = 1.5
        _StarTiling ("Star Tiling", Range(1.0, 8.0)) = 3.2
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Background"
            "RenderType" = "Background"
            "PreviewType" = "Skybox"
            "RenderPipeline" = "UniversalPipeline"
        }

        Cull Off
        ZWrite Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 viewDir : TEXCOORD0;
            };

            TEXTURE2D(_NebulaTex);
            SAMPLER(sampler_NebulaTex);
            TEXTURE2D(_StarTex);
            SAMPLER(sampler_StarTex);

            TEXTURE2D(_NebulaTexB);
            SAMPLER(sampler_NebulaTexB);
            TEXTURE2D(_StarTexB);
            SAMPLER(sampler_StarTexB);

            CBUFFER_START(UnityPerMaterial)
                half4 _NebulaTint;
                half _NebulaIntensity;
                half _StarIntensity;
                half4 _NebulaTintB;
                half _NebulaIntensityB;
                half _StarIntensityB;
                half _Blend;
                float _Tiling;
                float _StarTiling;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.viewDir = IN.positionOS.xyz;
                return OUT;
            }

            half3 SampleTriplanar(TEXTURE2D_PARAM(tex, samp), float3 dir, float scale)
            {
                float3 blend = abs(dir);
                blend = pow(blend, 4.0);
                blend /= max(dot(blend, float3(1.0, 1.0, 1.0)), 0.0001);

                half3 cx = SAMPLE_TEXTURE2D(tex, samp, dir.yz * scale * 0.5 + 0.5).rgb;
                half3 cy = SAMPLE_TEXTURE2D(tex, samp, dir.xz * scale * 0.5 + 0.5).rgb;
                half3 cz = SAMPLE_TEXTURE2D(tex, samp, dir.xy * scale * 0.5 + 0.5).rgb;

                return cx * blend.x + cy * blend.y + cz * blend.z;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float3 dir = normalize(IN.viewDir);

                half3 nebA = SampleTriplanar(TEXTURE2D_ARGS(_NebulaTex, sampler_NebulaTex), dir, _Tiling) * _NebulaTint.rgb * _NebulaIntensity;
                half3 starA = SampleTriplanar(TEXTURE2D_ARGS(_StarTex, sampler_StarTex), dir, _StarTiling) * _StarIntensity;
                half3 colA = nebA + starA;

                half3 colB = colA;
                if (_Blend > 0.001h)
                {
                    half3 nebB = SampleTriplanar(TEXTURE2D_ARGS(_NebulaTexB, sampler_NebulaTexB), dir, _Tiling) * _NebulaTintB.rgb * _NebulaIntensityB;
                    half3 starB = SampleTriplanar(TEXTURE2D_ARGS(_StarTexB, sampler_StarTexB), dir, _StarTiling) * _StarIntensityB;
                    colB = nebB + starB;
                }

                return half4(lerp(colA, colB, _Blend), 1.0);
            }
            ENDHLSL
        }
    }
}
