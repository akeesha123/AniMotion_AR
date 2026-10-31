using UnityEngine;

public class KeyframeAnimationController : MonoBehaviour
{
    public Animator cubeAnimator;

    public void PlayAnimation()
    {
        cubeAnimator.Play("CubePositionAnimation", 0, 0f);
    }
}