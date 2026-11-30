using UnityEngine;

public class CameraZoomEffect : MonoBehaviour
{
    [Header("Zoom Settings")]
    public float normalSize = 8f;
    public float dashSize = 9f;  // Slightly zoomed out during dash
    public float zoomSpeed = 3f;
    
    [Header("Level Bounds Reference")]
    public SpriteRenderer levelBoundsRenderer;
    
    // Private variables
    private Camera cam;
    private float targetSize;
    private Bounds levelBounds;
    
    void Awake()
    {
        cam = GetComponent<Camera>();
        targetSize = normalSize;
        
        // Get level bounds from the same renderer your CameraRules is using
        if (levelBoundsRenderer == null)
        {
            // Try to get reference from CameraRules if it exists
            CameraRules cameraRules = GetComponent<CameraRules>();
            if (cameraRules != null)
            {
                // We need to find a way to get this reference
                // For now, we'll look for a renderer with a specific tag
                GameObject boundsObj = GameObject.FindGameObjectWithTag("LevelBounds");
                if (boundsObj != null)
                    levelBoundsRenderer = boundsObj.GetComponent<SpriteRenderer>();
            }
        }
        
        if (levelBoundsRenderer != null)
        {
            levelBounds = levelBoundsRenderer.bounds;
        }
        else
        {
            Debug.LogWarning("Level bounds renderer not assigned to CameraZoomEffect!");
        }
        
        // Subscribe to player dash events
        PlayerDash.OnDashStart += HandleDashStart;
        PlayerDash.OnDashEnd += HandleDashEnd;
    }
    
    void OnDestroy()
    {
        // Unsubscribe from events when destroyed
        PlayerDash.OnDashStart -= HandleDashStart;
        PlayerDash.OnDashEnd -= HandleDashEnd;
    }
    
    void LateUpdate()
    {
        // First, calculate the appropriate orthographic size based on position
        float maxAllowedSize = CalculateMaxSizeAtCurrentPosition();
        float constrainedTargetSize = Mathf.Min(targetSize, maxAllowedSize);
        
        // Apply after the main camera movement (LateUpdate)
        if (cam.orthographicSize != constrainedTargetSize)
        {
            cam.orthographicSize = Mathf.Lerp(
                cam.orthographicSize, 
                constrainedTargetSize, 
                zoomSpeed * Time.deltaTime
            );
        }
    }
    
    float CalculateMaxSizeAtCurrentPosition()
    {
        if (levelBoundsRenderer == null)
            return targetSize; // No bounds to check against
            
        // Get the camera's current position
        Vector2 cameraPosition = new Vector2(transform.position.x, transform.position.y);
        
        // Calculate the distance to each edge of the bounds
        float distToTop = levelBounds.max.y - cameraPosition.y;
        float distToBottom = cameraPosition.y - levelBounds.min.y;
        float distToRight = levelBounds.max.x - cameraPosition.x;
        float distToLeft = cameraPosition.x - levelBounds.min.x;
        
        // The camera can zoom out until its view reaches the closest bound
        float maxVerticalSize = Mathf.Min(distToTop, distToBottom);
        
        // For horizontal constraints, we need to consider the aspect ratio
        float aspectRatio = cam.aspect;
        float maxHorizontalSize = Mathf.Min(distToRight, distToLeft) / aspectRatio;
        
        // The limiting factor is the smaller of the two
        return Mathf.Min(maxVerticalSize, maxHorizontalSize);
    }
    
    // Event handlers
    void HandleDashStart()
    {
        targetSize = dashSize;
    }
    
    void HandleDashEnd()
    {
        targetSize = normalSize;
    }
}