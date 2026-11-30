using UnityEngine;
using UnityEngine.SceneManagement;

public class FaderTransitioner : MonoBehaviour
{
    public RectTransform scrollingCanvas; // drag the scrolling Canvas here
    public float fadeStartY = 500f;       // world Y position where fade should start
    public float fadeDuration = 2f;
    public string nextSceneName = "NextScene";
    
    // Flag to enable skipping with Enter key
    public bool allowKeySkip = true;

    private CanvasGroup canvasGroup;
    private bool isFading = false;
    private float fadeTimer = 0f;

    void Start()
    {
        canvasGroup = GetComponent<CanvasGroup>();
    }

    void Update()
    {
        // Check for Enter key press to skip
        if (allowKeySkip && Input.GetKeyDown(KeyCode.Return))
        {
            // Start immediate transition
            StartFastFade();
        }
        
        float canvasY = scrollingCanvas.position.y;

        if (!isFading && canvasY >= fadeStartY)
        {
            isFading = true;
        }

        if (isFading)
        {
            fadeTimer += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, fadeTimer / fadeDuration);
            canvasGroup.alpha = alpha;

            if (fadeTimer >= fadeDuration)
            {
                LoadNextScene();
            }
        }
    }
    
    private void StartFastFade()
    {
        if (!isFading)
        {
            isFading = true;
        }

        LoadNextScene();
    }
    
    private void LoadNextScene()
    {
        SceneManager.LoadScene(nextSceneName);
    }
}