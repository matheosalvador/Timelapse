using UnityEngine;

public class LadderInteractable : MonoBehaviour, IInteractable
{
    private Rigidbody2D rb;
    private bool isLadder = false;
    private bool isClimbing = false;
    private float originalGravityScale;
    private PlayerMovement playerMovement;
    private LadderMovement ladderMovement;
    void Awake()
    {
        rb = GameObject.FindWithTag("Player").GetComponent<Rigidbody2D>();
        originalGravityScale = rb.gravityScale;
        playerMovement = GameObject.FindWithTag("Player").GetComponent<PlayerMovement>();
        ladderMovement = GameObject.FindWithTag("Player").GetComponent<LadderMovement>();
    }
    public void Interact()
    {
        if (isLadder){
            isClimbing = !isClimbing;
            if (isClimbing){
                rb.gravityScale = 0f;
            } else {
                rb.gravityScale = originalGravityScale;
            }
            ladderMovement.enabled = !ladderMovement.enabled;
            playerMovement.enabled = !playerMovement.enabled;
        }
    }
    private void OnTriggerEnter2D(Collider2D collision) {
        if(collision.CompareTag("Player")) {
            isLadder = true;
        }
    }
    private void OnTriggerExit2D(Collider2D collision) {
        if(collision.CompareTag("Player")) {
            isLadder = false;
        }
        if (isClimbing){
            isClimbing = false;
            rb.gravityScale = originalGravityScale;
            ladderMovement.enabled = false;
            playerMovement.enabled = true;
        }
    }
}
