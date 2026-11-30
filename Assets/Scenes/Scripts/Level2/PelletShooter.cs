using UnityEngine;
using UnityEngine.SceneManagement; 

public class PelletShooter : MonoBehaviour
{
    public GameObject pelletPrefab;
    public Transform firePoint;
    public float fireInterval = 3f;
    public float speed = 4f;

    void Start()
    {
        InvokeRepeating(nameof(Shoot), fireInterval, fireInterval);
    }

    void Shoot()
    {
        Debug.Log("Attempting to shoot pellet");
        GameObject pellet = Instantiate(pelletPrefab, firePoint.position, Quaternion.identity);
        Rigidbody2D rb = pellet.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.left * speed;
            Debug.Log("Pellet fired with velocity: " + rb.linearVelocity);
        }
        else
        {
            Debug.LogWarning("Pellet has no Rigidbody2D!");
        }
    }
}