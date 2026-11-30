using UnityEngine;

public class BackgroundBoundaryFinder : MonoBehaviour
{
    private float leftBound;
    private float rightBound;

    private void Awake()
    {
        // Get the SpriteRenderer attached to this GameObject.
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            // Determine the leftmost and rightmost x-coordinates in world space.
            leftBound = spriteRenderer.bounds.min.x;
            rightBound = spriteRenderer.bounds.max.x;
            Debug.Log("Left Bound: " + leftBound + " | Right Bound: " + rightBound);
        }
        else
        {
            Debug.LogError("No SpriteRenderer found on " + gameObject.name);
        }
    }

    // Public methods to access the bounds.
    public float GetLeftBound() { return leftBound; }
    public float GetRightBound() { return rightBound; }
}