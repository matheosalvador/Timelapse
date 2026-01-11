using UnityEngine;

public class LadderMovement : MonoBehaviour
{
    private PlayerInputActions InputActions;
    private float climbInput;
    private Rigidbody2D rb;

    [Header("Ladder Movement Settings")]
    [SerializeField] public float climbSpeed = 5f;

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
    }
    void FixedUpdate() {
        rb.linearVelocity = new Vector2(0f, climbInput * climbSpeed);
    }
}
