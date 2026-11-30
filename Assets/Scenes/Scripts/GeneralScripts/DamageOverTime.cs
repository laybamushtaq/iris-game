using UnityEngine;

public class DamageOverTime : MonoBehaviour
{
    [SerializeField] private float baseDamagePerSecond = 5f;
    [SerializeField] private float damageMultiplier = 1f;

    private float contactTime = 0f;
    private bool isTouchingPlayer = false;
    private PlayerHealth playerHealth;

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            playerHealth = collision.collider.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                isTouchingPlayer = true;
                contactTime = 0f;
            }
        }
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (isTouchingPlayer && playerHealth != null)
        {
            contactTime += Time.deltaTime;

            float damageThisFrame = baseDamagePerSecond * (1 + contactTime * damageMultiplier) * Time.deltaTime;
            playerHealth.TakeDamage(damageThisFrame);
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            isTouchingPlayer = false;
            contactTime = 0f;
            playerHealth = null;
        }
    }
}