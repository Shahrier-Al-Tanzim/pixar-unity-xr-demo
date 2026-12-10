// using UnityEngine;

// public class SimulatedPenDetection : MonoBehaviour
// {
//     private void OnGUI()
//     {
//         Rect box = new Rect(
//             Screen.width * 0.65f,
//             Screen.height * 0.60f,
//             Screen.width * 0.20f,
//             Screen.height * 0.08f
//         );

//         GUI.Box(box, "Pen (simulated)");
//     }
// }


using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class SimulatedPenDetection : MonoBehaviour
{
    [SerializeField] private ARRaycastManager raycastManager;
    [SerializeField] private GameObject penWorldLabel;

    private readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();

    private void Update()
    {
        if (Keyboard.current == null || !Keyboard.current.bKey.wasPressedThisFrame)
        {
            return;
        }

        // The center of the box is 75% across and 64% down.
        // AR raycasts measure screen height from the bottom.
        Vector2 boxCenter = new Vector2(
            Screen.width * 0.75f,
            Screen.height * 0.36f
        );

        if (raycastManager == null)
        {
            Debug.Log("Assign the AR Raycast Manager first.");
            return;
        }

        if (raycastManager.Raycast(boxCenter, hits, TrackableType.PlaneWithinPolygon))
        {
            penWorldLabel.transform.position = hits[0].pose.position + Vector3.up * 0.1f;
            penWorldLabel.SetActive(true);
            Debug.Log("Pen box hit a plane at: " + hits[0].pose.position);
        }
        else
        {
            Debug.Log("Pen box missed: no detected plane at its center.");
        }
    }

    private void OnGUI()
    {
        Rect box = new Rect(
            Screen.width * 0.65f,
            Screen.height * 0.60f,
            Screen.width * 0.20f,
            Screen.height * 0.08f
        );

        GUI.Box(box, "Pen (simulated)");
    }
}