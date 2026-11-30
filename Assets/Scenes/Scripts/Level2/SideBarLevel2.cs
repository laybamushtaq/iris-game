
using UnityEngine;
using UnityEngine.UI;

public class SideBarLevel2 : MonoBehaviour
{
    public Slider progressSlider;
    public float maxProgress = 50f;
    private float currentProgress;

    void Start()
    {
        currentProgress = maxProgress;
        progressSlider.maxValue = maxProgress;
        progressSlider.value = currentProgress;
    }

    public void DecreaseProgress(float amount)
    {
        currentProgress -= amount;
        currentProgress = Mathf.Clamp(currentProgress, 0, maxProgress);
        progressSlider.value = currentProgress;

        if (currentProgress <= 0)
        {
            Debug.Log("Progress depleted! Restarting...");
            UnityEngine.SceneManagement.SceneManager.LoadScene(
                UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
        }
    }
}


