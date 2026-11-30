using UnityEngine;

public class NPCDialogueTrigger : MonoBehaviour
{
    public GameObject dialogueUI;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            dialogueUI.SetActive(true);
            Debug.Log("Dialogue shown.");
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            dialogueUI.SetActive(false);
            Debug.Log("Dialogue hidden.");
        }
    }
}