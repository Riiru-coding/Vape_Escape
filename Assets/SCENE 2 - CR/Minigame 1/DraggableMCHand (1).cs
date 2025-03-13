using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;
using System;
using Unity.VisualScripting;

public class DraggableMCHand : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private Vector3 originalPosition;
    public RectTransform AcceptZone;
    public RectTransform RejectZone;
    public float minX, maxX; // Limits for horizontal movement
    public float snapBackSpeed = 5f; // Speed of smooth snapping
    public Action OnAccepted; // Event to trigger when dropped in AcceptZone
    public Action OnRejected; // Event to trigger when dropped in RejectZone
    public GameObject EventScript; // Reference to the GameObject holding the Visual Scripting graph

    private void Start()
    {
        originalPosition = transform.position;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        StopAllCoroutines(); // Stop any ongoing snapping
    }

    public void OnDrag(PointerEventData eventData)
    {
        float newX;
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            newX = touch.position.x;
        }
        else
        {
            newX = Input.mousePosition.x;
        }
        
        // Clamp position within limits
        newX = Mathf.Clamp(newX, minX, maxX);
        transform.position = new Vector3(newX, originalPosition.y, originalPosition.z);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        Vector2 localPoint;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(AcceptZone, eventData.position, eventData.pressEventCamera, out localPoint))
        {
            if (AcceptZone.rect.Contains(localPoint))
            {
                Debug.Log("MCHand dropped in AcceptZone!");
                OnAccepted?.Invoke(); // Trigger assigned event
                
                if (EventScript != null)
                {
                    CustomEvent.Trigger(EventScript, "acceptoffer"); // Trigger event on EventScript object
                }
                return;
            }
        }
        
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(RejectZone, eventData.position, eventData.pressEventCamera, out localPoint))
        {
            if (RejectZone.rect.Contains(localPoint))
            {
                Debug.Log("MCHand dropped in RejectZone!");
                OnRejected?.Invoke(); // Trigger assigned event
                
                if (EventScript != null)
                {
                    CustomEvent.Trigger(EventScript, "rejectoffer"); // Trigger event on EventScript object
                }
                return;
            }
        }
        
        StartCoroutine(SmoothSnapBack());
    }

    private IEnumerator SmoothSnapBack()
    {
        float duration = 0.5f; // Duration of the snap back
        float elapsedTime = 0f;
        Vector3 startPosition = transform.position;
        while (elapsedTime < duration)
        {
            transform.position = Vector3.Lerp(startPosition, originalPosition, elapsedTime / duration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        transform.position = originalPosition;
    }
}
