using UnityEngine;
using TMPro;

public class KeyframeAnimationController : MonoBehaviour
{
    public Animator cubeAnimator;
    public Transform cubeTransform;
    public TMP_Text learningDescription;

    // Play Animation
    public void PlayAnimation()
    {
        cubeAnimator.enabled = true;
        cubeAnimator.speed = 1f;
        cubeAnimator.Play("CubePositionAnimation", 0, 0f);

        learningDescription.text =
            "PLAY ANIMATION\n\nThe cube moves through different keyframe positions.";
    }

    // Speed Controls
    public void SetSlowSpeed()
    {
        cubeAnimator.enabled = true;
        cubeAnimator.speed = 0.5f;

        learningDescription.text =
            "SLOW SPEED (0.5x)\n\nThe animation plays at half of its normal speed.";
    }

    public void SetNormalSpeed()
    {
        cubeAnimator.enabled = true;
        cubeAnimator.speed = 1f;

        learningDescription.text =
            "NORMAL SPEED (1x)\n\nThe animation plays at its original speed.";
    }

    public void SetFastSpeed()
    {
        cubeAnimator.enabled = true;
        cubeAnimator.speed = 2f;

        learningDescription.text =
            "FAST SPEED (2x)\n\nThe animation plays twice as fast as normal.";
    }

    // Pause Animation
    public void PauseAnimation()
    {
        cubeAnimator.speed = 0f;

        learningDescription.text =
            "PAUSED\n\nThe animation has temporarily stopped.";
    }

    // Resume Animation
    public void ResumeAnimation()
    {
        cubeAnimator.enabled = true;
        cubeAnimator.speed = 1f;

        learningDescription.text =
            "RESUMED\n\nThe animation continues playing.";
    }

    // Keyframe 1
    public void ShowKeyframe1()
    {
        cubeAnimator.enabled = false;
        cubeTransform.localPosition = new Vector3(0f, 0f, 2f);

        learningDescription.text =
            "KEYFRAME 1 - START POSITION\n\nThis is the starting position of the cube.";
    }

    // Keyframe 2
    public void ShowKeyframe2()
    {
        cubeAnimator.enabled = false;
        cubeTransform.localPosition = new Vector3(0.5f, 0.3f, 2f);

        learningDescription.text =
            "KEYFRAME 2 - MOVEMENT\n\nThe cube moves to the right and upward.";
    }

    // Keyframe 3
    public void ShowKeyframe3()
    {
        cubeAnimator.enabled = false;
        cubeTransform.localPosition = new Vector3(-0.5f, 0.3f, 2f);

        learningDescription.text =
            "KEYFRAME 3 - MOVEMENT\n\nThe cube moves to the left and upward.";
    }
}