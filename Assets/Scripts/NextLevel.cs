using UnityEngine;

public class NextLevel : MonoBehaviour
{

    public string nextLevelSceneName; // Name of the next level scene to load
    public void LoadNextScene()
    {
        Time.timeScale = 1f; // Reset the time scale to normal
        UnityEngine.SceneManagement.SceneManager.LoadScene(nextLevelSceneName);
        
    }
}
