
using DG.Tweening.Core.Easing;
using System.Collections;
using UnityEngine;
using Zenject;

public sealed class SmileManCatchController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SmileManAnimationController animationController;
    [SerializeField] private PlayerStateSwitcher playerStateSwitcher;

    [Header("Animation")]
    [SerializeField] private string catchAnimationState = "Catch";
    [SerializeField] private float transitionDuration = 0.15f;

    [Header("Camera")]
    [SerializeField] private CameraController cameraController;
    [SerializeField] private Camera catchCamera;

    [Inject] private ScreenBlurManager screenBlurManager;
    [Inject] private GameManager gameManager;

    private object currentBlocker;
    private Coroutine catchRoutine;

    public bool IsCatching { get; private set; }
    public bool IsFinished { get; private set; }

    public bool BeginCatch(object blocker)
    {
        if (IsCatching || blocker == null)
            return false;

        if (animationController == null ||
            animationController.Animator == null)
        {
            Debug.LogError(
                "SmileManCatchController: Animator не найден!",
                this);
            return false;
        }

        if (playerStateSwitcher == null)
        {
            Debug.LogError(
                "SmileManCatchController: PlayerStateSwitcher не назначен!",
                this);
            return false;
        }

        currentBlocker = blocker;

        IsCatching = true;
        IsFinished = false;

        playerStateSwitcher.DeactivatePlayerControl(
            currentBlocker,
            true
        );

        cameraController.SwitchToCutsceneCamera(catchCamera);

        animationController.SetRunning(false);

        catchRoutine = StartCoroutine(PlayCatchAnimation());

        return true;
    }

    private IEnumerator PlayCatchAnimation()
    {
        Animator animator = animationController.Animator;

        animationController.CrossFade(
            catchAnimationState,
            transitionDuration
        );

        // Ждём перехода в нужное состояние Animator.
        while (!animator.GetCurrentAnimatorStateInfo(0)
                   .IsName(catchAnimationState))
        {
            yield return null;
        }

        yield return new WaitForSeconds(1.5f);
        screenBlurManager.PlayForward();

        // Ждём окончания анимации.
        while (animator.GetCurrentAnimatorStateInfo(0)
                   .IsName(catchAnimationState) &&
               animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
        {
            yield return null;
        }

        IsCatching = false;
        IsFinished = true;
        catchRoutine = null;

        gameManager.StartNextDay();

        Debug.Log("Анимация поимки завершена!", this);
    }

    public void CancelCatch()
    {
        if (catchRoutine != null)
        {
            StopCoroutine(catchRoutine);
            catchRoutine = null;
        }

        if (currentBlocker != null && playerStateSwitcher != null)
        {
            playerStateSwitcher.ActivatePlayerControl(currentBlocker);
        }

        if (cameraController != null)
            cameraController.ReturnToPlayerCamera();

        currentBlocker = null;

        IsCatching = false;
        IsFinished = false;
    }
}
