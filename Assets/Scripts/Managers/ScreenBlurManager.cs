
using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

public class ScreenBlurManager : MonoBehaviour
{
    [Header("Material")]
    [SerializeField] private Material screenEffectMaterial;

    [Header("Custom Pass")]
    [SerializeField] private CustomPassVolume customPassVolume;
    [SerializeField] private string customPassName = "HorrorDistortion";

    [Header("Animation")]
    [SerializeField] private float duration = 1.5f;
    [SerializeField] private Ease ease = Ease.InOutSine;

    [Header("Target Values")]
    [Range(0f, 1f)]
    [SerializeField] private float targetDistortion = 0.8f;

    [Range(0f, 2f)]
    [SerializeField] private float targetWaveDistortion = 1.3f;

    [Range(0f, 2f)]
    [SerializeField] private float targetChromatic = 0.7f;

    [Range(0f, 3f)]
    [SerializeField] private float targetGlow = 1.5f;

    [Range(0f, 1f)]
    [SerializeField] private float targetDarkness = 0.2f;

    private Tween effectTween;
    private CustomPass screenPass;

    public float Duration => duration;

    private static readonly int BlurID = Shader.PropertyToID("_Blur");
    private static readonly int DistortionID = Shader.PropertyToID("_Distortion");
    private static readonly int ChromaticID = Shader.PropertyToID("_Chromatic");
    private static readonly int GlowID = Shader.PropertyToID("_GlowIntensity");
    private static readonly int DarknessID = Shader.PropertyToID("_Darkness");

    private void Awake()
    {
        if (screenEffectMaterial == null || customPassVolume == null)
        {
            Debug.LogError("ScreenBlurManager: Не назначен Material или CustomPassVolume!", this);
            enabled = false;
            return;
        }

        FindCustomPass();

        if (screenPass == null)
        {
            Debug.LogError($"ScreenBlurManager: Custom Pass '{customPassName}' не найден!", this);
            enabled = false;
            return;
        }

        ResetEffect();
    }

    private void FindCustomPass()
    {
        foreach (CustomPass pass in customPassVolume.customPasses)
        {
            if (pass.name == customPassName)
            {
                screenPass = pass;
                return;
            }
        }
    }

    public void PlayForward(float animationDuration = -1f)
    {
        AnimateEffect(true, animationDuration < 0f ? duration : animationDuration);
    }

    public void PlayBackward(float animationDuration = -1f)
    {
        AnimateEffect(false, animationDuration < 0f ? duration : animationDuration);
    }

    public void StopAnimation()
    {
        effectTween?.Kill();
        effectTween = null;
    }

    public void ResetEffect()
    {
        StopAnimation();

        if (screenEffectMaterial == null)
            return;

        SetValues(0f);
        SetPassEnabled(false);
    }

    private void AnimateEffect(bool forward, float animationDuration)
    {
        if (screenEffectMaterial == null || screenPass == null)
            return;

        StopAnimation();

        // Включаем Pass перед началом анимации.
        SetPassEnabled(true);

        // Всегда начинаем строго с 0 или 1.
        float start = forward ? 0f : 1f;
        float end = forward ? 1f : 0f;

        SetValues(start);

        float progress = start;

        effectTween = DOTween.To(
            () => progress,
            value =>
            {
                progress = value;
                SetValues(value);
            },
            end,
            Mathf.Max(0f, animationDuration)
        )
        .SetEase(ease)
        .SetUpdate(true)
        .OnComplete(() =>
        {
            SetValues(end);

            if (!forward)
                SetPassEnabled(false);

            effectTween = null;
        });
    }

    private void SetValues(float multiplier)
    {
        screenEffectMaterial.SetFloat(BlurID, targetDistortion * multiplier);
        screenEffectMaterial.SetFloat(DistortionID, targetWaveDistortion * multiplier);
        screenEffectMaterial.SetFloat(ChromaticID, targetChromatic * multiplier);
        screenEffectMaterial.SetFloat(GlowID, targetGlow * multiplier);
        screenEffectMaterial.SetFloat(DarknessID, targetDarkness * multiplier);
    }

    private void SetPassEnabled(bool value)
    {
        if (screenPass != null)
            screenPass.enabled = value;
    }

    private void OnDestroy()
    {
        StopAnimation();
        SetPassEnabled(false);
    }
}
