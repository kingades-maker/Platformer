using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExamplePlayerJumpState : BaseState<ExamplePlayerState>
{
    private ExamplePlayerStateMachine _sm;

    public ExamplePlayerJumpState(ExamplePlayerStateMachine stateMachine, ExamplePlayerState key) : base(key)
    {
        _sm = stateMachine;
    }

    public override void EnterState()
    {
        _sm.rb.linearVelocity = new Vector3(_sm.rb.linearVelocity.x, 0, _sm.rb.linearVelocity.z);
        _sm.rb.AddForce(Vector3.up * _sm.JumpForce, ForceMode.Impulse);
        _sm.IsGrounded = false;
        _sm.anim.SetTrigger("Jump");
    }

    public override void UpdateState()
    {
        // Simple air control
        Vector3 forwardMovement = _sm.rb.transform.forward * _sm.MoveInput.z;
        Vector3 strafeMovement = _sm.rb.transform.right * _sm.MoveInput.x;
        Vector3 moveDirection = forwardMovement + strafeMovement;
        Vector3 targetVelocity = moveDirection * _sm.WalkSpeed * 0.5f;  // 50% speed in air

        // Apply horizontal air control, preserve Y (gravity/jump)
        _sm.rb.linearVelocity = new Vector3(targetVelocity.x, _sm.rb.linearVelocity.y, targetVelocity.z);
    }

    public override ExamplePlayerState GetNextState()
    {
        // In JumpState.GetNextState():
        if (_sm.IsGrounded)
        {
            // If moving when landing
            if (_sm.MoveInput.magnitude > 0.1f)
            {
                if (Input.GetKey(KeyCode.LeftShift))
                return ExamplePlayerState.Sprint;
                return ExamplePlayerState.Walk;
                    
            }
            // If not moving when landing
            return ExamplePlayerState.Idle;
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
