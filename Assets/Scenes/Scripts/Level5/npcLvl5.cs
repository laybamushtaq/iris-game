using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class NPCDialogue : MonoBehaviour
{
    public GameObject dialoguePanel;
    public TextMeshProUGUI dialogueText;

    [TextArea] public string message =
        "Find the password for each computer to escape!";

    void Start()
    {
        //Hide panel at start
        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(false);

            //Set background panel color to white
            Image panelImage = dialoguePanel.GetComponent<Image>();
            if (panelImage != null)
            {
                panelImage.color = Color.white;
            }
        }

        //Set text color to black
        if (dialogueText != null)
        {
            dialogueText.color = Color.black;
        }
    }

    void OnMouseDown()
    {
        if (dialoguePanel != null && dialogueText != null)
        {
            dialogueText.text = message;
            dialoguePanel.SetActive(true);
        }
    }
}