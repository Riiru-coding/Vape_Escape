using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneDelayLoader : MonoBehaviour
{
    [SerializeField] private string sceneToLoad = "1.1_MAINMENU"; // Replace with your scene name

    private void Start()
    {
        StartCoroutine(LoadSceneAfterDelay(46f));
    }

    private System.Collections.IEnumerator LoadSceneAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        // Load the new scene
        SceneManager.LoadScene(sceneToLoad);

        // Clear save data
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();

        Debug.Log("Scene loaded and save data deleted.");
    }
}
