using UnityEngine;
using UnityEngine.SceneManagement;

public class TimeBasedTransition : MonoBehaviour
{
    public float delay = 5f;
    public string nextSceneName;

    void Start()
    {
        Invoke(nameof(LoadScene), delay);
    }

    void LoadScene()
    {
        SceneManager.LoadScene(nextSceneName);
    }
}