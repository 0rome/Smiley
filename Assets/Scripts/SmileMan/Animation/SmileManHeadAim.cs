using UnityEngine;
using UnityEngine.Animations.Rigging;
using Zenject;

public sealed class SmileManHeadAim : MonoBehaviour
{
    [SerializeField] private MultiAimConstraint headMultiAimConstraint;
    [SerializeField] private float transitionSpeed = 2f;

    [Inject] private SmileManController smileManController;

    private void Update()
    {
        if (smileManController == null || headMultiAimConstraint == null)
            return;

        bool shouldAim =
            smileManController.smileManState == SmileManStateType.ChasingPlayer ||
            smileManController.smileManState == SmileManStateType.Catching;

        float targetWeight = shouldAim ? 1f : 0f;

        headMultiAimConstraint.weight = Mathf.MoveTowards(
            headMultiAimConstraint.weight,
            targetWeight,
            transitionSpeed * Time.deltaTime
        );
    }
}