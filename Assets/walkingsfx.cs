using UnityEngine;

public class FootstepSound : MonoBehaviour
{
    [Header("Audio Settings")]
    public AudioSource footstepAudio;

    [Header("Animator Settings")]
    public string walkingStateName = "Walking"; // customizable via Inspector

    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
        if (footstepAudio == null)
            footstepAudio = GetComponent<AudioSource>();
    }

    void Update()
    {
        // Check if the current animator state is the walking state
        bool isWalking = animator.GetCurrentAnimatorStateInfo(0).IsName(walkingStateName);

        if (isWalking && !footstepAudio.isPlaying)
        {
            footstepAudio.Play();
        }
        else if (!isWalking && footstepAudio.isPlaying)
        {
            footstepAudio.Stop();
        }
    }
}
