using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathScreenManager : MonoBehaviour
{
    public CanvasGroup deathScreenCanvasGroup;  
    public float fadeDuration = 1f;
    public string quitToSceneName = "MainMenu"; // <- Set this in the Inspector

    public void ShowDeathScreen()
    {
        StartCoroutine(FadeInDeathScreen());
    }

    private System.Collections.IEnumerator FadeInDeathScreen()
    {
        float time = 0f;

        deathScreenCanvasGroup.alpha = 0f;
        deathScreenCanvasGroup.interactable = false;
        deathScreenCanvasGroup.blocksRaycasts = false;

        while (time < fadeDuration)
        {
            time += Time.unscaledDeltaTime;
            deathScreenCanvasGroup.alpha = Mathf.Lerp(0f, 1f, time / fadeDuration);
            yield return null;
        }

        deathScreenCanvasGroup.alpha = 1f;
        deathScreenCanvasGroup.interactable = true;
        deathScreenCanvasGroup.blocksRaycasts = true;

        Time.timeScale = 0f; 
    }

    public void Retry()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(quitToSceneName);
    }
}