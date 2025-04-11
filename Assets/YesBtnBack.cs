using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuButton : MonoBehaviour
{
    public string menuSceneName = "1.1_MAINMENU";

    public void BackToMenu()
    {
        // Save current scene index before going to menu
        PlayerPrefs.SetInt("LastSceneIndex", SceneManager.GetActiveScene().buildIndex);
        PlayerPrefs.Save();

        // Reset timeScale in case the game was paused
        Time.timeScale = 1f;

        // Load the Main Menu scene
        SceneManager.LoadScene(menuSceneName);
    }
}
