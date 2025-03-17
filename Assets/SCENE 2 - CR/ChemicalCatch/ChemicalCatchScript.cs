using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Unity.VisualScripting; // Required for Bolt/Visual Scripting

public class DragImage : MonoBehaviour, IPointerDownHandler, IDragHandler, IEndDragHandler
{
    private RectTransform rectTransform;
    private Canvas canvas;
    private CanvasGroup canvasGroup;
    private Vector2 storedPosition;

    public float minX;
    public float maxX;
    public Spawner spawner; // Reference to Spawner script
    public GameObject eventReceiver; // GameObject with the Script Machine

    public void ResetPosition()
    {   
    rectTransform.localPosition = storedPosition; // Restore local position
    Debug.Log("Hand-playable position restored after enabling canvas.");
    }

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
        canvasGroup = GetComponent<CanvasGroup>();

        storedPosition = rectTransform.localPosition; // Store local position
        
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        canvasGroup.alpha = 1f;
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
                    spawner.MarkItemAsCaught(dropItem.name);
                }

                // **Trigger the corresponding event in the Script Machine**
                if (eventReceiver != null)
                {
                    string eventName = "";

                    switch (dropItem.name)
                    {
                        case "Formaldehyde":
                            eventName = "OnFormaldehydeCaught";
                            break;
                        case "Acrolein":
                            eventName = "OnAcroleinCaught";
                            break;
                        case "Acetaldehyde":
                            eventName = "OnAcetaldehydeCaught";
                            break;
                        case "Diacetyl":
                            eventName = "OnDiacetylCaught";
                            break;
                        case "Nicotine":
                            eventName = "OnNicotineCaught";
                            break;
                    }

                    if (!string.IsNullOrEmpty(eventName))
                    {
                        CustomEvent.Trigger(eventReceiver, eventName);
                        Debug.Log("Event Triggered: " + eventName);
                    }
                }

                Destroy(dropItem);
            }
        }
    }
}
