using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class typewriterUI_v2 : MonoBehaviour
{
    [SerializeField] Text text;
    [SerializeField] TMP_Text tmpProText;
    string writer;
    Coroutine coroutine;

    [SerializeField] float delayBeforeStart = 0f;
    [SerializeField] float timeBtwChars = 0.1f;
    [SerializeField] string leadingChar = "";
    [SerializeField] bool leadingCharBeforeDelay = false;
    [Space(10)] [SerializeField] private bool startOnEnable = false;

    [Header("Collision-Based")]
    [SerializeField] private bool clearAtStart = false;
    [SerializeField] private bool startOnCollision = false;
    enum options { clear, complete }
    [SerializeField] options collisionExitOptions;

    [Header("Audio")]
    [SerializeField] private AudioSource typingAudio;

    [Header("Raycast Settings")]
    [Tooltip("Disable raycast blocking on this object (useful to let clicks pass through)")]
    [SerializeField] private bool allowClickThrough = false;

    private bool isTyping = false;

    void Awake()
    {
        if (text != null)
            writer = text.text;

        if (tmpProText != null)
            writer = tmpProText.text;

        ApplyRaycastSettings();
    }

    void Start()
    {
        if (clearAtStart)
        {
            if (text != null) text.text = "";
            if (tmpProText != null) tmpProText.text = "";
        }
    }

    void Update()
    {
        if (isTyping && Input.GetMouseButtonDown(0))
        {
            FinishTyping();
        }
    }

    private void OnEnable()
    {
        if (startOnEnable)
            StartTypewriter();
    }

    private void OnCollisionEnter2D(Collision2D col)
    {
        if (startOnCollision)
            StartTypewriter();
    }

    private void OnCollisionExit2D(Collision2D other)
    {
        if (collisionExitOptions == options.complete)
        {
            if (text != null)
                text.text = writer;

            if (tmpProText != null)
                tmpProText.text = writer;
        }
        else
        {
            if (text != null)
                text.text = "";

            if (tmpProText != null)
                tmpProText.text = "";
        }

        StopAllCoroutines();
        StopTypingAudio();
        isTyping = false;
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        StopTypingAudio();
        isTyping = false;
    }

    private void StartTypewriter()
    {
        StopAllCoroutines();
        StopTypingAudio();

        if (text != null)
            text.text = "";

        if (tmpProText != null)
            tmpProText.text = "";

        if (typingAudio != null)
        {
            typingAudio.loop = true;
            typingAudio.Play();
        }

        if (text != null)
            coroutine = StartCoroutine(TypeWriterText());

        if (tmpProText != null)
            coroutine = StartCoroutine(TypeWriterTMP());

        isTyping = true;
    }

    private void FinishTyping()
    {
        StopAllCoroutines();

        if (text != null)
            text.text = writer;

        if (tmpProText != null)
            tmpProText.text = writer;

        StopTypingAudio();
        isTyping = false;
    }

    private void StopTypingAudio()
    {
        if (typingAudio != null && typingAudio.isPlaying)
            typingAudio.Stop();
    }

    IEnumerator TypeWriterText()
    {
        text.text = leadingCharBeforeDelay ? leadingChar : "";
        yield return new WaitForSeconds(delayBeforeStart);

        foreach (char c in writer)
        {
            if (!isTyping) yield break;

            if (text.text.Length > 0)
                text.text = text.text.Substring(0, text.text.Length - leadingChar.Length);

            text.text += c + leadingChar;
            yield return new WaitForSeconds(timeBtwChars);
        }

        if (leadingChar != "")
            text.text = text.text.Substring(0, text.text.Length - leadingChar.Length);

        StopTypingAudio();
        isTyping = false;
    }

    IEnumerator TypeWriterTMP()
    {
        tmpProText.text = leadingCharBeforeDelay ? leadingChar : "";
        yield return new WaitForSeconds(delayBeforeStart);

        foreach (char c in writer)
        {
            if (!isTyping) yield break;

            if (tmpProText.text.Length > 0)
                tmpProText.text = tmpProText.text.Substring(0, tmpProText.text.Length - leadingChar.Length);

            tmpProText.text += c + leadingChar;
            yield return new WaitForSeconds(timeBtwChars);
        }

        if (leadingChar != "")
            tmpProText.text = tmpProText.text.Substring(0, tmpProText.text.Length - leadingChar.Length);

        StopTypingAudio();
        isTyping = false;
    }

    private void ApplyRaycastSettings()
    {
        // If the object should allow clicks through, disable raycast components
        if (allowClickThrough)
        {
            // Disable raycast targets on Images
            foreach (var image in GetComponentsInChildren<Image>())
                image.raycastTarget = false;

            // Disable raycast targets on TMP_Text and Text
            foreach (var tmp in GetComponentsInChildren<TMP_Text>())
                tmp.raycastTarget = false;
            foreach (var txt in GetComponentsInChildren<Text>())
                txt.raycastTarget = false;

            // Also disable GraphicRaycaster if it exists
            var gr = GetComponent<GraphicRaycaster>();
            if (gr != null)
                gr.enabled = false;
        }
    }
}
