
using UnityEngine;
using Zenject;

public enum SmileManStateType
{
    Patrolling,
    LookingAround,
    ChasingPlayer,
    Investigating,
    SearchingHidingPlace,
    Catching
}

public sealed class SmileManController : MonoBehaviour
{
    [Header("State")]
    public SmileManStateType smileManState;

    [Header("Movement")]
    [SerializeField] private SmileManMovement movement;

    [Header("Other Components")]
    [SerializeField] private CapsuleCollider capsuleCollider;

    [Header("Patrol Settings")]
    [SerializeField] private float patrolSpeed = 1f;
    [SerializeField] private Transform[] patrolPoints;

    [Header("Perception")]
    [SerializeField] private float chaseSpeed = 3f;

    [Header("Perception")]
    [SerializeField] private SmileManPerception perception;

    [Header("Hiding")]
    [SerializeField] private PlayerHidingState playerHidingState;

    [Header("Animation")]
    [SerializeField] private SmileManAnimationController animationController;

    [Header("Catch")]
    [SerializeField] private SmileManCatchController catchController;


    public SmileManStateMachine StateMachine { get; private set; } // State Machine


    public float PatrolSpeed => patrolSpeed;
    public float ChaseSpeed => chaseSpeed;
    public Transform[] PatrolPoints => patrolPoints;
    public SmileManPerception Perception => perception;
    public PlayerHidingState PlayerHidingState => playerHidingState;
    public SmileManMovement Movement => movement;
    public SmileManAnimationController AnimationController => animationController;
    public CutsceneManager CutsceneManager => cutsceneManager;
    public SmileManCatchController CatchController => catchController;


    [Inject] private CutsceneManager cutsceneManager;

    private void Awake()
    {
        if (perception == null)
            perception = GetComponent<SmileManPerception>();

        if (movement == null)
            movement = GetComponent<SmileManMovement>();

        if (animationController == null)
            animationController =
                GetComponent<SmileManAnimationController>();

        if (catchController == null)
            catchController = GetComponent<SmileManCatchController>();

        StateMachine = new SmileManStateMachine();
    }

    private void Update()
    {
        StateMachine?.Update();

        UpdateAnimations();
    }

    private void UpdateAnimations()
    {
        if (animationController == null || movement == null)
            return;

        bool shouldRun =
            smileManState == SmileManStateType.ChasingPlayer ||
            smileManState == SmileManStateType.Investigating ||
            smileManState == SmileManStateType.SearchingHidingPlace;

        animationController.UpdateMovementAnimation(
            shouldRun,
            movement.IsMoving
        );
    }

    public void ChangeState(SmileManState newState)
    {
        if (newState == null)
            return;

        StateMachine.ChangeState(newState);
        smileManState = newState.StateType;
    }

    public void ActivateSmileMan()
    {
        if (capsuleCollider != null)
            capsuleCollider.enabled = true;

        ChangeState(new PatrolState(this));
    }

    public void DeactivateSmileMan()
    {
        StateMachine?.ClearState();

        if (capsuleCollider != null)
            capsuleCollider.enabled = false;

        if (animationController != null)
            animationController.ResetAnimations();

        if (catchController != null)
            catchController.CancelCatch();
    }
    public void ResetSmileMan()
    {
        // Очищаем текущее состояние
        StateMachine?.ClearState();

        // Сбрасываем перемещение
        movement?.StopMovement();

        // Сбрасываем анимации
        animationController?.ResetAnimations();

        // Сбрасываем захват игрока
        catchController?.CancelCatch();

        // Возвращаем коллайдер
        if (capsuleCollider != null)
            capsuleCollider.enabled = true;

        // Возвращаем исходное состояние
        ChangeState(new PatrolState(this));
    }
}
