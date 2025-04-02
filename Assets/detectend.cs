using UnityEngine;
using UnityEngine.UI;
using Unity.VisualScripting;

public class ScrollEventTrigger : MonoBehaviour
{
    public ScrollRect scrollRect; // Reference to the Scroll Rect
    public string eventReceiverName = "EventScriptpark"; // Name of the target GameObject
    public string customEventName = "ScrollEnd"; // Event name to trigger
    public Canvas parentCanvas; // Reference to the Canvas

    private bool hasTriggered = false; // Flag to prevent multiple triggers

    void Update()
    {
        // Prevent triggering when the Canvas is disabled
        if (parentCanvas != null && !parentCanvas.enabled)
        {
            return;
        }

        // Trigger event only once when reaching the end
        if (scrollRect.verticalNormalizedPosition <= 0.01f && !hasTriggered)
        {
            GameObject eventReceiver = GameObject.Find(eventReceiverName);
            if (eventReceiver != null)
            {
                CustomEvent.Trigger(eventReceiver, customEventName);
                hasTriggered = true; // Prevent further triggers
            }
            else
            {
                Debug.LogWarning("Event receiver GameObject not found: " + eventReceiverName);
            }
        }
        else if (scrollRect.verticalNormalizedPosition > 0.01f)
        {
            hasTriggered = false; // Reset flag when scrolled up again
        }
    }
}
