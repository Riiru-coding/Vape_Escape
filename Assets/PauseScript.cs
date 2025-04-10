using UnityEngine;

public class PauseManager : MonoBehaviour
{
    public GameObject pauseMenuUI;
    public AudioManager audioManager;  // Reference to AudioManager

    private bool isPaused = false;
    private bool muteStateBeforePause = false; // Track the mute state before pause

    void Update()
    {
        // Optional: Press Escape to toggle pause
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }
    }

    public void TogglePause()
    {
        isPaused = !isPaused;

        if (isPaused)
        {
            Time.timeScale = 0f; // Pause the game
            pauseMenuUI.SetActive(true);

            // Track current mute state before pausing
            muteStateBeforePause = audioManager.IsMuted();
        }
        else
        {
            Time.timeScale = 1f; // Resume the game
            pauseMenuUI.SetActive(false);

            // Ensure the audio stays in the same state (respect mute state)
            audioManager.SetMuteState(muteStateBeforePause);
        }
    }

    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;
        pauseMenuUI.SetActive(false);

        // Ensure the audio stays in the same state (respect mute state)
        audioManager.SetMuteState(muteStateBeforePause);
    }

    public void QuitGame()
    {
        // Application.Quit only works in a built game
        Debug.Log("Quitting Game...");
        Application.Quit();
    }
}
