using UnityEngine;
using Zenject;
using Cysharp.Threading.Tasks;

public class PlayerAnimation : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private HeadMotionController headMotionController;

    [Inject] private PlayerStateSwitcher stateSwitcher;

    private void Awake()
    {
        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (animator == null)
            Debug.LogError("Player Animator not found!", this);
    }
    public void PlayerWakeUo()
    {
        PlayAnimationAsync("WakeUp").Forget();
    }
    private async UniTask PlayAnimationAsync(
        string stateName,
        bool blockPlayerControl = true)
    {
        if (animator == null)
            return;

        animator.enabled = true;
        headMotionController.enabled = false;

        if (blockPlayerControl)
            stateSwitcher.DeactivatePlayerControl(this);

        animator.Play(stateName, 0, 0f);

        await UniTask.WaitUntil(
            () => animator.GetCurrentAnimatorStateInfo(0).IsName(stateName),
            cancellationToken: destroyCancellationToken
        );

        await UniTask.WaitUntil(
            () => animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f,
            cancellationToken: destroyCancellationToken
        );

        animator.enabled = false;
        headMotionController.enabled = true;

        if (blockPlayerControl)
            stateSwitcher.ActivatePlayerControl(this);
    }
}