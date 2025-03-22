using UnityEngine;

public class NPCFollow : MonoBehaviour
{
    public Transform target; // The player or character to follow
    public float followSpeed = 5f;
    public float xOffset = 2f; // Offset to maintain some distance from the player
    public float stopDistance = 1f; // Distance at which NPC stops before following again

    private Animator animator;
    private bool isWaiting = false;
    private bool hasFlipped = false;
    private float lastPlayerX;

    void Start()
    {
        animator = GetComponent<Animator>();
        lastPlayerX = target.position.x;
    }

    void Update()
    {
        if (target != null)
        {
            float distanceToPlayer = target.position.x - transform.position.x;
            bool playerFacingRight = target.localScale.x > 0;
            float direction = playerFacingRight ? -1 : 1;
            Vector3 targetPosition = new Vector3(target.position.x + (xOffset * direction), transform.position.y, transform.position.z);

            // Check if player is moving
            bool isPlayerMoving = Mathf.Abs(target.position.x - lastPlayerX) > 0.01f;
            bool hasPlayerPassed = Mathf.Abs(distanceToPlayer) > stopDistance + xOffset;

            if (isWaiting)
            {
                animator.Play("claire_idle");
                if (hasPlayerPassed)
                {
                    isWaiting = false; // Resume following
                    hasFlipped = false; // Allow flipping again
                }
            }
            else
            {
                if (Mathf.Abs(distanceToPlayer) <= stopDistance)
                {
                    isWaiting = true; // Stop moving and let the player pass
                }
                else
                {
                    transform.position = Vector3.MoveTowards(transform.position, targetPosition, followSpeed * Time.deltaTime);
                    animator.Play(isPlayerMoving ? "claire_walking" : "claire_idle");
                }
            }

            // Flip NPC only when the player has completely passed and it hasn't flipped yet
            if (!hasFlipped && hasPlayerPassed)
            {
                transform.localScale = new Vector3(playerFacingRight ? -1 : 1, transform.localScale.y, transform.localScale.z);
                hasFlipped = true;
            }

            lastPlayerX = target.position.x;
        }
    }
}