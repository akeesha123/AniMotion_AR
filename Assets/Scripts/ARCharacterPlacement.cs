using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using System.Collections.Generic;

public class ARCharacterPlacement : MonoBehaviour
{
    [Header("AR Components")]
    public ARRaycastManager raycastManager;
    public GameObject characterPrefab;
    public GameObject placementIndicator;

    private GameObject spawnedCharacter;

    private static List<ARRaycastHit> hits = new List<ARRaycastHit>();

    void Update()
    {
        if (raycastManager == null)
            return;

        Vector2 screenCenter = new Vector2(
            Screen.width / 2f,
            Screen.height / 2f
        );

        if (raycastManager.Raycast(
            screenCenter,
            hits,
            TrackableType.PlaneWithinPolygon))
        {
            Pose hitPose = hits[0].pose;

            if (placementIndicator != null)
            {
                placementIndicator.SetActive(true);
                placementIndicator.transform.SetPositionAndRotation(
                    hitPose.position,
                    hitPose.rotation
                );
            }

            if (Input.touchCount > 0 &&
                Input.GetTouch(0).phase == TouchPhase.Began)
            {
                if (spawnedCharacter == null)
                {
                    spawnedCharacter = Instantiate(
                        characterPrefab,
                        hitPose.position,
                        hitPose.rotation
                    );
                }
                else
                {
                    spawnedCharacter.transform.SetPositionAndRotation(
                        hitPose.position,
                        hitPose.rotation
                    );
                }
            }
        }
        else if (placementIndicator != null)
        {
            placementIndicator.SetActive(false);
        }
    }
}