using UnityEngine;
using UnityEngine.UI;

public class CharacterSelectMenu : MonoBehaviour
{
    public RectTransform[] characterTransforms; // Buttons
    private Vector3[] originalScales;
    private int currentSelection = 0;
    public float selectedScaleMultiplier = 1.1f;

    void Start()
    {
        // Cache the original scales
        originalScales = new Vector3[characterTransforms.Length];
        for (int i = 0; i < characterTransforms.Length; i++)
        {
            originalScales[i] = characterTransforms[i].localScale;
        }

        currentSelection = PlayerPrefs.GetInt("SelectedCharacter", 0);
        UpdateSelectionVisual();
    }

    public void SelectCharacter(int index)
    {
        currentSelection = index;
        PlayerPrefs.SetInt("SelectedCharacter", index);
        PlayerPrefs.Save();
        UpdateSelectionVisual();
    }

    void UpdateSelectionVisual()
    {
        for (int i = 0; i < characterTransforms.Length; i++)
        {
            characterTransforms[i].localScale = (i == currentSelection)
                ? originalScales[i] * selectedScaleMultiplier
                : originalScales[i];
        }
    }

    public void BackToMainMenu()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }
}