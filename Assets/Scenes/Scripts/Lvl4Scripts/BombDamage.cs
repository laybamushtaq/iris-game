using UnityEngine;

public class BombDamage : EnemyBullet
{
    override public void Start()
    {
    }
    
    override public void Update()
    {
    }
    
    override public void OnTriggerEnter2D(Collider2D collision)
    {
    }
    
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            DeflectFunction deflect = collision.gameObject.GetComponent<DeflectFunction>();
            
            // Check if player is deflecting 
            if (deflect != null && deflect.IsDeflecting())
            {
                Debug.Log("Bomb damage deflected!");
                return;
            }
            
            // Player not deflecting, apply damage normally
            PlayerHealth player = collision.gameObject.GetComponent<PlayerHealth>();
            if (player != null)
            {
                player.TakeDamage(damage);
                Debug.Log("Bomb damaged player for " + damage);
            }

            Destroy(gameObject);
        }
    }
    
    private void Explode()
    {
        Collider2D[] hitColliders = Physics2D.OverlapCircleAll(transform.position, 5f);
        
        foreach (Collider2D hitCollider in hitColliders)
        {
            if (hitCollider.CompareTag("Player"))
            {
                DeflectFunction deflect = hitCollider.GetComponent<DeflectFunction>();
                
                // Check if player is deflecting 
                if (deflect != null && deflect.IsDeflecting())
                {
                    Debug.Log("Explosion damage deflected!");
                    continue;
                }
                
                PlayerHealth player = hitCollider.GetComponent<PlayerHealth>();
                if (player != null)
                {
                    player.TakeDamage(damage);
                    Debug.Log("Bomb explosion damaged player for " + damage);
                }
            }
        }
        
        Destroy(gameObject);
    }
}