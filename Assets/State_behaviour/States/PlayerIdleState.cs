// PlayerIdleState.cs - Logic for standing still
using UnityEngine;

public class PlayerIdleState : BaseState<PlayerState>
{
    private PlayerStateMachine _playerManager;

    // Custom Constructor
    public PlayerIdleState(PlayerStateMachine playerManager, PlayerState key) : base(key)
    {
        _playerManager = playerManager;
    }

    public override void EnterState()
    {
        // 1. Animation: Set animation flag to false
        _playerManager.anim.SetBool("IsMoving", false);

        // 2. Movement: Stop all horizontal movement
        _playerManager.rb.linearVelocity = Vector3.zero;
    }

    public override void UpdateState()
    {
        /* Idle state usually requires no per-frame logic */
    }

    public override PlayerState GetNextState()
    {
        // 1. Transition to WALK/SPRINT if movement is detected
        if (_playerManager.MoveInput.magnitude > 0.1f)
        {
            if (Input.GetKey(KeyCode.LeftShift))
                return PlayerState.Sprint;

            return PlayerState.Walk;
        }

        // 2. Transition to JUMP
        if (Input.GetKeyDown(KeyCode.Space) && _playerManager.IsGrounded)
        {
            return PlayerState.Jump;
        }

        return StateKey; // Stay in Idle
    }

    public override void ExitState() { }

    // Mandatory empty methods
    public override void OnTriggerEnter(Collider other) { }
    public override void OnTriggerStay(Collider other) { }
    public override void OnTriggerExit(Collider other) { }
}