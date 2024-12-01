using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class DynamicDepthOfField : MonoBehaviour
{
    public PostProcessVolume postProcessVolume;
    public Transform focusPoint; // Object to focus on
    public Transform cameraTransform;
    public float focusSpeed = 2.0f; // Speed of focus adjustment

    private DepthOfField depthOfField;

    void Start()
    {
        if (postProcessVolume.profile.TryGetSettings(out depthOfField))
        {
            // Initialize Depth of Field
        }
        else
        {
            Debug.LogError("Depth of Field not found in Post-Processing Profile!");
        }
    }

    void Update()
    {
        if (depthOfField == null || focusPoint == null || cameraTransform == null)
            return;

        // Calculate the distance between the camera and the focus point
        float focusDistance = Vector3.Distance(cameraTransform.position, focusPoint.position);

        // Smoothly adjust the focus distance
        depthOfField.focusDistance.value = Mathf.Lerp(depthOfField.focusDistance.value, focusDistance, Time.deltaTime * focusSpeed);
    }
}
