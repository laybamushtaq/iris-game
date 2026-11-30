using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class ZoomOnComputer : MonoBehaviour
{
    public Camera mainCamera;

    [Header("Zoom Settings")]
    public Vector3 zoomPosition;
    public float zoomSize = 3f;
    public float zoomSpeed = 5f;

    [Header("Optional")] //Optionally ignore unwanted clicks on input and camera 
    public TMP_InputField inputFieldToIgnore;
    public MonoBehaviour cameraRulesScript; 

    [Header("Manual Fallback")]
    public Transform manualFollowTarget;    //Follow player
    public Vector3 manualFollowOffset = Vector3.zero;

    private Vector3 originalPosition;
    private float originalSize;
    private bool isZoomed = false;

    private static ZoomOnComputer activeZoom;

    void Start()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;

        originalPosition = mainCamera.transform.position;
        originalSize = mainCamera.orthographicSize;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && !ClickedOnInputField())
        {
            if (IsMouseOverThisObject())
            {
                HandleZoomRequest();
            }
        }
    }

    void HandleZoomRequest()
    {
        if (activeZoom != null && activeZoom != this)
        {
            activeZoom.ZoomOut();
        }

        if (!isZoomed)
        {
            ZoomIn();
            activeZoom = this;
        }
        else
        {
            ZoomOut();
            activeZoom = null;
        }
    }

    void ZoomIn()
    {
        isZoomed = true;

        if (cameraRulesScript != null)
            cameraRulesScript.enabled = false;

        StopAllCoroutines();
    
        //Store the configured zoom position
        Vector3 targetZoomPos = zoomPosition;
        Debug.Log($"Zooming to position: {targetZoomPos} for object: {gameObject.name}");
    
        //Z-coordinate from the camera
        targetZoomPos.z = mainCamera.transform.position.z;
    
        StartCoroutine(SmoothZoom(targetZoomPos, zoomSize));
    }

    public void ZoomOut()
    {
        isZoomed = false;

        StopAllCoroutines();
    
        //Smooth zoom the camera size
        StartCoroutine(SmoothZoomSizeOnly(originalSize));
    
        //Re-enable camera rules immediately
        if (cameraRulesScript != null)
            cameraRulesScript.enabled = true;
    }

//Size-only zoom
    System.Collections.IEnumerator SmoothZoomSizeOnly(float targetSize)
    {
        while (Mathf.Abs(mainCamera.orthographicSize - targetSize) > 0.01f)
        {
            mainCamera.orthographicSize = Mathf.Lerp(
                mainCamera.orthographicSize,
                targetSize,
                Time.deltaTime * zoomSpeed
            );
            yield return null;
        }
    
        mainCamera.orthographicSize = targetSize;
    }

    bool ClickedOnInputField()
    {
        GameObject clickedObj = EventSystem.current.currentSelectedGameObject;
        return clickedObj != null && inputFieldToIgnore != null && clickedObj == inputFieldToIgnore.gameObject;
    }

    bool IsMouseOverThisObject()
    {
        Vector2 mouseWorld = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        Collider2D hit = Physics2D.OverlapPoint(mouseWorld);
        return hit != null && hit.gameObject == gameObject;
    }

    System.Collections.IEnumerator SmoothZoom(Vector3 targetPos, float targetSize)
    {
        while (Mathf.Abs(mainCamera.orthographicSize - targetSize) > 0.01f ||
               Vector2.Distance(mainCamera.transform.position, targetPos) > 0.01f)
        {
            mainCamera.orthographicSize = Mathf.Lerp(
                mainCamera.orthographicSize,
                targetSize,
                Time.deltaTime * zoomSpeed
            );

            mainCamera.transform.position = Vector3.Lerp(
                mainCamera.transform.position,
                targetPos,
                Time.deltaTime * zoomSpeed
            );

            yield return null;
        }

        mainCamera.orthographicSize = targetSize;
        mainCamera.transform.position = targetPos;
    }
    public void ResetZoomPosition(Vector3 position)
    {
        zoomPosition = position;
        Debug.Log($"Reset zoom position for {gameObject.name} to {zoomPosition}");
    }
}
