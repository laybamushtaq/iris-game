using System.Collections;
using UnityEngine;
using UnityEngine.UI; // Required for UI components

public class DeflectFunction : MonoBehaviour
{
    [Header("Deflect Settings")]
    [SerializeField] private float deflectDuration = 3f;
    [SerializeField] private float deflectCooldown = 5f;
    [SerializeField] private GameObject shieldVisual; // Shield object

    [Header("UI Elements")]
    [SerializeField] private Image manaBar; // Reference to blue mana bar image
    [SerializeField] private string manaBarName = "ManaBar"; // Name of the mana bar UI element

    private bool isDeflecting = false;
    private bool canDeflect = true;
    private float currentCooldown = 0f;
    private float cooldownTimer = 0f;
    private bool manaBarInitialized = false;

    void Start()
    {
        if (shieldVisual != null)
        {
            shieldVisual.SetActive(false);
            shieldVisual.transform.SetParent(transform);
        }

        // Try to find mana bar, but don't worry if we can't find it yet
        FindManaBar();
    }

    void Update()
    {
        // Try to find mana bar if we haven't yet
        if (!manaBarInitialized)
        {
            FindManaBar();
        }

        // Check for deflect activation
        if (Input.GetKeyDown(KeyCode.F) && canDeflect)
        {
            StartCoroutine(ActivateDeflect());
        }

        // Update mana bar during cooldown
        if (!canDeflect && !isDeflecting)
        {
            UpdateManaBar();
        }
    }

    private void FindManaBar()
    {
        // If manaBar is already assigned, initialize it
        if (manaBar != null)
        {
            manaBar.fillAmount = 1f;
            manaBarInitialized = true;
            return;
        }

        // Try to find by name in the scene
        GameObject manaBarObject = GameObject.Find(manaBarName);
        if (manaBarObject != null)
        {
            manaBar = manaBarObject.GetComponent<Image>();
            if (manaBar != null)
            {
                manaBar.fillAmount = 1f;
                manaBarInitialized = true;
                Debug.Log("Found mana bar by name: " + manaBarName);
                return;
            }
        }

        // Try to find by tag
        GameObject[] uiElements = GameObject.FindGameObjectsWithTag("UI");
        foreach (GameObject ui in uiElements)
        {
            // Look for child objects with "mana" in the name
            Transform[] children = ui.GetComponentsInChildren<Transform>(true);
            foreach (Transform child in children)
            {
                if (child.name.ToLower().Contains("mana"))
                {
                    Image img = child.GetComponent<Image>();
                    if (img != null)
                    {
                        manaBar = img;
                        manaBar.fillAmount = 1f;
                        manaBarInitialized = true;
                        Debug.Log("Found mana bar: " + child.name);
                        return;
                    }
                }
            }
        }
    }

    private IEnumerator ActivateDeflect()
    {
        isDeflecting = true;
        canDeflect = false;

        // Show the shield
        if (shieldVisual != null)
            shieldVisual.SetActive(true);

        // When ability is activated, set mana bar to empty
        if (manaBar != null)
            manaBar.fillAmount = 0f;

        // Wait for deflect duration
        yield return new WaitForSeconds(deflectDuration);

        // End deflection
        isDeflecting = false;
        if (shieldVisual != null)
            shieldVisual.SetActive(false);

        // Set cooldown timer
        cooldownTimer = 0f;
        currentCooldown = deflectCooldown;

        // Wait for cooldown
        yield return new WaitForSeconds(deflectCooldown);
        
        // Ability ready again
        canDeflect = true;
    }

    private void UpdateManaBar()
    {
        if (manaBar == null) return;

        // Update cooldown timer
        cooldownTimer += Time.deltaTime;
        
        // Calculate and set fill amount based on cooldown progress
        float fillAmount = cooldownTimer / currentCooldown;
        manaBar.fillAmount = fillAmount;
    }

    public bool IsDeflecting()
    {
        return isDeflecting;
    }

    public float GetCooldownPercentage()
    {
        if (canDeflect) return 1f;
        if (isDeflecting) return 0f;
        return cooldownTimer / currentCooldown;
    }
    
    // This method can be called when you know the mana bar is available
    public void SetManaBar(Image newManaBar)
    {
        if (newManaBar != null)
        {
            manaBar = newManaBar;
            manaBar.fillAmount = canDeflect ? 1f : (cooldownTimer / currentCooldown);
            manaBarInitialized = true;
        }
    }
}