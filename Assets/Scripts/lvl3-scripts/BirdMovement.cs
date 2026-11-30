using UnityEngine;

public class EnemyDrone : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float stopXPosition = -4f;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] public float shootInterval = 1.5f;
    [Header("Hover Settings")]
    [SerializeField] public float hoverSpeed = 2.5f;
    [SerializeField] private float hoverHeight = 1.5f;

    public bool hasStopped = false;
    private float shootTimer = 0f;
    private float hoverDirection = 1f;
    private float startY;
    private Vector3 firePointOriginalLocalPos;
    

    void Start()
    {
        startY = transform.position.y;

        // Save the original local position of the fire point (relative to the bird)
        if (firePoint != null)
            firePointOriginalLocalPos = firePoint.localPosition;
    }

    void Update()
    {
        if (!hasStopped)
        {
            transform.Translate(Vector2.left * moveSpeed * Time.deltaTime);
            if (transform.position.x <= stopXPosition)
            {
                hasStopped = true;
            }
        }
        else
        {
            HoverMotion();

            shootTimer += Time.deltaTime;
            if (shootTimer >= shootInterval)
            {
                Shoot();
                shootTimer = 0f;
            }
        }
    }

    void HoverMotion()
    {
        float newY = transform.position.y + hoverDirection * hoverSpeed * Time.deltaTime;

        if (Mathf.Abs(newY - startY) >= hoverHeight)
        {
            hoverDirection *= -1f;
            newY = Mathf.Clamp(newY, startY - hoverHeight, startY + hoverHeight);
        }

        float deltaY = newY - transform.position.y;

        // Move the bird
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);

        // Move the firePoint up/down along with the bird
        if (firePoint != null)
        {
            firePoint.localPosition = firePointOriginalLocalPos + new Vector3(0, transform.position.y - startY, 0);
        }
    }

    void Shoot()
    {
        Debug.Log("Bullet fired");
        Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
    }
}
