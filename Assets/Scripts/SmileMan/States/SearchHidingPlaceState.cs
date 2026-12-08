
using UnityEngine;

public sealed class SearchHidingPlaceState : SmileManState
{
    private const float SearchDuration = 5f;

    private readonly SmileManMovement movement;
    private readonly SmileManPerception perception;
    private readonly HidebleBase hidingPlace;

    private float searchTimer;
    private bool isSearching;

    public SearchHidingPlaceState(
        SmileManController controller,
        HidebleBase hidingPlace)
        : base(controller, SmileManStateType.Investigating)
    {
        this.hidingPlace = hidingPlace;
        movement = controller.Movement;
        perception = controller.Perception;
    }

    public override void Enter()
    {
        if (movement == null || hidingPlace == null)
        {
            Debug.LogError("SearchHidingPlaceState: отсутствуют необходимые ссылки!");
            ReturnToPatrol();
            return;
        }

        if (hidingPlace.EnemySearchPoint == null)
        {
            Debug.LogWarning(
                $"У укрытия {hidingPlace.name} не назначен EnemySearchPoint!",
                hidingPlace);

            ReturnToPatrol();
            return;
        }

        isSearching = false;
        searchTimer = 0f;

        movement.SetSpeed(2f);
        movement.MoveTo(hidingPlace.EnemySearchPoint.position);

        Debug.Log($"SmileMan направляется проверить: {hidingPlace.name}");
    }

    public override void Update()
    {
        if (movement == null || hidingPlace == null)
            return;

        // Если враг снова увидел игрока — возобновляем погоню.
        if (perception != null && perception.CanSeePlayer)
        {
            Controller.ChangeState(new ChasePlayerState(Controller));
            return;
        }

        if (!isSearching)
        {
            if (!movement.HasReachedDestination())
                return;

            movement.StopMovement();

            hidingPlace.SearchByEnemy();

            isSearching = true;
            searchTimer = 0f;

            Debug.Log($"SmileMan начал проверять: {hidingPlace.name}");

            Controller.AnimationController.SetTrigger("LookUnderBed_1");

            return;
        }

        searchTimer += Time.deltaTime;

        if (searchTimer >= SearchDuration)
            ReturnToPatrol();
    }

    public override void Exit()
    {
        isSearching = false;
    }

    private void ReturnToPatrol()
    {
        Controller.ChangeState(new PatrolState(Controller));
    }
}
