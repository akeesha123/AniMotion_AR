using UnityEngine;

public class AnimationSpeedController : MonoBehaviour
{
    private Animator animator;


void Start()
    {
        animator = GetComponent<Animator>();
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

    public void PlayBounce()
    {
        animator.Play("CubeBounce", 0, 0f);
    }

    public void PlayRotation()
    {
        animator.Play("CubeRotation", 0, 0f);
    }

    public void PlayScale()
    {
        animator.Play("CubeScale", 0, 0f);
    }


}
