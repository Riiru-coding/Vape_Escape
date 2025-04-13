using System.Collections;
using TMPro;
using UnityEngine;

public class TypewriterEffect : MonoBehaviour
{
    [Header("Typing Settings")]
    public float typeDelay = 0.05f;

    private TextMeshProUGUI textMesh;
    private string fullText;
    private Coroutine typingCoroutine;

    void Awake()
    {
        textMesh = GetComponent<TextMeshProUGUI>();
        fullText = textMesh.text; // ✅ Grab the existing text
    }

    void OnEnable()
    {
        StartTyping();
    }

    public void StartTyping()
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }

        typingCoroutine = StartCoroutine(TypeText());
    }

    private IEnumerator TypeText()
    {
        textMesh.text = ""; // Clear the text first
        foreach (char c in fullText)
        {
            textMesh.text += c;
            yield return new WaitForSeconds(typeDelay);
        }
    }
}
