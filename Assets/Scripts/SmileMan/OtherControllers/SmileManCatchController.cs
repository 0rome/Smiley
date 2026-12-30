
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using Zenject;
using System.Threading;

public sealed class SmileManCatchController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SmileManAnimationController animationController;
    [SerializeField] private PlayerStateSwitcher playerStateSwitcher;

    [Header("Animation")]
    [SerializeField] private string defaultCatchState = "Catch";
    [SerializeField] private float transitionDuration = 0.15f;

    [Header("Camera")]
    [SerializeField] private CameraController cameraController;
    [SerializeField] private Camera catchCamera;

    [Inject] private ScreenBlurManager screenBlurManager;
    [Inject] private GameManager gameManager;
    [Inject] private PlayerHidingState playerHidingState;
    [Inject] private MusicAndJumpscares musicAndJumpscares;

    private object currentBlocker;
    private CancellationTokenSource catchCancellation;
    private bool didSwitchCamera;

    public bool IsCatching { get; private set; }
    public bool IsFinished { get; private set; }

    public bool BeginCatch(
        object blocker,
        string customAnimationState = null,
        bool switchCamera = true,
        bool copyPlayerCameraTransform = false)
    {
        if (IsCatching || blocker == null)
            return false;

        if (animationController == null || animationController.Animator == null)
        {
            Debug.LogError("SmileManCatchController: Animator не найден!", this);
            return false;
        }

        if (playerStateSwitcher == null)
        {
            Debug.LogError("SmileManCatchController: PlayerStateSwitcher не назначен!", this);
            return false;
        }

        currentBlocker = blocker;
        IsCatching = true;
        IsFinished = false;
        didSwitchCamera = switchCamera;

        catchCancellation = new CancellationTokenSource();

        animationController.SetRunning(false);

        string targetState = string.IsNullOrEmpty(customAnimationState)
            ? defaultCatchState
            : customAnimationState;

        musicAndJumpscares.PlayCatchSound();

        CatchAsync(
            targetState,
            copyPlayerCameraTransform,
            catchCancellation.Token
        ).Forget();

        return true;
    }

    private async UniTask CatchAsync(
        string targetState,
        bool copyPlayerCameraTransform,
        CancellationToken cancellationToken)
    {
        try
        {
            // Сначала подготавливаем укрытие.
            // Получаем фактическое укрытие игрока.
            HidebleBase hidingPlace = playerHidingState != null
                ? playerHidingState.CurrentHidingPlace
                : null;

            // Подготавливаем укрытие, если оно поддерживает специальную поимку.
            if (hidingPlace is IHideableCatchHandler handler)
            {
                Debug.Log($"Подготовка укрытия к поимке: {hidingPlace.name}");

                await handler.PrepareForCatchAsync();
            }

            cancellationToken.ThrowIfCancellationRequested();

            // Блокируем игрока после подготовки укрытия.
            playerStateSwitcher.DeactivatePlayerControl(currentBlocker, false);

            // Переключаем камеру.
            if (didSwitchCamera && cameraController != null)
            {
                if (copyPlayerCameraTransform)
                    cameraController.SwitchToCutsceneCameraFromCurrentView(catchCamera);
                else
                    cameraController.SwitchToCutsceneCamera(catchCamera);
            }

            await PlayCatchAnimationAsync(targetState, cancellationToken);

            cancellationToken.ThrowIfCancellationRequested();

            IsCatching = false;
            IsFinished = true;

            if (currentBlocker != null)
            {
                playerStateSwitcher.ActivatePlayerControl(currentBlocker);
                currentBlocker = null;
            }

            gameManager.StartNextDay();

            Debug.Log($"Анимация поимки ({targetState}) завершена!", this);
        }
        catch (System.OperationCanceledException)
        {
            // Поимка отменена.
        }
    }

    private async UniTask PlayCatchAnimationAsync(
    string targetState,
    CancellationToken cancellationToken)
    {
        Animator animator = animationController.Animator;

        animationController.CrossFade(targetState, transitionDuration);

        // 1. Ждём перехода в нужное состояние Animator.
        await UniTask.WaitUntil(
            () => animator.GetCurrentAnimatorStateInfo(0).IsName(targetState),
            cancellationToken: cancellationToken
        );

        // 2. Ждём момента, когда до конца анимации останется <= длительности блюра.
        // Замените screenBlurManager.Duration на ваше свойство/поле длительности.
        float blurDuration = screenBlurManager.Duration;

        await UniTask.WaitUntil(
            () =>
            {
                AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);
                if (!state.IsName(targetState))
                    return true;

                float remainingTime = state.length * (1f - state.normalizedTime);
                return remainingTime <= blurDuration;
            },
            cancellationToken: cancellationToken
        );

        // 3. Запускаем размытие.
        screenBlurManager.PlayForward();

        // 4. Ждём полного окончания анимации.
        await UniTask.WaitUntil(
            () =>
            {
                AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);
                return !state.IsName(targetState) || state.normalizedTime >= 1f;
            },
            cancellationToken: cancellationToken
        );
    }

    public void CancelCatch()
    {
        if (!IsCatching)
            return;

        catchCancellation?.Cancel();

        if (currentBlocker != null && playerStateSwitcher != null)
            playerStateSwitcher.ActivatePlayerControl(currentBlocker);

        if (cameraController != null)
            cameraController.ReturnToPlayerCamera();

        currentBlocker = null;
        IsCatching = false;
        IsFinished = false;
    }

    private void OnDestroy()
    {
        catchCancellation?.Cancel();
        catchCancellation?.Dispose();
        catchCancellation = null;
    }
}
