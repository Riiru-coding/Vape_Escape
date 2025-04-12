using System.Collections;
using UnityEngine;
using TMPro;

public class TypewriterEffect : MonoBehaviour
{
    [SerializeField] TMP_Text tmpText;  // Reference to the TMP_Text component
    [SerializeField] float typingSpeed = 0.1f; // Time between characters

    [Header("Audio")]
    [SerializeField] AudioSource typingAudio; // Typing sound effect

    private string fullText; // The full text to type
    private bool isTyping = false;

    void Start()
    {
        if (tmpText != null)
        {
            // Store the full text from the TMP_Text component
            fullText = tmpText.text;

            // Clear the text initially (so it can type out)
            tmpText.text = "";

            // Start the typing effect
            StartCoroutine(TypeWriterEffectCoroutine());
        }
    }

    private IEnumerator TypeWriterEffectCoroutine()
    {
        if (typingAudio != null)
            typingAudio.Play(); // Start typing sound effect

        foreach (char c in fullText)
        {
            if (!isTyping)
                yield break;

            tmpText.text += c; // Add character to TMP_Text

            // Wait for the next character
            yield return new WaitForSeconds(typingSpeed);
        }

        // Stop typing sound effect after typing is done
        if (typingAudio != null && typingAudio.isPlaying)
            typingAudio.Stop();
    }

    public void FinishTyping()
    {
        // Instant text display and stop audio
        tmpText.text = fullText;
        if (typingAudio != null && typingAudio.isPlaying)
            typingAudio.Stop();
    }

    public void StartTyping()
    {
        // Start the typing effect if not already typing
        if (!isTyping)
        {
            isTyping = true;
            StartCoroutine(TypeWriterEffectCoroutine());
        }
    }

    private void OnEnable()
    {
        // Ensure the typing effect starts when enabled
        StartTyping();
    }
}
