Shader "Cortex/AccretionDisk"
{
    Properties
    {
        [HDR] _InnerColor ("Inner Hot Color", Color) = (3.8, 2.8, 1.6, 1.0)
        [HDR] _MidColor ("Mid Plasma Color", Color) = (2.8, 0.82, 0.14, 1.0)
        [HDR] _OuterColor ("Outer Dust Color", Color) = (0.58, 0.14, 0.36, 1.0)
        _SwirlSpeed ("Swirl Speed", Range(0.1, 10.0)) = 4.2
        _NoiseScale ("Plasma Detail", Range(2.0, 32.0)) = 15.0
        _DustThickness ("Dust Thickness", Range(0.5, 5.0)) = 3.2
        _Opacity ("Opacity", Range(0.1, 3.0)) = 2.1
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
            Name "AccretionDisk"
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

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

            CBUFFER_START(UnityPerMaterial)
                half4 _InnerColor;
                half4 _MidColor;
                half4 _OuterColor;
                float _SwirlSpeed;
                float _NoiseScale;
                half _DustThickness;
                half _Opacity;
            CBUFFER_END

            float Hash21(float2 p)
            {
                p = frac(p * float2(123.34, 456.21));
                p += dot(p, p + 45.32);
                return frac(p.x * p.y);
            }

            float ValueNoise(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                float a = Hash21(i);
                float b = Hash21(i + float2(1.0, 0.0));
                float c = Hash21(i + float2(0.0, 1.0));
                float d = Hash21(i + float2(1.0, 1.0));
                return lerp(lerp(a, b, f.x), lerp(c, d, f.x), f.y);
            }

            float Fbm(float2 p)
            {
                float v = 0.0;
                float amp = 0.5;
                for (int i = 0; i < 5; i++)
                {
                    v += amp * ValueNoise(p);
                    p *= 2.08;
                    amp *= 0.5;
                }
                return v;
            }

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = IN.uv;
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float r = saturate(IN.uv.x);
                float angle = IN.uv.y * 6.2831853;

                // High-speed Keplerian differential rotation
                float spin = _Time.y * _SwirlSpeed * (2.2 / (0.25 + r));
                float twistedAngle = angle + spin + (1.0 - r) * 8.0;

                float2 circ = float2(cos(twistedAngle), sin(twistedAngle));
                float2 uvA = circ * (r * _NoiseScale * 0.45) + float2(r * _NoiseScale * 0.6, _Time.y * 0.35);
                float2 uvB = circ * (r * _NoiseScale * 0.9) - float2(_Time.y * 0.55, r * _NoiseScale * 0.4);

                float n1 = Fbm(uvA);
                float n2 = Fbm(uvB);
                float streaks = 0.58 + 0.42 * sin(r * 42.0 - _Time.y * 4.5 + n1 * 6.0);

                float dust = saturate((n1 * 0.68 + n2 * 0.55) * streaks * _DustThickness);

                // Connected directly into the Event Horizon (no inner gap!)
                float innerFade = smoothstep(0.0, 0.03, r);
                float outerFade = 1.0 - smoothstep(0.58, 1.0, r);
                float alpha = saturate(innerFade * outerFade * dust * _Opacity);

                half3 col = lerp(_InnerColor.rgb, _MidColor.rgb, smoothstep(0.02, 0.38, r));
                col = lerp(col, _OuterColor.rgb, smoothstep(0.38, 0.92, r));

                float hotCore = (1.0 - smoothstep(0.0, 0.22, r)) * 1.8;
                float darkLanes = lerp(0.40, 1.40, smoothstep(0.22, 0.85, n2));
                col *= (darkLanes + hotCore);

                return half4(col, alpha);
            }
            ENDHLSL
        }
    }
}
