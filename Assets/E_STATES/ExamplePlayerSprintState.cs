using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExamplePlayerSprintState : BaseState<ExamplePlayerState>
{
    private ExamplePlayerStateMachine _sm;

    public ExamplePlayerSprintState(ExamplePlayerStateMachine stateMachine, ExamplePlayerState key) : base(key)
    {
        _sm = stateMachine;
    }
        public override void EnterState()
        {
        _sm.anim.SetBool("IsMoving", true);
        _sm.anim.SetBool("IsSprinting", true);
    }

        public override void UpdateState()
        {
            Vector3 forwardMovement = _sm.rb.transform.forward * _sm.MoveInput.z;
            Vector3 strafeMovement = _sm.rb.transform.right * _sm.MoveInput.x;

            Vector3 moveDirection = forwardMovement + strafeMovement;
            Vector3 targetVelocity = moveDirection * _sm.SprintSpeed;
            _sm.rb.linearVelocity = new Vector3(targetVelocity.x, _sm.rb.linearVelocity.y, targetVelocity.z);
        }

        public override ExamplePlayerState GetNextState()
        {
            if (Mathf.Abs(_sm.MoveInput.z) < 0.1f) return ExamplePlayerState.Idle;  // If true, method ENDS here
            if (!Input.GetKey(KeyCode.LeftShift)) return ExamplePlayerState.Walk;   // Only checked if we didn't return above
            if (Input.GetKeyDown(KeyCode.Space) && _sm.IsGrounded) return ExamplePlayerState.Jump;  // Only checked if we didn't return above

            return StateKey;  // Only reached if none of the above returned
        }


        public override void ExitState()
        {
               _sm.anim.SetBool("IsSprinting", false);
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
