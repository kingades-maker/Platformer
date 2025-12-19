// PlayerWalkState.cs
using UnityEngine;

public class PlayerWalkState : BaseState<PlayerState>
{
    private PlayerStateMachine _playerManager;

    public PlayerWalkState(PlayerStateMachine playerManager, PlayerState key) : base(key)
    {
        _playerManager = playerManager;
    }

    public override void EnterState()
    {
        _playerManager.anim.SetBool("IsMoving", true);
        _playerManager.anim.SetBool("IsSprinting", false);
    }

    public override void UpdateState()
    {
        // 1. Movement Logic: Only use Z input (Vertical input, W/S keys)
        // We ignore the X input from the A/D keys.
        Vector3 localInput = new Vector3(0, 0, _playerManager.MoveInput.z);

        // 2. Convert the local input into a world velocity vector
        // The movement is relative to the character's current forward direction (transform.forward)
        Vector3 moveDirection = _playerManager.rb.transform.forward * localInput.z;

        // Apply walk velocity, preserving Y (gravity)
        Vector3 targetVelocity = moveDirection * _playerManager.WalkSpeed;
        _playerManager.rb.linearVelocity = new Vector3(targetVelocity.x, _playerManager.rb.linearVelocity.y, targetVelocity.z);

        // 3. ROTATION LOGIC REMOVED: The character will no longer turn.
    }

    public override PlayerState GetNextState()
    {
        // Check Z input for movement (W/S keys)
        if (Mathf.Abs(_playerManager.MoveInput.z) < 0.1f) return PlayerState.Idle;
        if (Input.GetKey(KeyCode.LeftShift)) return PlayerState.Sprint;
        if (Input.GetKeyDown(KeyCode.Space) && _playerManager.IsGrounded) return PlayerState.Jump;

        return StateKey;
    }

    public override void ExitState() { }
    public override void OnTriggerEnter(Collider other) { }
    public override void OnTriggerStay(Collider other) { }
    public override void OnTriggerExit(Collider other) { }
}