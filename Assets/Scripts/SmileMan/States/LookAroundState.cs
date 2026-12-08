
public sealed class LookAroundState : SmileManState
{
    private const float LookAroundDuration = 5f;

    private readonly SmileManMovement movement;

    private float timer;

    public LookAroundState(SmileManController controller)
        : base(controller, SmileManStateType.LookingAround)
    {
        movement = controller.Movement;
    }

    public override void Enter()
    {
        timer = 0f;

        movement.StopMovement();
        Controller.AnimationController.SetLookingAround(true);
    }

    public override void Update()
    {
        timer += UnityEngine.Time.deltaTime;

        if (timer >= LookAroundDuration)
        {
            Controller.ChangeState(new PatrolState(Controller));
        }
    }

    public override void Exit()
    {
        Controller.AnimationController.SetLookingAround(false);
    }
}
