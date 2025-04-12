using UnityEngine;

public class VibrationTrigger : MonoBehaviour
{
    // This method will make the device vibrate
    public void TriggerVibration()
    {
        Handheld.Vibrate();
        Debug.Log("Vibration triggered!");
    }
}
