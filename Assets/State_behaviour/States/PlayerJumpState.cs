// PlayerJumpState.cs
using UnityEngine;

public class PlayerJumpState : BaseState<PlayerState>
{
    private PlayerStateMachine _playerManager;

    public PlayerJumpState(PlayerStateMachine playerManager, PlayerState key) : base(key)
    {
        _playerManager = playerManager;
    }

    public override void EnterState()
    {
        // Apply jump force
        _playerManager.rb.linearVelocity = new Vector3(_playerManager.rb.linearVelocity.x, 0, _playerManager.rb.linearVelocity.z);
        _playerManager.rb.AddForce(Vector3.up * _playerManager.JumpForce, ForceMode.Impulse);

        _playerManager.anim.SetTrigger("Jump");
        _playerManager.IsGrounded = false; // Immediately set to false when jump starts
    }

    public override void UpdateState()
    {
        // Simple air control (only forward/backward movement allowed)
        Vector3 moveDirection = _playerManager.rb.transform.forward * _playerManager.MoveInput.z;
        Vector3 targetVelocity = moveDirection * _playerManager.WalkSpeed;

        // Apply horizontal air control, preserving Y (gravity/jump velocity)
        _playerManager.rb.linearVelocity = new Vector3(targetVelocity.x, _playerManager.rb.linearVelocity.y, targetVelocity.z);
    }

    public override PlayerState GetNextState()
    {
        // Transition when the reliable IsGrounded flag is true
        if (_playerManager.IsGrounded)
        {
            // If movement keys are held, go to Walk/Sprint, otherwise go to Idle
            if (Mathf.Abs(_playerManager.MoveInput.z) > 0.1f)
            {
                if (Input.GetKey(KeyCode.LeftShift)) return PlayerState.Sprint;
                return PlayerState.Walk;
            }
            return PlayerState.Idle;
        }

        return StateKey; // Stay in Jump
    }

    public override void ExitState() { }
    public override void OnTriggerEnter(Collider other) { }
    public override void OnTriggerStay(Collider other) { }
    public override void OnTriggerExit(Collider other) { }
}