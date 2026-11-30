using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class DashEnergyBarlvl3 : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerDashlvl3 playerDash; // Reference to your PlayerDash script
    [SerializeField] private Image dashEnergyBar;     // Reference to the UI energy bar Image

    [Header("Settings")]
    [SerializeField] private float refillDuration = 1.3f; // Time it takes to refill the bar
    [SerializeField] private Color readyColor = Color.cyan; // Color when dash is ready
    [SerializeField] private Color emptyColor = Color.gray; // Color when dash is empty

    private bool isRefilling = false;
    private float fillAmount = 1f;

    private void Start()
    {
        // If the dashEnergyBar is not assigned via the Inspector, try to find it in the scene.
        if (dashEnergyBar == null)
        {
            GameObject dashBarObj = GameObject.Find("DashBar");
            if (dashBarObj != null)
            {
                dashEnergyBar = dashBarObj.GetComponent<Image>();
            }
            else
            {
                Debug.LogWarning("DashBar object not found in the scene. Please ensure it is named 'DashBar'.");
            }
        }

        // If playerDash is not assigned, try to find it in the scene.
        if (playerDash == null)
        {
            playerDash = FindObjectOfType<PlayerDashlvl3>();
            if (playerDash == null)
            {
                Debug.LogError("No PlayerDash script found in the scene!");
            }
        }

        // Subscribe to dash events
        if (playerDash != null)
        {
            PlayerDashlvl3.OnDashStart += HandleDashStart;
            PlayerDashlvl3.OnDashEnd += HandleDashEnd;
        }

        // Initialize the energy bar to full if the reference is valid
        if (dashEnergyBar != null)
        {
            dashEnergyBar.fillAmount = 1f;
            dashEnergyBar.color = readyColor;
        }
    }

    private void OnDestroy()
    {
        // Unsubscribe from events to avoid memory leaks
        if (playerDash != null)
        {
            PlayerDashlvl3.OnDashStart -= HandleDashStart;
            PlayerDashlvl3.OnDashEnd -= HandleDashEnd;
        }
    }

    private void HandleDashStart()
    {
        // When dash starts, set the bar to empty
        isRefilling = false;
        fillAmount = 0f;
        if (dashEnergyBar != null)
        {
            dashEnergyBar.fillAmount = 0f;
            dashEnergyBar.color = emptyColor;
        }
    }

    private void HandleDashEnd()
    {
        // When dash ends, begin refilling the energy bar
        StartCoroutine(RefillEnergy());
    }

    private IEnumerator RefillEnergy()
    {
        isRefilling = true;
        float timer = 0f;
        while (timer < refillDuration && isRefilling)
        {
            timer += Time.deltaTime;
            fillAmount = timer / refillDuration;
            if (dashEnergyBar != null)
            {
                dashEnergyBar.fillAmount = fillAmount;
                // Optionally, smoothly interpolate the color from empty to ready
                dashEnergyBar.color = Color.Lerp(emptyColor, readyColor, fillAmount);
            }
            yield return null;
        }

        // Ensure the bar is completely filled at the end of the refill
        if (dashEnergyBar != null && isRefilling)
        {
            dashEnergyBar.fillAmount = 1f;
            dashEnergyBar.color = readyColor;
        }
        isRefilling = false;
    }

    // Optional: Other scripts can call this method to check dash energy status.
    public float GetDashEnergyPercentage()
    {
        return fillAmount;
    }
}
