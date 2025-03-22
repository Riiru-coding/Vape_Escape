using UnityEngine;

public class NPCFollow : MonoBehaviour
{
    public Transform target; // The player or character to follow
    public float followSpeed = 5f;
    public float xOffset = 2f; // Offset to maintain some distance from the player
    public float stopDistance = 1f; // Distance at which NPC stops before following again

    private Animator animator;
    private Rigidbody2D playerRb;
    private bool isWaiting = false;

    void Start()
    {
        animator = GetComponent<Animator>();
        playerRb = target.GetComponent<Rigidbody2D>(); // Get the player's Rigidbody2D
    }

    void Update()
    {
        if (target != null && playerRb != null)
        {
            float distanceToPlayer = target.position.x - transform.position.x;
            bool playerFacingRight = target.localScale.x > 0;
            float direction = playerFacingRight ? -1 : 1;
            Vector3 targetPosition = new Vector3(target.position.x + (xOffset * direction), transform.position.y, transform.position.z);

            // Check if the player is moving by reading velocity instead
            bool isPlayerMoving = Mathf.Abs(playerRb.linearVelocity.x) > 0.1f;
            
            if (isWaiting)
            {
                animator.Play("claire_idle");
                
                // Wait until the player moves far enough before following again
                if (Mathf.Abs(distanceToPlayer) > stopDistance + xOffset)
                {
                    isWaiting = false; // Resume following
                }
            }
            else
            {
                if (Mathf.Abs(distanceToPlayer) <= stopDistance && isPlayerMoving)
                {
                    isWaiting = true; // Stop moving and let the player pass
                }
                else if (!isWaiting)
                {
                    transform.position = Vector3.MoveTowards(transform.position, targetPosition, followSpeed * Time.deltaTime);
                    animator.Play("claire_walking");
                }
            }
        }
    }
}
