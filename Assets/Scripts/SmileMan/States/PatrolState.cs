
using UnityEngine;
using UnityEngine.AI;

public sealed class PatrolState : SmileManState
{
    private readonly SmileManMovement movement;
    private readonly Transform[] points;
    private readonly float patrolSpeed;

    private readonly NavMeshPath path = new NavMeshPath();

    public PatrolState(SmileManController controller)
        : base(controller, SmileManStateType.Patrolling)
    {
        movement = controller.Movement;
        points = controller.PatrolPoints;
        patrolSpeed = controller.PatrolSpeed;
    }

    public override void Enter()
    {
        Debug.Log("PatrolState: Enter вызван!");

        if (movement == null)
        {
            Debug.LogError("PatrolState: SmileManMovement не найден!");
            return;
        }

        Debug.Log($"PatrolState: точек патруля = {points?.Length ?? 0}");

        movement.SetSpeed(patrolSpeed);
        Controller.AnimationController.SetLookingAround(false);

        MoveToRandomPoint();
    }

    public override void Update()
    {
        if (Controller.Perception != null && Controller.Perception.CanSeePlayer)
        {
            Controller.ChangeState(new ChasePlayerState(Controller));
            return;
        }

        if (movement == null || movement.IsStopped)
            return;

        if (!movement.HasReachedDestination())
            return;

        // Враг дошёл до точки патруля.
        Controller.ChangeState(new LookAroundState(Controller));
    }

    public void MoveToClosestPoint(Vector3 searchPosition)
    {
        if (points == null || points.Length == 0)
            return;

        Transform closestPoint = null;
        float minDistance = float.MaxValue;

        foreach (Transform point in points)
        {
            if (point == null)
                continue;

            float distance = (point.position - searchPosition).sqrMagnitude;

            if (distance < minDistance)
            {
                minDistance = distance;
                closestPoint = point;
            }
        }

        if (closestPoint == null)
            return;

        movement.SetSpeed(patrolSpeed);
        movement.MoveTo(closestPoint.position);
    }

    private void MoveToRandomPoint()
    {
        if (points == null || points.Length == 0)
        {
            Debug.LogWarning("PatrolState: массив точек патруля пуст!");
            movement.StopMovement();
            return;
        }

        int startIndex = Random.Range(0, points.Length);

        // Сначала ищем точку с полностью доступным путём.
        for (int i = 0; i < points.Length; i++)
        {
            int index = (startIndex + i) % points.Length;
            Transform point = points[index];

            if (point == null)
                continue;

            if (!movement.TryCalculateCompletePath(point.position, path))
                continue;

            movement.SetPath(path);
            return;
        }

        // Если полностью доступных путей нет,
        // оставляем старое поведение с запасной точкой.
        for (int i = 0; i < points.Length; i++)
        {
            int index = Random.Range(0, points.Length);
            Transform point = points[index];

            if (point == null)
                continue;

            movement.MoveTo(point.position);
            return;
        }
        Debug.LogError("PatrolState: не удалось найти ни одной точки!");
        movement.StopMovement();
    }
}
