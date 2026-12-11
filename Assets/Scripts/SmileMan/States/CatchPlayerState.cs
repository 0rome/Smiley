
using UnityEngine;

public sealed class CatchPlayerState : SmileManState
{
    private readonly SmileManCatchController catchController;

    public CatchPlayerState(SmileManController controller)
        : base(controller, SmileManStateType.Catching)
    {
        catchController = controller.CatchController;
    }

    public override void Enter()
    {
        Controller.Movement?.StopMovement();

        if (catchController == null)
        {
            Debug.LogError(
                "CatchPlayerState: SmileManCatchController не найден!");

            return;
        }

        if (!catchController.BeginCatch(this))
        {
            Debug.LogError("Не удалось начать поимку игрока!");
        }
    }

    public override void Update()
    {
        if (catchController == null)
            return;

        if (catchController.IsFinished)
        {
            // Здесь позже подключим смерть игрока,
            // экран поражения или другую логику.
        }
    }

    public override void Exit()
    {
        // Не вызываем CancelCatch здесь:
        // поимка может завершиться, а блокировка игрока
        // должна сохраниться до отдельного решения.
    }
}
