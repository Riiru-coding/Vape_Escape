using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class SaveManager : MonoBehaviour
{
    public GameObject savingUIPrefab; // Assign your black bg + save icon UI prefab
    private GameObject savingUIInstance;
    private CanvasGroup canvasGroup;

    private static string savePath => Application.persistentDataPath + "/save.json";
    private static SaveManager instance;
    private bool isFirstSceneLoaded = false;
    private bool skipNextAutoUI = false;

    // Button references for updating the continue button state
    public Button continueButton;  // The Continue button you want to control
    public Sprite enabledContinueSprite;  // The sprite to show when the button is enabled
    public Sprite disabledContinueSprite; // The sprite to show when the button is disabled

public CanvasGroup GetCanvasGroup()
{
    return canvasGroup;
}

    public void SkipNextAutoSavingUI()
    {
        skipNextAutoUI = true;
    }

    void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.buildIndex == 0 && !isFirstSceneLoaded)
        {
            isFirstSceneLoaded = true;
            return;
        }

        SaveGame();

        if (skipNextAutoUI)
        {
            skipNextAutoUI = false;
            return;
        }

        ShowSavingUI(0f); // Show immediately, no 3s delay
    }

    public static SaveManager Instance => instance;

    public void ShowSavingUI(float delay = 0f)
{
    if (savingUIPrefab != null)
    {
        if (savingUIInstance == null)
        {
            savingUIInstance = Instantiate(savingUIPrefab);
            DontDestroyOnLoad(savingUIInstance);

            canvasGroup = savingUIInstance.GetComponent<CanvasGroup>();
            if (canvasGroup == null)
            {
                canvasGroup = savingUIInstance.AddComponent<CanvasGroup>();
            }
        }

        savingUIInstance.SetActive(true);
        //canvasGroup.alpha = 1; // immediate fade in (or handle fade separately)
        StartCoroutine(DelayedShowAndFade(delay));
    }
}

    IEnumerator DelayedShowAndFade(float delay)
    {
        if (delay > 0f)
        {
            yield return new WaitForSeconds(delay); // Optional delay before showing
        }

        savingUIInstance.SetActive(true);
        canvasGroup.alpha = 1;

        yield return new WaitForSeconds(2f); // Stay visible

        float duration = 2f;
        float t = 0;

        while (t < duration)
        {
            t += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(1, 0, t / duration);
            yield return null;
        }

        savingUIInstance.SetActive(false);
    }

public static void SaveGame()
{
    SaveData data = new SaveData
    {
        lastScene = SceneManager.GetActiveScene().name
    };

    string json = JsonUtility.ToJson(data);
    string saveFilePath = Application.persistentDataPath + "/save.json";

    // Debug log to check save path and data
    Debug.Log("Saving game data to: " + saveFilePath);
    Debug.Log("Game Data: " + json);

    File.WriteAllText(saveFilePath, json);

    if (SceneManager.GetActiveScene().name == "1.1_MAINMENU") return;

    // Proceed with saving...
}



public static void LoadLastScene()
{
    string saveFilePath = Application.persistentDataPath + "/save.json";
    Debug.Log("Trying to load save data from: " + saveFilePath);

    if (File.Exists(saveFilePath))
    {
        string json = File.ReadAllText(saveFilePath);
        SaveData data = JsonUtility.FromJson<SaveData>(json);

        Debug.Log("Loaded Save Data: " + json);

        if (!string.IsNullOrEmpty(data.lastScene))
        {
            Debug.Log("Loading scene: " + data.lastScene);
            SceneManager.LoadScene(data.lastScene);
        }
        else
        {
            Debug.LogWarning("Save file exists but lastScene is empty!");
        }
    }
    else
    {
        Debug.LogWarning("No save file found at: " + saveFilePath);
    }
}




    public static bool SaveExists()
    {
        return File.Exists(savePath);
    }

    // New method to update the continue button based on save data
    public void UpdateContinueButtonState()
    {
        if (continueButton != null)
        {
            if (SaveExists())
            {
                continueButton.interactable = true;
                continueButton.GetComponent<Image>().sprite = enabledContinueSprite; // Set enabled sprite
            }
            else
            {
                continueButton.interactable = false;
                continueButton.GetComponent<Image>().sprite = disabledContinueSprite; // Set disabled sprite
            }
        }
    }

    public void FadeOutSavingUI()
    {
        if (savingUIInstance != null && canvasGroup != null)
        {
            StartCoroutine(FadeOutCoroutine());
        }
    }

    private IEnumerator FadeOutCoroutine()
{
    float duration = 2f;
    float t = 0;

    while (t < duration)
    {
        t += Time.deltaTime;
        canvasGroup.alpha = Mathf.Lerp(1, 0, t / duration);
        yield return null;
    }

    savingUIInstance.SetActive(false);
}

[System.Serializable]
public class SaveData
{
    public string lastScene;
}

public IEnumerator FadeInSavingUI(float fadeDuration = 1f)
{
    if (savingUIPrefab == null) yield break;

    if (savingUIInstance == null)
    {
        savingUIInstance = Instantiate(savingUIPrefab);
        DontDestroyOnLoad(savingUIInstance);
        canvasGroup = savingUIInstance.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = savingUIInstance.AddComponent<CanvasGroup>();
        }
    }

    savingUIInstance.SetActive(true);
    canvasGroup.alpha = 0f;

    float t = 0;
    while (t < fadeDuration)
    {
        t += Time.deltaTime;
        canvasGroup.alpha = Mathf.Lerp(0f, 1f, t / fadeDuration);
        yield return null;
    }

    canvasGroup.alpha = 1f;
}


}

