using UnityEngine;
using TMPro;

public class SphereAnimationController : MonoBehaviour
{
    private Animator animator;

    public TMP_Text learningDescription;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    // Animation Speed Controls

    public void SetSlowSpeed()
    {
        animator.speed = 0.5f;

        learningDescription.text =
            "SLOW SPEED (0.5x)\n\nThe sphere animation plays at half of its normal speed.";
    }

    public void SetNormalSpeed()
    {
        animator.speed = 1f;

        learningDescription.text =
            "NORMAL SPEED (1x)\n\nThe sphere animation plays at its original speed.";
    }

    public void SetFastSpeed()
    {
        animator.speed = 2f;

        learningDescription.text =
            "FAST SPEED (2x)\n\nThe sphere animation plays twice as fast as normal.";
    }

    // Bounce Animation

    public void PlayBounce()
    {
        animator.Play("SphereBounce", 0, 0f);

        learningDescription.text =
            "SPHERE BOUNCE ANIMATION\n\nThe sphere moves up and down repeatedly.";
    }

    // Rotation Animation

    public void PlayRotation()
    {
        animator.Play("SphereRotation", 0, 0f);

        learningDescription.text =
            "SPHERE ROTATION ANIMATION\n\nThe sphere rotates around its axis.";
    }

    // Scale Animation

    public void PlayScale()
    {
        animator.Play("SphereScale", 0, 0f);

        learningDescription.text =
            "SPHERE SCALE ANIMATION\n\nThe sphere changes its size.";
    }
}