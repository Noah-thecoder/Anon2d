using UnityEngine;

public class SmoothCameraFollow : MonoBehaviour
{
    [Header("Target & Positioning")]
    public Transform target;
    public Vector3 offset = new Vector3(0f, 1.5f, -10f); // Slight upward offset for platformers

    [Header("Smoothing")]
    public float smoothTime = 0.2f;

    private Vector3 currentVelocity = Vector3.zero;

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 targetPosition = target.position + offset;
        transform.position = Vector3.SmoothDamp(
            transform.position,
            targetPosition,
            ref currentVelocity,
            smoothTime
        );
    }
}
