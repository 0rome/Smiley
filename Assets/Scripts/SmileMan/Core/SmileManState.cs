 public abstract class SmileManState
{
    protected readonly SmileManController Controller;

    public SmileManStateType StateType { get; }

    protected SmileManState(
        SmileManController controller,
        SmileManStateType stateType)
    {
        Controller = controller;
        StateType = stateType;
    }

    public virtual void Enter() { }

    public virtual void Update() { }

    public virtual void Exit() { }
}

