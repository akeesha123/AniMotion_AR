
using UnityEngine;

public class KeyframeAnimationController : MonoBehaviour
{
    public Animator cubeAnimator;

    // Play animation from the beginning
    public void PlayAnimation()
    {
        cubeAnimator.speed = 1f;
        cubeAnimator.Play("CubePositionAnimation", 0, 0f);
    }

    // Play animation slowly
    public void SetSlowSpeed()
    {
        cubeAnimator.speed = 0.5f;
    }

    // Play animation at normal speed
    public void SetNormalSpeed()
    {
        cubeAnimator.speed = 1f;
    }

    // Play animation faster
    public void SetFastSpeed()
    {
        cubeAnimator.speed = 2f;
    }

    // Pause animation
    public void PauseAnimation()
    {
        cubeAnimator.speed = 0f;
    }

    // Resume animation
    public void ResumeAnimation()
    {
        cubeAnimator.speed = 1f;
    }
}
