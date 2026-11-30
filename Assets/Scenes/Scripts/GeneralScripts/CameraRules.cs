using UnityEngine;

public class CameraRules : MonoBehaviour
{
    [SerializeField] private Vector3 followOffset;
    [SerializeField] private float lerpSpeed = 5f;
    [SerializeField] private SpriteRenderer levelBoundsRenderer;

    private Transform followTarget;
    private float camHalfWidth;
    private float camHalfHeight;
    private Vector2 minCamLimits;
    private Vector2 maxCamLimits;

    private void Start()
    {
        Camera mainCam = GetComponent<Camera>();
        mainCam.orthographicSize = 8f;

        camHalfHeight = mainCam.orthographicSize;
        camHalfWidth = mainCam.aspect * camHalfHeight;

        Bounds levelBounds = levelBoundsRenderer.bounds;

        minCamLimits = new Vector2(
            levelBounds.min.x + camHalfWidth,
            levelBounds.min.y + camHalfHeight
        );

        maxCamLimits = new Vector2(
            levelBounds.max.x - camHalfWidth,
            levelBounds.max.y - camHalfHeight
        );

        TryFindTarget();
    }

    private void LateUpdate()
    {
        if (followTarget == null)
        {
            TryFindTarget();
            if (followTarget == null) return;
        }

        Vector3 rawFollowPos = followTarget.position + followOffset;

        float boundedX = Mathf.Clamp(rawFollowPos.x, minCamLimits.x, maxCamLimits.x);
        float boundedY = Mathf.Clamp(rawFollowPos.y, minCamLimits.y, maxCamLimits.y);

        Vector3 adjustedPos = new Vector3(boundedX, boundedY, transform.position.z);
        Vector3 smoothedCamPos = Vector3.Lerp(transform.position, adjustedPos, lerpSpeed * Time.deltaTime);

        transform.position = smoothedCamPos;
    }

    private void TryFindTarget()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            followTarget = player.transform;
        }
    }
}