using System.Collections;
using UnityEngine;

public class SuperSpeed : MonoBehaviour
{
    private Coroutine speedCoroutine;
    private float originalSprintSpeed;
    private float originalWalkSpeed;
    private float originalAnimSpeed;
    private bool isInitialized = false;

    public void Fast()
    {
        if (speedCoroutine != null)
        {
            StopCoroutine(speedCoroutine);
        }

        speedCoroutine = StartCoroutine(SpeedBoostCoroutine());
    }

    private IEnumerator SpeedBoostCoroutine()
    {
        PlayerStateMachine stateMachine = GetComponent<PlayerStateMachine>();
        Animator animator = GetComponent<Animator>();

        if (stateMachine != null && animator != null)
        {
            // Only save original values the first time
            if (!isInitialized)
            {
                originalSprintSpeed = stateMachine.SprintSpeed;
                originalWalkSpeed = stateMachine.WalkSpeed;
                originalAnimSpeed = animator.speed;
                isInitialized = true;
            }

            // Apply boost (set to original + boost to prevent stacking)
            stateMachine.SprintSpeed = originalSprintSpeed + 21.4f;
            stateMachine.WalkSpeed = originalWalkSpeed + 8f;
            animator.speed = 2f;

            yield return new WaitForSeconds(5f);

            // Reset to original values
            stateMachine.SprintSpeed = originalSprintSpeed;
            stateMachine.WalkSpeed = originalWalkSpeed;
            animator.speed = originalAnimSpeed;

            speedCoroutine = null;
        }
    }
}