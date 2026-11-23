
using UnityEngine;
using System.Collections;

public class CharacterExpressionController : MonoBehaviour
{
    [Header("Character Parts")]
    public Transform head;
    public Transform leftEye;
    public Transform rightEye;
    public Transform leftPupil;
    public Transform rightPupil;
    public Transform mouth;
    public Transform leftEyebrow;
    public Transform rightEyebrow;
    public Transform leftCheek;
    public Transform rightCheek;

    [Header("Blink Settings")]
    public float blinkIntervalMin = 2.5f;
    public float blinkIntervalMax = 5f;
    public float blinkDuration = 0.12f;

    private Vector3 leftEyeScale;
    private Vector3 rightEyeScale;
    private Vector3 leftPupilScale;
    private Vector3 rightPupilScale;
    private Vector3 mouthScale;

    private Quaternion leftBrowRotation;
    private Quaternion rightBrowRotation;

    private Coroutine blinkCoroutine;

    void Start()
    {
        FindCharacterParts();
        SaveOriginalValues();
        StartAutoBlink();
    }

    void FindCharacterParts()
    {
        head = transform.Find("Head");

        if (head == null)
        {
            Debug.LogError("Head not found!");
            return;
        }

        leftEye = head.Find("LeftEye");
        rightEye = head.Find("RightEye");

        leftPupil = leftEye != null ?
            leftEye.Find("LeftPupil") : null;

        rightPupil = rightEye != null ?
            rightEye.Find("RightPupil") : null;

        mouth = head.Find("Mouth");

        leftEyebrow = head.Find("LeftEyebrow");
        rightEyebrow = head.Find("RightEyebrow");

        leftCheek = head.Find("LeftCheek");
        rightCheek = head.Find("RightCheek");
    }

    void SaveOriginalValues()
    {
        if (leftEye != null)
            leftEyeScale = leftEye.localScale;

        if (rightEye != null)
            rightEyeScale = rightEye.localScale;

        if (leftPupil != null)
            leftPupilScale = leftPupil.localScale;

        if (rightPupil != null)
            rightPupilScale = rightPupil.localScale;

        if (mouth != null)
            mouthScale = mouth.localScale;

        if (leftEyebrow != null)
            leftBrowRotation = leftEyebrow.localRotation;

        if (rightEyebrow != null)
            rightBrowRotation = rightEyebrow.localRotation;
    }

    // HAPPY
    public void Happy()
    {
        ResetExpression();

        if (mouth != null)
            mouth.localScale = new Vector3(
                mouthScale.x * 1.4f,
                mouthScale.y * 2f,
                mouthScale.z
            );

        if (leftEye != null)
            leftEye.localScale = new Vector3(
                leftEyeScale.x,
                leftEyeScale.y * 0.75f,
                leftEyeScale.z
            );

        if (rightEye != null)
            rightEye.localScale = new Vector3(
                rightEyeScale.x,
                rightEyeScale.y * 0.75f,
                rightEyeScale.z
            );

        Debug.Log("Happy Expression");
    }

    // SAD
    public void Sad()
    {
        ResetExpression();

        if (mouth != null)
        {
            mouth.localScale = new Vector3(
                mouthScale.x,
                mouthScale.y * 1.5f,
                mouthScale.z
            );

            mouth.localRotation = Quaternion.Euler(0, 0, 180);
        }

        if (leftEyebrow != null)
            leftEyebrow.localRotation =
                leftBrowRotation * Quaternion.Euler(0, 0, 25);

        if (rightEyebrow != null)
            rightEyebrow.localRotation =
                rightBrowRotation * Quaternion.Euler(0, 0, -25);

        Debug.Log("Sad Expression");
    }

    // ANGRY
    public void Angry()
    {
        ResetExpression();

        if (leftEyebrow != null)
            leftEyebrow.localRotation =
                leftBrowRotation * Quaternion.Euler(0, 0, -30);

        if (rightEyebrow != null)
            rightEyebrow.localRotation =
                rightBrowRotation * Quaternion.Euler(0, 0, 30);

        if (mouth != null)
            mouth.localScale = new Vector3(
                mouthScale.x * 0.8f,
                mouthScale.y,
                mouthScale.z
            );

        Debug.Log("Angry Expression");
    }

    // SURPRISED
    public void Surprised()
    {
        ResetExpression();

        if (leftEye != null)
            leftEye.localScale = leftEyeScale * 1.3f;

        if (rightEye != null)
            rightEye.localScale = rightEyeScale * 1.3f;

        if (mouth != null)
            mouth.localScale = new Vector3(
                mouthScale.x * 0.9f,
                mouthScale.y * 3f,
                mouthScale.z
            );

        Debug.Log("Surprised Expression");
    }

    // SLEEPY
    public void Sleepy()
    {
        ResetExpression();

        if (leftEye != null)
            leftEye.localScale = new Vector3(
                leftEyeScale.x,
                leftEyeScale.y * 0.15f,
                leftEyeScale.z
            );

        if (rightEye != null)
            rightEye.localScale = new Vector3(
                rightEyeScale.x,
                rightEyeScale.y * 0.15f,
                rightEyeScale.z
            );

        Debug.Log("Sleepy Expression");
    }

    // WINK
    public void Wink()
    {
        ResetExpression();

        if (leftEye != null)
            leftEye.localScale = new Vector3(
                leftEyeScale.x,
                leftEyeScale.y * 0.1f,
                leftEyeScale.z
            );

        Debug.Log("Wink Expression");
    }

    // RESET
    public void ResetExpression()
    {
        if (leftEye != null)
            leftEye.localScale = leftEyeScale;

        if (rightEye != null)
            rightEye.localScale = rightEyeScale;

        if (leftPupil != null)
            leftPupil.localScale = leftPupilScale;

        if (rightPupil != null)
            rightPupil.localScale = rightPupilScale;

        if (mouth != null)
        {
            mouth.localScale = mouthScale;
            mouth.localRotation = Quaternion.identity;
        }

        if (leftEyebrow != null)
            leftEyebrow.localRotation = leftBrowRotation;

        if (rightEyebrow != null)
            rightEyebrow.localRotation = rightBrowRotation;
    }

    // START AUTO BLINK
    public void StartAutoBlink()
    {
        if (blinkCoroutine != null)
            StopCoroutine(blinkCoroutine);

        blinkCoroutine = StartCoroutine(AutoBlink());
    }

    // STOP AUTO BLINK
    public void StopAutoBlink()
    {
        if (blinkCoroutine != null)
        {
            StopCoroutine(blinkCoroutine);
            blinkCoroutine = null;
        }
    }

    // SMOOTH AUTO BLINK
    IEnumerator AutoBlink()
    {
        while (true)
        {
            yield return new WaitForSeconds(
                Random.Range(blinkIntervalMin, blinkIntervalMax)
            );

            if (leftEye == null || rightEye == null)
                continue;

            Vector3 leftOpen = leftEyeScale;
            Vector3 rightOpen = rightEyeScale;

            Vector3 leftClosed = new Vector3(
                leftEyeScale.x,
                leftEyeScale.y * 0.08f,
                leftEyeScale.z
            );

            Vector3 rightClosed = new Vector3(
                rightEyeScale.x,
                rightEyeScale.y * 0.08f,
                rightEyeScale.z
            );

            // CLOSE EYES
            float timer = 0f;

            while (timer < blinkDuration)
            {
                timer += Time.deltaTime;

                float t = Mathf.SmoothStep(
                    0f, 1f,
                    Mathf.Clamp01(timer / blinkDuration)
                );

                leftEye.localScale = Vector3.Lerp(
                    leftOpen, leftClosed, t
                );

                rightEye.localScale = Vector3.Lerp(
                    rightOpen, rightClosed, t
                );

                yield return null;
            }

            // OPEN EYES
            timer = 0f;

            while (timer < blinkDuration)
            {
                timer += Time.deltaTime;

                float t = Mathf.SmoothStep(
                    0f, 1f,
                    Mathf.Clamp01(timer / blinkDuration)
                );

                leftEye.localScale = Vector3.Lerp(
                    leftClosed, leftOpen, t
                );

                rightEye.localScale = Vector3.Lerp(
                    rightClosed, rightOpen, t
                );

                yield return null;
            }

            leftEye.localScale = leftOpen;
            rightEye.localScale = rightOpen;
        }
    }
}
