using UnityEngine;

public class arrow : MonoBehaviour
{
    private Transform anchor;
    private Transform visual;
    private Rigidbody2D rb;
    bool hashit = false;
    void Start()
    {
        visual = transform.GetChild(0);
        rb = GetComponent<Rigidbody2D>();
    }
    void Update()
    {
        if (!hashit)
        {
            float angle = Mathf.Atan2(rb.linearVelocity.y, rb.linearVelocity.x) * Mathf.Rad2Deg;
            visual.rotation = Quaternion.Euler(0, 0, angle);
        }
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Ground") && !hashit)
        {
            hashit = true;
            rb.linearVelocity = Vector2.zero;
            rb.bodyType = RigidbodyType2D.Kinematic;
        }
    }
}
