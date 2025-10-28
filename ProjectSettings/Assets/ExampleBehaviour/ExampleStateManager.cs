using System.Collections.Generic;
using UnityEngine;
using System;
using Unity.VisualScripting;


public abstract class ExampleStateManager<EState> : MonoBehaviour where EState : Enum
{
    public Dictionary<EState, BaseState<EState>> States = new Dictionary<EState, BaseState<EState>>();

    protected BaseState<EState> CurrentState;

    protected bool IsTransitioningState = false;

    // Start is called before the first frame update
    void Start()
    {
        if (CurrentState!=null)
        {
           CurrentState.EnterState();
        }
    }

    // Update is called once per frame
    protected void Update()
    {
        if (CurrentState == null) 
        {
            return;
        }

        EState nextStateKey = CurrentState.GetNextState();

        if (!IsTransitioningState && nextStateKey.Equals(CurrentState.StateKey))
        {
            CurrentState.UpdateState();
        }else if (!IsTransitioningState)
        {
            TransitionToState(nextStateKey);

        }
    }

    public void TransitionToState(EState stateKey)
    {
        IsTransitioningState = true;
        CurrentState.ExitState();
        CurrentState = States[stateKey]; 
        CurrentState.EnterState();       
        IsTransitioningState = false;     
    }

    private void OnTriggerEnter(Collider other)
    {
        if (CurrentState!=null)
        {
            CurrentState.OnTriggerEnter(other);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (CurrentState != null)
        {
            CurrentState.OnTriggerStay(other);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (CurrentState!=null)
        {
            CurrentState.OnTriggerExit(other);
        }
    }
}
