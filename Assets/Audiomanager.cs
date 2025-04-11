using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    [Header("Audio")]
    public AudioMixer audioMixer;
    public string volumeParameter = "MasterVolume";
    private bool isMuted = false;

    [Header("UI")]
    public Image muteButtonImage;
    public Sprite soundOnSprite;
    public Sprite soundOffSprite;

    private const float mutedVolume = -80f;
    private const float normalVolume = 0f;

    private void Start()
    {
        // Initialize mute state from saved preference or default to unmuted
        isMuted = PlayerPrefs.GetInt("Muted", 0) == 1;
        ApplyMuteState();
    }

    public void ToggleMute()
    {
        isMuted = !isMuted;
        ApplyMuteState();
        PlayerPrefs.SetInt("Muted", isMuted ? 1 : 0); // Save preference
    }

    private void ApplyMuteState()
    {
        audioMixer.SetFloat(volumeParameter, isMuted ? mutedVolume : normalVolume);
        muteButtonImage.sprite = isMuted ? soundOffSprite : soundOnSprite;
    }

    public bool IsMuted()
    {
        return isMuted;
    }
}
