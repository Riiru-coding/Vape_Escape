using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Unity.VisualScripting; // Required for Visual Scripting Custom Events
using System; // Required for System.Action

public class ScreenEffects : MonoBehaviour
{
    [Header("Post-Processing Effects")]
    public Volume postProcessVolume;
    private ColorAdjustments colorAdjustments;
    private Vignette vignette;

    [Header("Effect Settings")]
    [Range(0f, 1f)] public float dimAmount = 0.3f;
    [Range(0f, 1f)] public float vignetteIntensity = 0.5f;
    public float effectDuration = 2f;

    [Header("Camera Shake")]
    public Transform cameraTransform;
    public float shakeDuration = 1f;
    public float shakeMagnitude = 0.1f;

    private Vector3 originalCamPosition;

    void Start()
    {
        if (postProcessVolume != null)
        {
            postProcessVolume.profile.TryGet(out colorAdjustments);
            postProcessVolume.profile.TryGet(out vignette);
        }
        originalCamPosition = cameraTransform.position;

        // Correct way to register an event with EventBus
        EventBus.Register(new EventHook("TriggerScreenEffects"), (Action<object>)OnTriggerCustomEvent);
    }

    // ✅ Corrected method signature to match System.Action<object>
    private void OnTriggerCustomEvent(object args)
    {
        StopAllCoroutines();
        StartCoroutine(ApplyEffects());
        StartCoroutine(ShakeCamera());
    }

    private IEnumerator ApplyEffects()
    {
        float timer = 0f;
        while (timer < effectDuration)
        {
            timer += Time.deltaTime;
            float progress = timer / effectDuration;

            if (colorAdjustments != null)
                colorAdjustments.postExposure.value = Mathf.Lerp(0, -dimAmount, progress);

            if (vignette != null)
                vignette.intensity.value = Mathf.Lerp(0, vignetteIntensity, progress);

            yield return null;
        }
    }

    private IEnumerator ShakeCamera()
    {
        float timer = 0f;
        while (timer < shakeDuration)
        {
            timer += Time.deltaTime;
            cameraTransform.localPosition = originalCamPosition + (Vector3)UnityEngine.Random.insideUnitCircle * shakeMagnitude;
            yield return null;
        }
        cameraTransform.localPosition = originalCamPosition;
    }

    private void OnDestroy()
    {
        // Correct way to unregister an event with EventBus
        EventBus.Unregister(new EventHook("TriggerScreenEffects"), (Action<object>)OnTriggerCustomEvent);
    }
}
