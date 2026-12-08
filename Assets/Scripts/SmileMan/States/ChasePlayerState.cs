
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

    private bool caughtPlayer;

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
        caughtPlayer = false;

        if (movement == null || perception == null)
        {
            Debug.LogError(
                "ChasePlayerState: не найдены необходимые компоненты!"
            );
            return;
        }

        movement.SetSpeed(3.5f);

        lastSeenPosition = perception.PlayerPosition;
        movement.MoveTo(lastSeenPosition);
    }

    public override void Update()
    {
        if (movement == null || perception == null || caughtPlayer)
            return;

        if (perception.CanSeePlayer)
        {
            lastSeenPosition = perception.PlayerPosition;
            loseSightTimer = LoseSightDelay;

            // Проверка поимки игрока.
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

        // Проверяем, видел ли враг вход игрока в укрытие.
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

        // Если вход в укрытие не был замечен,
        // исследуем последнюю известную позицию.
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

        // Не ловим игрока во время анимации входа в укрытие.
        if (playerHidingState != null &&
            playerHidingState.IsHiding &&
            playerHidingState.CurrentHidingPlace != null &&
            playerHidingState.CurrentHidingPlace.IsPlayerHidingAnimation)
        {
            return false;
        }

        caughtPlayer = true;

        movement.StopMovement();

        Debug.Log("SmileMan поймал игрока!", Controller);

        return true;
    }

    public override void Exit()
    {
        loseSightTimer = 0f;
        caughtPlayer = false;
    }
}
