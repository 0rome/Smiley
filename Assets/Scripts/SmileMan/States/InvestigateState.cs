
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public sealed class InvestigateState : SmileManState
{
    private const float InvestigateSpeed = 2f;
    private const float SearchPauseDuration = 1.5f;
    private const float SearchRadius = 8f;
    private const int MaxSearchPoints = 3;

    private readonly SmileManMovement movement;
    private readonly SmileManPerception perception;

    private readonly Vector3 searchOrigin;
    private readonly Transform[] patrolPoints;

    private readonly HashSet<Transform> visitedPoints = new();
    private readonly NavMeshPath path = new();

    private float pauseTimer;
    private int searchedPoints;

    private bool isWaiting;

    public InvestigateState(
        SmileManController controller,
        Vector3 targetPosition)
        : base(controller, SmileManStateType.Investigating)
    {
        movement = controller.Movement;
        perception = controller.Perception;

        searchOrigin = targetPosition;
        patrolPoints = controller.PatrolPoints;
    }

    public override void Enter()
    {
        if (movement == null)
            return;

        pauseTimer = 0f;
        searchedPoints = 0;
        isWaiting = false;

        visitedPoints.Clear();

        movement.SetSpeed(InvestigateSpeed);
        Controller.AnimationController.SetLookingAround(false);

        Debug.Log("SmileMan: начал расследование", Controller);

        movement.MoveTo(searchOrigin);
    }

    public override void Update()
    {
        if (movement == null)
            return;

        // Если снова увидел игрока — возобновляем погоню.
        if (perception != null && perception.CanSeePlayer)
        {
            Controller.ChangeState(
                new ChasePlayerState(Controller)
            );

            return;
        }

        // Ждём прибытия к текущей точке.
        if (!isWaiting)
        {
            if (!movement.HasReachedDestination())
                return;

            StartWaiting();
            return;
        }

        // Осматриваемся на месте.
        pauseTimer += Time.deltaTime;

        if (pauseTimer < SearchPauseDuration)
            return;

        // Завершили обследование.
        if (searchedPoints >= MaxSearchPoints ||
            !MoveToNextSearchPoint())
        {
            Debug.Log(
                "SmileMan: поиск завершён, возвращаюсь к патрулю",
                Controller
            );

            Controller.ChangeState(
                new PatrolState(Controller)
            );

            return;
        }
    }

    private void StartWaiting()
    {
        movement.StopMovement();

        isWaiting = true;
        pauseTimer = 0f;

        Controller.AnimationController.SetLookingAround(true);
    }

    private bool MoveToNextSearchPoint()
    {
        if (patrolPoints == null || patrolPoints.Length == 0)
            return false;

        Transform closestPoint = null;
        float closestDistance = float.MaxValue;

        foreach (Transform point in patrolPoints)
        {
            if (point == null || visitedPoints.Contains(point))
                continue;

            float distance = Vector3.Distance(
                searchOrigin,
                point.position
            );

            // Не уходим слишком далеко от места потери игрока.
            if (distance > SearchRadius)
                continue;

            if (distance >= closestDistance)
                continue;

            // Проверяем, существует ли полноценный путь.
            if (!movement.TryCalculateCompletePath(
                    point.position, path))
                continue;

            closestDistance = distance;
            closestPoint = point;
        }

        if (closestPoint == null)
            return false;

        visitedPoints.Add(closestPoint);
        searchedPoints++;

        isWaiting = false;
        pauseTimer = 0f;

        Controller.AnimationController.SetLookingAround(false);

        movement.SetPath(path);

        Debug.Log(
            $"SmileMan: проверяю точку {searchedPoints}/{MaxSearchPoints}: " +
            closestPoint.name,
            Controller
        );

        return true;
    }

    public override void Exit()
    {
        pauseTimer = 0f;
        isWaiting = false;

        Controller.AnimationController.SetLookingAround(false);
    }
}
