using UnityEngine;
using UnityEngine.InputSystem;
public class CubeHello : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.position += Vector3.right;
        Debug.Log("Cube is ready!");
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {    
            transform.position += Vector3.right;
        }
    }
}
