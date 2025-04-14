using UnityEngine;

public class SystemStatsDisplay : MonoBehaviour
{
    private float deltaTime = 0.0f;

    void Update()
    {
        deltaTime += (Time.unscaledDeltaTime - deltaTime) * 0.1f;
    }

    void OnGUI()
    {
        int w = Screen.width, h = Screen.height;

        GUIStyle style = new GUIStyle();

        Rect rect = new Rect(10, 10, w, h * 2 / 100);
        style.alignment = TextAnchor.UpperLeft;
        style.fontSize = h * 2 / 50;
        style.normal.textColor = Color.white;

        float msec = deltaTime * 1000.0f;
        float fps = 1.0f / deltaTime;

        string text = string.Format(
            "FPS: {0:0.} ({1:0.0} ms)\n" +
            "CPU: {2}\n" +
            "GPU: {3}\n" +
            "GPU Memory: {4} MB\n" +
            "System Memory: {5} MB",
            fps, msec,
            SystemInfo.processorType,
            SystemInfo.graphicsDeviceName,
            SystemInfo.graphicsMemorySize,
            SystemInfo.systemMemorySize
        );

        GUI.Label(rect, text, style);
    }
}