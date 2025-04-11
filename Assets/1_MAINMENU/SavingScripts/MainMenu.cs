using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class MainMenu : MonoBehaviour
{
    public GameObject continueButton;

    void Start()
    {
        Debug.Log("MainMenu Start() - Checking if save exists...");

        // Always show the Continue button, but make it interactable only if a save exists
        continueButton.SetActive(true);

        if (SaveManager.SaveExists() || PlayerPrefs.HasKey("LastSceneIndex"))
        {
            Debug.Log("Save exists. Enabling Continue button.");
            continueButton.GetComponent<Button>().interactable = true;
        }
        else
        {
            Debug.Log("No save found. Disabling Continue button.");
            continueButton.GetComponent<Button>().interactable = false;
        }
    }

public void RefreshContinueButtonState()
{
    Debug.Log("Refreshing Continue button state...");

    if (continueButton != null)
    {
        if (SaveManager.SaveExists() || PlayerPrefs.HasKey("LastSceneIndex"))
        {
            Debug.Log("Save exists. Enabling Continue button.");
            continueButton.GetComponent<Button>().interactable = true;
        }
        else
        {
            Debug.Log("No save found. Disabling Continue button.");
            continueButton.GetComponent<Button>().interactable = false;
        }
    }
}
 public void OnContinue()
{
    StartCoroutine(ContinueGameCoroutine());
}

private IEnumerator ContinueGameCoroutine()
{
    Debug.Log("Continue button pressed. Showing saving UI...");

    // Make sure the saving UI is created
    SaveManager.Instance.ShowSavingUI(0f);

    // Set to transparent before fading in
    CanvasGroup canvasGroup = SaveManager.Instance.GetCanvasGroup();
    if (canvasGroup != null)
    {
        canvasGroup.alpha = 0;
        canvasGroup.gameObject.SetActive(true);

        float duration = 1f;
        float t = 0;
        while (t < duration)
        {
            t += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(0, 1, t / duration);
            yield return null;
        }

        canvasGroup.alpha = 1;
    }

    // Wait a bit before loading
    yield return new WaitForSeconds(0.5f);

    // Now load scene and wait for completion to fade out
    SceneManager.sceneLoaded += OnSceneLoadedAfterContinue;
    SaveManager.LoadLastScene();

    if (PlayerPrefs.HasKey("LastSceneIndex"))
    {
        int index = PlayerPrefs.GetInt("LastSceneIndex");
        SceneManager.LoadScene(index);
    }
    else
    {
        SaveManager.LoadLastScene();
    }
}

private void OnSceneLoadedAfterContinue(Scene scene, LoadSceneMode mode)
{
    Debug.Log("Scene loaded from continue. Fading out...");

    SceneManager.sceneLoaded -= OnSceneLoadedAfterContinue;
    SaveManager.Instance.FadeOutSavingUI();
}

    public void OnNewGame(string sceneName)
    {
        StartCoroutine(StartNewGameCoroutine(sceneName));
    }

    private IEnumerator StartNewGameCoroutine(string sceneName)
{
    string currentScene = SceneManager.GetActiveScene().name;

    if (currentScene != "1.1_MAINMENU") // Replace "MainMenu" with your actual menu scene name if different
    {
        SaveManager.SaveGame();
    }

    yield return StartCoroutine(SaveManager.Instance.FadeInSavingUI());
    SaveManager.Instance.SkipNextAutoSavingUI();

    yield return new WaitForSeconds(2f);

    SceneManager.sceneLoaded += OnSceneLoaded;
    SceneManager.LoadScene(sceneName);
}

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SaveManager.Instance.FadeOutSavingUI();
    }

    public void OnQuit()
    {
        Application.Quit();
    }
}
