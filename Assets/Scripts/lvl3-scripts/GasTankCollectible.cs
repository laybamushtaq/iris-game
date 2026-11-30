using UnityEngine;

public class GasTankCollectible : MonoBehaviour
{
    public GameObject cutsceneObject; // Optional trigger or animation root

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Debug.Log("Gem collected!");

            // Trigger cutscene or call external function
            if (cutsceneObject != null)
            {
                cutsceneObject.SetActive(true); // or call PlayCutscene(), etc.
            }

            // Destroy the gem
            Destroy(gameObject);
        }
    }
}