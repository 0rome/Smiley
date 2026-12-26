
using UnityEngine;

public sealed class ChasePlayerState : SmileManState
{
    private const float LoseSightDelay = 2.5f;
    private const float CatchDistance = 1f;

    private readonly SmileManMovement movement;
    private readonly SmileManPerception perception;
    private readonly PlayerHidingState playerHidingState;

    private float loseSightTimer;
    private Vector3 lastSeenPosition;

    public ChasePlayerState(SmileManController controller)
        : base(controller, SmileManStateType.ChasingPlayer)
    {
        movement = controller.Movement;
        perception = controller.Perception;
        playerHidingState = controller.PlayerHidingState;
    }

    public override void Enter()
    {
        loseSightTimer = LoseSightDelay;

        if (movement == null || perception == null)
        {
            Debug.LogError(
                "ChasePlayerState: не найдены необходимые компоненты!"
            );
            return;
        }

        movement.SetSpeed(Controller.ChaseSpeed);

        lastSeenPosition = perception.PlayerPosition;
        movement.MoveTo(lastSeenPosition);
    }

    public override void Update()
    {
        if (movement == null || perception == null)
            return;

        if (perception.CanSeePlayer)
        {
            lastSeenPosition = perception.PlayerPosition;
            loseSightTimer = LoseSightDelay;

            if (TryCatchPlayer())
                return;

            movement.MoveTo(lastSeenPosition);
            return;
        }

        loseSightTimer -= Time.deltaTime;

        if (loseSightTimer > 0f)
        {
            movement.MoveTo(lastSeenPosition);
            return;
        }

        if (playerHidingState != null &&
            playerHidingState.IsHiding &&
            playerHidingState.WasSeenEntering)
        {
            Controller.ChangeState(
                new SearchHidingPlaceState(
                    Controller,
                    playerHidingState.CurrentHidingPlace
                )
            );

            return;
        }

        Controller.ChangeState(
            new InvestigateState(Controller, lastSeenPosition)
        );
    }

    private bool TryCatchPlayer()
    {
        float distance = Vector3.Distance(
            Controller.transform.position,
            perception.PlayerPosition
        );

        if (distance > CatchDistance)
            return false;

        // Не ловим игрока во время входа в укрытие.
        if (playerHidingState != null &&
            playerHidingState.IsHiding &&
            playerHidingState.CurrentHidingPlace != null &&
            playerHidingState.CurrentHidingPlace.IsPlayerHidingAnimation)
        {
            return false;
        }

        Controller.ChangeState(new CatchPlayerState(Controller));

        return true;
    }
}
