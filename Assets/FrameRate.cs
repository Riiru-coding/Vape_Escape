using UnityEngine;

public class FrameRateUnlocker : MonoBehaviour
{
    void Start()
    {
        // Set the target frame rate (0 means no limit, or specify a custom number like 120)
        Application.targetFrameRate = 60;

        // Ensure VSync is disabled
        QualitySettings.vSyncCount = 0;
    }
}