using UnityEngine;

public class StateMachine : MonoBehaviour
{
    public IState CurrentState { get; private set; }

    public void SwitchState(IState state)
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
