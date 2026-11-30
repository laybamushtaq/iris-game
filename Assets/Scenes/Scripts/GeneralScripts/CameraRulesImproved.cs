using UnityEngine;
using System.Collections;

public class CameraRulesImproved : MonoBehaviour
{
    [SerializeField] private Transform followTarget;
    [SerializeField] private Vector3 followOffset;
    [SerializeField] private float lerpSpeed = 5f;
    [SerializeField] private SpriteRenderer backgroundRenderer; // Use this for the background bounds
    [SerializeField] private float introViewDuration = 3f;
    [SerializeField] private float introToFollowTransitionTime = 2f;
    
    [Header("Circle Effect")]
    [SerializeField] private GameObject circleEffectObject;

    private float camHalfWidth;
    private float camHalfHeight;
    private Vector2 minCamLimits;
    private Vector2 maxCamLimits;
    private Camera mainCam;
    private bool isFollowingPlayer = false;
    private Vector3 introViewPosition;
    private float originalOrthoSize;
    private float introOrthoSize;

    private void Start()
    {
        // Disable the circle effect at the beginning
        if (circleEffectObject != null)
        {
            circleEffectObject.SetActive(false);
        }
        
        mainCam = GetComponent<Camera>();
        originalOrthoSize = 8f; // Your original camera size
        
        // Store the original values
        camHalfHeight = originalOrthoSize;
        camHalfWidth = mainCam.aspect * camHalfHeight;

        // Use the background renderer for bounds calculation
        Bounds backgroundBounds = backgroundRenderer.bounds;
        
        // Calculate camera limits based on the background
        minCamLimits = new Vector2(
            backgroundBounds.min.x + camHalfWidth,
            backgroundBounds.min.y + camHalfHeight
        );
        maxCamLimits = new Vector2(
            backgroundBounds.max.x - camHalfWidth,
            backgroundBounds.max.y - camHalfHeight
        );

        // Calculate the intro view to show just the background
        CalculateBackgroundView(backgroundBounds);
        
        // Set initial camera to show the background
        transform.position = introViewPosition;
        mainCam.orthographicSize = introOrthoSize;
        
        // Start the intro sequence
        StartCoroutine(IntroSequence());
    }

    private void CalculateBackgroundView(Bounds backgroundBounds)
    {
        // Calculate center of the background
        Vector3 backgroundCenter = backgroundBounds.center;
        introViewPosition = new Vector3(backgroundCenter.x, backgroundCenter.y, transform.position.z);
        
        // Calculate orthographic size needed to see the background
        float backgroundWidth = backgroundBounds.size.x;
        float backgroundHeight = backgroundBounds.size.y;
        
        // Calculate the orthographic size needed based on aspect ratio
        float widthOrthoSize = backgroundWidth / (2 * mainCam.aspect);
        float heightOrthoSize = backgroundHeight / 2;
        
        // Use the larger of the two to ensure entire background is visible
        introOrthoSize = Mathf.Max(widthOrthoSize, heightOrthoSize);
        
        // Removed the 5% margin to show exactly the background bounds
        // introOrthoSize *= 1.05f;
    }

    private IEnumerator IntroSequence()
    {
        // Wait for intro duration
        yield return new WaitForSeconds(introViewDuration);
        
        // Begin transition to player follow camera
        float elapsedTime = 0;
        Vector3 targetPos = CalculateTargetPosition();
        
        while (elapsedTime < introToFollowTransitionTime)
        {
            // Smoothly interpolate position and size
            float t = elapsedTime / introToFollowTransitionTime;
            t = Mathf.SmoothStep(0, 1, t); // Add easing
            
            mainCam.orthographicSize = Mathf.Lerp(introOrthoSize, originalOrthoSize, t);
            transform.position = Vector3.Lerp(introViewPosition, targetPos, t);
            
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        
        // Ensure we end at exactly the target values
        mainCam.orthographicSize = originalOrthoSize;
        transform.position = targetPos;
        
        // Enable normal camera following
        isFollowingPlayer = true;
        
        // Activate the circle effect AFTER the camera transition is complete
        if (circleEffectObject != null)
        {
            circleEffectObject.SetActive(true);
        }
    }

    private Vector3 CalculateTargetPosition()
    {
        if (followTarget == null) return transform.position;
        
        Vector3 rawFollowPos = followTarget.position + followOffset;
        float boundedX = Mathf.Clamp(rawFollowPos.x, minCamLimits.x, maxCamLimits.x);
        float boundedY = Mathf.Clamp(rawFollowPos.y, minCamLimits.y, maxCamLimits.y);
        
        return new Vector3(boundedX, boundedY, transform.position.z);
    }

    private void LateUpdate()
    {
        // Only follow the player after the intro sequence
        if (!isFollowingPlayer || followTarget == null) return;

        Vector3 targetPos = CalculateTargetPosition();
        transform.position = Vector3.Lerp(transform.position, targetPos, lerpSpeed * Time.deltaTime);
    }
}