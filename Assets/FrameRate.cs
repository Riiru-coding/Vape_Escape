using UnityEngine;

public class PerformanceOptimizer : MonoBehaviour
{
    void Start()
    {
        // Set the target frame rate
        Application.targetFrameRate = 60;
        QualitySettings.vSyncCount = 0;
    }
}
