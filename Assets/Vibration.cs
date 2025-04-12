using UnityEngine;

public class VibrationWithDuration : MonoBehaviour
{
#if UNITY_ANDROID && !UNITY_EDITOR
    private AndroidJavaObject vibrator;

    void Start()
    {
        AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
        AndroidJavaObject activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
        vibrator = activity.Call<AndroidJavaObject>("getSystemService", "vibrator");
    }

    public void VibrateForMilliseconds(int milliseconds)
    {
        if (vibrator != null)
        {
            vibrator.Call("vibrate", (long)milliseconds);
            Debug.Log($"Vibrating for {milliseconds}ms");
        }
    }
#else
    public void VibrateForMilliseconds(int milliseconds)
    {
        Debug.Log("VibrateForMilliseconds works only on Android devices.");
        Handheld.Vibrate(); // fallback
    }
#endif
}
