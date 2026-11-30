using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;                      // Your player
    public Vector3 offset = new Vector3(0, 0, -10);
    public float smoothSpeed = 5f;

    public Vector2 minBounds;                     // Bottom-left of your background
    public Vector2 maxBounds;                     // Top-right of your background
    private float camHalfWidth, camHalfHeight;

    void Start()
    {
        Camera cam = Camera.main;
        camHalfHeight = cam.orthographicSize;
        camHalfWidth = cam.aspect * camHalfHeight;
    }

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 targetPos = target.position + offset;

        // Clamp camera position to stay within bounds
        float clampedX = Mathf.Clamp(targetPos.x, minBounds.x + camHalfWidth, maxBounds.x - camHalfWidth);
        float clampedY = Mathf.Clamp(targetPos.y, minBounds.y + camHalfHeight, maxBounds.y - camHalfHeight);

        Vector3 finalPos = new Vector3(clampedX, clampedY, offset.z);
        transform.position = Vector3.Lerp(transform.position, finalPos, smoothSpeed * Time.deltaTime);
    }
}