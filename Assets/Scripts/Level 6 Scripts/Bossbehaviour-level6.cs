using UnityEngine;
using UnityEngine.SceneManagement; // Add this namespace
using System.Collections; // Add this for IEnumerator
public class EnemyHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public float health = 50f;
    public float damageFlashDuration = 0.1f; // Duration the boss flashes red

    [Header("Projectile Settings")]
    public GameObject projectilePrefab;   // Assign your projectile prefab in the Inspector.
    public float fireRate = 2f;           // Time (in seconds) between shots.
    public float projectileSpeed = 10f;   // Speed of the projectile.
    public Transform firePoint;           // The point from which projectiles will be spawned.

    [Header("Movement Settings")]
    public float moveSpeed = 3f;          // Speed at which the boss moves.
    public float moveDelayMin = 0.5f;     // Minimum delay between moves.
    public float moveDelayMax = 1.5f;     // Maximum delay between moves.
    public float radius = 5f;             // Movement radius around the spawn point.

    private Vector2 startPosition;        // Starting position of the boss.
    private float nextFireTime = 0f;      // Timer to control firing intervals.
    private SpriteRenderer spriteRenderer; // To show damage flash effect.

    [Header("Scene Settings")]
    public string sceneToLoad = "NextScene"; // Name of the scene to load after death

    void Start()
    {
        startPosition = transform.position;
        spriteRenderer = GetComponent<SpriteRenderer>(); // Assumes a SpriteRenderer is attached
        StartCoroutine(RandomMovement());
    }

    void Update()
    {
        // Find the player by tag (the player no longer needs to be directly referenced)
        GameObject playerObject = GameObject.FindWithTag("Player");

        // Ensure the player exists and is assigned before shooting
        if (playerObject != null && Time.time >= nextFireTime)
        {
            Vector3 playerPosition = playerObject.transform.position;
            ShootProjectile(playerPosition);
            nextFireTime = Time.time + fireRate;
        }
    }

    /// <summary>
    /// Instantiates and fires a projectile toward the player's current position,
    /// using the firePoint's position.
    /// </summary>
    void ShootProjectile(Vector3 playerPosition)
    {
        // Use firePoint's position if available, otherwise use enemy's position
        Vector2 spawnPosition = firePoint != null ? (Vector2)firePoint.position : (Vector2)transform.position;
        
        // Calculate direction towards the player
        Vector2 direction = ((Vector2)playerPosition - spawnPosition).normalized;

        // Instantiate the projectile at the spawn position
        GameObject projectile = Instantiate(projectilePrefab, spawnPosition, Quaternion.identity);
        
        // Set the velocity of the projectile
        Rigidbody2D rb = projectile.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = direction * projectileSpeed;
        }
    }

    /// <summary>
    /// Coroutine for random movement in cardinal directions while staying within a circle of radius 'radius'.
    /// </summary>
    IEnumerator RandomMovement()
    {
        while (true)
        {
            Vector2 direction = Vector2.zero;
            int randomDir = Random.Range(0, 4); // 0: up, 1: down, 2: left, 3: right
            switch (randomDir)
            {
                case 0: direction = Vector2.up; break;
                case 1: direction = Vector2.down; break;
                case 2: direction = Vector2.left; break;
                case 3: direction = Vector2.right; break;
            }

            float distance = Random.Range(0.5f, radius);
            Vector2 targetPos = (Vector2)transform.position + direction * distance;

            Vector2 offset = targetPos - startPosition;
            if (offset.magnitude > radius)
            {
                offset = offset.normalized * radius;
                targetPos = startPosition + offset;
            }

            float journeyLength = Vector2.Distance(transform.position, targetPos);
            float journeyDuration = journeyLength / moveSpeed;
            float elapsedTime = 0f;
            Vector2 startingPos = transform.position;

            while (elapsedTime < journeyDuration)
            {
                transform.position = Vector2.Lerp(startingPos, targetPos, elapsedTime / journeyDuration);
                elapsedTime += Time.deltaTime;
                yield return null;
            }
            transform.position = targetPos;

            yield return new WaitForSeconds(Random.Range(moveDelayMin, moveDelayMax));
        }
    }

    /// <summary>
    /// Applies damage to the boss and triggers a visual flash to indicate damage.
    /// </summary>
    /// <param name="damage">Amount of damage to apply.</param>
    public void TakeDamage(float damage)
    {
        health -= damage;
        Debug.Log("Boss took damage, current health: " + health);

        if (spriteRenderer != null)
        {
            StartCoroutine(DamageFlash());
        }

        if (health <= 0)
        {
            Die();
        }
    }

    /// <summary>
    /// Coroutine to flash the boss's sprite red briefly when damage is taken.
    /// </summary>
    IEnumerator DamageFlash()
    {
        Debug.Log("Flashing Red!");  // Debug log to confirm coroutine is running
        Color originalColor = spriteRenderer.color;
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(damageFlashDuration);
        spriteRenderer.color = originalColor;
    }

    /// <summary>
    /// Initiates the boss's death sequence with a fade-out effect.
    /// </summary>
    void Die()
    {
        Debug.Log("Boss died!");
        StartCoroutine(FadeOutAndDestroy());
    }

    /// <summary>
    /// Coroutine to gradually fade out the boss before destroying it and loading a new scene.
    /// </summary>
    IEnumerator FadeOutAndDestroy()
    {
        if (spriteRenderer != null)
        {
            Color originalColor = spriteRenderer.color;
            float fadeDuration = 1f;
            float timer = 0f;
            while (timer < fadeDuration)
            {
                timer += Time.deltaTime;
                float alpha = Mathf.Lerp(originalColor.a, 0, timer / fadeDuration);
                spriteRenderer.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);
                yield return null;
            }
        }

        // Load the specified scene after fade-out
        SceneManager.LoadScene(sceneToLoad);
        Destroy(gameObject);
    }
}
