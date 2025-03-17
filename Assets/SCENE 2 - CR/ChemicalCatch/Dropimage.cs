using UnityEngine;

public class DropImage : MonoBehaviour
{
    public float fallSpeed = 300f; // Adjust this value for speed

    private RectTransform rectTransform;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    private void Update()
    {
        // Moves the UI element down
        rectTransform.anchoredPosition += new Vector2(0, -fallSpeed * Time.deltaTime);
        
        // Destroy if it moves off-screen
        if (rectTransform.anchoredPosition.y < -Screen.height)
        {
            Destroy(gameObject);
        }
    }
}
