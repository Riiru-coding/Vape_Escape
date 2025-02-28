using UnityEngine;

public class FPSDisplay : MonoBehaviour
{
    private float deltaTime = 0.0f;

    void Update()
    {
        deltaTime += (Time.deltaTime - deltaTime) * 0.1f;
    }

    void OnGUI()
    {
        int fps = Mathf.CeilToInt(1.0f / deltaTime);
        string fpsText = fps + " FPS";

        // Create a custom GUIStyle
        GUIStyle style = new GUIStyle();
        style.fontSize = 30; // Set the font size (adjust this as needed)
        style.normal.textColor = Color.white; // Set text color to white

        // Draw the FPS counter with the custom style
        GUI.Label(new Rect(50, 50, 300, 50), fpsText, style);
    }
}
