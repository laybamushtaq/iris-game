using UnityEngine;
using TMPro;

public class Dialoguelvl3 : MonoBehaviour
{
    public GameObject dialogueUI;
    public TMP_Text dialogueText;
    public string[] dialogueLines;

    private int currentLineIndex = 0;
    private bool cutsceneActive = false;
    private bool playerInRange = false;
    private bool hasTriggered = false;
    private PlayerMovementL3 playerMovement;
    private EnemyDrone[] allBirds;
    public GameObject spaceship;
    public GameObject cutsceneObjectlvl3;

    private void Update()
    {
        if (cutsceneActive && Input.GetKeyDown(KeyCode.E))
        {
            NextLine();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (hasTriggered || !collision.CompareTag("Player")) return;

        playerMovement = collision.GetComponent<PlayerMovementL3>();
        if (playerMovement != null)
            playerMovement.enabled = false; // Freeze player

        playerInRange = true;
        cutsceneActive = true;
        hasTriggered = true;

        currentLineIndex = 0;
        dialogueUI.SetActive(true);
        dialogueText.text = dialogueLines[currentLineIndex];
    }

    private void NextLine()
    {
        currentLineIndex++;

        if (currentLineIndex < dialogueLines.Length)
        {
            dialogueText.text = dialogueLines[currentLineIndex];
        }
        else
        {
            EndCutscene();
        }
    }

    private void EndCutscene()
    {
        dialogueUI.SetActive(false);
        cutsceneActive = false;

        if (playerMovement != null)
            playerMovement.enabled = true; // Re-enable player movement
        // Find all EnemyDrone scripts in the scene
        allBirds = FindObjectsOfType<EnemyDrone>();
        spaceship.SetActive(true); // Show spaceship after dialogue
        cutsceneObjectlvl3.SetActive(true);
        foreach (EnemyDrone bird in allBirds)
        {
            bird.hoverSpeed *= 1.7f;        // Boost vertical speed by 50%
            bird.shootInterval *= 0.3f;     // Shoot twice as fast (halve the delay)
        }

        Destroy(gameObject); // Remove gas tank after cutscene
    }
}