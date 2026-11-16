using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HumanAnimationController : MonoBehaviour
{
    private Animator animator;

    [Header("Animation Speed")]
    public Slider speedSlider;
    public TMP_Text speedValueText;

    [Header("Animation Status")]
    public TMP_Text animationStatusText;

    void Start()
    {
        animator = GetComponent<Animator>();

        UpdateStatus("Idle");

        if (speedSlider != null)
        {
            speedSlider.onValueChanged.AddListener(ChangeAnimationSpeed);
            ChangeAnimationSpeed(speedSlider.value);
        }
    }

    public void Walk()
    {
        animator.SetBool("IsWalking", true);
        animator.SetBool("IsRunning", false);
        UpdateStatus("Walking");
    }

    public void Run()
    {
        animator.SetBool("IsWalking", false);
        animator.SetBool("IsRunning", true);
        UpdateStatus("Running");
    }

    public void Stop()
    {
        animator.SetBool("IsWalking", false);
        animator.SetBool("IsRunning", false);
        UpdateStatus("Idle");
    }

    public void Jump()
    {
        animator.SetTrigger("Jump");
        UpdateStatus("Jumping");
    }

    public void Wave()
    {
        animator.SetTrigger("Wave");
        UpdateStatus("Waving");
    }

    public void ChangeAnimationSpeed(float speed)
    {
        if (animator != null)
            animator.speed = speed;

        if (speedValueText != null)
            speedValueText.text = "Speed: " + speed.ToString("F1") + "x";
    }

    public void RotateLeft()
    {
        transform.Rotate(Vector3.up, -45f, Space.World);
    }

    public void RotateRight()
    {
        transform.Rotate(Vector3.up, 45f, Space.World);
    }

    private void UpdateStatus(string status)
    {
        if (animationStatusText != null)
            animationStatusText.text = "Current Animation: " + status;
    }
}