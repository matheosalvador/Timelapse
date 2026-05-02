using UnityEngine;
using UnityEngine.InputSystem;
public class Raygun : MonoBehaviour
{
    private PlayerInputActions InputActions;
    PlayerMovement playerMovement;
    private SpriteRenderer weaponSpriteRenderer;
    private Rigidbody2D rb;
    private Vector3 mousePos;
    [SerializeField] private Camera mainCamera;
    public GameObject weaponObject;
    public Transform weapon;
    public float RaygunDistance = 1f;
    public GameObject rayPrefab;
    private Vector2 recoilDirection;
    private GameObject ray;
    private bool isShooting = false;
    [Header("Shooting Settings")]
    public float shootInterval = 0.2f;
    public float recoilForce = 50f;
    private void Awake(){
        InputActions = new PlayerInputActions();
        playerMovement = GetComponent<PlayerMovement>();
        weaponSpriteRenderer = weaponObject.GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
    }
    private void Update(){
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Vector2 worldPoint = mainCamera.ScreenToWorldPoint(mousePos);
        Vector2 direction = worldPoint - (Vector2)transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        weapon.rotation = Quaternion.Euler(0, 0, angle);
        weapon.position = transform.position + (Vector3)(direction.normalized * RaygunDistance);
        if (weaponObject.transform.localPosition.x < 0)
        {
            weaponSpriteRenderer.flipY = true;
        } else {
            weaponSpriteRenderer.flipY = false;
        }
        if (isShooting){
            rb.AddForce(-new Vector2(weapon.position.x - transform.position.x, weapon.position.y - transform.position.y) * recoilForce * Time.deltaTime, ForceMode2D.Impulse);
            if (Time.time > shootInterval){
                ShootRaygun();
                shootInterval = Time.time + 0.2f;
            }
        }
        if (InputActions.Player.Shoot.WasPressedThisFrame()){
            SoundManager.Instance.PlaySound2D("raygun");
            isShooting = true;
        }
        if (InputActions.Player.Shoot.WasReleasedThisFrame()){
            isShooting = false;
        }
    }
    private void ShootRaygun(){
        ray = Instantiate(rayPrefab, weapon.position, weapon.rotation);
    }
    private void OnEnable(){
        SoundManager.Instance.PlaySound2D("take raygun");
        InputActions.Player.Enable();
        weapon.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
    }
    private void OnDisable(){
        InputActions.Player.Disable();
    }
}