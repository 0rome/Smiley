Shader "FullScreen/BloodBucketPour"
{
    Properties
    {
        [Header(Random and Flow)]
        _Seed ("Random Seed", Float) = 12.34
        _PourProgress ("Pour Progress", Range(0, 1.5)) = 0.0
        _SplashCoverage ("Splash Coverage", Range(0.2, 1.0)) = 0.68
        _DripStretch ("Drip Stretch", Range(0.2, 2.5)) = 1.35

        [Header(Transparency and Color)]
        _Opacity ("Blood Opacity", Range(0.1, 1.0)) = 0.62
        _BrightRed ("Translucent Blood Red", Color) = (0.65, 0.015, 0.015, 1.0)
        _DarkRed ("Thick Clot Red", Color) = (0.18, 0.002, 0.002, 1.0)

        [Header(Glass Optics)]
        _Refraction ("Glass Refraction", Range(0, 0.08)) = 0.028
        _SpecularIntensity ("Wet Specular Intensity", Range(0, 6)) = 3.5
        _SpecularPower ("Wet Gloss Power", Range(16, 256)) = 96.0
    }

    HLSLINCLUDE

    #pragma vertex Vert
    #pragma target 4.5
    #pragma only_renderers d3d11 playstation xboxone xboxseries vulkan metal switch switch2

    #include "Packages/com.unity.render-pipelines.high-definition/Runtime/RenderPipeline/RenderPass/CustomPass/CustomPassCommon.hlsl"

    float _Seed;
    float _PourProgress;
    float _SplashCoverage;
    float _DripStretch;

    float _Opacity;
    float4 _BrightRed;
    float4 _DarkRed;
    float _Refraction;
    float _SpecularIntensity;
    float _SpecularPower;

    float2 Hash22(float2 p)
    {
        p += _Seed * 23.17;
        float3 p3 = frac(float3(p.xyx) * float3(0.1031, 0.1030, 0.0973));
        p3 += dot(p3, p3.yzx + 33.33);
        return frac((p3.xx + p3.yz) * p3.zy);
    }

    float Hash21(float2 p)
    {
        p += _Seed * 19.31;
        float3 p3 = frac(float3(p.xyx) * 0.1031);
        p3 += dot(p3, p3.yzx + 33.33);
        return frac((p3.x + p3.y) * p3.z);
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

    // Органические кляксы и длинные неравномерные струи на стекле (без прямых линий)
    float OrganicSplashesAndStreams(float2 uv, float gridDensity, float radMin, float radMax, float slideAmount)
    {
        float2 p = uv * gridDensity;
        float2 ip = floor(p);
        float2 fp = frac(p);

        // Суммируем поле метаболов, чтобы соседние кляксы плавно сливались друг с другом
        float metaballField = 0.0;

        // Проверяем соседей сверху (до +3 ячеек), чтобы длинные струи тянулись через весь экран
        for (int y = -1; y <= 3; y++)
        {
            for (int x = -1; x <= 1; x++)
            {
                float2 neighbor = float2(x, y);
                float2 cellID = ip + neighbor;
                float2 rnd = Hash22(cellID);
                float rnd2 = Hash21(cellID + 71.4);

                // Случайный пропуск части ячеек для создания пустых просветов чистого стекла
                if (rnd2 > _SplashCoverage)
                    continue;

                float2 origin = neighbor + rnd;
                float baseRadius = lerp(radMin, radMax, rnd.x * rnd.x);

                // Индивидуальная скорость и длина стекания для каждой отдельной кляксы
                float individualSpeed = lerp(0.25, 1.65, rnd.y);
                float dripLen = slideAmount * _DripStretch * gridDensity * individualSpeed;
                dripLen = min(dripLen, 2.8);

                // Легкое естественное искривление траектории струи вниз
                float2 rel = fp - origin;
                float curve = sin((origin.y - fp.y) * 5.5 + rnd2 * 6.28) * 0.08 * saturate(-rel.y);
                rel.x += curve;

                // Проекция на вертикальный путь стекания [0, -dripLen]
                float clampedY = clamp(rel.y, -dripLen, 0.0);
                float tAlong = saturate(-clampedY / max(dripLen, 0.001));

                // Форма струи: широкая в месте удара, сужается в середине и собирается в тяжелую каплю на конце
                float widthProfile = lerp(1.0, 0.32, smoothstep(0.0, 0.55, tAlong));
                widthProfile += smoothstep(0.65, 1.0, tAlong) * 0.42;

                // По мере стекания верхняя часть кляксы истончается быстрее, чем нижняя капля
                float thicknessFade = lerp(1.0 - saturate(slideAmount * 0.55), 1.15, tAlong);

                float currentRad = baseRadius * widthProfile;
                float dist = length(float2(rel.x, rel.y - clampedY));

                // Мягкое ядро метабола
                float influence = saturate(1.0 - dist / max(currentRad, 0.001));
                influence = influence * influence * thicknessFade;

                metaballField += influence;
            }
        }

        return metaballField;
    }

    float EvaluateBloodLayer(float2 screenUV, float aspect)
    {
        if (_PourProgress <= 0.0001 || _PourProgress >= 1.499)
            return 0.0;

        float2 uv = screenUV;
        uv.x *= aspect;

        // Искажаем координаты мягким шумом, чтобы края клякс и струй не были геометрически идеальными
        float2 warp = float2(
            ValueNoise(uv * 3.8) - 0.5,
            ValueNoise(uv * 3.8 + 14.2) - 0.5
        ) * 0.14;

        float2 warpedUV = uv + warp;

        // Плавное появление в самом начале и стекание вниз
        float appear = smoothstep(0.0, 0.08, _PourProgress);
        float slide = max(0.0, _PourProgress - 0.04);

        // 1. Крупные кляксы от ведра + длинные стекающие потоки
        float bigSplashes = OrganicSplashesAndStreams(warpedUV, 2.4, 0.28, 0.72, slide * 0.85);
        
        // 2. Средние брызги и тонкие ручейки между ними
        float midDrips    = OrganicSplashesAndStreams(warpedUV + float2(4.7, 2.3), 4.8, 0.16, 0.45, slide * 1.15);

        // 3. Мелкие статичные капли-брызги вокруг основных потоков
        float fineSpray   = OrganicSplashesAndStreams(uv + warp * 0.5 + 9.1, 9.5, 0.08, 0.24, slide * 0.15);

        // Объединяем слои метаболов
        float field = bigSplashes * 0.95 + midDrips * 0.65 + fineSpray * 0.35;

        // Отсекаем по порогу поверхностного натяжения — получаем четкие органические кляксы с просветами
        float dryThreshold = lerp(0.32, 0.95, smoothstep(0.75, 1.48, _PourProgress));
        float shape = smoothstep(dryThreshold, dryThreshold + 0.12, field) * appear;

        // Возвращаем толщину слоя (от 0 до 1)
        return saturate(shape * (0.5 + field * 0.45));
    }

    float4 FullScreenPass(Varyings varyings) : SV_Target
    {
        UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(varyings);

        if (_PourProgress <= 0.0001 || _PourProgress >= 1.499)
            return float4(0, 0, 0, 0);

        float2 screenUV = varyings.positionCS.xy * _ScreenSize.zw;
        float aspect = _ScreenSize.x * _ScreenSize.w;

        // 1. Толщина слоя крови
        float thickness = EvaluateBloodLayer(screenUV, aspect);
        if (thickness <= 0.001)
            return float4(0, 0, 0, 0);

        // 2. Нормаль поверхности капли (создает объемный бортик по краю каждой кляксы и струи)
        float2 texel = _ScreenSize.zw * 2.0;
        float tRight = EvaluateBloodLayer(screenUV + float2(texel.x, 0), aspect);
        float tUp    = EvaluateBloodLayer(screenUV + float2(0, texel.y), aspect);

        float3 normal = normalize(float3((thickness - tRight) * 7.5, (thickness - tUp) * 7.5, 1.0));

        // 3. Преломление сцены за стеклом
        float edgeCurvature = length(normal.xy);
        float2 refractedUV = clamp(screenUV + normal.xy * _Refraction * (0.2 + edgeCurvature), 0.001, 0.999);
        
        float3 bgColor = float3(0, 0, 0);
        if (_CustomPassInjectionPoint != CUSTOMPASSINJECTIONPOINT_BEFORE_RENDERING)
        {
            bgColor = CustomPassSampleCameraColor(refractedUV, 0);
        }

        // 4. Прозрачность и цвет:
        // Тонкий слой просвечивает фон с ярким красным оттенком;
        // В центре крупных сгустков (thickness -> 1) цвет становится гуще и темнее, но не глухой стеной.
        float clotFactor = saturate(pow(thickness, 1.3));
        float3 bloodTint = lerp(_BrightRed.rgb, _DarkRed.rgb, clotFactor);

        // Пропускание света фона (фильтр красного стекла)
        float3 filteredBg = bgColor * lerp(float3(1.0, 0.22, 0.22), float3(0.18, 0.01, 0.01), clotFactor);
        
        // Смешиваем просвечивающий фон с собственным пигментом крови
        float pigmentMix = saturate(thickness * _Opacity);
        float3 bloodBody = lerp(filteredBg, bloodTint, pigmentMix * 0.72);

        // 5. Мокрые глянцевые блики на выпуклых краях капель и струй
        float3 lightDir1 = normalize(float3(0.35, 0.85, 0.45));
        float3 lightDir2 = normalize(float3(-0.5, 0.45, 0.65));
        float3 viewDir = float3(0, 0, 1);

        float spec1 = pow(saturate(dot(normal, normalize(lightDir1 + viewDir))), _SpecularPower) * _SpecularIntensity;
        float spec2 = pow(saturate(dot(normal, normalize(lightDir2 + viewDir))), _SpecularPower * 0.3) * (_SpecularIntensity * 0.3);

        float wetness = 1.0 - smoothstep(0.95, 1.48, _PourProgress);
        float totalSpec = (spec1 + spec2) * wetness;

        // 6. Плавный край капли
        float alpha = smoothstep(0.01, 0.08, thickness) * _FadeValue;
        float3 finalRGB = lerp(bgColor, bloodBody + totalSpec, alpha);

        return float4(finalRGB, alpha);
    }

    ENDHLSL

    SubShader
    {
        Tags { "RenderPipeline" = "HDRenderPipeline" }
        Pass
        {
            Name "Custom Pass 0"

            ZWrite Off
            ZTest Always
            Blend SrcAlpha OneMinusSrcAlpha
            Cull Off

            HLSLPROGRAM
                #pragma fragment FullScreenPass
            ENDHLSL
        }
    }
    Fallback Off
}
