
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

    private static readonly int BlurID =
        Shader.PropertyToID("_Blur");

    private static readonly int DistortionID =
        Shader.PropertyToID("_Distortion");

    private static readonly int ChromaticID =
        Shader.PropertyToID("_Chromatic");

    private static readonly int GlowID =
        Shader.PropertyToID("_GlowIntensity");

    private static readonly int DarknessID =
        Shader.PropertyToID("_Darkness");

    private void Awake()
    {
        if (screenEffectMaterial == null || customPassVolume == null)
        {
            Debug.LogError(
                "ScreenBlurManager: Не назначен Material или CustomPassVolume!",
                this);

            enabled = false;
            return;
        }

        FindCustomPass();

        if (screenPass == null)
        {
            Debug.LogError(
                $"ScreenBlurManager: Custom Pass '{customPassName}' не найден!",
                this);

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

    public void PlayForward()
    {
        AnimateEffect(1f, duration);
    }

    public void PlayBackward()
    {
        AnimateEffect(0f, duration);
    }

    public void PlayForward(float animationDuration)
    {
        AnimateEffect(1f, animationDuration);
    }

    public void PlayBackward(float animationDuration)
    {
        AnimateEffect(0f, animationDuration);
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

        screenEffectMaterial.SetFloat(BlurID, 0f);
        screenEffectMaterial.SetFloat(DistortionID, 0f);
        screenEffectMaterial.SetFloat(ChromaticID, 0f);
        screenEffectMaterial.SetFloat(GlowID, 0f);
        screenEffectMaterial.SetFloat(DarknessID, 0f);

        SetPassEnabled(false);
    }

    private void AnimateEffect(float target, float animationDuration)
    {
        if (screenEffectMaterial == null || screenPass == null)
            return;

        StopAnimation();

        if (target > 0f)
            SetPassEnabled(true);

        float startBlur = screenEffectMaterial.GetFloat(BlurID);
        float startDistortion = screenEffectMaterial.GetFloat(DistortionID);
        float startChromatic = screenEffectMaterial.GetFloat(ChromaticID);
        float startGlow = screenEffectMaterial.GetFloat(GlowID);
        float startDarkness = screenEffectMaterial.GetFloat(DarknessID);

        float endBlur = targetDistortion * target;
        float endDistortion = targetWaveDistortion * target;
        float endChromatic = targetChromatic * target;
        float endGlow = targetGlow * target;
        float endDarkness = targetDarkness * target;

        float progress = 0f;

        effectTween = DOTween.To(
            () => progress,
            value =>
            {
                progress = value;

                screenEffectMaterial.SetFloat(
                    BlurID, Mathf.Lerp(startBlur, endBlur, value));

                screenEffectMaterial.SetFloat(
                    DistortionID, Mathf.Lerp(startDistortion, endDistortion, value));

                screenEffectMaterial.SetFloat(
                    ChromaticID, Mathf.Lerp(startChromatic, endChromatic, value));

                screenEffectMaterial.SetFloat(
                    GlowID, Mathf.Lerp(startGlow, endGlow, value));

                screenEffectMaterial.SetFloat(
                    DarknessID, Mathf.Lerp(startDarkness, endDarkness, value));
            },
            1f,
            Mathf.Max(0f, animationDuration)
        )
        .SetEase(ease)
        .SetUpdate(true)
        .OnComplete(() =>
        {
            if (target <= 0f)
                SetPassEnabled(false);

            effectTween = null;
        });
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
