using UnityEngine;

public abstract class AStateMachine : MonoBehaviour
{
    public IState CurrentState { get; private set; }

    protected void SwitchState(IState state)
    {
        CurrentState?.End();

        CurrentState = state;

        CurrentState.Start();
    }

    private void Update()
    {
        CurrentState?.Update();
    }
}
