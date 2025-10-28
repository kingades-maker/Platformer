// StateManager.cs - FIXES FOR PROTECTION ERRORS INCLUDED
using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class StateManager<EState> : MonoBehaviour where EState : Enum
{
    // FIX: Made public to allow PlayerStateMachine to initialize it
    public Dictionary<EState, BaseState<EState>> States = new Dictionary<EState, BaseState<EState>>();

    protected BaseState<EState> CurrentState;
    protected bool IsTransitioningState = false;

    // Unity's Start method calls the state's Enter method
    void Start()
    {
        if (CurrentState != null)
        {
            CurrentState.EnterState();
        }
    }

    // FIX: Made protected so base.Update() works in PlayerStateMachine
    protected void Update()
    {
        if (CurrentState == null) return;

        EState nextStateKey = CurrentState.GetNextState();

        if (!IsTransitioningState && nextStateKey.Equals(CurrentState.StateKey))
        {
            CurrentState.UpdateState();
        }
        else if (!IsTransitioningState)
        {
            TransitionToState(nextStateKey);
        }
    }

    public void TransitionToState(EState statekey)
    {
        IsTransitioningState = true;
        CurrentState.ExitState();
        CurrentState = States[statekey];
        CurrentState.EnterState();
        IsTransitioningState = false;
    }

    // ... (Trigger methods remain the same)
    private void OnTriggerEnter(Collider other)
    {
        if (CurrentState != null) CurrentState.OnTriggerEnter(other);
    }
    private void OnTriggerStay(Collider other)
    {
        if (CurrentState != null) CurrentState.OnTriggerStay(other);
    }
    private void OnTriggerExit(Collider other)
    {
        if (CurrentState != null) CurrentState.OnTriggerExit(other);
    }
}