using UnityEngine;
using TMPro;

public class HumanAnimationController : MonoBehaviour
{
    public Animator characterAnimator;
    public TMP_Text animationInfoText;

    private void PlayAnimation(string animationName, string description)
    {
        if (characterAnimator == null)
        {
            animationInfoText.text = "Please assign the Human Character Animator.";
            return;
        }

        characterAnimator.Play(animationName, 0, 0f);
        animationInfoText.text = description;
    }

    public void PlayWalk()
    {
        PlayAnimation("Walk",
            "WALK ANIMATION\n\nThe character moves its legs and arms to walk.");
    }

    public void PlayRun()
    {
        PlayAnimation("Run",
            "RUN ANIMATION\n\nThe character moves faster while running.");
    }

    public void PlayJump()
    {
        PlayAnimation("Jump",
            "JUMP ANIMATION\n\nThe character bends its legs and jumps upward.");
    }

    public void PlayWave()
    {
        PlayAnimation("Wave",
            "WAVE ANIMATION\n\nThe character raises an arm and waves.");
    }

    public void SetSlowSpeed()
    {
        SetSpeed(0.5f, "SLOW SPEED (0.5x)");
    }

    public void SetNormalSpeed()
    {
        SetSpeed(1f, "NORMAL SPEED (1x)");
    }

    public void SetFastSpeed()
    {
        SetSpeed(2f, "FAST SPEED (2x)");
    }

    private void SetSpeed(float speed, string message)
    {
        if (characterAnimator == null)
        {
            animationInfoText.text = "Please assign the Human Character Animator.";
            return;
        }

        characterAnimator.speed = speed;
        animationInfoText.text = message;
    }
}