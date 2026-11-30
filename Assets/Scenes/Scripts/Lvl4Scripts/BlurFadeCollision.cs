using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class BlurSceneChanger : MonoBehaviour
{
    public string nextSceneName;
    public float transitionDelay = 2f; // Delay after blur effect before scene change
    private bool isTransitioning = false;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!isTransitioning && collision.gameObject.CompareTag("Player"))
        {
            isTransitioning = true;
            
            // Trigger the blur fade effect
            CircleBlurUIUpdater blurUpdater = FindObjectOfType<CircleBlurUIUpdater>();
            if (blurUpdater != null)
            {
                blurUpdater.FadeOutEffect();
                Debug.Log("Blur fade effect triggered");
            }
            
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
        }
    }
}