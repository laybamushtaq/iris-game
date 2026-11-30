using UnityEngine;

public class EnemyBulletL3 : MonoBehaviour
{
    [SerializeField] public float speed = 5f;
    [SerializeField] public float lifeTime = 5f;
    [SerializeField] public float damage = 20f;

     virtual public void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    virtual public void Update()
    {
        transform.Translate(Vector2.left * speed * Time.deltaTime);
    }

    virtual public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // Try to deal damage to the player
            PlayerHealth player = collision.GetComponent<PlayerHealth>();
            if (player != null)
            {
                player.TakeDamage(damage);
            }

            Destroy(gameObject);
        }
    }
}