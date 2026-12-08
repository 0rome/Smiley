
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using Zenject;

public class HidingBed : HidebleBase
{
    [Header("Animation")]
    [SerializeField] private float hideDuration = 1f;
    [SerializeField] private float exitDuration = 0.8f;
    [SerializeField] private Ease hideEase = Ease.InOutSine;
    [SerializeField] private Ease exitEase = Ease.InOutSine;

    [Header("References")]
    [SerializeField] private Transform entryPoint;
    [SerializeField] private Transform hidePoint;

    [Inject] private PlayerStateSwitcher playerStateSwitcher;
    [Inject] private ScreenClueManager screenClueManager;

    private Transform playerTransform;

    private Vector3 playerPreviousPosition;
    private Quaternion playerPreviousRotation;

    private void Start()
    {
        playerTransform = playerStateSwitcher.transform;
    }

    public override void HidePlayer()
    {
        if (isAnimating)
            return;

        if (!PlayerInside)
            Hide().Forget();
        else
            Exit().Forget();
    }

    private async UniTask Hide()
    {
        isAnimating = true;

        IsPlayerHidingAnimation = true;

        NotifyPlayerEntered();

        MakeHideSound();

        playerPreviousPosition = playerTransform.position;
        playerPreviousRotation = playerTransform.rotation;

        playerStateSwitcher.DeactivatePlayerControl(this, true);

        Sequence sequence = DOTween.Sequence();

        // Этап 1: перемещаем игрока к входу под кровать
        sequence.Append(
            playerTransform.DOMove(
                entryPoint.position,
                hideDuration * 0.5f
            ).SetEase(hideEase)
        );

        // Этап 2: перемещаем игрока в конечную точку
        sequence.Append(
            playerTransform.DOMove(
                hidePoint.position,
                hideDuration * 0.5f
            ).SetEase(hideEase)
        );

        sequence.Join(
            playerTransform.DORotateQuaternion(
                hidePoint.rotation,
                hideDuration
            ).SetEase(hideEase)
        );

        await sequence.AsyncWaitForCompletion();

        PlayerInside = true;

        IsPlayerHidingAnimation = false;
        PlayerInside = true;

        screenClueManager.ShowClue("Press Space to exit");

        isAnimating = false;
    }

    private async UniTask Exit()
    {
        isAnimating = true;

        IsPlayerHidingAnimation = true;

        NotifyPlayerExited();

        MakeHideSound();

        Sequence sequence = DOTween.Sequence();

        // Этап 1: возвращаемся ко входу
        sequence.Append(
            playerTransform.DOMove(
                entryPoint.position,
                exitDuration * 0.5f
            ).SetEase(exitEase)
        );

        // Этап 2: возвращаемся на исходное место
        sequence.Append(
            playerTransform.DOMove(
                playerPreviousPosition,
                exitDuration * 0.5f
            ).SetEase(exitEase)
        );

        sequence.Join(
            playerTransform.DORotateQuaternion(
                playerPreviousRotation,
                exitDuration
            ).SetEase(exitEase)
        );

        await sequence.AsyncWaitForCompletion();

        PlayerInside = false;

        IsPlayerHidingAnimation = false;
        PlayerInside = false;

        playerStateSwitcher.ActivatePlayerControl(this);

        isAnimating = false;
    }
}
