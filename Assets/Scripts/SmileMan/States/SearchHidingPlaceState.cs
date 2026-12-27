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
        : base(controller, SmileManStateType.SearchingHidingPlace)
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
            Debug.LogWarning($"У укрытия {hidingPlace.name} не назначен EnemySearchPoint!", hidingPlace);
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

        // Если уже идёт поимка игрока — ничего больше не делаем, ждём конца катсцены поимки
        if (Controller.CatchController != null && Controller.CatchController.IsCatching)
            return;

        // Если враг снова увидел игрока (и он ещё не начал обыск) — возобновляем погоню.
        if (!isSearching && perception != null && perception.CanSeePlayer)
        {
            Controller.ChangeState(new ChasePlayerState(Controller));
            return;
        }

        // Этап 1: движение к точке укрытия.
        if (!isSearching)
        {
            if (!movement.HasReachedDestination())
                return;

            movement.StopMovement();

            // Этап 2: точное выравнивание позиции и поворота.
            movement.SnapToPoint(hidingPlace.EnemySearchPoint);
            hidingPlace.SearchByEnemy();

            isSearching = true;
            searchTimer = 0f;

            Debug.Log($"SmileMan занял точную позицию у укрытия: {hidingPlace.name}");

            // Этап 3: ПРОВЕРКА — ИГРОК ВНУТРИ ИЛИ НЕТ?
            if (hidingPlace.PlayerInside)
            {
                if (Controller.CatchController != null)
                {
                    ////////////////////////////////////// ВЫЗОВ ПОИМКИ В УКРЫТИИ
                    Controller.CatchController.BeginCatch(
                        this,
                        hidingPlace.EnemyCatchState,
                        switchCamera: true,
                        copyPlayerCameraTransform: true
                    );
                    ////////////////////////////////////// ВЫЗОВ ПОИМКИ В УКРЫТИИ
                }
                else
                {
                    Debug.LogError("SearchHidingPlaceState: CatchController равен NULL!");
                }
                return;
            }

            // Если укрытие пустое — запускаем обычную анимацию осмотра
            if (!string.IsNullOrEmpty(hidingPlace.EnemySearchTrigger))
            {
                Controller.AnimationController.SetTrigger(hidingPlace.EnemySearchTrigger);
            }
            else
            {
                Debug.LogWarning($"У укрытия {hidingPlace.name} не задан триггер анимации поиска!", hidingPlace);
            }

            return;
        }

        // Этап 4: ждём завершения Timeline (если он используется для пустого обыска).
        if (Controller.CutsceneManager != null && Controller.CutsceneManager.IsPlaying)
        {
            return;
        }

        // Этап 5: продолжаем проверку пустого укрытия после анимации.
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
