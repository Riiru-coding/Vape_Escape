using UnityEngine;

[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class CustomDepthOfField : MonoBehaviour
{
    public Material depthOfFieldMaterial; // Reference to the material (link to the shader)
    public Transform focusObject; // Object to focus on
    public float focusDistance = 5.0f; // Default focus distance
    public float blurIntensity = 2.0f; // Blur intensity

    private Camera cam;

    void Start()
    {
        cam = GetComponent<Camera>();
        cam.depthTextureMode = DepthTextureMode.Depth;
    }

    void OnRenderImage(RenderTexture src, RenderTexture dest)
    {
        if (depthOfFieldMaterial != null)
        {
            if (focusObject != null)
            {
                // Calculate distance from camera to the object
                focusDistance = Vector3.Distance(transform.position, focusObject.position);
            }

            depthOfFieldMaterial.SetFloat("_FocusDistance", focusDistance);
            depthOfFieldMaterial.SetFloat("_BlurIntensity", blurIntensity);

            // Blit the image through the depth of field effect
            Graphics.Blit(src, dest, depthOfFieldMaterial);
        }
        else
        {
            Graphics.Blit(src, dest);
        }
    }
}
