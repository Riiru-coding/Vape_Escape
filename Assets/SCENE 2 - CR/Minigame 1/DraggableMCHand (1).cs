using UnityEngine;
using UnityEngine.EventSystems;

public class DraggableMCHand : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler
{
    private Vector3 originalPosition;
    public RectTransform AcceptZone;
    private bool isInAcceptZone = false;

    void Start()
    {
        originalPosition = transform.position;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        // You can add effects like scaling when dragging starts
    }

    public void OnDrag(PointerEventData eventData)
    {
        Vector3 newPosition = transform.position;
        newPosition.x = Input.mousePosition.x; // Allow only horizontal movement
        transform.position = newPosition;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (IsInsideAcceptZone())
        {
            Debug.Log("MCHand dropped in AcceptZone!");
            TriggerAcceptZoneEvent();
        }
        else
        {
            StartCoroutine(SmoothSnapBack());
        }
    }

    private bool IsInsideAcceptZone()
    {
        return RectTransformUtility.RectangleContainsScreenPoint(AcceptZone, transform.position);
    }

    private void TriggerAcceptZoneEvent()
    {
        // You can replace this with an actual event or action
        Debug.Log("Triggering AcceptZone event");
    }

    private System.Collections.IEnumerator SmoothSnapBack()
    {
        float duration = 0.5f;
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
