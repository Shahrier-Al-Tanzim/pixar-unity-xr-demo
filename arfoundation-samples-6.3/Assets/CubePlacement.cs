using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class CubePlacement : MonoBehaviour
{
    [SerializeField] private GameObject placementMarker;
    private ARRaycastManager raycastManager;
    private readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();

    void Awake()
    {
        raycastManager = GetComponent<ARRaycastManager>();
    }

    void Update()
    {
        if (Keyboard.current == null || !Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            return;
        }

        Vector2 screenCenter = new Vector2(Screen.width / 2f, Screen.height / 2f);

        if (raycastManager.Raycast(screenCenter, hits, TrackableType.PlaneWithinPolygon))
        {
            placementMarker.transform.position = hits[0].pose.position;
            placementMarker.SetActive(true);
            Debug.Log("Cube placed at: " + hits[0].pose.position);
        }
        else
        {
            Debug.Log("Miss: no detected plane at the center of the Game view.");
        }
    }
}