using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneTransitioner : MonoBehaviour
{
    public string nextSceneName;
    public float transitionDelay = 2f; // Delay before scene change
    private bool isTransitioning = false;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!isTransitioning && collision.gameObject.CompareTag("Player"))
        {
            isTransitioning = true;
            Debug.Log("Player collision detected, starting scene transition");
            
            // Start the scene transition after delay
            StartCoroutine(ChangeSceneWithDelay());
        }
    }
    
    private IEnumerator ChangeSceneWithDelay()
    {
        Debug.Log("Starting scene transition delay: " + transitionDelay + " seconds");
        
        // Wait for the specified delay
        yield return new WaitForSeconds(transitionDelay);
        
        Debug.Log("Delay complete, loading scene: " + nextSceneName);
        
        // Load the next scene
        if (!string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            Debug.LogError("Next scene name is not set on " + gameObject.name);
            isTransitioning = false;
        }
    }
}