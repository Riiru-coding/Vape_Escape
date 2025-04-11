using UnityEngine;
using System.Collections;
using UnityEngine.Audio;

public class AudioLoopCrossfade : MonoBehaviour
{
    [SerializeField] private AudioClip clip;
    [SerializeField] private float fadeDuration = 2.0f;
    [SerializeField] private AudioMixerGroup gameSoundsMixerGroup; // Drag this in the Inspector

    private AudioSource sourceA;
    private AudioSource sourceB;
    private bool isPlayingA = true;

    void Start()
    {
        // Create and set up two AudioSources
        sourceA = gameObject.AddComponent<AudioSource>();
        sourceB = gameObject.AddComponent<AudioSource>();

        SetupSource(sourceA);
        SetupSource(sourceB);

        // Start with sourceA and fade it in
        sourceA.volume = 0f;
        sourceA.Play();
        StartCoroutine(FadeIn(sourceA));
        StartCoroutine(LoopWithCrossfade());
    }

    private void SetupSource(AudioSource source)
    {
        source.clip = clip;
        source.loop = false; // Manual looping for crossfade
        source.playOnAwake = false;
        source.volume = 1f;
        source.outputAudioMixerGroup = gameSoundsMixerGroup;
    }

    private IEnumerator FadeIn(AudioSource source)
    {
        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            source.volume = Mathf.Lerp(0f, 1f, t / fadeDuration);
            yield return null;
        }
    }

    private IEnumerator LoopWithCrossfade()
    {
        while (true)
        {
            AudioSource current = isPlayingA ? sourceA : sourceB;
            AudioSource next = isPlayingA ? sourceB : sourceA;

            yield return new WaitForSeconds(current.clip.length - fadeDuration);

            next.volume = 0f;
            next.Play();

            float t = 0f;
            while (t < fadeDuration)
            {
                t += Time.deltaTime;
                float normalizedTime = t / fadeDuration;
                current.volume = Mathf.Lerp(1f, 0f, normalizedTime);
                next.volume = Mathf.Lerp(0f, 1f, normalizedTime);
                yield return null;
            }

            current.Stop();
            isPlayingA = !isPlayingA;
        }
    }

    // ✅ Call this method from a custom event to change the audio
    public void RestartWithNewClip(AudioClip newClip)
    {
        // Stop all current audio
        if (sourceA != null) sourceA.Stop();
        if (sourceB != null) sourceB.Stop();

        // Assign new clip and reconfigure sources
        clip = newClip;
        SetupSource(sourceA);
        SetupSource(sourceB);

        // Restart playback with crossfade
        isPlayingA = true;
        sourceA.volume = 0f;
        sourceA.Play();
        StartCoroutine(FadeIn(sourceA));
        StartCoroutine(LoopWithCrossfade());

        Debug.Log("AudioLoopCrossfade: Restarted with new clip.");
    }
}
