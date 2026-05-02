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
    [SerializeField] public float airSpeed = 5f;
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
                SoundManager.Instance.PlaySound2D("jump");
                isJumping = true;
            } else if (doubleJump) {
                SoundManager.Instance.PlaySound2D("double jump");
                isJumping = true;
                doubleJump = false;
            }

        }

    }
    public bool GetIsGrounded() {
        return isGrounded;
    }
    void FixedUpdate() {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        if (isGrounded){
            rb.linearVelocity = new Vector2(moveInput * speed, rb.linearVelocity.y);
        }
        if (isGrounded) {
            doubleJump = true;
        }
        if (moveInput != 0) {
            if (moveInput > 0) {
                sr.flipX = false;
            } else {
                sr.flipX = true;
            }
            if (isGrounded)
            {
                rb.linearVelocity = new Vector2(moveInput * speed, rb.linearVelocity.y);
            }
            else
            {
                rb.AddForce(new Vector2(moveInput * airSpeed, 0f), ForceMode2D.Impulse);
            }
        }
        if (isJumping) {
            rb.linearVelocity = new Vector2(moveInput * speed, 0f);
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
