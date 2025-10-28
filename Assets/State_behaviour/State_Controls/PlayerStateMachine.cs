// PlayerStateMachine.cs - ALL FIXES INCLUDED
using System.Collections.Generic;
using UnityEngine;


public class PlayerStateMachine : StateManager<PlayerState>
{
    // === REFERENCES & SETTINGS ===
    public Rigidbody rb;
    public Animator anim;
    public float WalkSpeed = 5f;
    public float SprintSpeed = 8f;
    public float JumpForce = 7f;

    // Input & Checks
    public Vector3 MoveInput;
    public bool IsGrounded = true;

    void Awake()
    {
        // Get components attached to this GameObject
        rb = GetComponent<Rigidbody>();
        anim = GetComponent<Animator>();

        // Initialize the State Dictionary with the four required states
        States = new Dictionary<PlayerState, BaseState<PlayerState>>()
        {
            { PlayerState.Idle,         new PlayerIdleState(this, PlayerState.Idle) },
            { PlayerState.Walk,         new PlayerWalkState(this, PlayerState.Walk) },
            { PlayerState.Sprint,       new PlayerSprintState(this, PlayerState.Sprint) },
            { PlayerState.Jump,         new PlayerJumpState(this, PlayerState.Jump) }
        };

        // Set the starting state
        CurrentState = States[PlayerState.Idle];
    }

    // FIX 3: Added 'new' keyword to resolve CS0108 error
    new void Update()
    {
        // Gather raw input
        MoveInput.x = Input.GetAxisRaw("Horizontal");
        MoveInput.z = Input.GetAxisRaw("Vertical");

        // Call the base class's logic
        base.Update();
    }

    // Simple Ground Check for the Jump state
    private void OnCollisionEnter(Collision collision)
    {
        IsGrounded = true;
    }

    private void OnCollisionExit(Collision collision)
    {
        IsGrounded = false;
    }
}