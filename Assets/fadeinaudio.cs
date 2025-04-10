using UnityEngine;
using System.Collections;
using UnityEngine.Audio;


public class AudioLoopCrossfade : MonoBehaviour
{
    public AudioClip clip;
    public float fadeDuration = 2.0f;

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

    [SerializeField] private AudioMixerGroup gameSoundsMixerGroup; // Drag this in the Inspector

void SetupSource(AudioSource source)
{
    source.clip = clip;
    source.loop = false; // Manual looping for crossfade
    source.playOnAwake = false;
    source.volume = 1f;

    source.outputAudioMixerGroup = gameSoundsMixerGroup; // Assign to GameSounds mixer group
}

    IEnumerator FadeIn(AudioSource source)
    {
        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            source.volume = Mathf.Lerp(0f, 1f, t / fadeDuration);
            yield return null;
        }
    }

    IEnumerator LoopWithCrossfade()
    {
        while (true)
        {
            AudioSource current = isPlayingA ? sourceA : sourceB;
            AudioSource next = isPlayingA ? sourceB : sourceA;

            // Wait until it's time to crossfade
            yield return new WaitForSeconds(current.clip.length - fadeDuration);

            // Prepare next source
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
}
