using UnityEngine;

public class Billboard : MonoBehaviour
{
    Camera cam;

    void Start() => cam = Camera.main;

    void LateUpdate()
    {
        if (cam == null) return;
        transform.forward = cam.transform.forward;   // copies the camera's facing so the bar is always readable
    }
}
