using UnityEngine;
using System.Collections;

public class PuppyHeadController : MonoBehaviour
{
    [Header("Head Settings")]
    public Transform head;

    [Header("Movement Settings")]
    public float rotationSpeed = 3f;
    public float movementAngle = 20f;

    private Quaternion originalRotation;
    private Coroutine movementCoroutine;

    void Start()
    {
        if (head == null)
            head = transform.Find("Head");

        if (head != null)
            originalRotation = head.localRotation;
        else
            Debug.LogError("Puppy Head not found!");
    }

    public void LookLeft()
    {
        RotateHead(new Vector3(0, -movementAngle, 0));
    }

    public void LookRight()
    {
        RotateHead(new Vector3(0, movementAngle, 0));
    }

    public void LookUp()
    {
        RotateHead(new Vector3(movementAngle, 0, 0));
    }

    public void LookDown()
    {
        RotateHead(new Vector3(-movementAngle, 0, 0));
    }

    public void TiltLeft()
    {
        RotateHead(new Vector3(0, 0, movementAngle));
    }

    public void TiltRight()
    {
        RotateHead(new Vector3(0, 0, -movementAngle));
    }

    public void ResetHead()
    {
        if (head == null) return;

        StartMovement(originalRotation);
    }

    private void RotateHead(Vector3 angle)
    {
        if (head == null) return;

        Quaternion targetRotation =
            originalRotation * Quaternion.Euler(angle);

        StartMovement(targetRotation);
    }

    private void StartMovement(Quaternion target)
    {
        if (movementCoroutine != null)
            StopCoroutine(movementCoroutine);

        movementCoroutine =
            StartCoroutine(SmoothRotation(target));
    }

    private IEnumerator SmoothRotation(Quaternion target)
    {
        Quaternion start = head.localRotation;

        float elapsed = 0f;
        float duration = 1f / rotationSpeed;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / duration);
            t = Mathf.SmoothStep(0f, 1f, t);

            head.localRotation =
                Quaternion.Slerp(start, target, t);

            yield return null;
        }

        head.localRotation = target;
        movementCoroutine = null;
    }
}
