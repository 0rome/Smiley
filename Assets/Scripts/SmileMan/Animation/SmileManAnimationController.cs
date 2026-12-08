
using UnityEngine;

public sealed class SmileManAnimationController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator animator;

    private const string IsRunningParameter = "isRunning";
    private const string IsLookingAroundParameter = "isLookingAround";

    public Animator Animator => animator;

    private void Awake()
    {
        if (animator == null)
            animator = GetComponentInChildren<Animator>();
    }

    // AUTOMATIC ANIMATIONS

    public void UpdateMovementAnimation(bool shouldRun, bool isMoving)
    {
        if (animator == null)
            return;

        animator.SetBool(IsRunningParameter, shouldRun && isMoving);
    }

    // BOOL

    public void SetRunning(bool value)
    {
        SetBool(IsRunningParameter, value);
    }

    public void SetLookingAround(bool value)
    {
        SetBool(IsLookingAroundParameter, value);
    }

    public void SetBool(string parameter, bool value)
    {
        if (animator != null)
            animator.SetBool(parameter, value);
    }

    // TRIGGERS

    public void SetTrigger(string parameter)
    {
        if (animator != null)
            animator.SetTrigger(parameter);
    }

    public void ResetTrigger(string parameter)
    {
        if (animator != null)
            animator.ResetTrigger(parameter);
    }

    // FLOAT / INTEGER

    public void SetFloat(string parameter, float value)
    {
        if (animator != null)
            animator.SetFloat(parameter, value);
    }

    public void SetInteger(string parameter, int value)
    {
        if (animator != null)
            animator.SetInteger(parameter, value);
    }

    // PLAY

    public void Play(
        string stateName,
        int layer = 0,
        float normalizedTime = 0f)
    {
        if (animator != null)
            animator.Play(stateName, layer, normalizedTime);
    }

    public void CrossFade(
        string stateName,
        float duration = 0.2f,
        int layer = 0)
    {
        if (animator != null)
            animator.CrossFade(stateName, duration, layer);
    }

    // RESET

    public void ResetAnimations()
    {
        if (animator == null)
            return;

        animator.SetBool(IsRunningParameter, false);
        animator.SetBool(IsLookingAroundParameter, false);
    }
}
