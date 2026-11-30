using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using System.Collections;

public class AnswerChecker : MonoBehaviour
{
    [Header("UI References")]
    public TMP_InputField inputField;
    public TextMeshProUGUI resultText;
    public GameObject backgroundBox; 

    [Header("Answer Settings")]
    public string correctAnswer = "yellow";

    [Header("Scene Transition Settings")]
    public string nextSceneName = "NextLevel"; //Next scene to laod
    public float delayBeforeTransition = 5f;   //Delay before loading the next scene

    [Header("Health Settings")]
    [Range(0f, 1f)]
    public float damagePercentPerWrongAnswer = 0.2f;  //20% damage on wrong answer

    //Reference to the player's health
    private PlayerHealth playerHealth;

    void Start()
    {
        backgroundBox.SetActive(false); //Hide background at the start
        inputField.onEndEdit.AddListener(OnEndEdit);
    }

    void OnEndEdit(string input)
    {
        //Only trigger when Enter is pressed
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            CheckAnswer();
        }
    }

    public void CheckAnswer()
    {
        string userInput = inputField.text.Trim().ToLower();

        if (userInput == correctAnswer.ToLower())
        {
            resultText.text = "Correct! You have unlocked the colour YELLOW!";
            resultText.color = Color.black;
            backgroundBox.SetActive(true); //Show background

            //Start the transition to the next scene after a delay
            StartCoroutine(TransitionToNextScene());
        }
        else
        {
            resultText.text = "Incorrect. Try again.";
            resultText.color = Color.blue;
            backgroundBox.SetActive(false); //Hide background

            //Retrieve the PlayerHealth component
            if (playerHealth == null)
            {
                playerHealth = FindObjectOfType<PlayerHealth>();
            }

            if (playerHealth != null)
            {
                float damage = playerHealth.maxHP * damagePercentPerWrongAnswer;
                playerHealth.TakeDamage(damage);
            }
            else
            {
                Debug.LogWarning("PlayerHealth not found! The player may not have spawned yet.");
            }
        }

        //Clear the input field for the next answer
        inputField.text = "";
    }

    private IEnumerator TransitionToNextScene()
    {
        yield return new WaitForSeconds(delayBeforeTransition);
        SceneManager.LoadScene("Level6PreCut");
    }
}
