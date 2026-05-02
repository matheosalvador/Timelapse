using UnityEngine;

public class RopeInteract : MonoBehaviour
{
    private Rigidbody2D rb;
    private bool isRope = false;
    private bool isClimbing = false;
    private float originalGravityScale;
    private int Ropecontact = 0;
    private PlayerMovement playerMovement;
    private RopeMovement ropeMovement;
    private GameObject player;
    void Awake()
    {
        player = GameObject.FindWithTag("Player");
        rb = player.GetComponent<Rigidbody2D>();
        originalGravityScale = rb.gravityScale;
        playerMovement = player.GetComponent<PlayerMovement>();
        ropeMovement = player.GetComponent<RopeMovement>();
    }
    public void Interact()
    {
        if (isRope){
            rb.linearVelocity = Vector2.zero;
            isClimbing = !isClimbing;
            if (isClimbing){
                rb.gravityScale = 0f;
            } else {
                rb.gravityScale = originalGravityScale;
            }
            ropeMovement.enabled = !ropeMovement.enabled;
            playerMovement.enabled = !playerMovement.enabled;
        }
    }
    private void OnTriggerEnter2D(Collider2D collision) {
        if(collision.CompareTag("RopeSegment")) {
            Ropecontact += 1;
            isRope = Ropecontact > 0;
        }
    }
    private void OnTriggerExit2D(Collider2D collision) {
        if(collision.CompareTag("RopeSegment")) {
            Ropecontact -= 1;
            isRope = Ropecontact > 0;
        }
        if (isClimbing && !isRope){
            isClimbing = false;
            rb.gravityScale = originalGravityScale;
            ropeMovement.enabled = false;
            playerMovement.enabled = true;
        }
    }
}
