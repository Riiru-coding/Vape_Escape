using UnityEngine;
using UnityEngine.UI;

public class AllowClickThroughUI : MonoBehaviour
{
    void Awake()
    {
        // Disable raycast target on all UI graphics
        foreach (var g in GetComponentsInChildren<Graphic>(true))
        {
            g.raycastTarget = false;
        }

        // Disable GraphicRaycaster if it exists
        var raycaster = GetComponent<GraphicRaycaster>();
        if (raycaster) raycaster.enabled = false;

        // Disable CanvasGroup raycast blocking if it exists
        var cg = GetComponent<CanvasGroup>();
        if (cg) cg.blocksRaycasts = false;
    }
}
