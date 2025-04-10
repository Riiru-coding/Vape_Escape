using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    public AudioMixer audioMixer;  // Reference to the Audio Mixer
    public Image muteButtonImage;  // Reference to the Image component (UI button)
    public Sprite soundOnSprite;   // Sprite for sound on
    public Sprite soundOffSprite;  // Sprite for sound off

    private bool isMuted = false;  // Tracks if muted or not

    void Start()
    {
        // Initialize audio state on start
        UpdateAudioState();
    }

    // This method toggles the mute state
    public void ToggleMute()
    {
        isMuted = !isMuted;
        UpdateAudioState();
    }

    // This method updates the audio and button sprite based on mute state
    private void UpdateAudioState()
    {
        if (isMuted)
        {
            // Mute GameSounds volume
            audioMixer.SetFloat("GameSounds", -80f);  // Mute
            muteButtonImage.sprite = soundOffSprite;  // Change sprite to 'muted'
        }
        else
        {
            // Restore volume to normal
            audioMixer.SetFloat("GameSounds", 0f);    // Unmute
            muteButtonImage.sprite = soundOnSprite;   // Change sprite to 'sound on'
        }
    }

    // This method returns the current mute state
    public bool IsMuted()
    {
        return isMuted;
    }

    // This method sets the mute state directly (for use when resuming the game)
    public void SetMuteState(bool muted)
    {
        isMuted = muted;
        UpdateAudioState();
    }
}
