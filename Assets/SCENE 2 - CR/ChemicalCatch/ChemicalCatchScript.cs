using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DragImage : MonoBehaviour, IPointerDownHandler, IDragHandler, IEndDragHandler
{
    private RectTransform rectTransform;
    private Canvas canvas;
    private CanvasGroup canvasGroup;
    private Rigidbody2D rb;

    public float minX;
    public float maxX;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
        canvasGroup = GetComponent<CanvasGroup>();
        rb = GetComponent<Rigidbody2D>();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        // Disable physics while dragging
        if (rb != null) rb.isKinematic = true;

        canvasGroup.alpha = 0.7f;
        canvasGroup.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (canvas != null)
        {
            Vector2 newPosition = rectTransform.anchoredPosition + new Vector2(eventData.delta.x / canvas.scaleFactor, 0);
            newPosition.x = Mathf.Clamp(newPosition.x, minX, maxX);
            rectTransform.anchoredPosition = newPosition;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        // Re-enable physics after dragging
        if (rb != null) rb.isKinematic = false;

        canvasGroup.alpha = 1f;
        canvasGroup.blocksRaycasts = true;
    }
}
