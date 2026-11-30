using UnityEngine;
using System.Collections;

public class PlayerDash : MonoBehaviour
{
    [Header("Dash Settings")]
    public float dashForce = 10f;
    public float dashDuration = 0.2f;
    public float dashCooldown = 1f;
    public KeyCode dashKey = KeyCode.LeftShift;
    public float horizontalDashBooster = 1.5f; // Extra multiplier specifically for horizontal dash
    
    [Header("Visual Effects")]
    public bool createTrail = true;
    public Color trailColor = new Color(1f, 1f, 1f, 0.5f);
    public int trailCount = 5;
    public float trailDuration = 0.5f;
    
    [Header("References")]
    public LayerMask groundLayer;
    public float groundCheckDistance = 0.1f;
    
    // Private variables
    private Rigidbody2D rb;
    private bool canDash = true;
    private bool isDashing = false;
    private float dashTimer = 0f;
    private float cooldownTimer = 0f;
    private SpriteRenderer spriteRenderer;
    private GameObject[] trailObjects;
    private Vector2 dashDirection;
    private float originalDrag;
    private float originalGravity;
    
    // Events for camera effects
    public delegate void DashEvent();
    public static event DashEvent OnDashStart;
    public static event DashEvent OnDashEnd;
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        // Store original physics values
        originalDrag = rb.linearDamping;
        originalGravity = rb.gravityScale;
        
        // Initialize trail objects
        if (createTrail)
        {
            trailObjects = new GameObject[trailCount];
            for (int i = 0; i < trailCount; i++)
            {
                trailObjects[i] = new GameObject("DashTrail_" + i);
                trailObjects[i].transform.SetParent(transform.parent);
                
                SpriteRenderer trailRenderer = trailObjects[i].AddComponent<SpriteRenderer>();
                trailRenderer.sprite = spriteRenderer.sprite;
                trailRenderer.color = trailColor;
                trailRenderer.sortingOrder = spriteRenderer.sortingOrder - 1;
                
                trailObjects[i].SetActive(false);
            }
        }
    }
    
    void Update()
    {
        // Handle cooldown
        if (!canDash && !isDashing)
        {
            cooldownTimer -= Time.deltaTime;
            if (cooldownTimer <= 0)
            {
                canDash = true;
            }
        }
        
        // Check for dash input
        if (Input.GetKeyDown(dashKey) && canDash)
        {
            StartDash();
        }
        
        // Manage active dash
        if (isDashing)
        {
            dashTimer -= Time.deltaTime;
            if (dashTimer <= 0)
            {
                EndDash();
            }
        }
    }
    
    void FixedUpdate()
    {
        // Apply dash force in FixedUpdate for more consistent physics
        if (isDashing)
        {
            // Apply base dash velocity
            Vector2 dashVelocity = dashDirection * dashForce;
            
            // Boost horizontal movement if needed
            if (Mathf.Abs(dashDirection.x) > 0.1f)
            {
                dashVelocity.x *= horizontalDashBooster;
            }
            
            rb.linearVelocity = dashVelocity;
        }
    }
    
    void StartDash()
    {
        isDashing = true;
        canDash = false;
        dashTimer = dashDuration;
        cooldownTimer = dashCooldown;
        
        bool isGrounded = IsGrounded();
        
        // Get input values
        float horizontalInput = Input.GetAxisRaw("Horizontal");
        float verticalInput = Input.GetAxisRaw("Vertical");
        
        // Print debug info
        Debug.Log($"Dash inputs - H: {horizontalInput}, V: {verticalInput}");
        
        // Determine dash direction based on combined inputs
        if (horizontalInput != 0 || verticalInput != 0)
        {
            // Create a direction vector from the inputs
            dashDirection = new Vector2(horizontalInput, verticalInput).normalized;
            Debug.Log($"Dashing with input direction: {dashDirection}");
        }
        // If no input, dash in the direction of movement
        else if (rb.linearVelocity.magnitude > 1f)
        {
            dashDirection = rb.linearVelocity.normalized;
            Debug.Log($"Dashing in velocity direction: {dashDirection}");
        }
        // Default to facing direction if no input or movement
        else
        {
            float facingDirection = transform.localScale.x;
            if (facingDirection == 0) facingDirection = 1;
            dashDirection = new Vector2(Mathf.Sign(facingDirection), 0);
            Debug.Log($"Dashing in facing direction: {dashDirection}");
        }
        
        // Temporarily modify physics properties to reduce friction
        ModifyPhysicsForDash();
        
        // Apply initial dash impulse
        Vector2 initialDashVelocity = dashDirection * dashForce;
        
        // Boost horizontal component specifically
        if (Mathf.Abs(dashDirection.x) > 0.1f)
        {
            initialDashVelocity.x *= horizontalDashBooster;
        }
        
        // Apply the velocity
        rb.linearVelocity = initialDashVelocity;
        Debug.Log($"Applied dash velocity: {rb.linearVelocity}");
        
        // If on ground, help overcome friction
        if (isGrounded)
        {
            // Add a small upward force to overcome ground friction
            rb.AddForce(Vector2.up * 2f, ForceMode2D.Impulse);
        }
        
        // Trigger camera effect
        OnDashStart?.Invoke();
        
        // Create trail effect
        if (createTrail)
        {
            StartCoroutine(CreateTrailEffect());
        }
    }
    
    void ModifyPhysicsForDash()
    {
        // Store current values
        originalDrag = rb.linearDamping;
        originalGravity = rb.gravityScale;
        
        // Reduce friction and gravity during dash
        rb.linearDamping = 0;
        rb.gravityScale = 0.1f;
        
        // Disable rotation
        rb.freezeRotation = true;
    }
    
    void RestorePhysics()
    {
        // Restore original physics properties
        rb.linearDamping = originalDrag;
        rb.gravityScale = originalGravity;
    }
    
    void EndDash()
    {
        isDashing = false;
        
        // Restore physics properties
        RestorePhysics();
        
        Debug.Log("Dash ended, velocity: " + rb.linearVelocity);
        
        // Trigger camera effect
        OnDashEnd?.Invoke();
    }
    
    System.Collections.IEnumerator CreateTrailEffect()
    {
        for (int i = 0; i < trailCount; i++)
        {
            if (trailObjects[i] != null)
            {
                // Set position and rotation to match player
                trailObjects[i].transform.position = transform.position;
                trailObjects[i].transform.rotation = transform.rotation;
                trailObjects[i].transform.localScale = transform.localScale;
                
                // Make visible
                trailObjects[i].SetActive(true);
                
                // Schedule to hide after duration
                StartCoroutine(HideTrailObject(trailObjects[i], trailDuration));
            }
            
            // Wait a fraction of the dash duration before creating next trail
            yield return new WaitForSeconds(dashDuration / trailCount);
        }
    }
    
    System.Collections.IEnumerator HideTrailObject(GameObject trail, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (trail != null)
        {
            trail.SetActive(false);
        }
    }
    
    bool IsGrounded()
    {
        // Simple ground check using raycast
        RaycastHit2D hit = Physics2D.Raycast(
            transform.position, 
            Vector2.down, 
            groundCheckDistance, 
            groundLayer
        );
        
        return hit.collider != null;
    }
    
    // Visualize ground check in editor
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawLine(
            transform.position, 
            transform.position + Vector3.down * groundCheckDistance
        );
    }
}