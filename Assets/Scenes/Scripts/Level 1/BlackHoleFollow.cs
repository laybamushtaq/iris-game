using UnityEngine;

public class BlackHoleFollow : MonoBehaviour
{
    public Transform player;
    public float normalSpeed = 3.3f;
    public float offScreenSpeed = 8f;  // Faster speed when off-screen
    public float rotationSpeed = 40f;
    
    [Header("Chase Delay Settings")]
    public float initialDelay = 5f;    // Time in seconds before chasing starts automatically
    public float playerMovementThreshold = 0.5f; // How far player must move to trigger chase
    
    // Private variables
    private Camera mainCamera;
    private bool isChasing = false;
    private float timer = 0f;
    private Vector3 initialPlayerPosition;
    private bool playerHasMoved = false;
    
    void Start()
    {
        // Find player if not assigned
        if (player == null)
            player = GameObject.FindGameObjectWithTag("Player").transform;
        
        mainCamera = Camera.main;
        
        // Store initial player position only once
        if (player != null)
            initialPlayerPosition = player.position;
            
        Debug.Log("Black hole initialized. Waiting for player to move or timer to expire.");
    }
    
    void Update()
    {
        // Rotate the black hole sprite
        transform.Rotate(0, 0, rotationSpeed * Time.deltaTime);
        
        // Only check for player movement if chase hasn't started yet
        if (player != null && !isChasing)
        {
            // Check if player has moved significantly from initial position
            if (Vector3.Distance(player.position, initialPlayerPosition) > playerMovementThreshold)
            {
                playerHasMoved = true;
                isChasing = true;
                Debug.Log("Player has moved significantly. Chase started!");
            }
            
            // Update timer if not chasing yet
            timer += Time.deltaTime;
            if (timer >= initialDelay)
            {
                isChasing = true;
                Debug.Log("Time delay reached. Chase started!");
            }
        }
        
        // Chase player if conditions are met
        if (isChasing && player != null)
        {
            ChasePlayer();
        }
    }
    
    void ChasePlayer()
    {
        // Calculate direction to player
        Vector3 direction = player.position - transform.position;
        
        // Check if black hole is visible on screen
        Vector3 viewportPosition = mainCamera.WorldToViewportPoint(transform.position);
        bool isVisible = viewportPosition.x >= 0 && viewportPosition.x <= 1 && 
                         viewportPosition.y >= 0 && viewportPosition.y <= 1 &&
                         viewportPosition.z > 0;
        
        // Use appropriate speed based on visibility
        float currentSpeed = isVisible ? normalSpeed : offScreenSpeed;
        
        // Move toward player
        transform.position += direction.normalized * currentSpeed * Time.deltaTime;
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player caught by black hole!");
            // Add your game over logic here
        }
    }
    
    // Optional: Visualize in the editor
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, 0.5f);
        
        if (player != null && Application.isPlaying)
        {
            // Draw the movement threshold
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(initialPlayerPosition, playerMovementThreshold);
            
            // Draw chase lines
            Gizmos.color = Color.green;
            Gizmos.DrawLine(transform.position, transform.position + (player.position - transform.position).normalized * normalSpeed);
            
            Gizmos.color = Color.red;
            Gizmos.DrawLine(transform.position, transform.position + (player.position - transform.position).normalized * offScreenSpeed);
        }
    }
}