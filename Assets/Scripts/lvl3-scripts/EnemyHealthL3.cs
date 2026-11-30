using System.Collections;
using UnityEngine;

public class EnemyHealthL3 : MonoBehaviour
{
    public float maxHP = 100f;
    private float currentHP;
    private Vector3 startPosition;

    private SpriteRenderer spriteRenderer;
    private EnemyDrone droneScript;
    private Collider2D col;

    private void Start()
    {
        currentHP = maxHP;
        startPosition = transform.position;

        spriteRenderer = GetComponent<SpriteRenderer>();
        droneScript = GetComponent<EnemyDrone>();
        col = GetComponent<Collider2D>();
    }

    public void TakeDamage(float damage)
    {
        currentHP -= damage;
        Debug.Log("Bird HP = " + currentHP);

        if (currentHP <= 0)
        {
            Debug.Log("Bird died — starting respawn timer");
            StartCoroutine(RespawnAfterDelay(6f));
        }
    }

    private IEnumerator RespawnAfterDelay(float delay)
    {
        // Disable visual + behavior
        if (spriteRenderer != null) spriteRenderer.enabled = false;
        if (droneScript != null) droneScript.enabled = false;
        if (col != null) col.enabled = false;

        yield return new WaitForSeconds(delay);

        // Reset
        currentHP = maxHP;
        transform.position = startPosition;

        if (spriteRenderer != null) spriteRenderer.enabled = true;
        if (droneScript != null)
        {
            droneScript.enabled = true;
            droneScript.hasStopped = false; // ← add this line
        }
        if (col != null) col.enabled = true;

        Debug.Log("Bird respawned!");
    }
}