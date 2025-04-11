using UnityEngine;
using UnityEngine.Audio;

public class UIAudioManager : MonoBehaviour
{
    public static UIAudioManager Instance;

    [Header("Audio")]
    public AudioClip clickSound;
    public AudioMixerGroup uiSoundMixerGroup;

    private AudioSource audioSource;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Create an AudioSource for UI sounds
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.outputAudioMixerGroup = uiSoundMixerGroup;
        audioSource.playOnAwake = false;
        audioSource.volume = 0.5f; // Set volume to 0.5
    }

    public void PlayClickSound()
    {
        if (clickSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(clickSound);
        }
    }
}
