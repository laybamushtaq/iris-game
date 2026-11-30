using UnityEngine;

public class BombController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject player1;
    [SerializeField] private GameObject player2;

    [Header("Activation Settings")]
    [SerializeField] private float activationDistance = 10f;
    [SerializeField] private bool stayActiveOnceTriggered = false;

    [Header("Knockback Settings")]
    [SerializeField] private float knockbackForce = 10f;
    [SerializeField] private float upwardForce = 5f;

    private GameObject activePlayer;
    private SpriteRenderer myRenderer;
    private bool hasBeenActivated = false;
    private bool hasExploded = false;

    private void Awake()
    {
        myRenderer = GetComponent<SpriteRenderer>();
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

        if (hasExploded || (stayActiveOnceTriggered && hasBeenActivated))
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

    private void OnTriggerEnter2D(Collider2D collision)
    {
        ApplyKnockbackIfPlayer(collision.gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        ApplyKnockbackIfPlayer(collision.gameObject);
    }

    private void ApplyKnockbackIfPlayer(GameObject other)
    {
        if (hasExploded)
            return;

        if (!other.CompareTag("Player")) return;

        DeflectFunction deflect = other.GetComponent<DeflectFunction>();
        if (deflect != null && deflect.IsDeflecting())
        {
            Debug.Log("Bomb nullified by deflect!");
            return;
        }

        hasExploded = true;

        Rigidbody2D playerRb = other.GetComponent<Rigidbody2D>();
        if (playerRb != null)
        {
            float horizontalDir = Mathf.Sign(other.transform.position.x - transform.position.x);
            Vector2 knockbackVector = new Vector2(horizontalDir * knockbackForce, upwardForce);

            playerRb.linearVelocity = Vector2.zero;
            playerRb.AddForce(knockbackVector, ForceMode2D.Impulse);
        }

        if (myRenderer != null)
            myRenderer.enabled = false;
    }
}
