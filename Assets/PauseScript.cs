using UnityEngine;
using UnityEngine.Audio;
using System.Collections;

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

    public void TogglePause()
    {
        isPaused = !isPaused;

        if (isPaused)
        {
            PauseGame();
        }
        else
        {
            ResumeGame();
        }
    }

    public void PauseGame()
    {
        StartCoroutine(DelayedPause());
    }

    private IEnumerator DelayedPause()
    {
        pauseMenuUI.SetActive(true);  // Show UI first
        yield return new WaitForEndOfFrame(); // Let Unity render at least one frame
        Time.timeScale = 0f; // THEN pause
        isPaused = true;
    }

    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;
        pauseMenuUI.SetActive(false);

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

    void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus && !isPaused)
        {
            PauseGame(); // Automatically pause when losing focus
        }
    }

    // Optional: Also pause when minimized or app is paused on mobile
    void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus && !isPaused)
        {
            PauseGame();
        }
    }
}
