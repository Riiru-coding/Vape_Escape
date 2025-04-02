using UnityEngine;

public class PerformanceOptimizer : MonoBehaviour
{
    public int targetFrameRate = 60;
    private float checkInterval = 10f;
    private float nextCheckTime = 0f;
    private int lowQualityThreshold = 40;
    private int highQualityThreshold = 55;
    private int[] qualityLevels;
    private int currentQualityLevel;
    
    void Start()
    {
        // Set the target frame rate
        Application.targetFrameRate = targetFrameRate;
        QualitySettings.vSyncCount = 0;
        
        // Get available quality levels and set to highest initially
        qualityLevels = new int[QualitySettings.names.Length];
        for (int i = 0; i < qualityLevels.Length; i++)
        {
            qualityLevels[i] = i;
        }
        
        currentQualityLevel = QualitySettings.GetQualityLevel();
    }

    void Update()
    {
        // Check performance at intervals to avoid excessive computation
        if (Time.time >= nextCheckTime)
        {
            AdjustQualityBasedOnFPS();
            nextCheckTime = Time.time + checkInterval;
        }
    }

    void AdjustQualityBasedOnFPS()
    {
        float avgFPS = Mathf.Clamp(1f / Time.deltaTime, 1, 120);

        if (avgFPS < lowQualityThreshold && currentQualityLevel > 0)
        {
            // Reduce quality to improve performance
            currentQualityLevel--;
            QualitySettings.SetQualityLevel(currentQualityLevel, true);
            Debug.Log("Lowering quality to: " + QualitySettings.names[currentQualityLevel]);
        }
        else if (avgFPS > highQualityThreshold && currentQualityLevel < qualityLevels.Length - 1)
        {
            // Increase quality if performance is stable
            currentQualityLevel++;
            QualitySettings.SetQualityLevel(currentQualityLevel, true);
            Debug.Log("Increasing quality to: " + QualitySettings.names[currentQualityLevel]);
        }
    }
}
