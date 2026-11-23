using UnityEngine;

public class DesktopTestMode : MonoBehaviour
{
    [Header("Testing Settings")]
    public GameObject animationStudioPrefab;

    private GameObject testStudio;

    void Start()
    {
        if (animationStudioPrefab == null)
        {
            Debug.LogError("Animation Studio Prefab is not assigned!");
            return;
        }

        // Create the animation studio in front of the camera
        Vector3 spawnPosition = new Vector3(0, 0, 4);

        testStudio = Instantiate(
            animationStudioPrefab,
            spawnPosition,
            Quaternion.identity
        );

        testStudio.transform.position =
    Camera.main.transform.position +
    Camera.main.transform.forward * 5f;

        testStudio.transform.rotation =
            Quaternion.identity;

        Debug.Log("Desktop Testing Mode Started!");
    }
}