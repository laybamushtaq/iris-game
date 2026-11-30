/*
using UnityEngine;
using UnityEngine.SceneManagement;

public class PelletCollision : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Debug.Log("Player hit! Restarting level...");
          SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        else if (!collision.isTrigger)
        {
            // Destroy pellet if it hits anything else
            Destroy(gameObject);
        }
    }
}
*/
using UnityEngine;

public class PelletCollision : MonoBehaviour
{
    public GameObject deathScreenPanel; // This MUST match in case and type!

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Debug.Log("Player hit! Showing death screen...");

            if (deathScreenPanel != null)
            {
                deathScreenPanel.SetActive(true);
                Time.timeScale = 0f; // Pause game
            }
            else
            {
                Debug.LogWarning("Death screen panel reference not set!");
            }

            // Disable player movement if it exists
            PlayerMovement movement = collision.GetComponent<PlayerMovement>();
            if (movement != null)
            {
                movement.enabled = false;
            }

            Destroy(gameObject); // Destroy the pellet
        }
        else if (!collision.isTrigger)
        {
            Destroy(gameObject);
        }
    }
}




   