using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ExamplePlayerIdleState : BaseState<ExamplePlayerState>
{
    private ExamplePlayerStateMachine _sm;

    public ExamplePlayerIdleState(ExamplePlayerStateMachine stateMachine, ExamplePlayerState key) : base(key)
    {
        _sm = stateMachine;
    }

    public override void EnterState()
    {
        _sm.anim.SetBool("IsMoving", false);
        _sm.rb.linearVelocity = Vector3.zero;
    }

    public override void UpdateState()
    {
        
    }
    public override ExamplePlayerState GetNextState()
    {
        if (_sm.MoveInput.magnitude > 0.1f)
        {
            if (Input.GetKey(KeyCode.LeftShift))
                return ExamplePlayerState.Sprint;
            return ExamplePlayerState.Walk;
        }

        if (Input.GetKeyDown(KeyCode.Space) && _sm.IsGrounded)
        {
            return ExamplePlayerState.Jump;
        }

        return StateKey;
    }

    public override void ExitState()
    {
        
    }

    public override void OnTriggerEnter(Collider other)
    {

    }

    public override void OnTriggerStay(Collider other)
    {

    }

    public override void OnTriggerExit(Collider other)
    {

    }

}
