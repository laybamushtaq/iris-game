using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public float maxHP = 200f;
    private float currentHP;

    void Start()
    {
        currentHP = maxHP;
    }

    public void TakeDamage(float damage)
    {
        currentHP -= damage;
        Debug.Log("Player HP: " + currentHP);

        if (currentHP <= 0)
        {
            Die();
        }
    }
    
    public float GetHealthPercent()
    {
        return currentHP / maxHP;
    }

    void Die()
    {
        Debug.Log("Player died!");
        // You can expand this: show death animation, disable controls, reload scene, etc.
        
        //Shows the death screen
        FindObjectOfType<DeathScreenManager>().ShowDeathScreen();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Deathzone"))
        {
            Debug.Log("Player touched DeathZone — instant death");
            currentHP = 0;
            Die();
        }
    }

}