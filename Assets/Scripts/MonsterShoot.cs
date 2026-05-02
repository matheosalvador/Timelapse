using UnityEngine;

public class MonsterShoot : MonoBehaviour
{
    private Transform player;
    public float lastShootTime = -Mathf.Infinity;
    public GameObject beam;
    public GameObject preBeam;
    private Rigidbody2D rb;
    private float angle;
    private Quaternion rotation;

    [Header("Shooting Settings")]
    [SerializeField] private float shootCooldown = 1f;
    [SerializeField] private float shootDuration = 0.5f;
    [SerializeField] private float shootPreparationTime = 0.5f;
    [SerializeField] private float beamOffset = 0.5f;
    [SerializeField] private GameObject preBeamPrefab;
    [SerializeField] private GameObject beamPrefab;

    private void Awake(){
        player = GameObject.FindGameObjectWithTag("Player").transform;
        rb = GetComponent<Rigidbody2D>();
    }
    private void Update()
    {
        Vector2 direction = player.position - transform.position;
        angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        if (CanShoot())
        {
            StartShoot();
        }
    }
    public bool CanShoot()
    {
        if (Time.time >= lastShootTime + shootCooldown)
        {
            lastShootTime = Time.time;
            return true;
        }
        return false;
    }
    
    public void StartShoot()
    {
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.linearVelocity = Vector2.zero;
        rotation = Quaternion.Euler(0, 0, angle);
        preBeam = Instantiate(preBeamPrefab, transform.position + rotation * transform.right * beamOffset, rotation);
        Invoke(nameof(Shoot), shootPreparationTime);
    }
    private void Shoot()
    {
        if (preBeam == null)
        {
            return;
        }
        beam = Instantiate(beamPrefab, transform.position + rotation * transform.right * beamOffset, rotation);
        DestroyPreBeam();
        Invoke(nameof(DestroyBeam), shootDuration);
        Invoke(nameof(ResetBodyType), shootDuration);
    }
    private void ResetBodyType()
    {
        rb.bodyType = RigidbodyType2D.Dynamic;
    }
    private void DestroyBeam()
    {
        if (beam != null)
        {
            Destroy(beam);
        }
    }
    private void DestroyPreBeam()
    {
        if (preBeam != null)
        {
            Destroy(preBeam);
        }
    }

    private void OnEnable()
    {
        lastShootTime = Time.time;
    }
    private void OnDisable()
    {
        DestroyBeam();
        DestroyPreBeam();
    }
}
