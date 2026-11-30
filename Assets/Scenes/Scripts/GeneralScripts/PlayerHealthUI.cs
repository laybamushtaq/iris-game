using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthUI : MonoBehaviour
{
    [Header("Player References")]
    public PlayerHealth player1;
    public PlayerHealth player2;

    [Header("UI Reference")]
    public Image healthBarFill;

    private PlayerHealth activePlayerHealth;

    void Start()
    {
        AssignActivePlayerHealth();
    }

    void Update()
    {
        if (activePlayerHealth == null)
        {
            AssignActivePlayerHealth();
            if (activePlayerHealth == null || healthBarFill == null)
                return;
        }

        float fillAmount = activePlayerHealth.GetHealthPercent();
        healthBarFill.fillAmount = fillAmount;
    }

    private void AssignActivePlayerHealth()
    {
        if (player1 != null && player1.gameObject.activeInHierarchy)
        {
            activePlayerHealth = player1;
        }
        else if (player2 != null && player2.gameObject.activeInHierarchy)
        {
            activePlayerHealth = player2;
        }
        else
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
                activePlayerHealth = playerObj.GetComponent<PlayerHealth>();
        }
    }
}