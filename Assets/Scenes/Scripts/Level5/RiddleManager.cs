using UnityEngine;
using TMPro;

public class RiddlePuzzle : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI riddleText;
    public TMP_InputField answerInput;
    public TextMeshProUGUI resultText;

    [Header("Puzzle Content")]
    [TextArea] public string riddle = "";
    public string correctAnswer = "";
    public string nextHint = "";

    [Header("Health Settings")]
    [Range(0f, 1f)]
    public float damagePercentPerWrongAnswer = 0.2f; //20% damage on wrong answer

    //Reference to the player's health
    private PlayerHealth playerHealth;

    private void Start()
    {
        riddleText.text = riddle;
        resultText.text = "";
        answerInput.text = "";
        answerInput.onEndEdit.AddListener(CheckAnswer);
    }

    public void CheckAnswer(string input)
    {
        string cleanedInput = input.Trim().ToLower();

        if (cleanedInput == correctAnswer.ToLower())
        {
            resultText.text = $"Correct! Your hint is: {nextHint}";
            resultText.color = Color.red;
        }
        else
        {
            resultText.text = "Incorrect. Try again!";
            resultText.color = Color.blue;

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

        answerInput.text = "";
    }
}
