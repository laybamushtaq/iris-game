using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    // Scene that starts the gameplay
    public string gameSceneName = "Level1";
    
    // Scene for character customization
    public string customizationSceneName = "CharacterCustomization";


    // Loads the main game scene.

    public void StartGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }


    // Loads the character customization scene.

    public void CustomizeCharacter()
    {
        SceneManager.LoadScene(customizationSceneName);
    }


    // Quits the application.

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}