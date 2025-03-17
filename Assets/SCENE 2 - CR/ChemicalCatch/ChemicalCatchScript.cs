using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DragImage : MonoBehaviour, IPointerDownHandler, IDragHandler, IEndDragHandler
{
    private RectTransform rectTransform;
    private Canvas canvas;
    private CanvasGroup canvasGroup;

    public float minX;
    public float maxX;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
        canvasGroup = GetComponent<CanvasGroup>();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        // Makes sure the object is draggable
        canvasGroup.alpha = 0.7f;
        canvasGroup.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        // Moves the object only horizontally with touch/mouse drag
        if (canvas != null)
        {
            Vector2 newPosition = rectTransform.anchoredPosition + new Vector2(eventData.delta.x / canvas.scaleFactor, 0);
            newPosition.x = Mathf.Clamp(newPosition.x, minX, maxX);
            rectTransform.anchoredPosition = newPosition;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        // Restore transparency and raycasting when drag ends
        canvasGroup.alpha = 1f;
        canvasGroup.blocksRaycasts = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Collision detected with: " + other.gameObject.name);

        if (other.CompareTag("Formaldehyde"))
        {
            Debug.Log("Formaldehyde caught!");
        }
        else if (other.CompareTag("Acrolein"))
        {
            Debug.Log("Acrolein caught!");
        }
        else if (other.CompareTag("Acetaldehyde"))
        {
            Debug.Log("Acetaldehyde caught!");
        }
        else if (other.CompareTag("Diacetyl"))
        {
            Debug.Log("Diacetyl caught!");
        }
        else if (other.CompareTag("Nicotine"))
        {
            Debug.Log("Nicotine caught!");
        }

        Destroy(other.gameObject);
    }
}
