using System;
using System.Collections.Generic;
using UnityEngine;
    
public class StateMachine
{
    private readonly Dictionary<Type, IGameStates> m_states = new();
    private IGameStates m_currentState;

    public void RegisterState(IGameStates state)
    {
        m_states.Add(state.GetType(), state);
    }

    public void ChangeState<TState>() where TState : IGameStates
    {
        m_currentState?.Exit();
        m_currentState = m_states[typeof(TState)];
        m_currentState.Enter();
    }

    
    
}
