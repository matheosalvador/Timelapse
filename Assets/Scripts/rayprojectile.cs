using UnityEngine;

public class rayprojectile : MonoBehaviour
{
    private Rigidbody2D rb;
    private Vector2 startingPosition;
    private Vector2 maxScale;
    [SerializeField] private float speed = 50f;
    [SerializeField] private float maxDistance = 50f;
    [SerializeField] private float force = 1f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        startingPosition = transform.position;
        rb.linearVelocity = transform.right * speed;
        maxScale = transform.localScale;
        transform.localScale = Vector2.zero;
    }
    void FixedUpdate()
    {
        if (Vector2.Distance(startingPosition, transform.position) > maxDistance)
        {
            Destroy(gameObject);
        }
        transform.localScale = Vector2.Distance(startingPosition, transform.position) / maxDistance * maxScale;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.GetComponent<Rigidbody2D>() != null && collision.gameObject.tag != "ray" && collision.gameObject.tag != "Player")
        {
            Rigidbody2D rigidbody = collision.gameObject.GetComponent<Rigidbody2D>();
            if (rigidbody.bodyType == RigidbodyType2D.Dynamic || rigidbody.bodyType == RigidbodyType2D.Kinematic)
            {
                rigidbody.AddForce(rb.linearVelocity * force, ForceMode2D.Impulse);
            }
        }
    }
}
