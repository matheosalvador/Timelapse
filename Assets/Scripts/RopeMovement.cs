using UnityEngine;

public class RopeMovement : MonoBehaviour
{
    private PlayerInputActions InputActions;
    private float climbInput;
    private float moveInput;
    private Rigidbody2D rb;

    [Header("Ladder Movement Settings")]
    [SerializeField] public float climbSpeed = 5f;
    [SerializeField] public float moveSpeed = 5f;

    void Awake() {
        InputActions = new PlayerInputActions();
        rb = GetComponent<Rigidbody2D>();
    }
    void OnEnable() {
        InputActions.Player.Enable();
    }
    void OnDisable() {
        InputActions.Player.Disable();
    }
    void Update() {
        climbInput = InputActions.Player.Climb.ReadValue<float>();
        moveInput = InputActions.Player.Move.ReadValue<float>();
    }
    void FixedUpdate() {
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, climbInput * climbSpeed);
    }
}
