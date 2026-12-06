using UnityEngine;

public class FaceCamera : MonoBehaviour
{
    void LateUpdate()
    {
        Camera viewCamera = Camera.main;

        if (viewCamera != null)
        {
            transform.rotation = viewCamera.transform.rotation;
        }
    }
}