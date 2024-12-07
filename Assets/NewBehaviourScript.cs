using UnityEngine;

public class DepthTextureCheck : MonoBehaviour
{
    void Start()
    {
        if (Camera.main != null && Camera.main.depthTextureMode != DepthTextureMode.None)
        {
            Debug.Log("Depth texture is enabled!");
        }
        else
        {
            Debug.LogWarning("Depth texture is not enabled!");
        }
    }
}
