
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using Zenject;

public class HidingCloset : HidebleBase, IHideableCatchHandler
{
    [Header("Settings")]
    [SerializeField] private Vector3 doorOpenRotation;
    [SerializeField] private float doorOpenSpeed = 0.5f;
    [SerializeField] private float playerGetInSpeed = 1f;

    [Header("References")]
    [SerializeField] private Transform startAnimationPoint;
    [SerializeField] private Transform hidingPoint;
    [SerializeField] private Transform closetDoorTransform;

    private Transform playerTransform;
    private Vector3 doorClosedRotation;

    private void Start()
    {
        playerTransform = playerStateSwitcher.transform;

        doorClosedRotation = closetDoorTransform.localEulerAngles;
    }

    public async UniTask PrepareForCatchAsync()
    {
        if (isAnimating)
            return;

        Debug.Log("CatchAnimationCloset");
    
        isAnimating = true;
        IsPlayerHidingAnimation = true;

        MakeHideSound();

        await closetDoorTransform
            .DOLocalRotate(doorOpenRotation, doorOpenSpeed)
            .SetEase(Ease.InOutSine)
            .AsyncWaitForCompletion();

        IsPlayerHidingAnimation = false;
        isAnimating = false;
    }

    public override void HidePlayer()
    {
        if (isAnimating)
            return;

        if (PlayerInside)
            GetOut().Forget();
        else
            GetIn().Forget();
    }

    private async UniTask GetIn()
    {
        screenClueManager.ShowClue("Press Space to exit");

        isAnimating = true;

        IsPlayerHidingAnimation = true;

        NotifyPlayerEntered();

        playerStateSwitcher.DeactivatePlayerControl(this, true);

        // Перемещаем игрока к точке входа
        playerTransform.SetPositionAndRotation(
            startAnimationPoint.position,
            startAnimationPoint.rotation
        );

        // Открываем дверь
        MakeHideSound();

        await closetDoorTransform
            .DOLocalRotate(doorOpenRotation, doorOpenSpeed)
            .SetEase(Ease.InOutSine)
            .AsyncWaitForCompletion();

        // Игрок перемещается внутрь и разворачивается
        Sequence sequence = DOTween.Sequence();

        sequence.Append(
            playerTransform.DOMove(
                hidingPoint.position,
                playerGetInSpeed
            ).SetEase(Ease.InOutSine)
        );

        sequence.Join(
            playerTransform.DORotateQuaternion(
                hidingPoint.rotation,
                playerGetInSpeed
            ).SetEase(Ease.InOutSine)
        );

        await sequence.AsyncWaitForCompletion();

        // Закрываем дверь
        MakeHideSound();

        await closetDoorTransform
            .DOLocalRotate(
                doorClosedRotation,
                doorOpenSpeed
            )
            .SetEase(Ease.InOutSine)
            .AsyncWaitForCompletion();

        PlayerInside = true;

        IsPlayerHidingAnimation = false;
        PlayerInside = true;

        isAnimating = false;
    }

    private async UniTask GetOut()
    {
        isAnimating = true;

        IsPlayerHidingAnimation = true;

        NotifyPlayerExited();

        // Открываем дверь
        MakeHideSound();

        await closetDoorTransform
            .DOLocalRotate(doorOpenRotation, doorOpenSpeed)
            .SetEase(Ease.InOutSine)
            .AsyncWaitForCompletion();

        // Возвращаем игрока к точке входа
        Sequence sequence = DOTween.Sequence();

        sequence.Append(
            playerTransform.DOMove(
                startAnimationPoint.position,
                playerGetInSpeed
            ).SetEase(Ease.InOutSine)
        );

        sequence.Join(
            playerTransform.DORotateQuaternion(
                startAnimationPoint.rotation,
                playerGetInSpeed
            ).SetEase(Ease.InOutSine)
        );

        await sequence.AsyncWaitForCompletion();

        // Закрываем дверь
        MakeHideSound();

        await closetDoorTransform
            .DOLocalRotate(
                doorClosedRotation,
                doorOpenSpeed
            )
            .SetEase(Ease.InOutSine)
            .AsyncWaitForCompletion();

        PlayerInside = false;

        IsPlayerHidingAnimation = false;
        PlayerInside = false;

        playerStateSwitcher.ActivatePlayerControl(this);

        isAnimating = false;
    }
}
