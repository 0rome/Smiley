
Shader "Custom/ScreenBlur"
{
    Properties
    {
        _Blur ("Distortion", Range(0, 1)) = 0
        _Darkness ("Darkness", Range(0, 1)) = 0

        _Distortion ("Wave Distortion", Range(0, 2)) = 1
        _Chromatic ("Chromatic Aberration", Range(0, 2)) = 0.6
        _GlowIntensity ("Glow Intensity", Range(0, 5)) = 1.5
        _GlowThreshold ("Glow Threshold", Range(0, 4)) = 1.0
        _Speed ("Distortion Speed", Range(0, 5)) = 1.2
    }

    SubShader
    {
        Tags { "RenderPipeline" = "HDRenderPipeline" }

        Pass
        {
            Name "HorrorDistortion"

            ZWrite Off
            ZTest Always
            Blend Off
            Cull Off

            HLSLPROGRAM

            #pragma vertex Vert
            #pragma fragment FullScreenPass
            #pragma target 4.5

            #include "Packages/com.unity.render-pipelines.high-definition/Runtime/RenderPipeline/RenderPass/CustomPass/CustomPassCommon.hlsl"

            float _Blur;
            float _Darkness;
            float _Distortion;
            float _Chromatic;
            float _GlowIntensity;
            float _GlowThreshold;
            float _Speed;

            // Билинейная выборка цвета.
            float3 ReadDistortionColor(float2 uv)
            {
                uv = saturate(uv);

                float2 pixelPosition = uv * _ScreenSize.xy - 0.5;
                float2 basePosition = floor(pixelPosition);
                float2 fraction = frac(pixelPosition);

                int2 maxPixel = (int2)_ScreenSize.xy - 1;

                uint2 p00 = (uint2)clamp(
                    (int2)basePosition, int2(0, 0), maxPixel);

                uint2 p10 = (uint2)clamp(
                    (int2)basePosition + int2(1, 0), int2(0, 0), maxPixel);

                uint2 p01 = (uint2)clamp(
                    (int2)basePosition + int2(0, 1), int2(0, 0), maxPixel);

                uint2 p11 = (uint2)clamp(
                    (int2)basePosition + int2(1, 1), int2(0, 0), maxPixel);

                float3 a = CustomPassLoadCameraColor(p00, 0).rgb;
                float3 b = CustomPassLoadCameraColor(p10, 0).rgb;
                float3 c = CustomPassLoadCameraColor(p01, 0).rgb;
                float3 d = CustomPassLoadCameraColor(p11, 0).rgb;

                return lerp(
                    lerp(a, b, fraction.x),
                    lerp(c, d, fraction.x),
                    fraction.y
                );
            }

            float4 FullScreenPass(Varyings varyings) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(varyings);

                float2 uv = varyings.positionCS.xy / _ScreenSize.xy;

                float effect = saturate(_Blur);

                float time = _Time.y * _Speed;

                // Плавное волнообразное искажение.
                
float waveX =
    sin(uv.y * 22.0 + time * 1.3) *
    cos(uv.x * 14.0 - time);

float waveY =
    cos(uv.x * 20.0 - time * 1.1) *
    sin(uv.y * 17.0 + time * 0.9);

float2 distortion = float2(waveX, waveY);

// Было 0.018 — теперь 0.055.
float distortionStrength =
    effect * _Distortion * 0.055;

float2 distortedUV = uv + distortion * distortionStrength;


                // Хроматическая аберрация.
                
float chromaticStrength =
    effect * _Chromatic * 0.012;


                float3 color;

                color.r = ReadDistortionColor(
                    distortedUV + float2(chromaticStrength, 0)).r;

                color.g = ReadDistortionColor(
                    distortedUV).g;

                color.b = ReadDistortionColor(
                    distortedUV - float2(chromaticStrength, 0)).b;

                // Мягкое усиление ярких участков.
                float brightness = max(
                    color.r,
                    max(color.g, color.b)
                );

                float highlight = max(
                    brightness - _GlowThreshold,
                    0.0
                );

                float glow = smoothstep(
                    0.0,
                    1.0,
                    highlight
                );

                color += color * glow *
                    _GlowIntensity * effect * 0.25;

                // Затемнение.
                color *= 1.0 - saturate(_Darkness);

                return float4(color, 1.0);
            }

            ENDHLSL
        }
    }

    Fallback Off
}
