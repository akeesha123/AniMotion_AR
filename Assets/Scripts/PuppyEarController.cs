
using UnityEngine;
using System.Collections;

public class PuppyEarController : MonoBehaviour
{
    [Header("Ear Settings")]
    public Transform leftEar;
    public Transform rightEar;

    [Header("Animation Settings")]
    public float rotationAngle = 15f;
    public float animationSpeed = 3f;

    private Quaternion leftOriginalRotation;
    private Quaternion rightOriginalRotation;

    private Coroutine earCoroutine;

    void Start()
    {
        if (leftEar == null)
            leftEar = transform.Find("Head/LeftEar");

        if (rightEar == null)
            rightEar = transform.Find("Head/RightEar");

        if (leftEar != null)
            leftOriginalRotation = leftEar.localRotation;

        if (rightEar != null)
            rightOriginalRotation = rightEar.localRotation;
    }

    public void WiggleLeftEar()
    {
        if (leftEar != null)
            AnimateEars(
                leftOriginalRotation *
                Quaternion.Euler(0, 0, rotationAngle),
                rightOriginalRotation
            );
    }

    public void WiggleRightEar()
    {
        if (rightEar != null)
            AnimateEars(
                leftOriginalRotation,
                rightOriginalRotation *
                Quaternion.Euler(0, 0, -rotationAngle)
            );
    }

    public void WiggleBothEars()
    {
        AnimateEars(
            leftOriginalRotation *
            Quaternion.Euler(0, 0, rotationAngle),

            rightOriginalRotation *
            Quaternion.Euler(0, 0, -rotationAngle)
        );
    }

    public void ResetEars()
    {
        AnimateEars(
            leftOriginalRotation,
            rightOriginalRotation
        );
    }

    private void AnimateEars(
        Quaternion leftTarget,
        Quaternion rightTarget)
    {
        if (earCoroutine != null)
            StopCoroutine(earCoroutine);

        earCoroutine = StartCoroutine(
            SmoothEarMovement(leftTarget, rightTarget)
        );
    }

    private IEnumerator SmoothEarMovement(
        Quaternion leftTarget,
        Quaternion rightTarget)
    {
        Quaternion leftStart = leftEar.localRotation;
        Quaternion rightStart = rightEar.localRotation;

        float elapsed = 0f;
        float duration = 1f / animationSpeed;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.SmoothStep(
                0f, 1f,
                Mathf.Clamp01(elapsed / duration)
            );

            leftEar.localRotation = Quaternion.Slerp(
                leftStart, leftTarget, t
            );

            rightEar.localRotation = Quaternion.Slerp(
                rightStart, rightTarget, t
            );

            yield return null;
        }

        leftEar.localRotation = leftTarget;
        rightEar.localRotation = rightTarget;

        earCoroutine = null;
    }
}
