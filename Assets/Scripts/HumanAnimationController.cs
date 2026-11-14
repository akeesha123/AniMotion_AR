using UnityEngine;

public class HumanAnimationController : MonoBehaviour
{
    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    public void Walk()
    {
        animator.SetBool("IsWalking", true);
        animator.SetBool("IsRunning", false);
    }

    public void Run()
    {
        animator.SetBool("IsWalking", false);
        animator.SetBool("IsRunning", true);
    }

    public void Stop()
    {
        animator.SetBool("IsWalking", false);
        animator.SetBool("IsRunning", false);
    }

    public void Jump()
    {
        animator.SetTrigger("Jump");
    }

    public void Wave()
    {
        animator.SetTrigger("Wave");
    }
}