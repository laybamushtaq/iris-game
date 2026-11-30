using UnityEngine;

public class BlackHolePullEffect : MonoBehaviour
{
    public float radius = 5f;
    public float pullStrength = 10f;
    public LayerMask affectedLayers;
    public bool pullTowardsBlackHole = true;
    
    [Header("Visual Only Distortion")]
    public bool visualDistortionOnly = false;
    public float visualMaxOffset = 0.2f;
    
    // Sprites affected by visual distortion
    private SpriteRenderer[] affectedSprites;
    private Vector3[] originalPositions;
    private Vector3[] originalScales;
    
    void Start()
    {
        // Cache all sprites in the scene for visual distortion
        if (visualDistortionOnly)
        {
            affectedSprites = FindObjectsOfType<SpriteRenderer>();
            originalPositions = new Vector3[affectedSprites.Length];
            originalScales = new Vector3[affectedSprites.Length];
            
            for (int i = 0; i < affectedSprites.Length; i++)
            {
                // Skip the black hole itself
                if (affectedSprites[i].transform == transform ||
                    affectedSprites[i].transform.IsChildOf(transform))
                    continue;
                
                originalPositions[i] = affectedSprites[i].transform.position;
                originalScales[i] = affectedSprites[i].transform.localScale;
            }
        }
    }
    
    void Update()
    {
        if (visualDistortionOnly)
        {
            ApplyVisualDistortion();
        }
    }
    
    void FixedUpdate()
    {
        if (!visualDistortionOnly && pullTowardsBlackHole)
        {
            ApplyPhysicalPull();
        }
    }
    
    void ApplyPhysicalPull()
    {
        Collider2D[] objectsInRange = Physics2D.OverlapCircleAll(transform.position, radius, affectedLayers);
        
        foreach (Collider2D obj in objectsInRange)
        {
            // Skip the black hole itself
            if (obj.transform == transform || obj.transform.IsChildOf(transform))
                continue;
                
            Rigidbody2D rb = obj.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                Vector2 direction = (Vector2)transform.position - rb.position;
                float distance = direction.magnitude;
                
                float forceMagnitude = pullStrength / (distance * distance + 0.1f);
                Vector2 force = direction.normalized * forceMagnitude;
                
                rb.AddForce(force);
            }
        }
    }
    
    void ApplyVisualDistortion()
    {
        for (int i = 0; i < affectedSprites.Length; i++)
        {
            if (affectedSprites[i] == null) continue;
            
            // Skip the black hole itself
            if (affectedSprites[i].transform == transform ||
                affectedSprites[i].transform.IsChildOf(transform))
                continue;
            
            // Calculate direction and distance to black hole
            Vector3 direction = transform.position - originalPositions[i];
            float distance = direction.magnitude;
            
            if (distance < radius)
            {
                // Calculate distortion factor (stronger closer to black hole)
                float factor = 1f - (distance / radius);
                factor = factor * factor; // Square for non-linear falloff
                
                // Move sprite slightly toward black hole
                Vector3 offset = direction.normalized * factor * visualMaxOffset;
                affectedSprites[i].transform.position = originalPositions[i] + offset;
                
                // Optional: Scale the sprite (stretching effect)
                float scaleFactor = 1f + factor * 0.1f;
                affectedSprites[i].transform.localScale = originalScales[i] * scaleFactor;
            }
            else
            {
                // Reset to original position
                affectedSprites[i].transform.position = originalPositions[i];
                affectedSprites[i].transform.localScale = originalScales[i];
            }
        }
    }
    
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}