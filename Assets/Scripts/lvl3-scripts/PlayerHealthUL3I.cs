using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthUIL3 : MonoBehaviour
{
    public PlayerHealthL3 playerHealth;      // Reference to your health script
    public Image healthBarFill;            // Drag the red fill image here

    void Update()
    {
        if (playerHealth != null && healthBarFill != null)
        {
            float fillAmount = playerHealth.GetHealthPercent();
            healthBarFill.fillAmount = fillAmount;
        }
    }
}
