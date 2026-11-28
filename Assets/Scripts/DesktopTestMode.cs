using UnityEngine;

public class DesktopTestMode : MonoBehaviour
{
    [Header("Testing Settings")]
    public GameObject animationStudioPrefab;

    [Header("Object Position")]
    public float distanceFromCamera = 4.5f;
    public float verticalOffset = 0f;

    private GameObject testStudio;

    private void Start()
    {
        if (animationStudioPrefab == null)
        {
            Debug.LogError("Animation Studio Prefab is not assigned!");
            return;
        }

        Camera mainCamera = Camera.main;

        if (mainCamera == null)
        {
            Debug.LogError("Main Camera not found!");
            return;
        }

        // Desktop background
        mainCamera.clearFlags = CameraClearFlags.SolidColor;
        mainCamera.backgroundColor = new Color(0.025f, 0.055f, 0.12f);

        // Spawn object in front of camera
        Vector3 spawnPosition =
            mainCamera.transform.position +
            mainCamera.transform.forward * distanceFromCamera +
            mainCamera.transform.up * verticalOffset;

        testStudio = Instantiate(
            animationStudioPrefab,
            spawnPosition,
            Quaternion.identity
        );

        Debug.Log("Desktop Testing Mode Started!");
    }
}