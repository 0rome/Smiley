
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public sealed class SmileManMovement : MonoBehaviour
{
    private NavMeshAgent agent;

    public bool IsMoving =>
        agent != null &&
        agent.enabled &&
        agent.velocity.sqrMagnitude > 0.01f;

    public bool IsStopped =>
        agent == null || !agent.enabled || agent.isStopped;

    public float RemainingDistance =>
        agent != null && agent.enabled
            ? agent.remainingDistance
            : Mathf.Infinity;
     
    public float StoppingDistance =>
        agent != null ? agent.stoppingDistance : 0f;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    public void SetSpeed(float speed)
    {
        if (!CanMove())
            return;

        agent.speed = speed;
    }

    public void MoveTo(Vector3 destination)
    {
        if (!CanMove())
        {
            Debug.LogError(
                $"SmileManMovement: нельзя двигаться! " +
                $"Agent enabled: {agent.enabled}, " +
                $"IsOnNavMesh: {agent.isOnNavMesh}",
                this);

            return;
        }

        agent.isStopped = false;
        bool result = agent.SetDestination(destination);

        Debug.Log($"MoveTo: {destination}, результат: {result}", this);
    }

    public void StopMovement()
    {
        if (!CanMove())
            return;

        agent.isStopped = true;
        agent.velocity = Vector3.zero;
    }

    public void ResumeMovement()
    {
        if (!CanMove())
            return;

        agent.isStopped = false;
    }
    public void SnapToPoint(Transform target)
    {
        if (target == null)
            return;

        agent.ResetPath();
        agent.Warp(target.position);

        transform.SetPositionAndRotation(
            target.position,
            target.rotation
        );
    }
    public void ResetPath()
    {
        if (!CanMove())
            return;

        agent.ResetPath();
    }

    public bool HasReachedDestination()
    {
        if (!CanMove() || agent.pathPending)
            return false;

        if (agent.pathStatus != NavMeshPathStatus.PathComplete)
            return false;

        return agent.remainingDistance <= agent.stoppingDistance &&
               agent.velocity.sqrMagnitude <= 0.01f;
    }

    public bool TryCalculateCompletePath(
        Vector3 destination,
        NavMeshPath path)
    {
        if (!CanMove() || path == null)
            return false;

        return agent.CalculatePath(destination, path) &&
               path.status == NavMeshPathStatus.PathComplete;
    }

    public void SetPath(NavMeshPath path)
    {
        if (!CanMove() || path == null)
            return;

        agent.isStopped = false;
        agent.SetPath(path);
    }

    private bool CanMove()
    {
        return agent != null &&
               agent.enabled &&
               agent.isOnNavMesh;
    }
}
