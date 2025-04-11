using UnityEngine;
using UnityEngine.Audio;

public class PauseManager : MonoBehaviour
{
    public GameObject pauseMenuUI;
    public AudioMixer audioMixer;
    public string volumeParameter = "GameSounds";
    private bool isPaused = false;

    private AudioManager audioManager; // Reference to the AudioManager

    private const float mutedVolume = -80f;
    private const float normalVolume = 0f;

    void Start()
    {
        audioManager = FindFirstObjectByType<AudioManager>();
    }

    void Update()
    {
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
            Time.timeScale = 0f;
            pauseMenuUI.SetActive(true);
            // Don't change audio, just pause gameplay
        }
        else
        {
            ResumeGame();
        }
    }

    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;
        pauseMenuUI.SetActive(false);

        // Only unmute if the game wasn't manually muted
        if (audioManager != null && !audioManager.IsMuted())
        {
            audioMixer.SetFloat(volumeParameter, normalVolume);
        }
    }

    public void QuitGame()
    {
        Debug.Log("Quitting Game...");
        Application.Quit();
    }
}
