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


}
