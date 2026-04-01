using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;           // The object the camera follows
    public Vector3 offset;             // Offset position from the target
    public float smoothSpeed = 0.125f; // Smoothness factor

    void LateUpdate()
    {
        if (target == null) return;

        // Desired camera position
        Vector3 desiredPosition = target.position + offset;

        // Smooth movement
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);

        transform.position = smoothedPosition;

        // Optional: Keep camera facing the target (useful for 3D)
        // transform.LookAt(target);
    }
}
