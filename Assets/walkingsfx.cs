using UnityEngine;

public class FootstepSound : MonoBehaviour
{
    public AudioSource footstepAudio;
    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
        if (footstepAudio == null)
            footstepAudio = GetComponent<AudioSource>();
    }

    void Update()
    {
        bool isWalking = animator.GetCurrentAnimatorStateInfo(0).IsName("mc_walk_unif");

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
