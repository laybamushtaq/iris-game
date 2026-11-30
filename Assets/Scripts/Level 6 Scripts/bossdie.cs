using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections; // Add this line to resolve the IEnumerator issue

public class BossDeathManager : MonoBehaviour
{
    public string nextSceneName; // Name of the next scene to load

    void Start()
    {
        // Optionally, initialize this value if the next scene name is not assigned in the Inspector
        if (string.IsNullOrEmpty(nextSceneName))
        {
            nextSceneName = "NextScene"; // Replace with the name of your scene.
        }
    }

    public void OnBossDeath()
    {
        // Call this method when the boss dies to load the next scene.
        StartCoroutine(LoadNextScene());
    }

    IEnumerator LoadNextScene()  // Ensure this method uses IEnumerator
    {
        // You can add a delay or fade-out effect before loading the scene
        yield return new WaitForSeconds(1f); // Wait for 1 second before loading the next scene

        // Load the next scene by name
        SceneManager.LoadScene(nextSceneName);
    }
}
