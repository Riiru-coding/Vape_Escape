using System.Collections.Generic;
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
    public Spawner spawner; // Reference to Spawner script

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

    private void Update()
    {
        foreach (GameObject dropItem in GameObject.FindGameObjectsWithTag("DropItem"))
        {
            RectTransform dropItemRect = dropItem.GetComponent<RectTransform>();
            if (dropItemRect != null && RectTransformUtility.RectangleContainsScreenPoint(rectTransform, dropItemRect.position, null))
            {
                Debug.Log(dropItem.name + " caught!");
                
                if (spawner != null)
                {
                    spawner.MarkItemAsCaught(dropItem.name); // Notify the Spawner
                }
                
                switch (dropItem.name)
                {
                    case "Formaldehyde":
                        Debug.Log("Formaldehyde caught!");
                        break;
                    case "Acrolein":
                        Debug.Log("Acrolein caught!");
                        break;
                    case "Acetaldehyde":
                        Debug.Log("Acetaldehyde caught!");
                        break;
                    case "Diacetyl":
                        Debug.Log("Diacetyl caught!");
                        break;
                    case "Nicotine":
                        Debug.Log("Nicotine caught!");
                        break;
                }
                
                Destroy(dropItem);
            }
        }
    }
}
