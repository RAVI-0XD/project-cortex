Shader "Cortex/ThrusterJet"
{
    Properties
    {
        [HDR] _CoreColor ("Core Hot Color", Color) = (2.8, 3.2, 4.0, 1.0)
        [HDR] _FlameColor ("Outer Flame Color", Color) = (2.4, 0.72, 0.14, 1.0)
        _Speed ("Scroll Speed", Range(1.0, 25.0)) = 12.0
        _Intensity ("Intensity", Range(0.2, 4.0)) = 1.6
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
            Name "ThrusterJet"
            Blend SrcAlpha One
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float3 viewDirWS : TEXCOORD2;
            };

            CBUFFER_START(UnityPerMaterial)
                half4 _CoreColor;
                half4 _FlameColor;
                float _Speed;
                half _Intensity;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                VertexPositionInputs posInputs = GetVertexPositionInputs(IN.positionOS.xyz);
                OUT.positionHCS = posInputs.positionCS;
                OUT.uv = IN.uv;
                OUT.normalWS = TransformObjectToWorldNormal(IN.normalOS);
                OUT.viewDirWS = GetWorldSpaceNormalizeViewDir(posInputs.positionWS);
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                // uv.y = 0 at nozzle, 1 at tail tip
                float along = saturate(IN.uv.y);

                // Soft Fresnel edge fade so cone sides never look sharp
                float3 N = normalize(IN.normalWS);
                float3 V = normalize(IN.viewDirWS);
                float fresnel = pow(abs(dot(N, V)), 1.4);

                // Shock-diamond plasma pulses scrolling from nozzle to tip
                float pulse = 0.72 + 0.28 * sin(along * 22.0 - _Time.y * _Speed);
                float streak = 0.8 + 0.2 * sin(IN.uv.x * 37.699 + _Time.y * 8.0);

                // Fade cleanly at nozzle and tip
                float nozzleFade = smoothstep(0.0, 0.08, along);
                float tipFade = pow(1.0 - along, 1.8);

                float alpha = saturate(nozzleFade * tipFade * fresnel * pulse * streak * _Intensity);
                half3 col = lerp(_CoreColor.rgb, _FlameColor.rgb, smoothstep(0.05, 0.55, along));

                return half4(col * alpha, alpha);
            }
            ENDHLSL
        }
    }
}
