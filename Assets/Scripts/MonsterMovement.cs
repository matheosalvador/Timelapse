using UnityEngine;

public class MonsterMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    private float distanceToPlayer;
    private CircleCollider2D circleCollider;
    private Transform player;

    [Header("Attraction Settings")]

    [SerializeField] private float distance = 5f;
    [SerializeField] private float k = 15f;
    [SerializeField] private float dampingRatio = 1f;
    [SerializeField] private float a = 0.04f;
    [SerializeField] private float maxSpeed = 10f;
    
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        circleCollider = GetComponent<CircleCollider2D>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }
    void FixedUpdate()
    {
        //calculate the direction and distance to the player
        Vector2 toPlayer = (Vector2)(player.position - transform.position);
        distanceToPlayer = toPlayer.magnitude;
        Vector2 directionToPlayer = toPlayer.normalized;
        Vector2 targetPosition = (Vector2)player.position - directionToPlayer * distance;

        //calculate the attraction force
        Vector2 toTarget = targetPosition - (Vector2)transform.position;
        float distanceToTarget = toTarget.magnitude;
        Vector2 direction = toTarget.normalized;

        //calculate the attraction magnitude
        float attractionMag = k * distanceToTarget / (1f + a * distanceToTarget * distanceToTarget);

        //limit the attraction force to prevent excessive acceleration
        float F_max = rb.mass * maxSpeed / Time.fixedDeltaTime;
        attractionMag = Mathf.Min(attractionMag, F_max);
        Vector2 attractionForce = direction * attractionMag;

        //calculate the damping force
        float damping = 2f * Mathf.Sqrt(k * rb.mass) * dampingRatio;
        Vector2 dampingForce = -rb.linearVelocity * damping;

        //apply the forces to the monster
        rb.AddForce(attractionForce + dampingForce);
    }
    void OnDisable(){
        rb.linearVelocity = Vector2.zero;
    }
}
