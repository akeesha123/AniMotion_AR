using UnityEngine;

public class SphereAnimationController : MonoBehaviour
{
    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    public void PlayBounce()
    {
        animator.Play("SphereBounce", 0, 0f);
    }

    public void PlayRotation()
    {
        animator.Play("SphereRotation", 0, 0f);
    }

    public void PlayScale()
    {
        animator.Play("SphereScale", 0, 0f);
    }

    public void SetSlowSpeed()
    {
        animator.speed = 0.5f;
    }

    public void SetNormalSpeed()
    {
        animator.speed = 1f;
    }

    public void SetFastSpeed()
    {
        animator.speed = 2f;
    }
}