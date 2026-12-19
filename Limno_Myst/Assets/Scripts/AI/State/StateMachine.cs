using System;
using System.Collections.Generic;

public class StateMachine
{
    private Dictionary<StateTypes, IState> states = new Dictionary<StateTypes, IState>();
    private IState currentState;
    public event Action<StateTypes> StateChanged;

    public StateTypes GetCurrentStateType()
    {
        return currentState.Type;
    }
    public void AddState(IState state)
    {
        if (!states.ContainsKey(state.Type))
        {
            states.Add(state.Type, state);
        }
    }
    public void TransitionToState(StateTypes type)
    {
        IState nextState;
        if (!states.TryGetValue(type, out nextState))
        {
            throw new InvalidOperationException("No state has been registered for " + type + ".");
        }

        if (currentState != null && currentState.Type == type)
        {
            return;
        }

        currentState?.Exit();
        currentState = nextState;
        currentState.Enter();
        StateChanged?.Invoke(type);
    }
    public void Update()
    {
        currentState?.Execute();
    }
}
