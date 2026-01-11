using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour {
   
    private PlayerInputActions InputActions;
    private float moveInput;
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private bool isGrounded;
    private bool isJumping;
    private bool doubleJump;

    [Header("Movement Settings")]
    [SerializeField] public float speed = 5f;
    [SerializeField] public float jumpForce = 5f;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;


    // Update is called once per frame
    void Awake() {
        InputActions = new PlayerInputActions();
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    void OnEnable() {
        InputActions.Player.Enable();
    }

    void OnDisable() {
        InputActions.Player.Disable();
    }

    void Update() {
        moveInput = InputActions.Player.Move.ReadValue<float>();
        if (InputActions.Player.Jump.triggered) {
            if (isGrounded) {
                isJumping = true;
            } else if (doubleJump) {
                isJumping = true;
                doubleJump = false;
            }

        }

    }

    void FixedUpdate() {
        rb.linearVelocity = new Vector2(moveInput * speed, rb.linearVelocity.y);
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        if (isGrounded) {
            doubleJump = true;
        }
        if (moveInput > 0) {
            sr.flipX = false;
        } else if (moveInput < 0) {
            sr.flipX = true;
        }
        if (isJumping) {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
            rb.AddForce(new Vector2(0f, jumpForce), ForceMode2D.Impulse);
            isJumping = false;
        }

    }
    void OnDrawGizmosSelected() {
        if (groundCheck != null) {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}
