using UnityEngine;

public class Projectile : MonoBehaviour
{
    public int damage = 10;  // Damage to deal to the player.

    // Reference to the DeflectFunction script
    private DeflectFunction deflectScript;

    void Start()
    {
        // Find the DeflectFunction script on the player
        deflectScript = GameObject.FindGameObjectWithTag("Player")?.GetComponent<DeflectFunction>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Check if the projectile hit the player
        if (collision.gameObject.CompareTag("Player"))
        {
            // If deflect is active, destroy the projectile
            if (deflectScript != null && deflectScript.IsDeflecting())
            {
                // Log for debugging
                Debug.Log("Deflect active, projectile destroyed");
                Destroy(gameObject);
            }
            else
            {
                // Otherwise, deal damage to the player
                PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();
                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(damage);
                }

                // Destroy the projectile after hitting the player
                Destroy(gameObject);
            }
        }
        else
        {
            // Destroy projectile on collision with other objects
            Destroy(gameObject);
        }
    }
}
