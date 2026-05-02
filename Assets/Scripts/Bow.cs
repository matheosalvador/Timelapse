using UnityEngine;
using UnityEngine.InputSystem;
public class Bow : MonoBehaviour
{
    private PlayerInputActions InputActions;
    private Vector3 mousePos;
    private bool chargingArrow = false;
    private GameObject arrowObject;
    [SerializeField] private Camera mainCamera;
    public GameObject arrowPrefab;
    private float arrowSpeed;
    private bool arrowAvailable = true;
    public Transform weapon;
    public float bowDistance = 1f;
    [Header("Shooting Settings")]
    public float IarrowSpeed = 1f;
    public float arrowChargeRate = 0.2f;
    public float arrowMaxSpeed = 20f;
    private void Awake(){
        InputActions = new PlayerInputActions();
        arrowSpeed = IarrowSpeed;
    }
    private void Update(){
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Vector2 worldPoint = mainCamera.ScreenToWorldPoint(mousePos);
        Vector2 direction = worldPoint - (Vector2)transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        weapon.rotation = Quaternion.Euler(0, 0, angle);
        weapon.position = transform.position + (Vector3)(direction.normalized * bowDistance);

        if (InputActions.Player.Shoot.WasPressedThisFrame() && !chargingArrow && arrowAvailable){
            SoundManager.Instance.PlaySound2D("load bow");
            chargingArrow = true;
        }

        if (chargingArrow){
            arrowSpeed += arrowChargeRate * Time.deltaTime;
            arrowSpeed = Mathf.Min(arrowSpeed, arrowMaxSpeed);
        }

        if (InputActions.Player.Shoot.WasReleasedThisFrame() && chargingArrow && arrowAvailable){
            chargingArrow = false;
            ShootArrow();
            arrowSpeed = IarrowSpeed;
            arrowAvailable = false;
        }
        
        if (InputActions.Player.Reload.triggered){ 
            Reload();
        }
    }
    private void Reload(){
        SoundManager.Instance.PlaySound2D("take bow");
        Destroy(arrowObject);
        arrowAvailable = true;
    }
    void ShootArrow(){
        SoundManager.Instance.PlaySound2D("bow");
        GameObject arrow = Instantiate(arrowPrefab, weapon.position, weapon.rotation);
        arrowObject = arrow;
        Rigidbody2D rb = arrow.GetComponent<Rigidbody2D>();
        rb.linearVelocity = weapon.right * arrowSpeed;
    }
    private void OnEnable(){
        SoundManager.Instance.PlaySound2D("take bow");
        InputActions.Player.Enable();
        weapon.transform.localScale = new Vector3(1f, 1f, 1f);
    }
    private void OnDisable(){
        InputActions.Player.Disable();
    }
}
