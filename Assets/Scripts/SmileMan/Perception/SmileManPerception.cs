
using UnityEngine;
using Zenject;

public sealed class SmileManPerception : MonoBehaviour
{
    [Header("Vision Settings")]
    [SerializeField] private float viewDistance = 12f;
    [SerializeField, Range(0f, 360f)] private float viewAngle = 90f;
    [SerializeField, Range(0f, 180f)] private float maxVerticalAngle = 45f;
    [SerializeField] private float closeRadius = 2.5f;

    [Header("Positions")]
    [SerializeField] private float eyeHeight = 1.5f;
    [SerializeField] private float playerCenterOffset = 1f;

    [Header("Obstacles")]
    [SerializeField] private LayerMask obstacleLayer;

    [Inject] private PlayerController playerController;
    [Inject] private PlayerHidingState playerHidingState;

    public bool CanSeePlayer { get; private set; }
    public bool CanDetectPlayer { get; private set; } = true;

    public Vector3 PlayerPosition =>
        playerController != null
            ? playerController.transform.position
            : transform.position;

    private void Update()
    {
        CanSeePlayer = CheckPlayerInVision();

        if (playerHidingState != null)
            playerHidingState.IsVisibleToEnemy = CanSeePlayer;
    }

    public void SetDetectionEnabled(bool enabled)
    {
        CanDetectPlayer = enabled;

        if (!enabled)
        {
            CanSeePlayer = false;

            if (playerHidingState != null)
                playerHidingState.IsVisibleToEnemy = false;
        }
    }

    private bool CheckPlayerInVision()
    {
        if (!CanDetectPlayer)
            return false;

        if (playerController == null ||
            !playerController.gameObject.activeInHierarchy)
        {
            return false;
        }

        Vector3 eyePosition =
            transform.position + Vector3.up * eyeHeight;

        Vector3 targetPosition =
            playerController.transform.position +
            Vector3.up * playerCenterOffset;

        Vector3 direction = targetPosition - eyePosition;
        float distance = direction.magnitude;

        if (distance <= 0.001f)
            return true;

        // Игрок находится непосредственно рядом с врагом.
        bool isClose = distance <= closeRadius;

        // За пределами ближнего радиуса действует обычная дальность.
        if (!isClose && distance > viewDistance)
            return false;

        direction.Normalize();

        // Конус обзора применяется только на дальней дистанции.
        if (!isClose && !IsInViewCone(direction))
            return false;

        // Препятствия блокируют обнаружение и вблизи, и издалека.
        return !Physics.Raycast(
            eyePosition,
            direction,
            distance,
            obstacleLayer
        );
    }

    private bool IsInViewCone(Vector3 direction)
    {
        Vector3 forwardXZ =
            Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;

        Vector3 directionXZ =
            Vector3.ProjectOnPlane(direction, Vector3.up).normalized;

        float horizontalAngle =
            Vector3.Angle(forwardXZ, directionXZ);

        Vector3 targetYZ =
            Vector3.ProjectOnPlane(direction, transform.right).normalized;

        float verticalAngle =
            Vector3.Angle(transform.forward, targetYZ);

        return horizontalAngle <= viewAngle / 2f &&
               verticalAngle <= maxVerticalAngle;
    }
}
