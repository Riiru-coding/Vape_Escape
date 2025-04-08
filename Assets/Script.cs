using UnityEngine;
using UnityEngine.UI;

public class SoundToggleButton : MonoBehaviour
{
    public Sprite soundOnSprite;
    public Sprite soundOffSprite;

    private Image buttonImage;
    private bool isMuted = false;

    private void Start()
    {
        buttonImage = GetComponent<Image>();
        buttonImage.sprite = soundOnSprite;
        AudioListener.volume = 1f;
    }

    public void ToggleSound()
    {
        isMuted = !isMuted;

        if (isMuted)
        {
            AudioListener.volume = 0f;
            buttonImage.sprite = soundOffSprite;
        }
        else
        {
            AudioListener.volume = 1f;
            buttonImage.sprite = soundOnSprite;
        }
    }
}
