public sealed class SmileManStateMachine
{
    public SmileManState CurrentState { get; private set; }

    public void ChangeState(SmileManState newState)
    {
        if (newState == null)
            return;

        if (CurrentState == newState)
            return;

        CurrentState?.Exit();

        CurrentState = newState;

        CurrentState.Enter();
    }

    public void Update()
    {
        CurrentState?.Update();
    }

    public void ClearState()
    {
        CurrentState?.Exit();
        CurrentState = null;
    }
}

