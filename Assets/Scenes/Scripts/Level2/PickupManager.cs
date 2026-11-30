using UnityEngine;

public class PickupManager : MonoBehaviour
{
    private GameObject carriedItem;
    private SideBarLevel2 progressBarManager;

    void Start()
    {
        progressBarManager = FindObjectOfType<SideBarLevel2>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Pickup
        if (collision.CompareTag("Pickup") && carriedItem == null)
        {
            carriedItem = collision.gameObject;
            carriedItem.SetActive(false);
            Debug.Log("Picked up: " + carriedItem.name);
        }

        // Drop off
        if (collision.CompareTag("DropZone") && carriedItem != null)
        {
            Destroy(carriedItem);
            carriedItem = null;
            Debug.Log("Item destroyed at drop zone!");

            // ✅ THIS LINE is what updates the progress bar
            if (progressBarManager != null)
                progressBarManager.DecreaseProgress(20f);
        }
    }
}
