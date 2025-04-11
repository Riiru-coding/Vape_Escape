using UnityEngine;
using Unity.VisualScripting;
using System.IO;

public class TriggerCustomEvent : MonoBehaviour
{
    [Header("Target GameObject with Script Machine")]
    public GameObject targetObject;

    [Header("Custom Event name to trigger")]
    public string customEventName = "DataReset";

    [Header("Main Menu Object with MainMenu.cs script")]
    public GameObject mainMenuObject;

    public void TriggerEventAndDeleteSave()
    {
        // 1. Trigger Visual Scripting Event
        if (targetObject != null)
        {
            CustomEvent.Trigger(targetObject, customEventName);
            Debug.Log($"Triggered custom event '{customEventName}' on {targetObject.name}");
        }

        // 2. Delete PlayerPrefs
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
        Debug.Log("PlayerPrefs deleted.");

        // 3. Delete save.json
        string saveFilePath = Application.persistentDataPath + "/save.json";

        if (File.Exists(saveFilePath))
        {
            File.Delete(saveFilePath);
            Debug.Log("Save file deleted at: " + saveFilePath);
        }
        else
        {
            Debug.LogWarning("Save file not found at: " + saveFilePath);
        }

        // 4. Update Continue button state
        if (mainMenuObject != null)
        {
            MainMenu menu = mainMenuObject.GetComponent<MainMenu>();
            if (menu != null)
            {
                menu.RefreshContinueButtonState();
            }
            else
            {
                Debug.LogWarning("MainMenu component not found on mainMenuObject.");
            }
        }
        else
        {
            Debug.LogWarning("MainMenu GameObject reference not set.");
        }
    }
}
