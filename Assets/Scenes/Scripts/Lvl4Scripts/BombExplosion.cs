using UnityEngine;

public class BombExplosion : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject player1;
    [SerializeField] private GameObject player2;
    [SerializeField] private GameObject explosionPrefab;
    [SerializeField] private AudioClip explosionSound;

    [Header("Activation Settings")]
    [SerializeField] private float activationDistance = 10f;
    [SerializeField] private bool stayActiveOnceTriggered = false;

    [Header("Explosion Settings")]
    [SerializeField] private float explosionDuration = 1f;
    [SerializeField] private bool destroyAfterExplosion = true;

    private GameObject activePlayer;
    private SpriteRenderer myRenderer;
    private AudioSource audioSource;
    private bool hasBeenActivated = false;
    private bool hasExploded = false;

    private void Awake()
    {
        myRenderer = GetComponent<SpriteRenderer>();

        audioSource = GetComponent<AudioSource>();
        if (explosionSound != null && audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        AssignActivePlayer();

        if (myRenderer != null)
            myRenderer.enabled = false;
        else
            gameObject.SetActive(false);
    }

    private void Update()
    {
        if (activePlayer == null)
        {
            AssignActivePlayer();
            if (activePlayer == null) return;
        }

        if (hasExploded)
            return;

        float xDistance = Mathf.Abs(transform.position.x - activePlayer.transform.position.x);
        bool shouldBeActive = xDistance <= activationDistance;

        if (shouldBeActive)
        {
            hasBeenActivated = true;
            if (myRenderer != null)
                myRenderer.enabled = true;
            else
                gameObject.SetActive(true);
        }
        else if (!stayActiveOnceTriggered)
        {
            hasBeenActivated = false;
            if (myRenderer != null)
                myRenderer.enabled = false;
            else
                gameObject.SetActive(false);
        }
    }

    private void AssignActivePlayer()
    {
        if (player1 != null && player1.activeInHierarchy)
            activePlayer = player1;
        else if (player2 != null && player2.activeInHierarchy)
            activePlayer = player2;
        else
        {
            GameObject tagged = GameObject.FindGameObjectWithTag("Player");
            if (tagged != null)
                activePlayer = tagged;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        TryExplode(collision.gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        TryExplode(collision.gameObject);
    }

    private void TryExplode(GameObject otherObject)
    {
        if (hasExploded) return;
        if (!otherObject.CompareTag("Player")) return;

        DeflectFunction deflect = otherObject.GetComponent<DeflectFunction>();
        if (deflect != null && deflect.IsDeflecting())
        {
            Debug.Log("Bomb explosion prevented by deflect!");
            return;
        }

        hasExploded = true;
        SwitchToPrefab();
    }

    private void SwitchToPrefab()
    {
        if (explosionSound != null && audioSource != null)
            audioSource.PlayOneShot(explosionSound);

        if (myRenderer != null)
            myRenderer.enabled = false;

        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
            col.enabled = false;

        if (explosionPrefab != null)
        {
            GameObject explosion = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            explosion.SetActive(true);
            Destroy(explosion, explosionDuration);
        }

        if (destroyAfterExplosion)
            Destroy(gameObject, 0.1f);
    }
}
