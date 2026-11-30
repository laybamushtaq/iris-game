using UnityEngine;

public class WallMonsterMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float speed = 2f;  // Movement speed of the monster.
    [SerializeField] private BackgroundBoundaryFinder backgroundBounds;  // Reference to the background bounds script.
    [SerializeField] private float startDelay = 6f;  // Delay before the monster starts moving (in seconds).

    [Header("Push Settings")]
    [SerializeField] private float pushForce = 5f;  // Force applied to the player on collision.

    [Header("Player Settings")]
    [SerializeField] private Transform playerTransform;  // Reference to the player's transform.
    [SerializeField] private float playerOffset = 1f;  // Distance in front of the monster the player should maintain.

    private float leftBound;
    private float rightBound;
    private Rigidbody2D rb;
    private float timer = 0f;
    private bool isMoving = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        // Ensure the backgroundBounds reference is set.
        if (backgroundBounds != null)
        {
            leftBound = backgroundBounds.GetLeftBound();
            rightBound = backgroundBounds.GetRightBound();
        }
        else
        {
            Debug.LogError("BackgroundBounds reference not assigned in the Inspector on " + gameObject.name);
        }

        // If the playerTransform wasn't assigned in the Inspector, try to find it by tag.
        if (playerTransform == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                playerTransform = playerObj.transform;
            }
            else
            {
                Debug.LogError("Player not found in the scene. Please assign the playerTransform manually in the Inspector.");
            }
        }
    }

    private void Update()
    {
        // Update the timer and check if it's time to start moving
        if (!isMoving)
        {
            timer += Time.deltaTime;
            if (timer >= startDelay)
            {
                isMoving = true;
                timer = 0f;
            }
        }
    }

    private void FixedUpdate()
    {
        // Only move after the delay has passed
        if (!isMoving)
            return;

        // Move the monster to the right continuously.
        Vector2 newPosition = rb.position + Vector2.right * speed * Time.fixedDeltaTime;
        rb.MovePosition(newPosition);

        // When the monster goes past the right bound, reset its position to the left bound.
        if (rb.position.x > rightBound)
        {
            rb.position = new Vector2(leftBound, rb.position.y);
        }

        // Ensure the player is always in front of the monster.
        if (playerTransform != null && playerTransform.position.x <= rb.position.x)
        {
            // Reposition the player to be ahead of the monster by playerOffset.
            playerTransform.position = new Vector2(rb.position.x + playerOffset, playerTransform.position.y);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Only apply the push if the colliding object is tagged as "Player".
        if (collision.gameObject.CompareTag("Player"))
        {
            Rigidbody2D playerRb = collision.gameObject.GetComponent<Rigidbody2D>();
            if (playerRb != null)
            {
                playerRb.AddForce(Vector2.right * pushForce, ForceMode2D.Impulse);
            }
        }
    }
}