using UnityEngine;
using TMPro;

public class AnimationSpeedController : MonoBehaviour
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
            "SLOW SPEED (0.5x)\n\nThe animation plays at half of its normal speed.";
    }

    public void SetNormalSpeed()
    {
        animator.speed = 1f;

        learningDescription.text =
            "NORMAL SPEED (1x)\n\nThe animation plays at its original speed.";
    }

    public void SetFastSpeed()
    {
        animator.speed = 2f;

        learningDescription.text =
            "FAST SPEED (2x)\n\nThe animation plays twice as fast as normal.";
    }

    // Bounce Animation

    public void PlayBounce()
    {
        animator.Play("CubeBounce", 0, 0f);

        learningDescription.text =
            "BOUNCE ANIMATION\n\nThe object moves up and down repeatedly.";
    }

    // Rotation Animation

    public void PlayRotation()
    {
        animator.Play("CubeRotation", 0, 0f);

        learningDescription.text =
            "ROTATION ANIMATION\n\nThe object turns around its axis.";
    }

    // Scale Animation

    public void PlayScale()
    {
        animator.Play("CubeScale", 0, 0f);

        learningDescription.text =
            "SCALE ANIMATION\n\nThe object changes its size.";
    }
}