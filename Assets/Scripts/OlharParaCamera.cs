using UnityEngine;

public class OlharParaCamera : MonoBehaviour
{
    public Transform cameraVR;

    void Update()
    {
        if (cameraVR != null)
        {
            transform.LookAt(transform.position + cameraVR.forward);
        }
    }
}