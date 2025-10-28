using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExamplePlayerStateMachine : ExampleStateManager<ExamplePlayerState>
{

    public Rigidbody rb;
    public Animator anim;
    public bool IsGrounded = true;
    public Vector3 MoveInput;
    public float WalkSpeed;
    public float SprintSpeed;
    public float JumpForce;
   

    private void Awake()
    {

        rb = GetComponent<Rigidbody>();
        anim = GetComponent<Animator>();

       States = new Dictionary<ExamplePlayerState, BaseState<ExamplePlayerState>>();
       States[ExamplePlayerState.Idle] = new ExamplePlayerIdleState(this, ExamplePlayerState.Idle);
       States[ExamplePlayerState.Walk] = new ExamplePlayerWalkState(this, ExamplePlayerState.Walk);
       States[ExamplePlayerState.Sprint] = new ExamplePlayerSprintState(this, ExamplePlayerState.Sprint);
       States[ExamplePlayerState.Jump] = new ExamplePlayerJumpState(this, ExamplePlayerState.Jump);

        CurrentState = States[ExamplePlayerState.Idle];
    }

    new void Update()
    {
        MoveInput.x = Input.GetAxis("Horizontal");
        MoveInput.z = Input.GetAxisRaw("Vertical");
        base.Update();
    }

    private void OnCollisionEnter(Collision collision)
    {
        IsGrounded = true;
    }

    private void OnCollisionExit(Collision collision)
    {
        IsGrounded = false;
    }


}
