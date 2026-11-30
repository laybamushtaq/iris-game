using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class CircleBlurUIUpdater : MonoBehaviour
{
    public Camera gameCamera;
    public Transform player1;
    public Transform player2;
    [Tooltip("Reference to your CameraRules component")]
    public CameraRules cameraController;
    [Tooltip("Reference to BackgroundBoundaryFinder component or GameObject")]
    public BackgroundBoundaryFinder backgroundBoundary;

    [Range(0.01f, 0.5f)] public float circleRadius = 0.2f;
    [Range(0.001f, 0.1f)] public float softEdge = 0.02f;
    [Tooltip("Time in seconds to show full screen before activating circle effect")]
    public float fullScreenDuration = 3f;
    [Tooltip("Additional delay before camera starts to follow player (in seconds)")]
    public float playerFollowDelay = 2f;
    [Tooltip("True to start with full screen, false to start with circle effect")]
    public bool startWithFullScreen = true;
    
    private Material circleMaterial;
    private RawImage overlay;
    private bool isFading = false;
    private Transform activePlayer;
    private float initialRadius = 1.5f; // Value larger than 1 to show full screen
    private bool isInitialized = false;
    private bool isCameraControlEnabled = true;

    void Start()
    {
        overlay = GetComponent<RawImage>() ?? gameObject.AddComponent<RawImage>();

        RectTransform rt = GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        Shader circleShader = Shader.Find("Unlit/CircleBlurShader");
        if (circleShader != null)
        {
            circleMaterial = new Material(circleShader);
            overlay.material = circleMaterial;
        }
        else
        {
            Debug.LogError("Cannot find Unlit/CircleBlurShader shader!");
        }

        overlay.color = Color.white;
        overlay.enabled = true;

        if (gameCamera != null && circleMaterial != null)
        {
            float screenAspect = (float)Screen.width / Screen.height;
            circleMaterial.SetFloat("_AspectRatio", screenAspect);
        }

        // Find CameraRules if not assigned
        if (cameraController == null)
        {
            cameraController = gameCamera.GetComponent<CameraRules>();
            if (cameraController == null && gameCamera != null)
            {
                cameraController = gameCamera.gameObject.GetComponent<CameraRules>();
            }
        }

        // Find BackgroundBoundaryFinder if not assigned
        if (backgroundBoundary == null)
        {
            backgroundBoundary = FindObjectOfType<BackgroundBoundaryFinder>();
        }

        // Apply default center and radius
        if (circleMaterial != null)
        {
            circleMaterial.SetVector("_Center", new Vector4(0.5f, 0.5f, 0, 0));
            
            // Start with full screen view if specified
            if (startWithFullScreen)
            {
                circleMaterial.SetFloat("_Radius", initialRadius); // Start with full screen view
                
                if (cameraController != null)
                {
                    // Temporarily disable camera follow
                    DisableCameraControl();
                    StartCoroutine(InitialFullScreenSequence());
                }
                else
                {
                    // Just do the circle effect transition without camera control
                    StartCoroutine(CircleEffectOnlyTransition());
                }
            }
            else
            {
                circleMaterial.SetFloat("_Radius", circleRadius);
                isInitialized = true;
            }
            
            circleMaterial.SetFloat("_SoftEdgeSize", softEdge);
        }

        AssignActivePlayer();
    }

    void Update()
    {
        if (circleMaterial == null || gameCamera == null || !isInitialized)
            return;

        if (activePlayer == null)
            AssignActivePlayer();

        Vector4 center = new Vector4(0.5f, 0.5f, 0, 0); // Default center in middle of screen
        if (activePlayer != null)
        {
            Vector3 viewportPos = gameCamera.WorldToViewportPoint(activePlayer.position);
            viewportPos.x = Mathf.Clamp01(viewportPos.x);
            viewportPos.y = Mathf.Clamp01(viewportPos.y);
            center = new Vector4(viewportPos.x, viewportPos.y, 0, 0);
        }

        circleMaterial.SetVector("_Center", center);
        circleMaterial.SetFloat("_Radius", circleRadius);
        circleMaterial.SetFloat("_SoftEdgeSize", softEdge);
    }

    private IEnumerator InitialFullScreenSequence()
    {
        // Set camera to show full background
        if (gameCamera != null && gameCamera.orthographic && backgroundBoundary != null)
        {
            float leftBound = backgroundBoundary.GetLeftBound();
            float rightBound = backgroundBoundary.GetRightBound();
            
            // Center camera on the background
            float centerX = (leftBound + rightBound) / 2f;
            Vector3 centerPos = new Vector3(centerX, gameCamera.transform.position.y, gameCamera.transform.position.z);
            gameCamera.transform.position = centerPos;
            
            // Calculate the orthographic size needed to see the entire width
            float backgroundWidth = Mathf.Abs(rightBound - leftBound);
            float aspectRatio = (float)Screen.width / Screen.height;
            float targetOrthoSize = backgroundWidth / (2f * aspectRatio);
            
            // Add padding (10%)
            targetOrthoSize *= 1.1f;
            
            // Store original size
            float originalSize = gameCamera.orthographicSize;
            
            // Set size to fit background
            gameCamera.orthographicSize = targetOrthoSize;
            
            // Wait for the initial duration
            yield return new WaitForSeconds(fullScreenDuration);
            
            // Transition circle effect first
            float circleTransitionDuration = 1f;
            float elapsed = 0f;
            
            while (elapsed < circleTransitionDuration)
            {
                elapsed += Time.deltaTime;
                float progress = elapsed / circleTransitionDuration;
                
                // Transition from full screen to focused circle
                float currentRadius = Mathf.Lerp(initialRadius, circleRadius, progress);
                circleMaterial.SetFloat("_Radius", currentRadius);
                
                yield return null;
            }
            
            // Additional delay before camera starts following again
            yield return new WaitForSeconds(playerFollowDelay);
            
            // Smooth transition back to original camera size
            float cameraSizeTransitionDuration = 1f;
            elapsed = 0f;
            
            while (elapsed < cameraSizeTransitionDuration)
            {
                elapsed += Time.deltaTime;
                float progress = elapsed / cameraSizeTransitionDuration;
                
                // Smooth transition back to original size
                gameCamera.orthographicSize = Mathf.Lerp(targetOrthoSize, originalSize, progress);
                
                yield return null;
            }
            
            // Re-enable the camera controller
            EnableCameraControl();
        }
        else
        {
            // Just do circle transition if we don't have camera or background
            yield return new WaitForSeconds(fullScreenDuration);
            
            // Simple circle effect transition
            float duration = 1f;
            float elapsed = 0f;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float progress = elapsed / duration;
                float currentRadius = Mathf.Lerp(initialRadius, circleRadius, progress);
                circleMaterial.SetFloat("_Radius", currentRadius);
                yield return null;
            }
            
            // Wait for player follow delay
            yield return new WaitForSeconds(playerFollowDelay);
            
            // Re-enable the camera controller
            EnableCameraControl();
        }
        
        isInitialized = true;
    }
    
    private IEnumerator CircleEffectOnlyTransition()
    {
        // Wait for the specified duration
        yield return new WaitForSeconds(fullScreenDuration);
        
        // Transition from full screen to circle effect
        float duration = 1f;
        float elapsed = 0f;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float progress = elapsed / duration;
            float currentRadius = Mathf.Lerp(initialRadius, circleRadius, progress);
            circleMaterial.SetFloat("_Radius", currentRadius);
            yield return null;
        }
        
        isInitialized = true;
    }
    
    // Disable the camera controller's ability to follow the player
    private void DisableCameraControl()
    {
        if (cameraController != null)
        {
            // We need to disable the LateUpdate functionality
            // Since we can't directly disable it, we'll use a script-enabled approach
            cameraController.enabled = false;
            isCameraControlEnabled = false;
        }
    }
    
    // Re-enable the camera controller
    private void EnableCameraControl()
    {
        if (cameraController != null && !isCameraControlEnabled)
        {
            cameraController.enabled = true;
            isCameraControlEnabled = true;
        }
    }

    private void AssignActivePlayer()
    {
        if (player1 != null && player1.gameObject.activeInHierarchy)
        {
            activePlayer = player1;
        }
        else if (player2 != null && player2.gameObject.activeInHierarchy)
        {
            activePlayer = player2;
        }
        else
        {
            GameObject taggedPlayer = GameObject.FindGameObjectWithTag("Player");
            if (taggedPlayer != null)
                activePlayer = taggedPlayer.transform;
        }
    }

    public void FadeOutEffect()
    {
        if (!isFading)
            StartCoroutine(FadeOutCoroutine());
    }

    private IEnumerator FadeOutCoroutine()
    {
        isFading = true;

        float duration = 1f;
        float startRadius = circleRadius;
        float endRadius = 0f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            circleRadius = Mathf.Lerp(startRadius, endRadius, elapsed / duration);
            yield return null;
        }

        circleRadius = 0f;
        overlay.enabled = false;
    }

    // Call this to show full screen again for the specified duration
    public void ShowFullScreenThenFocus(float duration = -1f, float followDelay = -1f)
    {
        if (duration < 0)
            duration = fullScreenDuration;
            
        if (followDelay < 0)
            followDelay = playerFollowDelay;
            
        StopAllCoroutines();
        isInitialized = false;
        circleMaterial.SetFloat("_Radius", initialRadius);
        
        if (cameraController != null)
        {
            DisableCameraControl();
            StartCoroutine(InitialFullScreenSequence());
        }
        else
        {
            StartCoroutine(CircleEffectOnlyTransition());
        }
    }
    
    // In case the camera aspect ratio changes (e.g., device rotation, window resize)
    void OnRectTransformDimensionsChange()
    {
        if (circleMaterial != null && gameCamera != null)
        {
            float screenAspect = (float)Screen.width / Screen.height;
            circleMaterial.SetFloat("_AspectRatio", screenAspect);
        }
    }
    
    private void OnDestroy()
    {
        // Make sure camera control is re-enabled if this object is destroyed
        if (cameraController != null && !isCameraControlEnabled)
        {
            cameraController.enabled = true;
        }
    }
}