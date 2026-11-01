using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using System.Collections.Generic;

public class CharacterPlacementManager : MonoBehaviour
{
    public GameObject characterPrefab;
    public ARRaycastManager raycastManager;

    private GameObject placedCharacter;

    private List<ARRaycastHit> hits = new List<ARRaycastHit>();

    void Update()
    {
        if (Input.touchCount == 0)
            return;

        Touch touch = Input.GetTouch(0);

        if (touch.phase != TouchPhase.Began)
            return;

        if (raycastManager.Raycast(
            touch.position,
            hits,
            TrackableType.PlaneWithinPolygon))
        {
            Pose hitPose = hits[0].pose;

            if (placedCharacter == null)
            {
                placedCharacter = Instantiate(
                    characterPrefab,
                    hitPose.position,
                    hitPose.rotation
                );
            }
            else
            {
                placedCharacter.transform.SetPositionAndRotation(
                    hitPose.position,
                    hitPose.rotation
                );
            }
        }
    }
}