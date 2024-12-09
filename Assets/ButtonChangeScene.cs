using UnityEngine;
using UnityEngine.SceneManagement; // Required to change scenes

public class ChangeSceneWith3DTrigger : MonoBehaviour
{
    [SerializeField] private string sceneName; // Name of the scene to load
    [SerializeField] private string requiredObjectName = "Portal"; // Name of the trigger object
    private bool playerIsInTrigger = false; // Tracks if the player is inside the specific trigger

    // Called when a collider enters the trigger
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) 
        {
            Debug.Log("Player has entered the trigger: " + other.gameObject.name);
            if (gameObject.name == requiredObjectName) 
            {
                playerIsInTrigger = true; 
                Debug.Log("Player is in the correct trigger zone: " + requiredObjectName);
            }
        }
    }

    // Called when a collider exits the trigger
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player")) 
        {
            if (gameObject.name == requiredObjectName) 
            {
                playerIsInTrigger = false; 
                Debug.Log("Player has exited the trigger zone: " + requiredObjectName);
            }
        }
    }

    // This function is called when the button is clicked
    public void ChangeScene()
    {
        if (playerIsInTrigger) 
        {
            if (!string.IsNullOrEmpty(sceneName)) 
            {
                SceneManager.LoadScene(sceneName);
            }
            else 
            {
                Debug.LogWarning("Scene name is empty. Please set a scene name in the inspector.");
            }
        }
        else 
        {
            Debug.Log("Player is not in the trigger, so the button won't work.");
        }
    }
}
