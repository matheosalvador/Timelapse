using UnityEngine;
using UnityEngine.InputSystem;
public class Gun : MonoBehaviour
{
    private PlayerInputActions InputActions;
    PlayerMovement playerMovement;
    private SpriteRenderer weaponSpriteRenderer;
    private Rigidbody2D rb;
    private Vector3 mousePos;
    private GameObject ammo;
    [SerializeField] private Camera mainCamera;
    public GameObject ammoPrefab;
    public GameObject weaponObject;
    private int shots = 0;
    public Transform weapon;
    public float gunDistance = 1f;
    private Vector2 recoilDirection;
    [Header("Shooting Settings")]
    public float bulletSpeed = 50f;
    public float recoilForce = 50f;
    public int ammoCapacity = 2;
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
        weapon.position = transform.position + (Vector3)(direction.normalized * gunDistance);
        if (weaponObject.transform.localPosition.x < 0)
        {
            weaponSpriteRenderer.flipY = true;
        } else {
            weaponSpriteRenderer.flipY = false;
        }
        if (InputActions.Player.Shoot.triggered && shots < ammoCapacity){
            ShootGun();
            shots += 1;
        }
        if (playerMovement.GetIsGrounded()){
            Reload();
        }
    }
    private void ShootGun(){
        SoundManager.Instance.PlaySound2D("gun");
        ammo = Instantiate(ammoPrefab, weapon.position, weapon.rotation);
        Rigidbody2D ammorb = ammo.GetComponent<Rigidbody2D>();
        ammorb.linearVelocity = weapon.right * bulletSpeed;
        rb.linearVelocity = Vector2.zero;
        recoilDirection = -new Vector2(weapon.position.x - transform.position.x, (weapon.position.y - transform.position.y)* 1.2f);
        rb.AddForce(recoilDirection * recoilForce, ForceMode2D.Impulse);
    }
    private void Reload(){
        shots = 0;
    }
    private void OnEnable(){
        SoundManager.Instance.PlaySound2D("take gun");
        InputActions.Player.Enable();
        weapon.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
    }
    private void OnDisable(){
        InputActions.Player.Disable();
    }
}